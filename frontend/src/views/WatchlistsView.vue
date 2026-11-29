<script setup>
import { computed, ref, watch } from 'vue'
import {
  createWatchlist,
  getWatchlistDetails,
  removeMediaItem
} from '../api/watchlists'
import { getErrorMessage } from '../api/errors'

const props = defineProps({
  watchlists: {
    type: Array,
    default: () => []
  },
  selectedWatchlistId: {
    type: Number,
    default: null
  }
})

const emit = defineEmits(['select-watchlist', 'list-changed'])

const newListName = ref('')
const details = ref(null)
const loading = ref(false)
const creating = ref(false)
const removingItemId = ref(null)
const errorMessage = ref('')
const successMessage = ref('')
const selectedListId = computed({
  get: () => props.selectedWatchlistId ?? '',
  set: (value) => emit('select-watchlist', value ? Number(value) : null)
})

async function loadDetails() {
  if (!props.selectedWatchlistId) {
    details.value = null
    return
  }

  loading.value = true
  errorMessage.value = ''

  try {
    details.value = await getWatchlistDetails(props.selectedWatchlistId)
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    loading.value = false
  }
}

async function submitNewList() {
  creating.value = true
  errorMessage.value = ''
  successMessage.value = ''

  try {
    const created = await createWatchlist(newListName.value.trim())
    newListName.value = ''
    successMessage.value = `Lista «${created.name}» creada.`
    emit('list-changed', created.id)
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    creating.value = false
  }
}

async function deleteItem(mediaItemId) {
  if (!details.value) return

  removingItemId.value = mediaItemId
  errorMessage.value = ''

  try {
    await removeMediaItem(details.value.id, mediaItemId)
    await loadDetails()
    emit('list-changed')
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    removingItemId.value = null
  }
}

watch(() => props.selectedWatchlistId, loadDetails, { immediate: true })
</script>

<template>
  <section>
    <div class="page-heading">
      <div>
        <p class="eyebrow mb-2">TU COLECCIÓN PERSONAL</p>
        <h1 class="page-title">Mis listas.</h1>
      </div>
      <p class="heading-note mb-0">
        Organiza lo que quieres ver,<br />a tu manera.
      </p>
    </div>

    <p v-if="errorMessage" class="alert alert-danger" role="alert">{{ errorMessage }}</p>
    <p v-if="successMessage" class="alert alert-success" role="status">{{ successMessage }}</p>

    <div class="watchlist-layout">
      <aside class="watchlist-sidebar">
        <form class="new-list-form" @submit.prevent="submitNewList">
          <label for="new-list-name" class="form-label">Crear una lista</label>
          <div class="input-group">
            <input
              id="new-list-name"
              v-model="newListName"
              class="form-control"
              maxlength="100"
              placeholder="Ej. Para el fin de semana"
              required
            />
            <button class="btn btn-accent" :disabled="creating">
              <span v-if="creating" class="spinner-border spinner-border-sm"></span>
              <span v-else>＋</span>
            </button>
          </div>
        </form>

        <div class="list-sidebar-heading">
          <span>TUS LISTAS</span>
          <span class="list-total">{{ watchlists.length }}</span>
        </div>

        <button
          v-for="(list, index) in watchlists"
          :key="list.id"
          class="watchlist-option"
          :class="{ active: selectedWatchlistId === list.id }"
          type="button"
          @click="emit('select-watchlist', list.id)"
        >
          <span class="list-option-icon">{{ String(index + 1).padStart(2, '0') }}</span>
          <span class="list-option-content">
            <strong>{{ list.name }}</strong>
            <small>{{ list.itemCount }} {{ list.itemCount === 1 ? 'título' : 'títulos' }}</small>
          </span>
          <span class="list-option-arrow">↗</span>
        </button>

        <p v-if="watchlists.length === 0" class="sidebar-empty">
          Tus listas aparecerán aquí cuando crees una.
        </p>
      </aside>

      <div class="watchlist-content">
        <div v-if="watchlists.length > 1" class="watchlist-mobile-select">
          <label for="watchlist-select" class="form-label">Lista seleccionada</label>
          <select id="watchlist-select" v-model="selectedListId" class="form-select">
            <option v-for="list in watchlists" :key="list.id" :value="String(list.id)">
              {{ list.name }}
            </option>
          </select>
        </div>

        <div v-if="loading" class="loading-state">
          <span class="spinner-border spinner-border-sm me-2"></span>
          Cargando lista...
        </div>
        <div v-else-if="details" class="watchlist-detail">
          <div class="watchlist-detail-heading">
            <div>
              <p class="eyebrow mb-2">LISTA DE SEGUIMIENTO</p>
              <h2 class="watchlist-title">{{ details.name }}</h2>
            </div>
            <div class="watchlist-item-count">
              <strong>{{ details.items.length }}</strong>
              <span>{{ details.items.length === 1 ? 'TÍTULO' : 'TÍTULOS' }}</span>
            </div>
          </div>

          <div v-if="details.items.length === 0" class="empty-state list-empty">
            <span class="empty-icon">＋</span>
            <h3 class="h5">Tu lista está esperando</h3>
            <p>Añade películas y series desde el catálogo.</p>
          </div>
          <div v-else class="watchlist-items">
            <article v-for="(item, index) in details.items" :key="item.id" class="watchlist-item">
              <span class="item-index">{{ String(index + 1).padStart(2, '0') }}</span>
              <div class="item-initial" :class="`media-card-${(index % 4) + 1}`">
                {{ item.title.slice(0, 1).toUpperCase() }}
              </div>
              <div class="item-copy">
                <h3>{{ item.title }}</h3>
                <p>
                  {{ Number(item.type) === 1 ? 'Película' : 'Serie' }}
                  <span v-if="item.releaseYear"> · {{ item.releaseYear }}</span>
                </p>
                <div class="genre-tags">
                  <span v-for="genre in item.genres" :key="genre" class="genre-tag">{{ genre }}</span>
                </div>
              </div>
              <button
                class="remove-button"
                type="button"
                :disabled="removingItemId === item.id"
                :aria-label="`Eliminar ${item.title} de la lista`"
                title="Quitar de la lista"
                @click="deleteItem(item.id)"
              >
                <span v-if="removingItemId === item.id" class="spinner-border spinner-border-sm"></span>
                <span v-else>×</span>
              </button>
            </article>
          </div>
        </div>
        <div v-else class="empty-state list-empty">
          <span class="empty-icon">▤</span>
          <h3 class="h5">Empieza tu primera lista</h3>
          <p>Asigna un nombre y añade los títulos que quieras ver.</p>
        </div>
      </div>
    </div>
  </section>
</template>
