# Netflix WatchLists

Aplicación para consultar un catálogo de películas y series y organizarlo en listas de seguimiento personales.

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

Requiere Docker Compose:

```bash
docker compose up -d
```

La instancia local expone MySQL en `localhost:3306`, crea la base `netflix_watchlists` y persiste los datos en el volumen `mysql_data`. Las credenciales del Compose son exclusivamente para desarrollo local.

## Estado de desarrollo

La estructura inicial, el modelo relacional y el mapeo EF Core corresponden a la Fase 1. La configuración completa de conexión, las migraciones, el seeding, los servicios/endpoints y la inicialización de la API se completarán en fases posteriores.
