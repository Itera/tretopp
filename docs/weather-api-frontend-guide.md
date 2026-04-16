# Weather API — Frontend Guide

Short guide for consuming `GET /api/weather` from the Vue SPA.

**This is HuMotivatoren's own backend endpoint** — it proxies
[MET Norway's locationforecast/2.0/compact](https://api.met.no/weatherapi/locationforecast/2.0/documentation),
caches per coordinate, and hands back a trimmed shape. **Never call
`api.met.no` directly from the browser** — MET's ToS forbids it and
CORS is unsupported.

---

## Endpoint

```
GET /api/weather?lat=<number>&lon=<number>
```

| Param | Required | Range                |
|-------|----------|----------------------|
| `lat` | yes      | −90 … 90             |
| `lon` | yes      | −180 … 180           |

Out-of-range values → `400 Validation Problem`.

No auth. No headers required. Safe to call from any component.

### Status codes

| Code | Meaning |
|------|---------|
| 200  | OK, body is a `WeatherSnapshot` |
| 400  | `lat`/`lon` missing or out of range |
| 502  | Upstream (met.no) failed — show a friendly error |

---

## TypeScript client (already wired)

Import from `src/api/client.ts`:

```ts
import { getWeather, type WeatherSnapshot } from '../api/client'

const snap: WeatherSnapshot = await getWeather(59.9139, 10.7522)
```

Signature:

```ts
function getWeather(lat: number, lon: number): Promise<WeatherSnapshot>
```

Throws on non-2xx — wrap in try/catch or surface via your own error state.

---

## Response shape

```ts
interface WeatherSnapshot {
  latitude:    number          // echoed back, truncated to 4 decimals
  longitude:   number
  fetchedAt:   string          // ISO-8601 UTC — when our backend last hit met.no
  now:         WeatherNow
  today:       WeatherDay
  tomorrow:    WeatherDay
  attribution: string          // ALWAYS "Weather data from MET Norway (CC BY 4.0)"
}

interface WeatherNow {
  time:             string      // ISO-8601 UTC of the "now" tick
  airTemperatureC:  number      // °C, can be negative
  windSpeedMs:      number      // m/s (multiply by 3.6 for km/h)
  windGustMs:       number | null   // m/s — null if MET didn't report it
  windFromDegrees:  number      // 0 = from N, 90 = from E, 180 = from S, 270 = from W
  precipitationMm:  number | null   // total in the next hour; null if unavailable
  symbolCode:       string      // see "Symbol codes" below
}

interface WeatherDay {
  date:                 string  // "YYYY-MM-DD" — UTC date
  temperatureMinC:      number
  temperatureMaxC:      number
  totalPrecipitationMm: number  // sum of hourly precipitation across the day
  symbolCode:           string  // representative symbol (~midday)
}
```

### Example JSON

```json
{
  "latitude": 59.9139,
  "longitude": 10.7522,
  "fetchedAt": "2026-04-16T13:05:00Z",
  "now": {
    "time": "2026-04-16T13:00:00Z",
    "airTemperatureC": 7.4,
    "windSpeedMs": 3.2,
    "windGustMs": 5.1,
    "windFromDegrees": 180,
    "precipitationMm": 0.0,
    "symbolCode": "partlycloudy_day"
  },
  "today": {
    "date": "2026-04-16",
    "temperatureMinC": 2.8,
    "temperatureMaxC": 9.5,
    "totalPrecipitationMm": 0.4,
    "symbolCode": "partlycloudy_day"
  },
  "tomorrow": {
    "date": "2026-04-17",
    "temperatureMinC": 1.1,
    "temperatureMaxC": 6.3,
    "totalPrecipitationMm": 3.2,
    "symbolCode": "lightrain"
  },
  "attribution": "Weather data from MET Norway (CC BY 4.0)"
}
```

---

## Symbol codes

`symbolCode` comes straight from MET's catalog. Common values:

- `clearsky_day`, `clearsky_night`
- `fair_day`, `fair_night`
- `partlycloudy_day`, `partlycloudy_night`
- `cloudy`
- `fog`
- `lightrain`, `rain`, `heavyrain`
- `lightrainshowers_day`, `rainshowers_day`, `heavyrainshowers_day`
- `lightsnow`, `snow`, `heavysnow`
- `sleet`, `lightsleet`, `heavysleet`
- `thunder`, `rainandthunder`, `snowandthunder`

Full list: <https://api.met.no/weatherapi/weathericon/2.0/documentation>.

**Icon sources:** grab the SVGs from MET's official set
<https://github.com/metno/weathericons> (MIT license) and name them
exactly as the `symbolCode` returns. One render helper is enough:

```ts
function iconUrl(code: string): string {
  return `/weather-icons/${code}.svg`
}
```

**Typo quirk (kept for back-compat):** two codes have an extra `s`:
`lightssleetshowersandthunder`, `lightssnowshowersandthunder`. Don't
"fix" them — the filename must match verbatim.

**Branding rules:**
- Always show `attribution` somewhere visible, linked to
  <https://www.met.no/en>.
- **Never** use "Yr" or NRK branding anywhere in the UI — MET's ToS
  prohibits it.

---

## Vue usage pattern

```vue
<script setup lang="ts">
import { onMounted, ref } from 'vue'
import { getWeather, type WeatherSnapshot } from '../api/client'

const snapshot = ref<WeatherSnapshot | null>(null)
const error    = ref<string | null>(null)

async function load(lat: number, lon: number) {
  try {
    snapshot.value = await getWeather(lat, lon)
    error.value = null
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Unknown error'
  }
}

onMounted(() => load(59.9139, 10.7522))   // Oslo default
</script>

<template>
  <section v-if="snapshot">
    <h2>Nå</h2>
    <p>
      {{ snapshot.now.airTemperatureC.toFixed(1) }} °C
      — {{ snapshot.now.symbolCode }}
    </p>

    <h2>I dag</h2>
    <p>
      {{ snapshot.today.temperatureMinC.toFixed(0) }}° /
      {{ snapshot.today.temperatureMaxC.toFixed(0) }}°
      — {{ snapshot.today.symbolCode }}
    </p>

    <h2>I morgen</h2>
    <p>
      {{ snapshot.tomorrow.temperatureMinC.toFixed(0) }}° /
      {{ snapshot.tomorrow.temperatureMaxC.toFixed(0) }}°
      — {{ snapshot.tomorrow.symbolCode }}
    </p>

    <footer>
      <a href="https://www.met.no/en" target="_blank" rel="noopener">
        {{ snapshot.attribution }}
      </a>
    </footer>
  </section>

  <p v-else-if="error">Vær er utilgjengelig: {{ error }}</p>
</template>
```

See `src/pages/WeatherPage.vue` for a working reference with a coord
form.

---

## Formatting helpers

Small utilities you'll probably want:

```ts
// Wind direction from degrees to 16-point compass
const COMPASS = ['N','NNE','NE','ENE','E','ESE','SE','SSE',
                 'S','SSW','SW','WSW','W','WNW','NW','NNW']
export function compass(deg: number): string {
  return COMPASS[Math.round(deg / 22.5) % 16]
}

// m/s → km/h
export const toKmh = (ms: number) => ms * 3.6

// "YYYY-MM-DD" → localized weekday
export function weekday(iso: string, locale = 'nb-NO'): string {
  const [y, m, d] = iso.split('-').map(Number)
  return new Date(Date.UTC(y, m - 1, d))
    .toLocaleDateString(locale, { weekday: 'long', timeZone: 'UTC' })
}
```

---

## Caching and polling

- Backend caches per `(lat, lon)` in memory, honoring MET's
  `Expires` / `Last-Modified`. Repeated calls with the same coords are
  cheap — free if within `Expires`, otherwise one conditional `GET`
  that usually comes back `304`.
- Safe to call on mount. If you want to auto-refresh, poll no more
  than once every 10 minutes — MET data updates roughly hourly and
  aggressive polling from multiple browsers still consumes backend
  quota.

## Error handling checklist

- [ ] Validate `lat`/`lon` in the UI before calling — friendlier than
      surfacing a 400.
- [ ] Catch `getWeather()` rejections and show a fallback line
      (`"Vær er utilgjengelig"`). Don't crash the page.
- [ ] On 502 (upstream failure) offer a retry button — it's transient.
- [ ] Treat `precipitationMm === null` and `windGustMs === null` as
      "not reported", not as zero.

---

## Not in scope (yet)

Things the backend doesn't expose today — if you want them, ping the
conductor before hacking them in:

- Minute-level precipitation (Nowcast 2.0) — Nordics-only, ~2 h ahead.
- Multi-day forecast beyond tomorrow.
- Browser geolocation / city search.
- Persistent cache across restarts.
