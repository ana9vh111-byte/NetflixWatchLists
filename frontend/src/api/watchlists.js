import { api } from './client'

export async function getWatchlists() {
  const { data } = await api.get('/watchlists')
  return data
}

export async function getWatchlistDetails(watchlistId) {
  const { data } = await api.get(`/watchlists/${watchlistId}`)
  return data
}

export async function createWatchlist(name) {
  const { data } = await api.post('/watchlists', { name })
  return data
}

export async function addMediaItem(watchlistId, mediaItemId) {
  await api.post(`/watchlists/${watchlistId}/items/${mediaItemId}`)
}

export async function removeMediaItem(watchlistId, mediaItemId) {
  await api.delete(`/watchlists/${watchlistId}/items/${mediaItemId}`)
}
