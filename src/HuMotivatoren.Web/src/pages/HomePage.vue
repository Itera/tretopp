<script setup lang="ts">
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { motivate, type MotivationResponse } from '../api/client'

const router = useRouter()

type MotivationLevel = 'chuck-norris' | 'developer' | 'norwegian-king'

interface LevelConfig {
  id: MotivationLevel
  name: string
  emoji: string
  description: string
  borderColor: string
  bgColor: string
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
    borderColor: 'border-orange-500',
    bgColor: 'bg-orange-50',
    textColor: 'text-orange-700',
    tier: 'Free',
    tierLimit: '5 motivations/day',
  },
  {
    id: 'developer',
    name: 'Developer/QA',
    emoji: '💻',
    description: 'Technical, witty, code-focused',
    borderColor: 'border-blue-500',
    bgColor: 'bg-blue-50',
    textColor: 'text-blue-700',
    tier: 'Pro',
    tierLimit: 'Unlimited',
  },
  {
    id: 'norwegian-king',
    name: 'Kong Harald',
    emoji: '👑',
    description: 'Regal, sophisticated wisdom',
    borderColor: 'border-yellow-600',
    bgColor: 'bg-yellow-50',
    textColor: 'text-yellow-800',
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

const selectedLevelData = computed(() => levels.find(l => l.id === selectedLevel.value) ?? null)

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
</script>

<template>
  <div class="space-y-6">

    <!-- Input view -->
    <div v-if="!result" class="max-w-4xl mx-auto space-y-6">

      <!-- Motivation level selector -->
      <div class="grid grid-cols-1 md:grid-cols-3 gap-4">
        <button
          v-for="level in levels"
          :key="level.id"
          type="button"
          @click="level.id === 'developer' ? router.push('/dev-qa') : level.id === 'chuck-norris' ? router.push('/chuck-norris') : level.id === 'norwegian-king' ? router.push('/kong-harald') : (selectedLevel = level.id)"
          :class="[
            'p-5 rounded-xl border-2 transition-all cursor-pointer',
            selectedLevel === level.id
              ? `${level.borderColor} ${level.bgColor} shadow-lg`
              : 'border-gray-200 bg-white hover:border-gray-300 hover:shadow-md'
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
        <div v-if="selectedLevel" class="space-y-3">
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
    <div v-else class="max-w-4xl mx-auto space-y-4">

      <!-- Task summary -->
      <div class="p-4 bg-white/60 rounded-lg border border-gray-200">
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
    <footer class="border-t border-gray-200 mt-8 pt-4">
      <p class="text-center text-sm text-gray-600">
        Powered by Itera &bull; Motivation meets Innovation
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
