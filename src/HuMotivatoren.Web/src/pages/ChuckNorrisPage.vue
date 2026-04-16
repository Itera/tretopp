<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { motivate, type MotivationResponse } from '../api/client'
import WeatherWidget from '../components/WeatherWidget.vue'
import { usePersonaSounds } from '../composables/usePersonaSounds'

const { playAnswer } = usePersonaSounds('/sounds/chuck-norris-entry.mp3', '/sounds/chuck-norris-answer.mp3')

const router = useRouter()
const task = ref('')
const loading = ref(false)
const error = ref<string | null>(null)
const result = ref<MotivationResponse | null>(null)
const submittedTask = ref('')
const punchCount = ref(0)

const chuckImages = [
  '/images/chuck-norris/Chuck_Norris,_The_Delta_Force_1986_(slight_cropped).jpg',
  '/images/chuck-norris/Chuck_Norris_May_2015.jpg.webp',
  '/images/chuck-norris/MV5BZDFjOWRiNDktMTMyNy00MDYxLWFkYjYtN2IxNTYyMzZmZjljXkEyXkFqcGc@._V1_QL75_UY207_CR4,0,140,207_.jpg',
  '/images/chuck-norris/images.jpg',
]
const randomImage = ref('')

function pickRandomImage() {
  randomImage.value = chuckImages[Math.floor(Math.random() * chuckImages.length)]
}

async function submit() {
  if (!task.value.trim()) return
  loading.value = true
  error.value = null
  submittedTask.value = task.value
  punchCount.value++
  pickRandomImage()
  try {
    result.value = await motivate({ task: task.value, persona: 'chuck-norris' })
    playAnswer()
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Unknown error'
  } finally {
    loading.value = false
  }
}

function reset() {
  result.value = null
  task.value = ''
  submittedTask.value = ''
  error.value = null
}
</script>

<template>
  <!-- Explosive orange/red action theme -->
  <div class="min-h-[80vh] bg-gradient-to-br from-orange-950 via-red-950 to-gray-950 rounded-xl overflow-hidden relative">

    <!-- Explosion background decoration -->
    <div class="absolute inset-0 pointer-events-none overflow-hidden">
      <div class="absolute -top-20 -right-20 w-96 h-96 bg-orange-500 rounded-full opacity-5 blur-3xl"></div>
      <div class="absolute -bottom-20 -left-20 w-96 h-96 bg-red-600 rounded-full opacity-5 blur-3xl"></div>
    </div>

    <!-- Header -->
    <div class="relative border-b border-orange-900 bg-black/40 px-6 py-4 flex items-center gap-4">
      <span class="text-5xl">🦾</span>
      <div>
        <h2 class="text-2xl font-black text-orange-400 uppercase tracking-widest">Chuck Norris Mode</h2>
        <p class="text-orange-700 text-xs uppercase tracking-wider">Warning: Side effects include growing a beard and roundhouse kicking your desk</p>
      </div>
      <button
        type="button"
        @click="router.push('/')"
        class="ml-auto text-orange-800 hover:text-orange-500 transition-colors text-sm font-bold"
      >
        ← Retreat (cowards only)
      </button>
    </div>

    <div class="relative p-6 space-y-6">

      <!-- Weather widget -->
      <div class="max-w-2xl mx-auto">
        <WeatherWidget
          persona="chuck-norris"
          theme-class="border-orange-800 bg-black/40 text-orange-200"
        />
      </div>

      <!-- Input view -->
      <div v-if="!result" class="space-y-6 max-w-2xl mx-auto">

        <!-- Chuck fact of the session -->
        <div class="bg-black/40 border border-orange-900 rounded-xl p-4 text-center">
          <p class="text-orange-500 text-xs uppercase tracking-widest mb-1">Chuck Norris Fact</p>
          <p class="text-orange-200 text-sm italic">"Chuck Norris doesn't need motivation. Motivation needs Chuck Norris."</p>
        </div>

        <!-- Input -->
        <div class="space-y-3">
          <label class="block text-orange-400 font-black text-lg uppercase tracking-wide">
            🎯 State Your Mission, Soldier
          </label>
          <textarea
            v-model="task"
            placeholder="What are you too scared to do alone? Chuck will help."
            maxlength="200"
            rows="4"
            class="w-full bg-black/60 border-2 border-orange-800 rounded-lg px-4 py-3 text-orange-100 placeholder-orange-900 resize-none focus:outline-none focus:border-orange-500 text-sm font-semibold"
          />
          <div class="text-right text-orange-800 text-xs font-mono">{{ task.length }}/200 characters of bravery</div>
        </div>

        <p v-if="error" class="text-red-400 font-bold">💥 ERROR: {{ error }}</p>

        <!-- CTA -->
        <div class="flex flex-col items-center gap-2">
          <button
            type="button"
            :disabled="loading || !task.trim()"
            @click="submit"
            class="group relative w-full max-w-xs disabled:opacity-40 disabled:cursor-not-allowed"
          >
            <div class="absolute inset-0 bg-orange-600 rounded-xl blur-md opacity-60 group-hover:opacity-80 transition-opacity disabled:opacity-0"></div>
            <div class="relative bg-gradient-to-r from-orange-600 to-red-600 hover:from-orange-500 hover:to-red-500 text-white font-black text-xl px-8 py-4 rounded-xl uppercase tracking-wider transition-all transform group-hover:scale-105">
              <span v-if="loading" class="flex items-center justify-center gap-2">
                <span class="animate-spin">🦵</span> Charging roundhouse...
              </span>
              <span v-else class="flex items-center justify-center gap-2">
                💥 MOTIVATE ME!
              </span>
            </div>
          </button>
          <p class="text-orange-900 text-xs">{{ punchCount }} roundhouse kicks deployed this session</p>
        </div>
      </div>

      <!-- Result view -->
      <div v-else class="space-y-5 max-w-3xl mx-auto">

        <!-- Task echo -->
        <div class="text-orange-800 text-sm font-mono">
          Mission accepted: "{{ submittedTask }}"
        </div>

        <!-- Random Chuck image -->
        <div class="flex justify-center">
          <div class="relative">
            <div class="absolute inset-0 bg-orange-500 rounded-xl blur-xl opacity-20"></div>
            <img
              :src="randomImage"
              alt="Chuck Norris"
              class="relative rounded-xl max-h-64 object-cover border-2 border-orange-700 shadow-2xl"
            />
            <div class="absolute bottom-2 right-2 bg-black/70 text-orange-400 text-xs font-black px-2 py-1 rounded uppercase tracking-wider">
              Approved 🦾
            </div>
          </div>
        </div>

        <!-- Widget 1: THE VERDICT — big dramatic headline -->
        <div class="bg-black/60 border-2 border-orange-600 rounded-xl overflow-hidden">
          <div class="bg-gradient-to-r from-orange-900 to-red-900 px-5 py-2 flex items-center gap-2">
            <span>💥</span>
            <span class="text-orange-300 font-black uppercase tracking-widest text-sm">The Verdict</span>
          </div>
          <div class="p-6 text-center space-y-4">
            <div class="text-6xl">🦾</div>
            <p class="text-3xl font-black text-orange-300 leading-tight uppercase tracking-wide">
              {{ result.headline }}
            </p>
            <div class="w-16 h-1 bg-orange-600 mx-auto rounded"></div>
            <p class="text-orange-200 text-lg leading-relaxed font-semibold">
              {{ result.pep }}
            </p>
          </div>
        </div>

        <!-- Widget 2: CHUCK FACTS — styled as wanted posters -->
        <div class="space-y-2">
          <h3 class="text-orange-500 font-black uppercase tracking-widest text-sm flex items-center gap-2">
            <span>📋</span> Intelligence Report — Facts You Can't Ignore
          </h3>
          <div class="grid grid-cols-1 sm:grid-cols-2 gap-3">
            <div
              v-for="(fact, i) in result.facts"
              :key="i"
              class="bg-orange-950/60 border border-orange-800 rounded-lg p-4 relative overflow-hidden hover:border-orange-600 transition-colors"
            >
              <!-- Stamp decoration -->
              <div class="absolute -top-1 -right-1 text-3xl opacity-10 select-none rotate-12">🦾</div>
              <div class="flex items-start gap-3">
                <span class="text-orange-600 font-black text-lg flex-shrink-0">{{ i + 1 }}.</span>
                <p class="text-orange-100 text-sm leading-relaxed">{{ fact }}</p>
              </div>
            </div>
          </div>
        </div>

        <!-- Widget 3: ACTION PLAN — military briefing style -->
        <div class="bg-black/60 border border-orange-900 rounded-xl overflow-hidden">
          <div class="bg-gradient-to-r from-red-950 to-orange-950 px-5 py-3 flex items-center justify-between">
            <div class="flex items-center gap-2">
              <span>🎯</span>
              <span class="text-orange-300 font-black uppercase tracking-widest text-sm">Action Orders</span>
            </div>
            <span class="text-xs text-orange-700 font-mono">CLASSIFIED: EXECUTE IMMEDIATELY</span>
          </div>
          <div class="divide-y divide-orange-950">
            <div
              v-for="(suggestion, i) in result.suggestions"
              :key="i"
              class="flex items-start gap-4 px-5 py-4 hover:bg-orange-950/30 transition-colors"
            >
              <div class="flex-shrink-0 w-7 h-7 rounded-full bg-orange-700 flex items-center justify-center text-white font-black text-xs">
                {{ i + 1 }}
              </div>
              <p class="text-orange-100 text-sm leading-relaxed font-semibold">{{ suggestion }}</p>
              <span class="ml-auto text-lg flex-shrink-0">{{ ['✅','🔥','💪','⚡','🎯'][i % 5] }}</span>
            </div>
          </div>
        </div>

        <!-- Reset -->
        <div class="flex justify-center pt-2">
          <button
            type="button"
            @click="reset"
            class="group relative"
          >
            <div class="absolute inset-0 bg-orange-700 rounded-lg blur-sm opacity-50 group-hover:opacity-70 transition-opacity"></div>
            <div class="relative bg-gradient-to-r from-orange-700 to-red-700 hover:from-orange-600 hover:to-red-600 text-white font-black px-8 py-3 rounded-lg uppercase tracking-wider transition-all transform group-hover:scale-105 flex items-center gap-2">
              🦵 New Mission
            </div>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
