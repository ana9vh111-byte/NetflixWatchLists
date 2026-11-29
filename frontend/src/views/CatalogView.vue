<script setup>
import { onMounted, ref } from 'vue'
import { getCatalog, getGenres, getMediaDetails } from '../api/catalog'
import { addMediaItem } from '../api/watchlists'
import { getErrorMessage } from '../api/errors'

const props = defineProps({
  watchlists: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(['list-changed'])

const filters = ref({
  title: '',
  type: '',
  genreId: '',
  releaseYear: ''
})
const mediaItems = ref([])
const genres = ref([])
const loading = ref(false)
const actionItemId = ref(null)
const selectedMedia = ref(null)
const pendingMedia = ref(null)
const errorMessage = ref('')
const successMessage = ref('')

function mediaTypeLabel(type) {
  return Number(type) === 1 ? 'Película' : 'Serie'
}

async function searchCatalog() {
  loading.value = true
  errorMessage.value = ''

  const query = {
    ...filters.value,
    type: filters.value.type ? Number(filters.value.type) : undefined,
    genreId: filters.value.genreId ? Number(filters.value.genreId) : undefined,
    releaseYear: filters.value.releaseYear
      ? Number(filters.value.releaseYear)
      : undefined
  }

  try {
    mediaItems.value = await getCatalog(query)
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    loading.value = false
  }
}

function clearFilters() {
  filters.value = { title: '', type: '', genreId: '', releaseYear: '' }
  searchCatalog()
}

async function showDetails(mediaItemId) {
  errorMessage.value = ''

  try {
    selectedMedia.value = await getMediaDetails(mediaItemId)
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  }
}

function chooseWatchlist(mediaItem) {
  selectedMedia.value = null
  pendingMedia.value = mediaItem
  errorMessage.value = ''
  successMessage.value = ''
}

async function saveToWatchlist(watchlistId) {
  const mediaItem = pendingMedia.value
  const watchlist = props.watchlists.find((list) => list.id === watchlistId)

  if (!mediaItem || !watchlist) {
    errorMessage.value = 'Selecciona una lista válida para guardar el contenido.'
    return
  }

  actionItemId.value = mediaItem.id
  errorMessage.value = ''
  successMessage.value = ''

  try {
    await addMediaItem(watchlistId, mediaItem.id)
    successMessage.value = `«${mediaItem.title}» añadido a «${watchlist.name}».`
    pendingMedia.value = null
    emit('list-changed')
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    actionItemId.value = null
  }
}

onMounted(async () => {
  try {
    genres.value = await getGenres()
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  }

  await searchCatalog()
})
</script>

<template>
  <section>
    <div class="page-heading">
      <div>
        <p class="eyebrow mb-2">EXPLORA EL CATÁLOGO</p>
        <h1 class="page-title">Historias para<br class="d-sm-none" /> descubrir.</h1>
      </div>
      <p class="heading-note mb-0">
        Películas y series seleccionadas<br />para tu próxima noche de pantalla.
      </p>
    </div>

    <form class="filter-panel row g-3 align-items-end" @submit.prevent="searchCatalog">
      <div class="col-12 col-md-4">
        <label class="form-label" for="filter-title">Título</label>
        <input
          id="filter-title"
          v-model="filters.title"
          class="form-control"
          placeholder="Buscar por título..."
          maxlength="200"
        />
      </div>
      <div class="col-6 col-md-2">
        <label class="form-label" for="filter-type">Tipo</label>
        <select id="filter-type" v-model="filters.type" class="form-select">
          <option value="">Todos</option>
          <option value="1">Película</option>
          <option value="2">Serie</option>
        </select>
      </div>
      <div class="col-6 col-md-2">
        <label class="form-label" for="filter-genre">Género</label>
        <select id="filter-genre" v-model="filters.genreId" class="form-select">
          <option value="">Todos</option>
          <option v-for="genre in genres" :key="genre.id" :value="String(genre.id)">
            {{ genre.name }}
          </option>
        </select>
      </div>
      <div class="col-6 col-md-2">
        <label class="form-label" for="filter-year">Año</label>
        <input
          id="filter-year"
          v-model="filters.releaseYear"
          class="form-control"
          type="number"
          min="1888"
          max="2100"
          placeholder="2024"
        />
      </div>
      <div class="col-6 col-md-2 d-flex gap-2">
        <button class="btn btn-accent flex-grow-1" :disabled="loading">
          Buscar
        </button>
        <button
          class="btn btn-outline-light filter-reset"
          type="button"
          aria-label="Limpiar filtros"
          title="Limpiar filtros"
          @click="clearFilters"
        >
          ↺
        </button>
      </div>
    </form>

    <div class="catalog-toolbar">
      <div class="catalog-count">
        <span class="count-mark"></span>
        <span>{{ mediaItems.length }} títulos</span>
      </div>
      <p class="catalog-instruction mb-0">Pulsa «Añadir» en un título para elegir la lista.</p>
    </div>

    <p v-if="errorMessage" class="alert alert-danger" role="alert">{{ errorMessage }}</p>
    <p v-if="successMessage" class="alert alert-success" role="status">{{ successMessage }}</p>
    <div v-if="watchlists.length === 0" class="empty-note mb-4">
      Todavía no tienes listas. Crea una en <strong>Mis listas</strong> para guardar títulos.
    </div>

    <div v-if="loading" class="loading-state">
      <span class="spinner-border spinner-border-sm me-2"></span>
      Cargando catálogo...
    </div>
    <div v-else-if="mediaItems.length === 0" class="empty-state">
      <span class="empty-icon">⌕</span>
      <h2 class="h5">No encontramos títulos</h2>
      <p>Prueba a cambiar los filtros de búsqueda.</p>
    </div>
    <div v-else class="row g-3 g-lg-4">
      <div v-for="(item, index) in mediaItems" :key="item.id" class="col-12 col-sm-6 col-xl-4">
        <article class="media-card h-100" :class="`media-card-${(index % 4) + 1}`">
          <div class="media-art">
            <span class="media-type">{{ mediaTypeLabel(item.type) }}</span>
            <span class="media-art-index">{{ String(index + 1).padStart(2, '0') }}</span>
            <span class="media-art-title">{{ item.title }}</span>
            <span class="media-art-year">{{ item.releaseYear || 'AÑO DESCONOCIDO' }}</span>
          </div>
          <div class="media-card-body">
            <div class="d-flex justify-content-between align-items-start gap-3">
              <div>
                <h2 class="media-title">{{ item.title }}</h2>
                <p class="media-meta mb-2">
                  {{ mediaTypeLabel(item.type) }}<span v-if="item.releaseYear"> · {{ item.releaseYear }}</span>
                </p>
              </div>
              <button
                class="icon-button"
                type="button"
                :aria-label="`Ver detalles de ${item.title}`"
                title="Ver detalles"
                @click="showDetails(item.id)"
              >
                ↗
              </button>
            </div>
            <div class="genre-tags">
              <span v-for="genre in item.genres" :key="genre" class="genre-tag">{{ genre }}</span>
              <span v-if="item.genres.length === 0" class="genre-tag">Sin género</span>
            </div>
            <button
              class="btn btn-card-action w-100 mt-3"
              type="button"
              :disabled="watchlists.length === 0 || actionItemId === item.id"
              @click="chooseWatchlist(item)"
            >
              <span class="me-2">＋</span>
              Añadir a mi lista
            </button>
          </div>
        </article>
      </div>
    </div>

    <div v-if="selectedMedia" class="modal-backdrop-custom" @click.self="selectedMedia = null">
      <section
        class="detail-modal"
        role="dialog"
        aria-modal="true"
        :aria-label="`Detalles de ${selectedMedia.title}`"
      >
        <button class="modal-close" type="button" aria-label="Cerrar" @click="selectedMedia = null">
          ×
        </button>
        <p class="eyebrow mb-2">{{ mediaTypeLabel(selectedMedia.type) }} · {{ selectedMedia.releaseYear || 'Año desconocido' }}</p>
        <h2 class="detail-title">{{ selectedMedia.title }}</h2>
        <p class="detail-synopsis">
          {{ selectedMedia.synopsis || 'No hay sinopsis disponible para este título.' }}
        </p>
        <div class="genre-tags">
          <span v-for="genre in selectedMedia.genres" :key="genre.id" class="genre-tag">
            {{ genre.name }}
          </span>
        </div>
        <button
          class="btn btn-accent mt-4"
          type="button"
          :disabled="watchlists.length === 0"
          @click="chooseWatchlist(selectedMedia)"
        >
          Añadir a mi lista
        </button>
      </section>
    </div>

    <div
      v-if="pendingMedia"
      class="modal-backdrop-custom"
      @click.self="pendingMedia = null"
      @keydown.esc="pendingMedia = null"
    >
      <section
        class="detail-modal list-picker-modal"
        role="dialog"
        aria-modal="true"
        aria-labelledby="list-picker-title"
      >
        <button
          class="modal-close"
          type="button"
          aria-label="Cerrar"
          @click="pendingMedia = null"
        >
          ×
        </button>
        <p class="eyebrow mb-2">GUARDAR EN MI COLECCIÓN</p>
        <h2 id="list-picker-title" class="detail-title">Elige una lista</h2>
        <p class="detail-synopsis">
          ¿En qué lista quieres añadir «{{ pendingMedia.title }}»?
        </p>

        <p v-if="errorMessage" class="alert alert-danger" role="alert">
          {{ errorMessage }}
        </p>
        <p v-if="watchlists.length === 0" class="empty-note">
          Aún no tienes listas. Crea una desde «Mis listas» y vuelve al catálogo.
        </p>
        <div v-else class="list-picker-options">
          <button
            v-for="list in watchlists"
            :key="list.id"
            class="list-picker-option"
            type="button"
            :disabled="actionItemId === pendingMedia.id"
            @click="saveToWatchlist(list.id)"
          >
            <span class="list-option-icon">▤</span>
            <span class="list-picker-copy">
              <strong>{{ list.name }}</strong>
              <small>{{ list.itemCount }} {{ list.itemCount === 1 ? 'título' : 'títulos' }}</small>
            </span>
            <span v-if="actionItemId === pendingMedia.id" class="spinner-border spinner-border-sm"></span>
            <span v-else class="list-option-arrow">↗</span>
          </button>
        </div>
      </section>
    </div>
  </section>
</template>
