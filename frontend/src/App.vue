<script setup>
import { onMounted, onUnmounted, ref } from 'vue'
import LoginView from './views/LoginView.vue'
import CatalogView from './views/CatalogView.vue'
import WatchlistsView from './views/WatchlistsView.vue'
import { getWatchlists } from './api/watchlists'
import { getErrorMessage } from './api/errors'

const userEmail = ref(sessionStorage.getItem('userEmail') || '')
const activeView = ref('catalog')
const watchlists = ref([])
const selectedWatchlistId = ref(null)
const errorMessage = ref('')

async function loadWatchlists(preferredId = null) {
  if (!sessionStorage.getItem('accessToken')) {
    watchlists.value = []
    selectedWatchlistId.value = null
    return
  }

  try {
    watchlists.value = await getWatchlists()
    const preferredListExists = watchlists.value.some((list) => list.id === preferredId)
    const selectedListExists = watchlists.value.some(
      (list) => list.id === selectedWatchlistId.value
    )

    if (preferredListExists) {
      selectedWatchlistId.value = preferredId
    } else if (!selectedListExists) {
      selectedWatchlistId.value = watchlists.value[0]?.id ?? null
    }
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  }
}

async function onAuthenticated(email) {
  userEmail.value = email
  errorMessage.value = ''
  await loadWatchlists()
}

async function onListChanged(preferredId = null) {
  await loadWatchlists(preferredId)
}

function selectWatchlist(id) {
  selectedWatchlistId.value = id
}

function logout(message = '') {
  sessionStorage.removeItem('accessToken')
  sessionStorage.removeItem('userEmail')
  userEmail.value = ''
  watchlists.value = []
  selectedWatchlistId.value = null
  activeView.value = 'catalog'
  errorMessage.value = message
}

function handleSessionExpired() {
  logout('Tu sesión ha caducado. Inicia sesión de nuevo.')
}

onMounted(() => {
  window.addEventListener('session-expired', handleSessionExpired)

  if (userEmail.value) {
    loadWatchlists()
  }
})

onUnmounted(() => {
  window.removeEventListener('session-expired', handleSessionExpired)
})
</script>

<template>
  <div class="app-shell">
    <header v-if="userEmail" class="topbar">
      <a class="brand-mark" href="#" aria-label="Netflix WatchLists" @click.prevent="activeView = 'catalog'">
        <span class="brand-icon">N</span>
        <span>WATCH<span class="brand-accent">LISTS</span></span>
      </a>

      <nav class="main-nav" aria-label="Navegación principal">
        <button
          class="nav-link"
          :class="{ active: activeView === 'catalog' }"
          type="button"
          @click="activeView = 'catalog'"
        >
          Catálogo
        </button>
        <button
          class="nav-link"
          :class="{ active: activeView === 'watchlists' }"
          type="button"
          @click="activeView = 'watchlists'"
        >
          Mis listas <span v-if="watchlists.length" class="nav-count">{{ watchlists.length }}</span>
        </button>
      </nav>

      <div class="account-menu">
        <span class="account-avatar">{{ userEmail.slice(0, 1).toUpperCase() }}</span>
        <span class="account-email">{{ userEmail }}</span>
        <button class="logout-button" type="button" title="Cerrar sesión" @click="logout()">
          Salir
        </button>
      </div>
    </header>

    <main v-if="userEmail" class="main-content">
      <p v-if="errorMessage" class="alert alert-warning" role="alert">
        {{ errorMessage }}
        <button
          type="button"
          class="btn-close float-end"
          aria-label="Cerrar"
          @click="errorMessage = ''"
        ></button>
      </p>
      <CatalogView
        v-if="activeView === 'catalog'"
        :watchlists="watchlists"
        @list-changed="onListChanged"
      />
      <WatchlistsView
        v-else
        :watchlists="watchlists"
        :selected-watchlist-id="selectedWatchlistId"
        @select-watchlist="selectWatchlist"
        @list-changed="onListChanged"
      />
    </main>

    <LoginView v-else @authenticated="onAuthenticated" />

    <footer v-if="userEmail" class="app-footer">
      <span><span class="footer-dot"></span> WATCHLISTS / TU COLECCIÓN</span>
      <span>Tu próxima historia empieza aquí.</span>
    </footer>
  </div>
</template>
