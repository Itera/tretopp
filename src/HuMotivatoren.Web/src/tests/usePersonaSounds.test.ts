import { defineComponent } from 'vue'
import { mount } from '@vue/test-utils'
import { describe, it, expect, vi, afterEach } from 'vitest'
import { usePersonaSounds } from '../composables/usePersonaSounds'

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

// Minimal host component that wires the composable and exposes playAnswer
function makeHost(entrySrc: string, answerSrc: string) {
  return defineComponent({
    setup() {
      const { playAnswer } = usePersonaSounds(entrySrc, answerSrc)
      return { playAnswer }
    },
    template: '<div />',
  })
}

// ---------------------------------------------------------------------------
// Tests
// ---------------------------------------------------------------------------

describe('usePersonaSounds', () => {
  afterEach(() => {
    vi.unstubAllGlobals()
    vi.restoreAllMocks()
  })

  it('constructs Audio with entrySrc and calls play() on mount', () => {
    const mock = makeAudioMock()
    stubAudio(mock)

    mount(makeHost('/sounds/chuck-norris-entry.mp3', '/sounds/chuck-norris-answer.mp3'))

    expect(globalThis.Audio).toHaveBeenCalledWith('/sounds/chuck-norris-entry.mp3')
    expect(mock.play).toHaveBeenCalledOnce()
  })

  it('playAnswer() constructs Audio with answerSrc and calls play()', () => {
    // Use separate mocks per Audio call so we can distinguish entry vs answer
    const entryMock = makeAudioMock()
    const answerMock = makeAudioMock()
    let callCount = 0
    vi.stubGlobal(
      'Audio',
      vi.fn(() => (callCount++ === 0 ? entryMock : answerMock)),
    )

    const wrapper = mount(makeHost('/sounds/developer-entry.mp3', '/sounds/developer-answer.mp3'))
    wrapper.vm.playAnswer()

    // Audio was constructed twice: once for entry, once for answer
    expect(globalThis.Audio).toHaveBeenCalledTimes(2)
    expect(globalThis.Audio).toHaveBeenNthCalledWith(1, '/sounds/developer-entry.mp3')
    expect(globalThis.Audio).toHaveBeenNthCalledWith(2, '/sounds/developer-answer.mp3')
    expect(answerMock.play).toHaveBeenCalledOnce()
  })

  it('does not throw when entry play() promise rejects (autoplay blocked)', async () => {
    const rejection = Promise.reject(new DOMException('NotAllowedError'))
    const mock = makeAudioMock(rejection)
    stubAudio(mock)

    const wrapper = mount(makeHost('/sounds/norwegian-king-entry.mp3', '/sounds/norwegian-king-answer.mp3'))

    // Drain microtask queue — rejection must be silently swallowed
    await new Promise((r) => setTimeout(r, 0))

    expect(wrapper.exists()).toBe(true)
  })

  it('does not throw when playAnswer() play() promise rejects', async () => {
    const rejection = Promise.reject(new DOMException('NotAllowedError'))
    const entryMock = makeAudioMock()
    const answerMock = makeAudioMock(rejection)
    let callCount = 0
    vi.stubGlobal(
      'Audio',
      vi.fn(() => (callCount++ === 0 ? entryMock : answerMock)),
    )

    const wrapper = mount(makeHost('/sounds/chuck-norris-entry.mp3', '/sounds/chuck-norris-answer.mp3'))

    // Must not throw
    expect(() => wrapper.vm.playAnswer()).not.toThrow()
    await new Promise((r) => setTimeout(r, 0))
    expect(wrapper.exists()).toBe(true)
  })

  it('pauses entry audio on unmount', () => {
    const mock = makeAudioMock()
    stubAudio(mock)

    const wrapper = mount(makeHost('/sounds/norwegian-king-entry.mp3', '/sounds/norwegian-king-answer.mp3'))
    wrapper.unmount()

    expect(mock.pause).toHaveBeenCalledOnce()
  })

  it('pauses answer audio on unmount if playAnswer was called', () => {
    const entryMock = makeAudioMock()
    const answerMock = makeAudioMock()
    let callCount = 0
    vi.stubGlobal(
      'Audio',
      vi.fn(() => (callCount++ === 0 ? entryMock : answerMock)),
    )

    const wrapper = mount(makeHost('/sounds/developer-entry.mp3', '/sounds/developer-answer.mp3'))
    wrapper.vm.playAnswer()
    wrapper.unmount()

    expect(entryMock.pause).toHaveBeenCalledOnce()
    expect(answerMock.pause).toHaveBeenCalledOnce()
  })
})
