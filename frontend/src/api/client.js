import axios from 'axios'

export const api = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL || '/api'
})

api.interceptors.request.use((config) => {
  const token = sessionStorage.getItem('accessToken')

  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }

  return config
})

api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (
      error.response?.status === 401 &&
      !error.config?.url?.endsWith('/auth/login')
    ) {
      sessionStorage.removeItem('accessToken')
      sessionStorage.removeItem('userEmail')
      window.dispatchEvent(new Event('session-expired'))
    }

    return Promise.reject(error)
  }
)
