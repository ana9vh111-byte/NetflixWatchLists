import { api } from './client'

export async function getCatalog(filters = {}) {
  const params = Object.fromEntries(
    Object.entries(filters).filter(([, value]) => value !== '' && value != null)
  )
  const { data } = await api.get('/media', { params })
  return data
}

export async function getGenres() {
  const { data } = await api.get('/genres')
  return data
}

export async function getMediaDetails(mediaItemId) {
  const { data } = await api.get(`/media/${mediaItemId}`)
  return data
}
