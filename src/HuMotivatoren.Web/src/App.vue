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
        <div class="flex items-center space-x-3">
          <img src="/logo.svg" alt="Tretopp logo" class="w-8 h-8" />
          <div class="flex flex-col leading-tight">
            <h1 class="text-2xl font-bold bg-gradient-to-r from-indigo-600 to-purple-600 bg-clip-text text-transparent">
              Tretopp
            </h1>
            <span class="text-xs text-gray-400 hidden sm:block">Din daglige gnist</span>
          </div>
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
        </nav>
      </div>
    </header>
    <main class="container mx-auto px-4 py-8 max-w-6xl">
      <RouterView />
    </main>
  </div>
</template>
