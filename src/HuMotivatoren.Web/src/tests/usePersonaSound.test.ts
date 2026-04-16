import { defineComponent } from 'vue'
import { mount } from '@vue/test-utils'
import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest'
import { usePersonaSound } from '../composables/usePersonaSound'

// ---------------------------------------------------------------------------
// Audio mock helpers
// ---------------------------------------------------------------------------

function makeAudioMock(playResult: Promise<void> = Promise.resolve()) {
  return {
    loop: false,
    play: vi.fn(() => playResult),
    pause: vi.fn(),
  }
}

function stubAudio(mock: ReturnType<typeof makeAudioMock>) {
  vi.stubGlobal('Audio', vi.fn(() => mock))
}

// Minimal host component that wires the composable
function makeHost(src: string) {
  return defineComponent({
    setup() {
      usePersonaSound(src)
    },
    template: '<div />',
  })
}

// ---------------------------------------------------------------------------
// Tests
// ---------------------------------------------------------------------------

describe('usePersonaSound', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
    vi.restoreAllMocks()
  })

  it('constructs Audio with the expected src and calls play() on mount', () => {
    const mock = makeAudioMock()
    stubAudio(mock)

    mount(makeHost('/sounds/chuck-norris.mp3'))

    expect(globalThis.Audio).toHaveBeenCalledWith('/sounds/chuck-norris.mp3')
    expect(mock.play).toHaveBeenCalledOnce()
  })

  it('does not throw when play() promise rejects (autoplay blocked)', async () => {
    const rejection = Promise.reject(new DOMException('NotAllowedError'))
    const mock = makeAudioMock(rejection)
    stubAudio(mock)

    // Mount must not throw synchronously or reject the test
    const wrapper = mount(makeHost('/sounds/developer.mp3'))

    // Let microtask queue drain — the rejection should be silently swallowed
    await new Promise((r) => setTimeout(r, 0))

    expect(wrapper.exists()).toBe(true)
  })

  it('pauses audio on unmount', () => {
    const mock = makeAudioMock()
    stubAudio(mock)

    const wrapper = mount(makeHost('/sounds/norwegian-king.mp3'))
    wrapper.unmount()

    expect(mock.pause).toHaveBeenCalledOnce()
  })
})
