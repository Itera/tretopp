import { mount, flushPromises } from '@vue/test-utils'
import { describe, it, expect, vi, beforeEach } from 'vitest'
import HomePage from '../pages/HomePage.vue'

describe('HomePage', () => {
  beforeEach(() => {
    vi.restoreAllMocks()
  })

  it('renders input and button', () => {
    const wrapper = mount(HomePage)
    expect(wrapper.find('input').exists()).toBe(true)
    expect(wrapper.find('button').text()).toContain('Motiver')
  })

  it('calls /api/motivate and renders the response', async () => {
    const mockResponse = {
      headline: 'Tid for å knuse: teste',
      pep: 'You got this',
      facts: ['fakta 1'],
      suggestions: ['forslag 1'],
    }
    const fetchMock = vi.fn().mockResolvedValue({
      ok: true,
      json: async () => mockResponse,
    })
    vi.stubGlobal('fetch', fetchMock)

    const wrapper = mount(HomePage)
    await wrapper.find('input').setValue('teste')
    await wrapper.find('form').trigger('submit.prevent')
    await flushPromises()

    expect(fetchMock).toHaveBeenCalledWith('/api/motivate', expect.objectContaining({ method: 'POST' }))
    expect(wrapper.text()).toContain('Tid for å knuse: teste')
    expect(wrapper.text()).toContain('fakta 1')
    expect(wrapper.text()).toContain('forslag 1')
  })
})
