<script setup lang="ts">
import { ref } from 'vue'
import { getWeather, type WeatherSnapshot } from '../api/client'

const lat = ref<number>(59.9139)
const lon = ref<number>(10.7522)
const loading = ref(false)
const error = ref<string | null>(null)
const snapshot = ref<WeatherSnapshot | null>(null)

async function fetchWeather() {
  loading.value = true
  error.value = null
  try {
    snapshot.value = await getWeather(lat.value, lon.value)
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Unknown error'
  } finally {
    loading.value = false
  }
}

function formatTemp(v: number): string {
  return Number.isFinite(v) ? `${v.toFixed(1)} °C` : '—'
}

function formatPrecip(v: number | null): string {
  if (v === null || !Number.isFinite(v)) return '—'
  return `${v.toFixed(1)} mm`
}
</script>

<template>
  <section class="space-y-6">
    <header class="flex items-baseline justify-between">
      <h2 class="text-xl font-semibold">Vær</h2>
      <span v-if="snapshot" class="text-xs text-slate-400" data-testid="fetched-at">
        Hentet {{ new Date(snapshot.fetchedAt).toLocaleTimeString() }}
      </span>
    </header>

    <form
      class="flex flex-wrap items-end gap-3 rounded-xl border border-gray-200 bg-white/70 px-4 py-3"
      @submit.prevent="fetchWeather"
    >
      <label class="flex flex-col text-xs text-gray-600">
        Breddegrad
        <input
          v-model.number="lat"
          type="number"
          step="0.0001"
          class="mt-1 rounded border border-gray-300 px-2 py-1 text-sm text-gray-900 w-32"
          data-testid="lat-input"
        />
      </label>
      <label class="flex flex-col text-xs text-gray-600">
        Lengdegrad
        <input
          v-model.number="lon"
          type="number"
          step="0.0001"
          class="mt-1 rounded border border-gray-300 px-2 py-1 text-sm text-gray-900 w-32"
          data-testid="lon-input"
        />
      </label>
      <button
        type="submit"
        :disabled="loading"
        class="rounded-lg bg-indigo-600 px-4 py-2 text-sm font-medium text-white hover:bg-indigo-700 disabled:opacity-50"
        data-testid="fetch-weather"
      >
        {{ loading ? 'Henter…' : 'Hent vær' }}
      </button>
    </form>

    <p v-if="error" class="text-red-500 text-sm" data-testid="weather-error">
      Feil: {{ error }}
    </p>

    <div v-if="snapshot" class="grid grid-cols-1 md:grid-cols-3 gap-4">
      <div class="rounded-xl border border-indigo-200 bg-indigo-50 p-5" data-testid="now-card">
        <div class="text-xs uppercase tracking-wide text-indigo-700">Nå</div>
        <div class="mt-2 text-3xl font-semibold text-gray-900" data-testid="now-temp">
          {{ formatTemp(snapshot.now.airTemperatureC) }}
        </div>
        <div class="mt-1 text-sm text-gray-700" data-testid="now-symbol">
          {{ snapshot.now.symbolCode }}
        </div>
        <dl class="mt-3 grid grid-cols-2 gap-y-1 text-xs text-gray-600">
          <dt>Vind</dt>
          <dd>{{ snapshot.now.windSpeedMs.toFixed(1) }} m/s ({{ snapshot.now.windFromDegrees }}°)</dd>
          <dt v-if="snapshot.now.windGustMs !== null">Kast</dt>
          <dd v-if="snapshot.now.windGustMs !== null">{{ snapshot.now.windGustMs.toFixed(1) }} m/s</dd>
          <dt>Nedbør (1t)</dt>
          <dd>{{ formatPrecip(snapshot.now.precipitationMm) }}</dd>
        </dl>
      </div>

      <div class="rounded-xl border border-gray-200 bg-white p-5" data-testid="today-card">
        <div class="text-xs uppercase tracking-wide text-gray-500">I dag</div>
        <div class="mt-2 text-lg text-gray-900">{{ snapshot.today.symbolCode }}</div>
        <dl class="mt-3 grid grid-cols-2 gap-y-1 text-sm text-gray-700">
          <dt>Min</dt>
          <dd>{{ formatTemp(snapshot.today.temperatureMinC) }}</dd>
          <dt>Maks</dt>
          <dd>{{ formatTemp(snapshot.today.temperatureMaxC) }}</dd>
          <dt>Nedbør</dt>
          <dd>{{ formatPrecip(snapshot.today.totalPrecipitationMm) }}</dd>
        </dl>
      </div>

      <div class="rounded-xl border border-gray-200 bg-white p-5" data-testid="tomorrow-card">
        <div class="text-xs uppercase tracking-wide text-gray-500">I morgen</div>
        <div class="mt-2 text-lg text-gray-900">{{ snapshot.tomorrow.symbolCode }}</div>
        <dl class="mt-3 grid grid-cols-2 gap-y-1 text-sm text-gray-700">
          <dt>Min</dt>
          <dd>{{ formatTemp(snapshot.tomorrow.temperatureMinC) }}</dd>
          <dt>Maks</dt>
          <dd>{{ formatTemp(snapshot.tomorrow.temperatureMaxC) }}</dd>
          <dt>Nedbør</dt>
          <dd>{{ formatPrecip(snapshot.tomorrow.totalPrecipitationMm) }}</dd>
        </dl>
      </div>
    </div>

    <p
      v-if="snapshot"
      class="text-xs text-gray-500"
      data-testid="attribution"
    >
      {{ snapshot.attribution }} —
      <a
        href="https://www.met.no/en"
        class="text-indigo-600 hover:underline"
        target="_blank"
        rel="noopener"
      >
        met.no
      </a>
    </p>
  </section>
</template>
