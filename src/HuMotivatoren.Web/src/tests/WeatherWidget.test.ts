import { mount, flushPromises } from '@vue/test-utils'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import WeatherWidget from '../components/WeatherWidget.vue'
import type { WeatherSnapshot, WeatherCommentResponse } from '../api/client'

const weatherPayload: WeatherSnapshot = {
  latitude: 59.9139,
  longitude: 10.7522,
  fetchedAt: '2026-04-16T12:00:00Z',
  now: {
    time: '2026-04-16T12:00:00Z',
    airTemperatureC: 7.2,
    windSpeedMs: 3.1,
    windGustMs: 5.4,
    windFromDegrees: 210,
    precipitationMm: 0.2,
    symbolCode: 'partlycloudy_day',
  },
  today: {
    date: '2026-04-16',
    temperatureMinC: 3.0,
    temperatureMaxC: 8.5,
    totalPrecipitationMm: 0.3,
    symbolCode: 'partlycloudy_day',
  },
  tomorrow: {
    date: '2026-04-17',
    temperatureMinC: 6.0,
    temperatureMaxC: 10.0,
    totalPrecipitationMm: 4.0,
    symbolCode: 'rain',
  },
  attribution: 'Weather data from MET Norway (CC BY 4.0)',
}

const commentPayload: WeatherCommentResponse = {
  comment: 'Delvis skyet, men sola blunker — dra deg ut på en rask runde!',
  attribution: 'Weather data from MET Norway (CC BY 4.0)',
}

function stubFetch(
  weather: unknown | { error: true; status?: number },
  comment: unknown | { error: true; status?: number },
) {
  return vi.fn((input: RequestInfo | URL) => {
    const url = typeof input === 'string' ? input : input.toString()
    const isWeather = url.startsWith('/api/weather?') || url === '/api/weather'
    const isComment = url.startsWith('/api/weather-comment')
    const payload = isComment ? comment : isWeather ? weather : null

    if (payload && typeof payload === 'object' && (payload as { error?: boolean }).error) {
      const p = payload as { error: true; status?: number }
      return Promise.resolve({
        ok: false,
        status: p.status ?? 500,
        json: async () => ({}),
      } as Response)
    }
    return Promise.resolve({
      ok: true,
      status: 200,
      json: async () => payload,
    } as Response)
  })
}

describe('WeatherWidget', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('fetches weather + comment on mount and renders both', async () => {
    const fetchMock = stubFetch(weatherPayload, commentPayload)
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(WeatherWidget, {
      props: { persona: 'developer' },
    })
    await flushPromises()

    // Both endpoints were called
    const urls = fetchMock.mock.calls.map((c) => c[0] as string)
    expect(urls.some((u) => u.startsWith('/api/weather?'))).toBe(true)
    const commentUrl = urls.find((u) => u.startsWith('/api/weather-comment'))
    expect(commentUrl).toBeTruthy()
    expect(commentUrl!).toContain('persona=developer')
    expect(commentUrl!).toContain('lat=59.9139')
    expect(commentUrl!).toContain('lon=10.7522')

    const temp = wrapper.find('[data-testid="weather-temp"]')
    expect(temp.text()).toContain('7.2')

    const comment = wrapper.find('[data-testid="weather-comment"]')
    expect(comment.text()).toContain('Delvis skyet')

    const attribution = wrapper.find('[data-testid="weather-attribution"]')
    expect(attribution.text()).toContain('MET Norway')
  })

  it('renders weather but a muted placeholder when the comment request fails', async () => {
    const fetchMock = stubFetch(weatherPayload, { error: true, status: 502 })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(WeatherWidget, {
      props: { persona: 'chuck-norris' },
    })
    await flushPromises()

    expect(wrapper.find('[data-testid="weather-temp"]').text()).toContain('7.2')
    expect(wrapper.find('[data-testid="weather-comment"]').exists()).toBe(false)
    expect(wrapper.find('[data-testid="weather-comment-missing"]').exists()).toBe(true)
  })

  it('shows an unavailable placeholder when both requests fail', async () => {
    const fetchMock = stubFetch({ error: true }, { error: true })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(WeatherWidget, {
      props: { persona: 'norwegian-king' },
    })
    await flushPromises()

    expect(wrapper.text()).toContain('værdata utilgjengelig')
  })

  it('respects custom lat/lon props', async () => {
    const fetchMock = stubFetch(weatherPayload, commentPayload)
    vi.stubGlobal('fetch', fetchMock)

    mount(WeatherWidget, {
      props: { persona: 'developer', lat: 63.43, lon: 10.39 },
    })
    await flushPromises()

    const urls = fetchMock.mock.calls.map((c) => c[0] as string)
    expect(urls.some((u) => u.includes('lat=63.43'))).toBe(true)
    expect(urls.some((u) => u.includes('lon=10.39'))).toBe(true)
  })
})
