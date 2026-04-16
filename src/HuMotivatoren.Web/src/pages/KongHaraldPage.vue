<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { motivate, type MotivationResponse } from '../api/client'
import WeatherWidget from '../components/WeatherWidget.vue'
import { usePersonaSound } from '../composables/usePersonaSound'

usePersonaSound('/sounds/norwegian-king.mp3')

const router = useRouter()
const task = ref('')
const loading = ref(false)
const error = ref<string | null>(null)
const result = ref<MotivationResponse | null>(null)
const submittedTask = ref('')

const kingImages: string[] = [
  '/images/kong-harald/kong_harald.avif',
]

const randomImage = ref('')

function pickRandomImage() {
  if (kingImages.length > 0) {
    randomImage.value = kingImages[Math.floor(Math.random() * kingImages.length)]
  }
}

async function submit() {
  if (!task.value.trim()) return
  loading.value = true
  error.value = null
  submittedTask.value = task.value
  pickRandomImage()
  try {
    result.value = await motivate({ task: task.value, persona: 'norwegian-king' })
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
  randomImage.value = ''
}
</script>

<template>
  <!-- Deep Norwegian red base fading to dark navy -->
  <div class="min-h-[80vh] rounded-xl overflow-hidden relative font-serif" style="background: linear-gradient(160deg, #1a0008 0%, #2a0010 30%, #001433 70%, #001a40 100%);">

    <!-- Subtle Norwegian-flag-inspired red stripe on the left (offset cross vertical bar) -->
    <div class="absolute inset-0 pointer-events-none overflow-hidden" style="opacity: 0.07;">
      <div class="absolute inset-0" style="background: linear-gradient(to right, transparent 22%, #EF2B2D 22%, #EF2B2D 27%, transparent 27%);"></div>
    </div>

    <!-- Royal header -->
    <div class="relative border-b px-6 py-5 flex items-center gap-4" style="background: rgba(0,0,0,0.5); border-color: rgba(255,215,0,0.3);">

      <!-- Proper Norwegian flag SVG -->
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 22 16" class="flex-shrink-0 w-12 h-9 rounded shadow-lg border" style="border-color: rgba(255,215,0,0.4);">
        <rect width="22" height="16" fill="#EF2B2D"/>
        <!-- White cross -->
        <rect x="6" y="0" width="4" height="16" fill="white"/>
        <rect x="0" y="6" width="22" height="4" fill="white"/>
        <!-- Blue cross -->
        <rect x="7" y="0" width="2" height="16" fill="#002868"/>
        <rect x="0" y="7" width="22" height="2" fill="#002868"/>
      </svg>

      <div class="flex-1">
        <div class="flex items-center gap-2">
          <span class="text-3xl">👑</span>
          <h2 class="text-2xl font-black tracking-widest uppercase" style="font-family: Georgia, serif; color: #FFD700;">
            Kong Harald Modus
          </h2>
          <span class="text-3xl">👑</span>
        </div>
        <p class="text-xs tracking-wider italic mt-0.5" style="color: #EF2B2D;">
          «Alt er mulig med kongens velsignelse» — Kongeriket Norge 🇳🇴
        </p>
      </div>

      <button
        type="button"
        @click="router.push('/')"
        class="flex-shrink-0 text-sm italic transition-colors"
        style="color: rgba(255,215,0,0.5);"
        onmouseover="this.style.color='#FFD700'"
        onmouseout="this.style.color='rgba(255,215,0,0.5)'"
      >
        ← Tilbake til folket
      </button>
    </div>

    <div class="relative p-6 space-y-6">

      <!-- Weather widget -->
      <div class="max-w-2xl mx-auto">
        <WeatherWidget
          persona="norwegian-king"
          theme-class="border-yellow-500/30 bg-black/40 text-yellow-100 font-serif"
        />
      </div>

      <!-- Input view -->
      <div v-if="!result" class="space-y-6 max-w-2xl mx-auto">

        <!-- Royal decree intro -->
        <div class="rounded-xl p-5 text-center space-y-2 relative" style="background: rgba(0,0,0,0.4); border: 1px solid rgba(255,215,0,0.25);">
          <div class="absolute -top-3 left-1/2 -translate-x-1/2 px-3" style="background: #001a40;">
            <span class="text-xs uppercase tracking-widest font-bold" style="color: #FFD700;">Kongelig kunngjøring</span>
          </div>
          <p class="text-sm italic leading-relaxed" style="color: #e0d0a0;">
            "Vi, Harald V, Rex Norvegiae, gir herved vår kongelige velsignelse til ditt foretak.
            Fortell oss hva du søker motivasjon for, og vi skal svare med visdom og verdighet."
          </p>
          <p class="text-xs" style="color: #EF2B2D;">— Hans Majestet Kong Harald V</p>
        </div>

        <!-- Task input -->
        <div class="space-y-3">
          <label class="block font-bold text-lg tracking-wide" style="color: #FFD700; font-variant: small-caps;">
            👑 Din Kongelige Henvendelse
          </label>
          <textarea
            v-model="task"
            placeholder="Hva trenger du kongens motivasjon for? Skriv her, undersått..."
            maxlength="200"
            rows="4"
            class="w-full rounded-lg px-4 py-3 resize-none focus:outline-none text-sm"
            style="background: rgba(0,0,0,0.5); border: 2px solid rgba(255,215,0,0.3); color: #e0d0a0; placeholder-color: #444;"
            onfocus="this.style.borderColor='#FFD700'"
            onblur="this.style.borderColor='rgba(255,215,0,0.3)'"
          />
          <div class="flex justify-between text-xs">
            <span class="italic" style="color: #EF2B2D;">Kongen lytter...</span>
            <span class="font-mono" style="color: rgba(255,215,0,0.4);">{{ task.length }}/200</span>
          </div>
        </div>

        <p v-if="error" class="text-red-400 italic">⚠ Kongelig feil: {{ error }}</p>

        <!-- Submit button -->
        <div class="flex justify-center">
          <button
            type="button"
            :disabled="loading || !task.trim()"
            @click="submit"
            class="group relative disabled:opacity-40 disabled:cursor-not-allowed"
          >
            <div class="absolute inset-0 rounded-xl blur-lg opacity-60 group-hover:opacity-90 transition-opacity" style="background: #FFD700;"></div>
            <div class="relative font-black text-lg px-10 py-4 rounded-xl tracking-wider transition-all transform group-hover:scale-105 shadow-lg"
              style="background: linear-gradient(135deg, #B8860B, #FFD700, #B8860B); color: #001a40; font-variant: small-caps; border: 1px solid #FFD700;">
              <span v-if="loading" class="flex items-center gap-2">
                <span class="animate-spin inline-block">👑</span> Kongen tenker...
              </span>
              <span v-else class="flex items-center gap-2">
                👑 Søk Kongelig Råd
              </span>
            </div>
          </button>
        </div>
      </div>

      <!-- Result view -->
      <div v-else class="space-y-5 max-w-3xl mx-auto">

        <!-- Decree header -->
        <div class="flex items-center gap-3 text-sm italic pb-3" style="border-bottom: 1px solid rgba(255,215,0,0.2); color: rgba(255,215,0,0.5);">
          <span>👑</span>
          <span>Kongelig respons på: "{{ submittedTask }}"</span>
          <span>👑</span>
        </div>

        <!-- King image -->
        <div v-if="randomImage" class="flex justify-center">
          <div class="relative">
            <div class="absolute inset-0 rounded-xl blur-xl opacity-30" style="background: #FFD700;"></div>
            <img
              :src="randomImage"
              alt="Kong Harald"
              class="relative rounded-xl max-h-64 object-cover shadow-2xl"
              style="border: 2px solid #FFD700;"
            />
            <div class="absolute bottom-2 right-2 text-xs font-bold px-2 py-1 rounded tracking-wider italic" style="background: rgba(0,0,0,0.75); color: #FFD700;">
              👑 Kong Harald V
            </div>
          </div>
        </div>

        <!-- Widget 1: Kongelig Proklamasjon -->
        <div class="rounded-xl overflow-hidden" style="background: rgba(0,0,0,0.5); border: 2px solid #FFD700;">
          <div class="px-5 py-3 flex items-center justify-between" style="background: linear-gradient(90deg, #001a40, #002868, #001a40); border-bottom: 1px solid rgba(255,215,0,0.4);">
            <div class="flex items-center gap-2">
              <span>📜</span>
              <span class="font-bold uppercase tracking-widest text-sm" style="color: #FFD700;">Kongelig Proklamasjon</span>
            </div>
            <!-- Mini Norwegian flag in header -->
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 22 16" class="w-8 h-5 rounded" style="opacity:0.8;">
              <rect width="22" height="16" fill="#EF2B2D"/>
              <rect x="6" y="0" width="4" height="16" fill="white"/>
              <rect x="0" y="6" width="22" height="4" fill="white"/>
              <rect x="7" y="0" width="2" height="16" fill="#002868"/>
              <rect x="0" y="7" width="22" height="2" fill="#002868"/>
            </svg>
          </div>
          <div class="p-6 text-center space-y-4">
            <div class="text-5xl">👑</div>
            <p class="text-2xl font-black leading-snug italic" style="font-family: Georgia, serif; color: #FFD700;">
              "{{ result.headline }}"
            </p>
            <div class="flex items-center gap-4">
              <div class="flex-1 h-px" style="background: linear-gradient(to right, transparent, #EF2B2D, transparent);"></div>
              <span class="text-xs" style="color: #FFD700;">✦</span>
              <div class="flex-1 h-px" style="background: linear-gradient(to right, transparent, #EF2B2D, transparent);"></div>
            </div>
            <p class="leading-relaxed italic text-sm max-w-xl mx-auto" style="color: #e0d0a0;">
              {{ result.pep }}
            </p>
          </div>
        </div>

        <!-- Widget 2: Kongelig Arkiv — facts -->
        <div class="rounded-xl overflow-hidden" style="background: rgba(0,0,0,0.4); border: 1px solid #002868;">
          <div class="px-5 py-3 flex items-center justify-between" style="background: linear-gradient(90deg, #EF2B2D22, #002868, #EF2B2D22); border-bottom: 1px solid #002868;">
            <div class="flex items-center gap-2">
              <span>📚</span>
              <span class="font-bold uppercase tracking-widest text-sm" style="color: #FFD700;">Kongelig Arkiv — Visdomsperler</span>
            </div>
            <span class="text-xs px-2 py-0.5 rounded font-mono" style="background: #002868; color: #FFD700; border: 1px solid rgba(255,215,0,0.3);">{{ result.facts.length }} fakta</span>
          </div>
          <div>
            <div
              v-for="(fact, i) in result.facts"
              :key="i"
              class="flex items-start gap-4 px-5 py-4 transition-colors"
              style="border-bottom: 1px solid rgba(0,40,104,0.5);"
            >
              <span class="flex-shrink-0 mt-0.5 font-bold" style="color: #EF2B2D;">✦</span>
              <p class="text-sm leading-relaxed italic" style="color: #e0d0a0;">{{ fact }}</p>
            </div>
          </div>
        </div>

        <!-- Widget 3: Hoffets Anbefalinger — suggestions as list -->
        <div class="rounded-xl overflow-hidden" style="background: rgba(0,0,0,0.4); border: 1px solid rgba(239,43,45,0.5);">
          <div class="px-5 py-3 flex items-center justify-between" style="background: linear-gradient(90deg, #EF2B2D33, #001a40, #EF2B2D33); border-bottom: 1px solid rgba(239,43,45,0.4);">
            <div class="flex items-center gap-2">
              <span>🏰</span>
              <span class="font-bold uppercase tracking-widest text-sm" style="color: #FFD700;">Hoffets Anbefalinger</span>
            </div>
            <span class="text-xs italic" style="color: rgba(239,43,45,0.8);">Fra Slottet 🇳🇴</span>
          </div>
          <div>
            <div
              v-for="(suggestion, i) in result.suggestions"
              :key="i"
              class="flex items-start gap-4 px-5 py-4 transition-colors hover:bg-white/5"
              style="border-bottom: 1px solid rgba(239,43,45,0.15);"
            >
              <div class="flex-shrink-0 w-7 h-7 rounded-full flex items-center justify-center font-black text-xs"
                style="background: linear-gradient(135deg, #EF2B2D, #002868); color: #FFD700;">
                {{ i + 1 }}
              </div>
              <p class="text-sm leading-relaxed italic" style="color: #e0d0a0;">{{ suggestion }}</p>
            </div>
          </div>
        </div>

        <!-- Norwegian sign-off -->
        <div class="text-center py-2 space-y-1">
          <p class="text-xs italic" style="color: rgba(255,215,0,0.5);">«Kongen befaler, folket handler.»</p>
          <div class="flex items-center justify-center gap-2 text-xs" style="color: rgba(239,43,45,0.6);">
            <span>🇳🇴</span>
            <span>Kong Harald V — Kongehuset.no</span>
            <span>🇳🇴</span>
          </div>
        </div>

        <!-- Reset button -->
        <div class="flex justify-center pt-2">
          <button
            type="button"
            @click="reset"
            class="group relative"
          >
            <div class="absolute inset-0 rounded-lg blur-sm opacity-50 group-hover:opacity-80 transition-opacity" style="background: #FFD700;"></div>
            <div class="relative font-bold px-8 py-3 rounded-lg tracking-wider transition-all transform group-hover:scale-105 flex items-center gap-2 italic"
              style="background: linear-gradient(135deg, #B8860B, #FFD700, #B8860B); color: #001a40; border: 1px solid #FFD700;">
              👑 Ny Kongelig Henvendelse
            </div>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
