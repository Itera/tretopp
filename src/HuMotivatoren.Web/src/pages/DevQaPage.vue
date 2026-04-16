<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { motivate, type MotivationResponse } from '../api/client'
import WeatherWidget from '../components/WeatherWidget.vue'
import { usePersonaSounds } from '../composables/usePersonaSounds'

const { playAnswer } = usePersonaSounds('/sounds/developer-entry.mp3', '/sounds/developer-answer.mp3')

const router = useRouter()
const task = ref('')
const loading = ref(false)
const error = ref<string | null>(null)
const result = ref<MotivationResponse | null>(null)
const submittedTask = ref('')

async function submit() {
  if (!task.value.trim()) return
  loading.value = true
  error.value = null
  submittedTask.value = task.value
  try {
    result.value = await motivate({ task: task.value, persona: 'developer' })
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
  <!-- Full dark terminal overlay -->
  <div class="min-h-[80vh] bg-gray-950 rounded-xl p-6 font-mono text-green-400 space-y-6">

    <!-- Terminal header bar -->
    <div class="flex items-center gap-2 pb-3 border-b border-gray-800">
      <span class="w-3 h-3 rounded-full bg-red-500"></span>
      <span class="w-3 h-3 rounded-full bg-yellow-500"></span>
      <span class="w-3 h-3 rounded-full bg-green-500"></span>
      <span class="ml-4 text-gray-500 text-sm">humotivatoren — dev/qa mode</span>
      <button
        type="button"
        @click="router.push('/')"
        class="ml-auto text-xs text-gray-600 hover:text-gray-400 transition-colors"
      >
        ← back
      </button>
    </div>

    <!-- Weather widget -->
    <WeatherWidget
      persona="developer"
      theme-class="border-gray-800 bg-gray-900 text-green-300 font-mono"
    />

    <!-- Input view -->
    <div v-if="!result" class="space-y-4">
      <div class="text-green-500 text-sm">
        <p>$ humotivatoren --mode dev-qa --interactive</p>
        <p class="text-gray-500 text-xs mt-1"># Initializing motivation engine... OK</p>
        <p class="text-gray-500 text-xs"># Loading sarcasm module............. OK</p>
        <p class="text-gray-500 text-xs"># Connecting to Stack Overflow........ OK</p>
      </div>

      <div class="space-y-2">
        <label class="block text-green-300 text-sm">$ describe --task</label>
        <div class="flex items-start gap-2">
          <span class="text-green-600 pt-3 select-none">&gt;</span>
          <textarea
            v-model="task"
            placeholder="What are you about to build/break/debug?"
            maxlength="200"
            rows="3"
            class="flex-1 bg-gray-900 border border-gray-700 rounded px-3 py-2 text-green-300 placeholder-gray-700 resize-none focus:outline-none focus:ring-1 focus:ring-green-700 text-sm font-mono"
          />
        </div>
        <div class="text-right text-gray-600 text-xs">{{ task.length }}/200</div>
      </div>

      <p v-if="error" class="text-red-400 text-sm">ERROR: {{ error }}</p>

      <button
        type="button"
        :disabled="loading || !task.trim()"
        @click="submit"
        class="flex items-center gap-2 bg-green-900 hover:bg-green-800 disabled:opacity-30 disabled:cursor-not-allowed text-green-300 font-mono px-6 py-2 rounded border border-green-700 transition-colors text-sm"
      >
        <span v-if="loading" class="animate-pulse">▶ running...</span>
        <span v-else>▶ ./run --motivate</span>
      </button>
    </div>

    <!-- Result view: three widgets -->
    <div v-else class="space-y-5">

      <!-- Command echo -->
      <div class="text-xs text-gray-600">
        <span class="text-green-600">$</span> humotivatoren --task "{{ submittedTask }}" --persona developer
      </div>

      <!-- Widget 1: Terminal Output -->
      <div class="rounded-lg border border-gray-800 overflow-hidden">
        <div class="bg-gray-900 px-4 py-2 text-xs text-gray-500 flex items-center gap-2 border-b border-gray-800">
          <span class="text-green-600">●</span>
          STDOUT — motivation.log
        </div>
        <div class="bg-black px-4 py-4 space-y-2 text-sm">
          <p class="text-gray-500">[INFO] Process started at {{ new Date().toISOString() }}</p>
          <p class="text-yellow-400">[WARN] High motivation required — deploying pep talk...</p>
          <p class="text-green-300 font-bold leading-snug">{{ result.headline }}</p>
          <p class="text-green-400 leading-relaxed">{{ result.pep }}</p>
          <p class="text-gray-500">[INFO] Exit code: 0 (success)</p>
        </div>
      </div>

      <!-- Widget 2: Code Review / Facts -->
      <div class="rounded-lg border border-gray-800 overflow-hidden">
        <div class="bg-gray-900 px-4 py-2 text-xs text-gray-500 flex items-center gap-2 border-b border-gray-800">
          <span class="text-blue-500">●</span>
          CODE REVIEW — facts.diff
          <span class="ml-auto bg-blue-900 text-blue-300 text-xs px-2 py-0.5 rounded">{{ result.facts.length }} comments</span>
        </div>
        <div class="bg-gray-950 divide-y divide-gray-900">
          <div
            v-for="(fact, i) in result.facts"
            :key="i"
            class="flex items-start gap-3 px-4 py-3 hover:bg-gray-900 transition-colors"
          >
            <span class="text-gray-700 text-xs w-5 text-right select-none flex-shrink-0 pt-0.5">{{ i + 1 }}</span>
            <span class="text-blue-400 text-xs flex-shrink-0 pt-0.5">💬</span>
            <span class="text-gray-300 text-sm leading-relaxed">
              <span class="text-gray-600">// </span>{{ fact }}
            </span>
          </div>
        </div>
      </div>

      <!-- Widget 3: Sprint Board / Suggestions -->
      <div class="rounded-lg border border-gray-800 overflow-hidden">
        <div class="bg-gray-900 px-4 py-2 text-xs text-gray-500 flex items-center gap-2 border-b border-gray-800">
          <span class="text-purple-500">●</span>
          SPRINT BOARD — suggestions.backlog
          <span class="ml-auto bg-purple-900 text-purple-300 text-xs px-2 py-0.5 rounded">{{ result.suggestions.length }} tickets</span>
        </div>
        <div class="bg-gray-950 grid grid-cols-1 sm:grid-cols-2 gap-3 p-4">
          <div
            v-for="(suggestion, i) in result.suggestions"
            :key="i"
            class="bg-gray-900 border border-gray-800 rounded p-3 space-y-1 hover:border-purple-800 transition-colors"
          >
            <div class="flex items-center gap-2">
              <span class="text-xs text-purple-500 font-semibold">HUM-{{ i + 1 }}</span>
              <span class="text-xs bg-green-900 text-green-400 px-1.5 py-0.5 rounded">TODO</span>
            </div>
            <p class="text-gray-300 text-sm leading-snug">{{ suggestion }}</p>
          </div>
        </div>
      </div>

      <!-- Reset button -->
      <div class="pt-2">
        <button
          type="button"
          @click="reset"
          class="flex items-center gap-2 bg-gray-900 hover:bg-gray-800 text-green-400 font-mono px-5 py-2 rounded border border-gray-700 transition-colors text-sm"
        >
          ↺ ./run --reset
        </button>
      </div>
    </div>
  </div>
</template>
