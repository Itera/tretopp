import { mount, flushPromises } from '@vue/test-utils'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import WeatherPage from '../pages/WeatherPage.vue'
import type { WeatherSnapshot } from '../api/client'

describe('WeatherPage', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('fetches /api/weather on click and renders Now temperature and attribution', async () => {
    const payload: WeatherSnapshot = {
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

    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: async () => payload,
    })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(WeatherPage)
    await wrapper.find('[data-testid="fetch-weather"]').trigger('click')
    // submit fires via form @submit.prevent — trigger that explicitly to be safe.
    await wrapper.find('form').trigger('submit.prevent')
    await flushPromises()

    expect(fetchMock).toHaveBeenCalled()
    const url = fetchMock.mock.calls[0][0] as string
    expect(url).toContain('/api/weather?lat=')
    expect(url).toContain('lon=')

    const nowTemp = wrapper.find('[data-testid="now-temp"]')
    expect(nowTemp.text()).toContain('7.2')

    const attribution = wrapper.find('[data-testid="attribution"]')
    expect(attribution.text()).toContain('MET Norway')
    expect(attribution.html()).toContain('https://www.met.no/en')
  })

  it('renders an error line when fetch fails', async () => {
    const fetchMock = vi.fn().mockResolvedValue({ ok: false, status: 502, json: async () => ({}) })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(WeatherPage)
    await wrapper.find('form').trigger('submit.prevent')
    await flushPromises()

    const err = wrapper.find('[data-testid="weather-error"]')
    expect(err.exists()).toBe(true)
    expect(err.text()).toContain('Feil')
  })
})
