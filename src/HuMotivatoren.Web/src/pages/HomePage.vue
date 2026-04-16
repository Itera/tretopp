<script setup lang="ts">
import { ref } from 'vue'
import { motivate, type MotivationResponse } from '../api/client'

const task = ref('')
const loading = ref(false)
const error = ref<string | null>(null)
const result = ref<MotivationResponse | null>(null)

async function submit() {
  if (!task.value.trim()) return
  loading.value = true
  error.value = null
  try {
    result.value = await motivate({ task: task.value })
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Unknown error'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <section class="space-y-6">
    <p class="text-slate-300">
      Fortell hva du skal gjøre — så finner HuMotivatoren et dytt.
    </p>

    <form class="flex gap-2" @submit.prevent="submit">
      <input
        v-model="task"
        type="text"
        placeholder="f.eks. lese nyhetene, spille fotball, kode på hackathon"
        class="flex-1 rounded-lg bg-slate-900 border border-slate-700 px-4 py-3 focus:outline-none focus:border-cyan-500"
      />
      <button
        type="submit"
        :disabled="loading || !task.trim()"
        class="rounded-lg bg-cyan-500 text-slate-950 font-medium px-5 py-3 disabled:opacity-40 disabled:cursor-not-allowed hover:bg-cyan-400"
      >
        {{ loading ? 'Tenker…' : 'Motiver meg' }}
      </button>
    </form>

    <p v-if="error" class="text-red-400 text-sm">Feil: {{ error }}</p>

    <article v-if="result" class="rounded-xl border border-slate-800 bg-slate-900/60 p-6 space-y-4">
      <h2 class="text-xl font-semibold text-cyan-300">{{ result.headline }}</h2>
      <p class="text-slate-200">{{ result.pep }}</p>

      <div>
        <h3 class="text-sm uppercase tracking-wide text-slate-400 mb-2">Fakta</h3>
        <ul class="list-disc list-inside space-y-1 text-slate-200">
          <li v-for="(f, i) in result.facts" :key="i">{{ f }}</li>
        </ul>
      </div>

      <div>
        <h3 class="text-sm uppercase tracking-wide text-slate-400 mb-2">Forslag</h3>
        <ul class="list-disc list-inside space-y-1 text-slate-200">
          <li v-for="(s, i) in result.suggestions" :key="i">{{ s }}</li>
        </ul>
      </div>
    </article>
  </section>
</template>
