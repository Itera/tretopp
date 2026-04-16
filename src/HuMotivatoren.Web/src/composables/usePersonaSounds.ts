import { onMounted, onBeforeUnmount } from 'vue'

export function usePersonaSounds(
  entrySrc: string,
  answerSrc: string,
): { playAnswer: () => void } {
  let entryAudio: HTMLAudioElement | null = null
  let answerAudio: HTMLAudioElement | null = null

  onMounted(() => {
    entryAudio = new Audio(entrySrc)
    entryAudio.loop = false
    entryAudio.play().catch((err: unknown) => {
      console.debug('[usePersonaSounds] Autoplay blocked:', err)
    })
  })

  function playAnswer(): void {
    // Cancel any in-progress answer clip before starting a new one so rapid
    // calls don't overlap and stack up. The previous Audio instance is paused
    // and dereferenced; the browser GCs it.
    if (answerAudio) {
      answerAudio.pause()
      answerAudio = null
    }
    const audio = new Audio(answerSrc)
    answerAudio = audio
    audio.play().catch((err: unknown) => {
      console.debug('[usePersonaSounds] Answer playback blocked:', err)
    })
  }

  onBeforeUnmount(() => {
    if (entryAudio) {
      entryAudio.pause()
      entryAudio = null
    }
    if (answerAudio) {
      answerAudio.pause()
      answerAudio = null
    }
  })

  return { playAnswer }
}
