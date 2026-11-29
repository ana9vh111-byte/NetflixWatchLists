import { api } from './client'

export async function login(credentials) {
  const { data } = await api.post('/auth/login', credentials)
  return data
}
