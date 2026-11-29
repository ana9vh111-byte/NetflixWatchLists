# Netflix WatchLists

Aplicación para consultar un catálogo de películas y series y organizarlo en listas de seguimiento personales.

## Requisitos para ejecutar localmente

- .NET 8 SDK (`dotnet --version` debe mostrar una versión `8.0.x`).
- Docker Desktop con Docker Compose v2.
- Node.js LTS y npm.

La aplicación no está desplegada en un servidor público: quien la evalúe debe clonar el repositorio y arrancar sus servicios siguiendo estos pasos.

## Arquitectura

La solución se organiza en proyectos pequeños con responsabilidades explícitas:

- `Domain`: entidades y tipos de dominio, sin dependencia de EF Core ni de la API.
- `Application`: contratos, DTOs y servicios de aplicación. Aquí vive la lógica de negocio.
- `Infrastructure`: persistencia con EF Core y MySQL (Pomelo).
- `Api`: endpoints REST, composición de dependencias, Swagger y manejo HTTP.
- `UnitTests`: pruebas de servicios de aplicación con xUnit y Moq.
- `frontend`: aplicación Vue 3 con Bootstrap 5 y Axios.

Las dependencias apuntan hacia el dominio: `Application` depende de `Domain`; `Infrastructure` implementa necesidades de persistencia de la aplicación; y `Api` conecta las capas. Los controladores deben limitarse a traducir HTTP y delegar el trabajo a servicios.

## Modelo relacional

- `Users` tiene una relación 1:N con `Watchlists`.
- `Watchlists` y `MediaItems` tienen una relación N:M mediante `WatchlistItems`.
- `MediaItems` y `Genres` tienen una relación N:M mediante `MediaItemGenres`.
- `WatchlistItems` y `MediaItemGenres` usan claves primarias compuestas; así la base de datos impide asociaciones duplicadas.
- El email de usuario y el nombre de género son únicos. El nombre de lista es único por usuario.
- Las categorías se almacenan en `Genres`, no como texto repetido en cada contenido.
- Las contraseñas se almacenan como hash (`PasswordHash`), nunca en texto plano.

`AppDbContext.OnModelCreating` configura las longitudes, campos obligatorios, índices, claves, relaciones y reglas de borrado. El catálogo no se elimina en cascada desde una lista: `DeleteBehavior.Restrict` evita borrar un contenido que aún esté asociado.

## Decisiones SOLID

- **SRP:** cada capa tiene un motivo de cambio distinto: HTTP en `Api`, reglas de aplicación en `Application`, modelo en `Domain` y persistencia en `Infrastructure`.
- **OCP:** los controladores consumen interfaces de servicios; se pueden añadir implementaciones o casos de uso sin convertir los controladores en el lugar de la lógica.
- **LSP:** las implementaciones de los servicios deben respetar los contratos de sus interfaces y poder sustituirse sin cambiar el comportamiento esperado por sus consumidores.
- **ISP:** los contratos de aplicación se mantendrán enfocados por caso de uso (por ejemplo, catálogo, autenticación y listas), en vez de una interfaz general con métodos no relacionados.
- **DIP:** la API depende de abstracciones de aplicación; los detalles de EF Core y MySQL quedan en infraestructura.

## MySQL local

La cadena de conexión de `appsettings.json` coincide con las credenciales de desarrollo del Compose. Para otros entornos, sobrescríbela con la variable `ConnectionStrings__MySql`; no reutilices las credenciales locales fuera del equipo.

```bash
docker compose up -d --wait
```

En PowerShell, crea una clave aleatoria para esta sesión y arranca la API:

```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$env:Jwt__SigningKey = [Convert]::ToBase64String($bytes)
dotnet tool restore
dotnet run --project .\backend\src\NetflixWatchLists.Api\NetflixWatchLists.Api.csproj
```

MySQL escucha en `localhost:3307` (el puerto interno del contenedor sigue siendo `3306`, para no interferir con instalaciones locales), crea `netflix_watchlists` y persiste los datos en el volumen `mysql_data`. Al arrancar, la API aplica las migraciones EF Core. El perfil de lanzamiento usa el entorno `Development`; en ese entorno se insertan datos de demostración únicamente cuando la base está vacía:

- Usuarios: `demo@watchlists.local` y `maria@watchlists.local`
- Contraseña para ambos: `Demo123!`
- 12 géneros, 13 películas/series y dos listas con contenido

Las contraseñas se guardan usando el hasher de ASP.NET Core Identity. No uses las cuentas ni credenciales de demostración en producción. El seeding está desactivado fuera de `Development`.

## Servicios de aplicación y pruebas

La lógica principal está separada en servicios (`AuthenticationService`, `MediaCatalogService` y `WatchlistService`) que dependen de interfaces de repositorio. Infrastructure implementa esos repositorios con EF Core; `Program.cs` registra cada interfaz e implementación con ciclo de vida `Scoped`. Así los servicios se pueden probar sin conectarse a MySQL y los detalles de persistencia no se filtran a la capa de aplicación.

Las reglas cubiertas incluyen validación de credenciales, filtros y detalle del catálogo, propiedad de listas, prevención de elementos duplicados y operaciones de añadir/eliminar contenido. Para ejecutar las pruebas:

```powershell
dotnet test .\NetflixWatchLists.sln
```

Los tests usan xUnit y Moq; los repositorios y servicios se mantienen detrás de interfaces para aislar la lógica probada.

## API y autenticación

- `POST /api/auth/login` valida las credenciales y devuelve un token de acceso JWT; las credenciales no válidas reciben `401`.
- `GET /api/media?title=&type=&genreId=&releaseYear=` consulta el catálogo y permite combinar filtros. `GET /api/media/{id}` devuelve el detalle y `GET /api/genres` los géneros disponibles.
- `GET/POST /api/watchlists`, `GET /api/watchlists/{id}` y las rutas `POST/DELETE /api/watchlists/{id}/items/{mediaItemId}` requieren `Authorization: Bearer <token>`. El identificador del usuario se toma del claim `sub`, nunca del cuerpo de la petición.
- La API devuelve `400` para solicitudes inválidas, `404` para recursos inexistentes y `409` para conflictos de negocio. Los errores inesperados se registran en el servidor y no exponen detalles internos.

La clave de firma no se guarda en `appsettings.json`. Si arrancas la API manualmente, crea una clave aleatoria de 32 bytes para esa sesión antes de ejecutarla:

```powershell
$bytes = New-Object byte[] 32
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
$env:Jwt__SigningKey = [Convert]::ToBase64String($bytes)
dotnet run --project .\backend\src\NetflixWatchLists.Api\NetflixWatchLists.Api.csproj
```

La clave debe mantenerse fuera del repositorio y configurarse mediante un gestor de secretos en otros entornos. La duración predeterminada es 60 minutos y puede cambiarse con `Jwt__AccessTokenMinutes`. Swagger permite introducir el token con el botón **Authorize**; solo marca como protegidas las operaciones de listas.

## Frontend Vue

El frontend separa las vistas de login, catálogo y listas en `frontend/src/views`; los módulos de `frontend/src/api` concentran las llamadas Axios a la API. Durante el desarrollo, Vite reenvía `/api` a `http://localhost:5070`, así que no hace falta habilitar CORS para ejecutar ambos proyectos localmente.

Con la API y MySQL iniciados en una terminal, abre otra terminal de PowerShell:

```powershell
Set-Location .\frontend
npm ci
npm run dev
```

Abre la URL que muestra Vite (normalmente `http://localhost:5173`) e inicia sesión con la cuenta demo documentada arriba. El token se conserva en `sessionStorage` durante la sesión de la pestaña. Para comprobar la compilación de producción ejecuta `npm run build` desde `frontend`.

Para crear una migración nueva, restaura la herramienta local con `dotnet tool restore` y ejecuta:

```powershell
dotnet ef migrations add NombreMigracion `
  --project .\backend\src\NetflixWatchLists.Infrastructure\NetflixWatchLists.Infrastructure.csproj `
  --startup-project .\backend\src\NetflixWatchLists.Api\NetflixWatchLists.Api.csproj `
  --output-dir Persistence\Migrations
```

## Estado de desarrollo

Las fases completadas hasta ahora incluyen la estructura, el modelo, la conexión MySQL, la migración inicial, el seeding de desarrollo, los servicios de aplicación, los endpoints REST, la autenticación JWT y la interfaz Vue para iniciar sesión, explorar el catálogo y gestionar listas.
