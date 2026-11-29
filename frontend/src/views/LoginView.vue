<script setup>
import { ref } from 'vue'
import { login } from '../api/auth'
import { getErrorMessage } from '../api/errors'

const emit = defineEmits(['authenticated'])

const email = ref('')
const password = ref('')
const loading = ref(false)
const errorMessage = ref('')

async function submitLogin() {
  loading.value = true
  errorMessage.value = ''

  try {
    const session = await login({
      email: email.value.trim(),
      password: password.value
    })

    sessionStorage.setItem('accessToken', session.accessToken)
    sessionStorage.setItem('userEmail', email.value.trim())
    emit('authenticated', email.value.trim())
  } catch (error) {
    errorMessage.value = getErrorMessage(error)
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <main class="login-layout">
    <section class="login-card">
      <a class="brand-mark" href="#" aria-label="Netflix WatchLists">
        <span class="brand-icon">N</span>
        <span>WATCH<span class="brand-accent">LISTS</span></span>
      </a>

      <p class="eyebrow mt-5 mb-2">TU PRÓXIMA HISTORIA</p>
      <h1 class="login-title">Encuentra algo<br />que te mueva.</h1>
      <p class="text-secondary mb-4">
        Inicia sesión para explorar el catálogo y guardar tus favoritos.
      </p>

      <form class="login-form" @submit.prevent="submitLogin">
        <label for="email" class="form-label">Correo electrónico</label>
        <input
          id="email"
          v-model="email"
          class="form-control form-control-lg"
          type="email"
          autocomplete="username"
          placeholder="tu@correo.com"
          required
        />

        <label for="password" class="form-label mt-3">Contraseña</label>
        <input
          id="password"
          v-model="password"
          class="form-control form-control-lg"
          type="password"
          autocomplete="current-password"
          placeholder="Tu contraseña"
          required
        />

        <p v-if="errorMessage" class="alert alert-danger mt-3 mb-0" role="alert">
          {{ errorMessage }}
        </p>

        <button class="btn btn-accent btn-lg w-100 mt-4" :disabled="loading">
          <span
            v-if="loading"
            class="spinner-border spinner-border-sm me-2"
            aria-hidden="true"
          ></span>
          {{ loading ? 'Iniciando sesión...' : 'Entrar a mi espacio' }}
        </button>
      </form>

      <div class="demo-hint mt-4">
        <span class="demo-dot"></span>
        <span>Demo: <strong>demo@watchlists.local</strong> · <strong>Demo123!</strong></span>
      </div>
    </section>

    <aside class="login-art" aria-hidden="true">
      <div class="art-orbit orbit-one"></div>
      <div class="art-orbit orbit-two"></div>
      <div class="art-card art-card-back">
        <span class="art-card-label">SERIE</span>
        <span class="art-card-number">02</span>
      </div>
      <div class="art-card art-card-front">
        <span class="art-card-label">PELÍCULA</span>
        <span class="art-card-number">01</span>
        <span class="art-card-caption">Tu colección.<br />Tu historia.</span>
      </div>
      <div class="art-caption">CINEMA · SERIES · YOU</div>
    </aside>
  </main>
</template>
