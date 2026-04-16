<script setup lang="ts">
import { onMounted, ref } from 'vue'
import {
  getWeather,
  getWeatherComment,
  type WeatherSnapshot,
} from '../api/client'

const props = withDefaults(
  defineProps<{
    persona: string
    lat?: number
    lon?: number
    /** Optional Tailwind classes applied to the outer card — lets each
     *  persona page blend the widget into its theme. */
    themeClass?: string
  }>(),
  {
    // Oslo defaults — match WeatherPage.vue.
    lat: 59.9139,
    lon: 10.7522,
    themeClass: '',
  },
)

const snapshot = ref<WeatherSnapshot | null>(null)
const comment = ref<string | null>(null)
const attribution = ref<string | null>(null)
const weatherError = ref(false)
const commentError = ref(false)

// Tiny emoji map for met.no symbol codes. The actual symbol code has
// suffixes like `_day`, `_night`, `_polartwilight` — we strip those and
// fall back to a generic cloud if the stem is unknown.
const symbolEmoji: Record<string, string> = {
  clearsky: 'sun',
  fair: 'sun',
  partlycloudy: 'cloud-sun',
  cloudy: 'cloud',
  fog: 'fog',
  lightrain: 'drizzle',
  rain: 'rain',
  heavyrain: 'rain',
  lightrainshowers: 'drizzle',
  rainshowers: 'rain',
  heavyrainshowers: 'rain',
  sleet: 'sleet',
  sleetshowers: 'sleet',
  snow: 'snow',
  snowshowers: 'snow',
  lightsnow: 'snow',
  heavysnow: 'snow',
  rainandthunder: 'thunder',
  thunderstorm: 'thunder',
}

const emojiByKind: Record<string, string> = {
  sun: '☀️',
  'cloud-sun': '⛅',
  cloud: '☁️',
  fog: '🌫️',
  drizzle: '🌦️',
  rain: '🌧️',
  sleet: '🌨️',
  snow: '❄️',
  thunder: '⛈️',
}

function symbolToEmoji(code: string | undefined): string {
  if (!code) return '🌤️'
  // Strip suffix like _day / _night / _polartwilight
  const stem = code.split('_')[0]
  const kind = symbolEmoji[stem]
  return emojiByKind[kind ?? ''] ?? '🌤️'
}

function formatTemp(v: number | undefined | null): string {
  if (v === null || v === undefined || !Number.isFinite(v)) return '—'
  return `${v.toFixed(1)} °C`
}

async function load() {
  const lat = props.lat
  const lon = props.lon
  const [snapRes, commentRes] = await Promise.allSettled([
    getWeather(lat, lon),
    getWeatherComment(props.persona, lat, lon),
  ])

  if (snapRes.status === 'fulfilled') {
    snapshot.value = snapRes.value
    attribution.value = snapRes.value.attribution
  } else {
    weatherError.value = true
  }

  if (commentRes.status === 'fulfilled') {
    comment.value = commentRes.value.comment
    // Prefer the comment-endpoint attribution when we have no weather snapshot.
    if (!attribution.value) {
      attribution.value = commentRes.value.attribution
    }
  } else {
    commentError.value = true
  }
}

onMounted(load)
</script>

<template>
  <section
    :class="[
      'rounded-xl border border-white/10 bg-black/30 px-4 py-3 text-sm',
      themeClass,
    ]"
    data-testid="weather-widget"
    aria-label="Værvarsel"
  >
    <div v-if="weatherError && commentError" class="text-xs italic opacity-70">
      [værdata utilgjengelig]
    </div>

    <div v-else class="flex items-start gap-3">
      <div class="text-3xl leading-none" data-testid="weather-symbol">
        {{ snapshot ? symbolToEmoji(snapshot.now.symbolCode) : '…' }}
      </div>

      <div class="flex-1 space-y-1">
        <div class="flex items-baseline gap-2">
          <span
            class="text-xl font-semibold tracking-tight"
            data-testid="weather-temp"
          >
            {{ snapshot ? formatTemp(snapshot.now.airTemperatureC) : '—' }}
          </span>
          <span
            v-if="snapshot"
            class="text-xs opacity-60"
            data-testid="weather-symbol-code"
          >
            {{ snapshot.now.symbolCode }}
          </span>
        </div>

        <p
          v-if="comment"
          class="italic leading-snug"
          data-testid="weather-comment"
        >
          "{{ comment }}"
        </p>
        <p
          v-else-if="commentError && !weatherError"
          class="text-xs italic opacity-60"
          data-testid="weather-comment-missing"
        >
          [kommentar utilgjengelig]
        </p>
        <p v-else-if="!snapshot && !weatherError" class="text-xs opacity-60">
          Henter vær…
        </p>

        <p
          v-if="attribution"
          class="text-[10px] uppercase tracking-wider opacity-50"
          data-testid="weather-attribution"
        >
          {{ attribution }}
        </p>
      </div>
    </div>
  </section>
</template>
