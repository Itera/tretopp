export interface MotivationRequest {
  task: string
  persona?: string
}

export interface MotivationResponse {
  headline: string
  pep: string
  facts: string[]
  suggestions: string[]
}

export async function motivate(req: MotivationRequest): Promise<MotivationResponse> {
  const res = await fetch('/api/motivate', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(req),
  })
  if (!res.ok) {
    throw new Error(`Motivate request failed: ${res.status}`)
  }
  return (await res.json()) as MotivationResponse
}

export type StatusLevel = 'ok' | 'degraded' | 'down' | 'not_configured'

export interface StatusCheck {
  name: string
  status: StatusLevel
  detail: string
}

export interface AppStatus {
  overall: Exclude<StatusLevel, 'not_configured'>
  version: string
  environment: string
  startedAt: string
  uptimeSeconds: number
  checks: StatusCheck[]
}

export async function getStatus(): Promise<AppStatus> {
  const res = await fetch('/api/status')
  if (!res.ok) {
    throw new Error(`Status request failed: ${res.status}`)
  }
  return (await res.json()) as AppStatus
}

export interface WeatherNow {
  time: string
  airTemperatureC: number
  windSpeedMs: number
  windGustMs: number | null
  windFromDegrees: number
  precipitationMm: number | null
  symbolCode: string
}

export interface WeatherDay {
  date: string
  temperatureMinC: number
  temperatureMaxC: number
  totalPrecipitationMm: number
  symbolCode: string
}

export interface WeatherSnapshot {
  latitude: number
  longitude: number
  fetchedAt: string
  now: WeatherNow
  today: WeatherDay
  tomorrow: WeatherDay
  attribution: string
}

export async function getWeather(lat: number, lon: number): Promise<WeatherSnapshot> {
  const res = await fetch(`/api/weather?lat=${encodeURIComponent(lat)}&lon=${encodeURIComponent(lon)}`)
  if (!res.ok) {
    throw new Error(`Weather request failed: ${res.status}`)
  }
  return (await res.json()) as WeatherSnapshot
}

export interface WeatherCommentResponse {
  comment: string
  attribution: string
}

export async function getWeatherComment(
  persona: string,
  lat: number,
  lon: number,
): Promise<WeatherCommentResponse> {
  const params = new URLSearchParams({
    persona,
    lat: String(lat),
    lon: String(lon),
  })
  const res = await fetch(`/api/weather-comment?${params.toString()}`)
  if (!res.ok) {
    throw new Error(`Weather comment request failed: ${res.status}`)
  }
  return (await res.json()) as WeatherCommentResponse
}
