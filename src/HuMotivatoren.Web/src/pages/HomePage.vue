<script setup lang="ts">
import {
  computed,
  onBeforeUnmount,
  onMounted,
  onUnmounted,
  ref,
} from 'vue'
import { useRouter } from 'vue-router'
import { motivate, type MotivationResponse } from '../api/client'

const router = useRouter()
const backgroundCanvas = ref<HTMLCanvasElement | null>(null)

type MotivationLevel = 'chuck-norris' | 'developer' | 'norwegian-king'

interface OrbitParticle {
  angle: number
  baseRadius: number
  speed: number
  size: number
  color: string
  wobble: number
  wobbleSpeed: number
  offset: number
}

interface PolygonRing {
  sides: number
  radius: number
  rotation: number
  speed: number
  color: string
  lineWidth: number
  dash: number[]
  alpha: number
}

interface Strand {
  radius: number
  startAngle: number
  endAngle: number
  speed: number
  width: number
  color: string
  alpha: number
}

interface TextPoint {
  x: number
  y: number
  baseX: number
  baseY: number
  phase: number
  color: string
}

interface LevelConfig {
  id: MotivationLevel
  name: string
  emoji: string
  description: string
  borderColor: string
  pastelBg: string
  textColor: string
  tier: string
  tierLimit: string
}

const levels: LevelConfig[] = [
  {
    id: 'chuck-norris',
    name: 'Chuck Norris',
    emoji: '🦾',
    description: 'Bold, action-oriented, humorous',
    borderColor: 'border-orange-400',
    pastelBg: 'bg-orange-100/80',
    textColor: 'text-orange-700',
    tier: 'Free',
    tierLimit: '5 motivations/day',
  },
  {
    id: 'developer',
    name: 'Developer/QA',
    emoji: '💻',
    description: 'Technical, witty, code-focused',
    borderColor: 'border-sky-400',
    pastelBg: 'bg-sky-100/80',
    textColor: 'text-sky-700',
    tier: 'Pro',
    tierLimit: 'Unlimited',
  },
  {
    id: 'norwegian-king',
    name: 'Kong Harald',
    emoji: '👑',
    description: 'Regal, sophisticated wisdom',
    borderColor: 'border-violet-400',
    pastelBg: 'bg-violet-100/80',
    textColor: 'text-violet-700',
    tier: 'Enterprise',
    tierLimit: 'Unlimited + Custom AI',
  },
]

const selectedLevel = ref<MotivationLevel | null>(null)
const task = ref('')
const loading = ref(false)
const error = ref<string | null>(null)
const result = ref<MotivationResponse | null>(null)
const openAccordions = ref<string[]>([])

const palette = ['99, 102, 241', '56, 189, 248', '20, 184, 166', '245, 158, 11', '168, 85, 247']

let context: CanvasRenderingContext2D | null = null
let animationFrameId: number | null = null
let disposed = false
let viewportWidth = 0
let viewportHeight = 0
let centerX = 0
let centerY = 0
let textFontSize = 180
let orbitParticles: OrbitParticle[] = []
let polygonRings: PolygonRing[] = []
let strands: Strand[] = []
let textPoints: TextPoint[] = []

const selectedLevelData = computed(() => levels.find(l => l.id === selectedLevel.value) ?? null)

function clamp(value: number, min: number, max: number): number {
  return Math.min(Math.max(value, min), max)
}

function rgba(color: string, alpha: number): string {
  return `rgba(${color}, ${alpha})`
}

function buildOrbitParticles(baseRadius: number): OrbitParticle[] {
  return Array.from({ length: 42 }, (_, index) => {
    const seed = index + 1
    return {
      angle: (Math.PI * 2 * seed) / 42,
      baseRadius: baseRadius + 24 + (seed % 7) * 48,
      speed: 0.00022 + (seed % 5) * 0.00004,
      size: 1.5 + (seed % 4) * 0.7,
      color: palette[seed % palette.length],
      wobble: 10 + (seed % 6) * 4,
      wobbleSpeed: 0.0011 + (seed % 4) * 0.0002,
      offset: seed * 0.72,
    }
  })
}

function buildPolygonRings(baseRadius: number): PolygonRing[] {
  return [
    {
      sides: 5,
      radius: baseRadius * 0.7,
      rotation: 0.12,
      speed: 0.00022,
      color: palette[0],
      lineWidth: 1.4,
      dash: [14, 12],
      alpha: 0.28,
    },
    {
      sides: 7,
      radius: baseRadius * 1.0,
      rotation: -0.24,
      speed: -0.00018,
      color: palette[1],
      lineWidth: 1,
      dash: [3, 10],
      alpha: 0.2,
    },
    {
      sides: 9,
      radius: baseRadius * 1.32,
      rotation: 0.44,
      speed: 0.00012,
      color: palette[4],
      lineWidth: 1.2,
      dash: [10, 16],
      alpha: 0.16,
    },
  ]
}

function buildStrands(baseRadius: number): Strand[] {
  return [
    {
      radius: baseRadius * 0.75,
      startAngle: 0.2,
      endAngle: 2.6,
      speed: 0.00026,
      width: 14,
      color: palette[2],
      alpha: 0.18,
    },
    {
      radius: baseRadius * 1.05,
      startAngle: 2.7,
      endAngle: 5.5,
      speed: -0.00018,
      width: 18,
      color: palette[1],
      alpha: 0.14,
    },
    {
      radius: baseRadius * 1.38,
      startAngle: 3.9,
      endAngle: 6.1,
      speed: 0.00011,
      width: 22,
      color: palette[3],
      alpha: 0.1,
    },
  ]
}

function rebuildTextPoints(): void {
  if (viewportWidth === 0 || viewportHeight === 0) {
    textPoints = []
    return
  }

  const offscreen = document.createElement('canvas')
  offscreen.width = viewportWidth
  offscreen.height = viewportHeight

  const offscreenContext = offscreen.getContext('2d')

  if (!offscreenContext) {
    textPoints = []
    return
  }

  textFontSize = clamp(Math.min(viewportWidth * 0.22, viewportHeight * 0.308), 154, 330)
  offscreenContext.clearRect(0, 0, viewportWidth, viewportHeight)
  offscreenContext.fillStyle = '#111827'
  offscreenContext.textAlign = 'center'
  offscreenContext.textBaseline = 'middle'
  offscreenContext.font = `900 ${textFontSize}px "Trebuchet MS", "Avenir Next", sans-serif`
  offscreenContext.fillText('TRETOPP', centerX, centerY)

  const measure = offscreenContext.measureText('TRETOPP')
  const sampleLeft = Math.max(0, Math.floor(centerX - measure.width / 2 - textFontSize * 0.08))
  const sampleTop = Math.max(0, Math.floor(centerY - textFontSize * 0.56))
  const sampleWidth = Math.min(viewportWidth - sampleLeft, Math.ceil(measure.width + textFontSize * 0.16))
  const sampleHeight = Math.min(viewportHeight - sampleTop, Math.ceil(textFontSize * 1.1))
  const image = offscreenContext.getImageData(sampleLeft, sampleTop, sampleWidth, sampleHeight)
  const gap = viewportWidth < 768 ? 8 : 6
  const points: TextPoint[] = []

  for (let y = 0; y < sampleHeight; y += gap) {
    for (let x = 0; x < sampleWidth; x += gap) {
      const alpha = image.data[(y * sampleWidth + x) * 4 + 3]

      if (alpha < 120) {
        continue
      }

      const colorIndex = Math.floor((x + y) / gap) % palette.length
      const baseX = sampleLeft + x
      const baseY = sampleTop + y

      points.push({
        x: baseX,
        y: baseY,
        baseX,
        baseY,
        phase: (x + y) * 0.04,
        color: palette[colorIndex],
      })
    }
  }

  textPoints = points
}

function resizeCanvas(): void {
  const canvas = backgroundCanvas.value

  if (!canvas) {
    return
  }

  viewportWidth = window.innerWidth
  viewportHeight = window.innerHeight
  centerX = viewportWidth / 2
  centerY = viewportHeight * 0.68

  const pixelRatio = clamp(window.devicePixelRatio || 1, 1, 2)
  canvas.width = Math.floor(viewportWidth * pixelRatio)
  canvas.height = Math.floor(viewportHeight * pixelRatio)
  canvas.style.width = `${viewportWidth}px`
  canvas.style.height = `${viewportHeight}px`

  context = canvas.getContext('2d')

  if (!context) {
    return
  }

  context.setTransform(pixelRatio, 0, 0, pixelRatio, 0, 0)
  context.lineCap = 'round'
  context.lineJoin = 'round'

  const baseRadius = Math.min(viewportWidth, viewportHeight) * 0.418
  orbitParticles = buildOrbitParticles(baseRadius)
  polygonRings = buildPolygonRings(baseRadius)
  strands = buildStrands(baseRadius)
  rebuildTextPoints()
}

function drawBackdrop(ctx: CanvasRenderingContext2D, time: number): void {
  const backgroundGradient = ctx.createLinearGradient(0, 0, viewportWidth, viewportHeight)
  backgroundGradient.addColorStop(0, 'rgba(255, 255, 255, 0.98)')
  backgroundGradient.addColorStop(0.48, 'rgba(247, 250, 255, 0.98)')
  backgroundGradient.addColorStop(1, 'rgba(238, 244, 255, 0.99)')
  ctx.fillStyle = backgroundGradient
  ctx.fillRect(0, 0, viewportWidth, viewportHeight)

  const halo = ctx.createRadialGradient(
    centerX,
    centerY,
    0,
    centerX,
    centerY,
    Math.min(viewportWidth, viewportHeight) * 0.58,
  )
  halo.addColorStop(0, 'rgba(255, 255, 255, 0.12)')
  halo.addColorStop(0.24, 'rgba(191, 219, 254, 0.24)')
  halo.addColorStop(0.54, 'rgba(196, 181, 253, 0.16)')
  halo.addColorStop(1, 'rgba(255, 255, 255, 0)')
  ctx.fillStyle = halo
  ctx.fillRect(0, 0, viewportWidth, viewportHeight)

  const shimmer = ctx.createLinearGradient(0, centerY - 120, viewportWidth, centerY + 120)
  shimmer.addColorStop(0, 'rgba(255, 255, 255, 0)')
  shimmer.addColorStop(0.5, 'rgba(255, 255, 255, 0.22)')
  shimmer.addColorStop(1, 'rgba(255, 255, 255, 0)')
  ctx.save()
  ctx.translate(Math.sin(time * 0.00018) * 30, 0)
  ctx.fillStyle = shimmer
  ctx.fillRect(-80, centerY - 140, viewportWidth + 160, 280)
  ctx.restore()
}

function drawTextSignature(ctx: CanvasRenderingContext2D, time: number): void {
  const pulseY = Math.sin(time * 0.0014) * 4
  const textGradient = ctx.createLinearGradient(
    centerX - textFontSize,
    centerY,
    centerX + textFontSize,
    centerY,
  )
  textGradient.addColorStop(0, rgba(palette[1], 0.14))
  textGradient.addColorStop(0.35, rgba(palette[0], 0.26))
  textGradient.addColorStop(0.65, rgba(palette[4], 0.22))
  textGradient.addColorStop(1, rgba(palette[2], 0.16))

  ctx.save()
  ctx.textAlign = 'center'
  ctx.textBaseline = 'middle'
  ctx.font = `900 ${textFontSize}px "Trebuchet MS", "Avenir Next", sans-serif`
  ctx.lineWidth = 2.2
  ctx.strokeStyle = textGradient
  ctx.shadowBlur = 28
  ctx.shadowColor = rgba(palette[1], 0.22)
  ctx.globalAlpha = 0.9
  ctx.strokeText('TRETOPP', centerX, centerY + pulseY)
  ctx.restore()
}

function drawLightStrands(ctx: CanvasRenderingContext2D, time: number): void {
  strands.forEach(strand => {
    ctx.save()
    ctx.translate(centerX, centerY)
    ctx.rotate(time * strand.speed)
    ctx.beginPath()
    ctx.arc(0, 0, strand.radius, strand.startAngle, strand.endAngle)
    ctx.lineWidth = strand.width
    ctx.strokeStyle = rgba(strand.color, strand.alpha)
    ctx.shadowBlur = 36
    ctx.shadowColor = rgba(strand.color, strand.alpha * 1.4)
    ctx.stroke()
    ctx.restore()
  })
}

function drawPolygonRings(ctx: CanvasRenderingContext2D, time: number): void {
  polygonRings.forEach(ring => {
    const vertices: Array<{ x: number; y: number }> = []

    for (let index = 0; index < ring.sides; index += 1) {
      const angle = ring.rotation + time * ring.speed + (Math.PI * 2 * index) / ring.sides
      vertices.push({
        x: centerX + Math.cos(angle) * ring.radius,
        y: centerY + Math.sin(angle) * ring.radius * 0.82,
      })
    }

    ctx.save()
    ctx.beginPath()
    vertices.forEach((vertex, index) => {
      if (index === 0) {
        ctx.moveTo(vertex.x, vertex.y)
      } else {
        ctx.lineTo(vertex.x, vertex.y)
      }
    })
    ctx.closePath()
    ctx.setLineDash(ring.dash)
    ctx.lineWidth = ring.lineWidth
    ctx.strokeStyle = rgba(ring.color, ring.alpha)
    ctx.shadowBlur = 18
    ctx.shadowColor = rgba(ring.color, ring.alpha * 1.6)
    ctx.stroke()
    ctx.restore()

    ctx.save()
    ctx.strokeStyle = rgba(ring.color, ring.alpha * 0.7)
    ctx.lineWidth = 0.75
    vertices.forEach((vertex, index) => {
      if (index % 2 !== 0) {
        return
      }

      ctx.beginPath()
      ctx.moveTo(centerX, centerY)
      ctx.lineTo(vertex.x, vertex.y)
      ctx.stroke()
    })
    ctx.restore()
  })
}

function drawTextConstellation(ctx: CanvasRenderingContext2D, time: number): void {
  const activePoints: TextPoint[] = []

  textPoints.forEach((point, index) => {
    point.x = point.baseX + Math.sin(time * 0.0016 + point.phase) * 3.4
    point.y = point.baseY + Math.cos(time * 0.0012 + point.phase * 0.7) * 4.2

    if (index % 2 === 0) {
      activePoints.push(point)
    }
  })

  for (let index = 0; index < activePoints.length; index += 1) {
    const point = activePoints[index]

    for (let nextIndex = index + 1; nextIndex < Math.min(index + 8, activePoints.length); nextIndex += 1) {
      const neighbour = activePoints[nextIndex]
      const distance = Math.hypot(point.x - neighbour.x, point.y - neighbour.y)

      if (distance > 26) {
        continue
      }

      ctx.beginPath()
      ctx.moveTo(point.x, point.y)
      ctx.lineTo(neighbour.x, neighbour.y)
      ctx.strokeStyle = rgba(point.color, 0.06 + (1 - distance / 26) * 0.12)
      ctx.lineWidth = 0.7
      ctx.stroke()
    }
  }

  activePoints.forEach(point => {
    ctx.beginPath()
    ctx.arc(point.x, point.y, 1.4, 0, Math.PI * 2)
    ctx.fillStyle = rgba(point.color, 0.42)
    ctx.shadowBlur = 12
    ctx.shadowColor = rgba(point.color, 0.3)
    ctx.fill()
    ctx.shadowBlur = 0
  })
}

function drawParticleWeb(ctx: CanvasRenderingContext2D, time: number): void {
  const positions = orbitParticles.map(particle => {
    const angle = particle.angle + time * particle.speed
    const radius = particle.baseRadius + Math.sin(time * particle.wobbleSpeed + particle.offset) * particle.wobble

    return {
      x: centerX + Math.cos(angle) * radius,
      y: centerY + Math.sin(angle) * radius * 0.82,
      size: particle.size,
      color: particle.color,
    }
  })

  for (let index = 0; index < positions.length; index += 1) {
    const particle = positions[index]

    for (let nextIndex = index + 1; nextIndex < positions.length; nextIndex += 1) {
      const neighbour = positions[nextIndex]
      const distance = Math.hypot(particle.x - neighbour.x, particle.y - neighbour.y)

      if (distance > 118) {
        continue
      }

      ctx.beginPath()
      ctx.moveTo(particle.x, particle.y)
      ctx.lineTo(neighbour.x, neighbour.y)
      ctx.strokeStyle = rgba(particle.color, 0.02 + (1 - distance / 118) * 0.16)
      ctx.lineWidth = 0.85
      ctx.stroke()
    }

    const textAnchor = textPoints[(index * 5) % Math.max(textPoints.length, 1)]

    if (textAnchor) {
      const distance = Math.hypot(particle.x - textAnchor.x, particle.y - textAnchor.y)

      if (distance < 180) {
        ctx.beginPath()
        ctx.moveTo(particle.x, particle.y)
        ctx.lineTo(textAnchor.x, textAnchor.y)
        ctx.strokeStyle = rgba(particle.color, 0.08)
        ctx.lineWidth = 0.75
        ctx.stroke()
      }
    }
  }

  positions.forEach(particle => {
    ctx.beginPath()
    ctx.arc(particle.x, particle.y, particle.size, 0, Math.PI * 2)
    ctx.fillStyle = rgba(particle.color, 0.64)
    ctx.shadowBlur = 16
    ctx.shadowColor = rgba(particle.color, 0.42)
    ctx.fill()
    ctx.shadowBlur = 0
  })
}

function renderFrame(time: number): void {
  if (disposed || !context) {
    return
  }

  context.clearRect(0, 0, viewportWidth, viewportHeight)
  drawBackdrop(context, time)
  drawLightStrands(context, time)
  drawPolygonRings(context, time)
  drawTextSignature(context, time)
  drawTextConstellation(context, time)
  drawParticleWeb(context, time)

  animationFrameId = window.requestAnimationFrame(renderFrame)
}

function handleResize(): void {
  resizeCanvas()
}

function stopAnimation(): void {
  if (animationFrameId !== null) {
    window.cancelAnimationFrame(animationFrameId)
    animationFrameId = null
  }

  window.removeEventListener('resize', handleResize)
}

function toggleAccordion(id: string) {
  const idx = openAccordions.value.indexOf(id)
  if (idx === -1) openAccordions.value.push(id)
  else openAccordions.value.splice(idx, 1)
}

function isOpen(id: string) {
  return openAccordions.value.includes(id)
}

async function submit() {
  if (!task.value.trim() || !selectedLevel.value) return
  loading.value = true
  error.value = null
  try {
    result.value = await motivate({ task: task.value, persona: selectedLevel.value })
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Unknown error'
  } finally {
    loading.value = false
  }
}

function reset() {
  result.value = null
  task.value = ''
  selectedLevel.value = null
  error.value = null
  openAccordions.value = []
}

onMounted(() => {
  disposed = false
  resizeCanvas()
  window.addEventListener('resize', handleResize, { passive: true })
  animationFrameId = window.requestAnimationFrame(renderFrame)
})

onBeforeUnmount(() => {
  disposed = true
})

onUnmounted(() => {
  stopAnimation()
  context = null
  textPoints = []
  orbitParticles = []
  polygonRings = []
  strands = []
})
</script>

<template>
  <div class="relative isolate space-y-6">
    <canvas
      ref="backgroundCanvas"
      class="fixed inset-0 w-full h-full pointer-events-none"
      style="z-index: -1"
      aria-hidden="true"
    />

    <!-- Input view -->
    <div
      v-if="!result"
      class="mx-auto max-w-4xl space-y-6 rounded-[32px] border border-white/60 bg-gray-100/60 p-5 shadow-[0_30px_120px_rgba(99,102,241,0.10)] backdrop-blur-sm md:p-8"
    >

      <!-- Motivation level selector -->
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <button
          v-for="level in levels"
          :key="level.id"
          type="button"
          @click="level.id === 'developer' ? router.push('/dev-qa') : level.id === 'chuck-norris' ? router.push('/chuck-norris') : level.id === 'norwegian-king' ? router.push('/kong-harald') : (selectedLevel = level.id)"
          :class="[
            'rounded-[24px] border-2 p-5 transition-all cursor-pointer backdrop-blur-sm',
            selectedLevel === level.id
              ? `${level.borderColor} ${level.pastelBg} shadow-lg ring-1 ring-white/80 backdrop-blur-sm`
              : `${level.pastelBg} ${level.borderColor} border-opacity-40 hover:border-opacity-80 hover:shadow-md backdrop-blur-sm`
          ]"
        >
          <div class="flex flex-col items-center text-center space-y-2">
            <span class="text-4xl">{{ level.emoji }}</span>
            <h3 :class="['font-bold', selectedLevel === level.id ? level.textColor : 'text-gray-900']">
              {{ level.name }}
            </h3>
            <p class="text-xs text-gray-600">{{ level.description }}</p>
            <div class="pt-2 border-t border-gray-200 w-full">
              <p class="text-xs font-semibold text-gray-700">{{ level.tier }}</p>
              <p class="text-xs text-gray-500">{{ level.tierLimit }}</p>
            </div>
          </div>
        </button>
      </div>

      <!-- Task input (appears after level is chosen) -->
      <Transition name="slide-fade">
        <div
          v-if="selectedLevel"
          class="space-y-3 rounded-[28px] border border-white/80 bg-white/70 p-4 shadow-[0_18px_45px_rgba(148,163,184,0.16)] backdrop-blur-md md:p-5"
        >
          <div class="space-y-2">
            <label for="task-input" class="block text-sm font-medium text-gray-700">
              What do you need motivation for?
            </label>
            <textarea
              id="task-input"
              v-model="task"
              placeholder="Tell us what you need motivation for..."
              maxlength="200"
              rows="4"
              class="w-full rounded-lg border border-gray-300 px-4 py-3 text-gray-900 placeholder-gray-400 resize-none focus:outline-none focus:ring-2 focus:ring-indigo-500 focus:border-transparent"
            />
            <div class="text-sm text-gray-500 text-right">{{ task.length }}/200</div>
          </div>

          <p v-if="error" class="text-red-500 text-sm">Error: {{ error }}</p>

          <div class="flex justify-center pt-2">
            <button
              type="button"
              :disabled="loading || !task.trim()"
              @click="submit"
              class="inline-flex items-center gap-2 rounded-lg bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white font-semibold px-12 py-3 text-lg disabled:opacity-40 disabled:cursor-not-allowed transition-all"
            >
              <svg class="w-5 h-5" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M9.937 15.5A2 2 0 0 0 8.5 14.063l-6.135-1.582a.5.5 0 0 1 0-.962L8.5 9.936A2 2 0 0 0 9.937 8.5l1.582-6.135a.5.5 0 0 1 .963 0L14.063 8.5A2 2 0 0 0 15.5 9.937l6.135 1.582a.5.5 0 0 1 0 .962L15.5 14.063a2 2 0 0 0-1.437 1.437l-1.582 6.135a.5.5 0 0 1-.963 0z"/>
                <path d="M20 3v4"/><path d="M22 5h-4"/>
                <path d="M4 17v2"/><path d="M5 18H3"/>
              </svg>
              {{ loading ? 'Thinking…' : 'Get Motivated!' }}
            </button>
          </div>
        </div>
      </Transition>
    </div>

    <!-- Result view -->
    <div
      v-else
      class="mx-auto max-w-4xl space-y-4 rounded-[32px] border border-white/70 bg-white/55 p-5 shadow-[0_30px_120px_rgba(99,102,241,0.12)] backdrop-blur-xl md:p-8"
    >

      <!-- Task summary -->
      <div class="rounded-[24px] border border-white/80 bg-white/70 p-4 shadow-[0_18px_45px_rgba(148,163,184,0.16)] backdrop-blur-md">
        <p class="text-sm text-gray-600">Your Task:</p>
        <p class="font-semibold text-gray-900">{{ task }}</p>
      </div>

      <!-- Main quote card -->
      <div class="bg-gradient-to-br from-indigo-50 to-purple-50 border-2 border-indigo-200 rounded-xl p-6">
        <div class="flex items-start space-x-4">
          <span class="text-5xl flex-shrink-0">{{ selectedLevelData?.emoji }}</span>
          <div class="flex-1">
            <p class="text-xl font-bold text-gray-900 leading-relaxed">{{ result!.headline }}</p>
            <p class="mt-3 text-gray-700">{{ result!.pep }}</p>
          </div>
        </div>
      </div>

      <!-- Accordion sections -->
      <div class="space-y-2">

        <!-- Facts -->
        <div class="bg-white border border-gray-200 rounded-lg overflow-hidden">
          <button
            type="button"
            class="w-full flex items-center justify-between px-4 py-3 text-left hover:bg-gray-50 transition-colors"
            @click="toggleAccordion('facts')"
          >
            <div class="flex items-center space-x-2">
              <svg class="w-5 h-5 text-green-600" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <polyline points="22 7 13.5 15.5 8.5 10.5 2 17"/>
                <polyline points="16 7 22 7 22 13"/>
              </svg>
              <span class="font-semibold text-gray-900">Relevant Facts</span>
            </div>
            <svg :class="['w-4 h-4 text-gray-500 transition-transform duration-200', isOpen('facts') ? 'rotate-180' : '']" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M19 9l-7 7-7-7"/>
            </svg>
          </button>
          <div v-if="isOpen('facts')" class="px-4 pb-4 pl-11">
            <ul class="space-y-1 text-gray-700 list-disc list-inside">
              <li v-for="(f, i) in result!.facts" :key="i">{{ f }}</li>
            </ul>
          </div>
        </div>

        <!-- Suggestions -->
        <div class="bg-white border border-gray-200 rounded-lg overflow-hidden">
          <button
            type="button"
            class="w-full flex items-center justify-between px-4 py-3 text-left hover:bg-gray-50 transition-colors"
            @click="toggleAccordion('suggestions')"
          >
            <div class="flex items-center space-x-2">
              <svg class="w-5 h-5 text-yellow-600" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                <path d="M15 14c.2-1 .7-1.7 1.5-2.5 1-.9 1.5-2.2 1.5-3.5A6 6 0 0 0 6 8c0 1 .2 2.2 1.5 3.5.7.7 1.3 1.5 1.5 2.5"/>
                <path d="M9 18h6"/><path d="M10 22h4"/>
              </svg>
              <span class="font-semibold text-gray-900">Suggestions</span>
            </div>
            <svg :class="['w-4 h-4 text-gray-500 transition-transform duration-200', isOpen('suggestions') ? 'rotate-180' : '']" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
              <path d="M19 9l-7 7-7-7"/>
            </svg>
          </button>
          <div v-if="isOpen('suggestions')" class="px-4 pb-4 pl-11">
            <ul class="space-y-1 text-gray-700 list-disc list-inside">
              <li v-for="(s, i) in result!.suggestions" :key="i">{{ s }}</li>
            </ul>
          </div>
        </div>
      </div>

      <!-- Get Another Boost button -->
      <div class="flex justify-center pt-2">
        <button
          type="button"
          @click="reset"
          class="inline-flex items-center gap-2 rounded-lg bg-gradient-to-r from-indigo-600 to-purple-600 hover:from-indigo-700 hover:to-purple-700 text-white font-semibold px-8 py-3 transition-all"
        >
          <svg class="w-4 h-4" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M21 2v6h-6"/><path d="M3 12a9 9 0 0 1 15-6.7L21 8"/>
            <path d="M3 22v-6h6"/><path d="M21 12a9 9 0 0 1-15 6.7L3 16"/>
          </svg>
          Get Another Boost
        </button>
      </div>
    </div>

    <!-- Footer -->
    <footer class="mt-8 border-t border-white/70 pt-4">
      <p class="text-center text-sm text-gray-500/60">
        Make this day count &bull; Use your powers
      </p>
    </footer>
  </div>
</template>

<style scoped>
.slide-fade-enter-active {
  transition: all 0.3s ease-out;
}
.slide-fade-enter-from {
  opacity: 0;
  transform: translateY(-8px);
}
</style>
