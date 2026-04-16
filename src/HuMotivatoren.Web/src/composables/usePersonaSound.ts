import { onMounted, onBeforeUnmount } from 'vue'

export function usePersonaSound(src: string): void {
  let audio: HTMLAudioElement | null = null

  onMounted(() => {
    audio = new Audio(src)
    audio.loop = false
    audio.play().catch((err: unknown) => {
      console.debug('[usePersonaSound] Autoplay blocked:', err)
    })
  })

  onBeforeUnmount(() => {
    if (audio) {
      audio.pause()
      audio = null
    }
  })
}
