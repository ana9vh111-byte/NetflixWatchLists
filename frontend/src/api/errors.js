export function getErrorMessage(error) {
  if (!error.response) {
    return 'No se pudo conectar con la API. Comprueba que esté iniciada en http://localhost:5070.'
  }

  return (
    error.response?.data?.detail ||
    error.response?.data?.title ||
    'No se pudo completar la solicitud. Inténtalo de nuevo.'
  )
}
