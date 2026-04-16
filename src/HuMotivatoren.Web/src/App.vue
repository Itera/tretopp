<script setup lang="ts">
import { RouterView } from 'vue-router'
</script>

<template>
  <div class="min-h-screen bg-slate-950 text-slate-100">
    <header class="border-b border-slate-800">
      <div class="max-w-3xl mx-auto px-6 py-5 flex items-baseline gap-3">
        <h1 class="text-2xl font-semibold tracking-tight">HuMotivatoren</h1>
        <span class="text-slate-400 text-sm">Ditt (u)profesjonelle motivasjonsverktøy</span>
      </div>
    </header>
    <main class="max-w-3xl mx-auto px-6 py-10">
      <RouterView />
    </main>
  </div>
</template>
