import { mount, flushPromises } from '@vue/test-utils'
import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest'
import StatusPage from '../pages/StatusPage.vue'
import type { AppStatus } from '../api/client'

describe('StatusPage', () => {
  beforeEach(() => {
    vi.useFakeTimers()
    vi.restoreAllMocks()
  })

  afterEach(() => {
    vi.useRealTimers()
  })

  it('fetches /api/status and renders version and check rows', async () => {
    const payload: AppStatus = {
      overall: 'ok',
      version: '1.2.3-test',
      environment: 'Development',
      startedAt: '2026-04-16T12:00:00Z',
      uptimeSeconds: 125,
      checks: [
        { name: 'api', status: 'ok', detail: 'HuMotivatoren.Api running' },
        { name: 'database', status: 'not_configured', detail: 'No database configured' },
        { name: 'motivation', status: 'ok', detail: 'MotivationService resolvable' },
      ],
    }

    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: async () => payload,
    })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(StatusPage)
    await flushPromises()

    expect(fetchMock).toHaveBeenCalledWith('/api/status')

    const text = wrapper.text()
    expect(text).toContain('1.2.3-test')
    expect(text).toContain('Development')
    expect(text).toContain('HuMotivatoren.Api running')
    expect(text).toContain('No database configured')

    const rows = wrapper.findAll('[data-testid="check-row"]')
    expect(rows.length).toBe(3)
  })

  it('renders an error row when fetch fails', async () => {
    const fetchMock = vi.fn().mockResolvedValue({
      ok: false,
      status: 500,
      json: async () => ({}),
    })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(StatusPage)
    await flushPromises()

    const err = wrapper.find('[data-testid="error-row"]')
    expect(err.exists()).toBe(true)
    expect(err.text()).toContain('Fetch failed')
  })
})
