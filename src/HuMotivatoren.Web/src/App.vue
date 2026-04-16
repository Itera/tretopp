<script setup lang="ts">
import { computed } from 'vue'
import { RouterView, RouterLink, useRoute } from 'vue-router'

const route = useRoute()
const isHomeRoute = computed(() => route.name === 'home')
</script>

<template>
  <div
    :class="[
      'min-h-screen',
      isHomeRoute ? 'bg-transparent' : 'bg-gradient-to-br from-slate-50 via-white to-indigo-50',
    ]"
  >
    <header class="border-b bg-white/80 backdrop-blur-sm sticky top-0 z-50">
      <div class="container mx-auto px-4 py-4 flex items-center justify-between gap-4">
        <div class="flex items-center space-x-2">
          <svg class="w-8 h-8 text-indigo-600" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <path d="M9.937 15.5A2 2 0 0 0 8.5 14.063l-6.135-1.582a.5.5 0 0 1 0-.962L8.5 9.936A2 2 0 0 0 9.937 8.5l1.582-6.135a.5.5 0 0 1 .963 0L14.063 8.5A2 2 0 0 0 15.5 9.937l6.135 1.582a.5.5 0 0 1 0 .962L15.5 14.063a2 2 0 0 0-1.437 1.437l-1.582 6.135a.5.5 0 0 1-.963 0z"/>
            <path d="M20 3v4"/><path d="M22 5h-4"/>
            <path d="M4 17v2"/><path d="M5 18H3"/>
          </svg>
          <h1 class="text-2xl font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
            HuMotivatoren
          </h1>
        </div>
        <nav class="flex items-center gap-4 text-sm">
          <RouterLink
            to="/"
            class="text-gray-500 hover:text-indigo-600"
            active-class="text-indigo-600 font-medium"
            :exact-active-class="'text-indigo-600 font-medium'"
          >
            Home
          </RouterLink>
          <RouterLink
            to="/status"
            class="text-gray-500 hover:text-indigo-600"
            active-class="text-indigo-600 font-medium"
          >
            Status
          </RouterLink>
          <RouterLink
            to="/weather"
            class="text-gray-500 hover:text-indigo-600"
            active-class="text-indigo-600 font-medium"
          >
            Weather
          </RouterLink>
          <span class="text-sm text-gray-500 hidden sm:block">Ditt (u)profesjonelle motivasjonsverktøy</span>
        </nav>
      </div>
    </header>
    <main class="container mx-auto px-4 py-8 max-w-6xl">
      <RouterView />
    </main>
  </div>
</template>
