<script setup lang="ts">
import { onMounted, onBeforeUnmount, ref, computed } from 'vue'
import { getStatus, type AppStatus, type StatusLevel } from '../api/client'

const status = ref<AppStatus | null>(null)
const error = ref<string | null>(null)
const lastFetched = ref<Date | null>(null)

let timer: ReturnType<typeof setInterval> | null = null

async function refresh() {
  try {
    status.value = await getStatus()
    error.value = null
  } catch (e) {
    error.value = e instanceof Error ? e.message : 'Unknown error'
  } finally {
    lastFetched.value = new Date()
  }
}

onMounted(() => {
  refresh()
  timer = setInterval(refresh, 5000)
})

onBeforeUnmount(() => {
  if (timer) {
    clearInterval(timer)
    timer = null
  }
})

function dotColor(level: StatusLevel): string {
  switch (level) {
    case 'ok':
      return 'bg-emerald-500'
    case 'degraded':
      return 'bg-amber-400'
    case 'down':
      return 'bg-red-500'
    case 'not_configured':
      return 'bg-slate-500'
  }
}

function overallColor(level: 'ok' | 'degraded' | 'down'): string {
  switch (level) {
    case 'ok':
      return 'bg-emerald-500'
    case 'degraded':
      return 'bg-amber-400'
    case 'down':
      return 'bg-red-500'
  }
}

function formatUptime(seconds: number): string {
  const s = Math.max(0, Math.floor(seconds))
  const hours = Math.floor(s / 3600)
  const minutes = Math.floor((s % 3600) / 60)
  const rem = s % 60
  if (hours > 0) return `${hours}h ${minutes}m ${rem}s`
  if (minutes > 0) return `${minutes}m ${rem}s`
  return `${rem}s`
}

const startedAtLocal = computed(() => {
  if (!status.value) return ''
  const d = new Date(status.value.startedAt)
  return isNaN(d.getTime()) ? status.value.startedAt : d.toLocaleString()
})
</script>

<template>
  <section class="space-y-6">
    <header class="flex items-baseline justify-between">
      <h2 class="text-xl font-semibold">System status</h2>
      <span v-if="lastFetched" class="text-xs text-slate-400">
        Updated {{ lastFetched.toLocaleTimeString() }}
      </span>
    </header>

    <div
      v-if="status"
      class="flex items-center gap-3 rounded-xl border border-slate-800 bg-slate-900/60 px-5 py-4"
    >
      <span
        class="inline-block h-3 w-3 rounded-full"
        :class="overallColor(status.overall)"
        data-testid="overall-dot"
      />
      <span class="font-medium capitalize">{{ status.overall }}</span>
      <span class="text-slate-400 text-sm ml-auto" data-testid="version">
        v{{ status.version }} · {{ status.environment }}
      </span>
    </div>

    <div
      v-if="status"
      class="grid grid-cols-1 sm:grid-cols-2 gap-3 text-sm text-slate-300"
    >
      <div class="rounded-lg border border-slate-800 bg-slate-900/40 px-4 py-3">
        <div class="text-slate-500 text-xs uppercase tracking-wide">Uptime</div>
        <div>{{ formatUptime(status.uptimeSeconds) }}</div>
      </div>
      <div class="rounded-lg border border-slate-800 bg-slate-900/40 px-4 py-3">
        <div class="text-slate-500 text-xs uppercase tracking-wide">Started</div>
        <div>{{ startedAtLocal }}</div>
      </div>
    </div>

    <div
      v-if="status"
      class="rounded-xl border border-slate-800 bg-slate-900/60 overflow-hidden"
    >
      <table class="w-full text-sm">
        <thead class="bg-slate-900/80 text-slate-400 text-xs uppercase tracking-wide">
          <tr>
            <th class="text-left px-4 py-2 font-normal">Check</th>
            <th class="text-left px-4 py-2 font-normal">Status</th>
            <th class="text-left px-4 py-2 font-normal">Detail</th>
          </tr>
        </thead>
        <tbody>
          <tr
            v-for="c in status.checks"
            :key="c.name"
            class="border-t border-slate-800"
            data-testid="check-row"
          >
            <td class="px-4 py-2 font-medium">{{ c.name }}</td>
            <td class="px-4 py-2">
              <span class="inline-flex items-center gap-2">
                <span
                  class="inline-block h-2.5 w-2.5 rounded-full"
                  :class="dotColor(c.status)"
                />
                <span class="capitalize">{{ c.status.replace('_', ' ') }}</span>
              </span>
            </td>
            <td class="px-4 py-2 text-slate-300">{{ c.detail }}</td>
          </tr>
        </tbody>
      </table>
    </div>

    <p v-if="error" class="text-red-400 text-sm" data-testid="error-row">
      Fetch failed: {{ error }}
    </p>

    <p v-if="!status && !error" class="text-slate-400 text-sm">
      Loading status…
    </p>
  </section>
</template>
