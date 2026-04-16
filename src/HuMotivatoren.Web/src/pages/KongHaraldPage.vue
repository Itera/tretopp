<script setup lang="ts">
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { motivate, type MotivationResponse } from '../api/client'
import WeatherWidget from '../components/WeatherWidget.vue'
import { usePersonaSounds } from '../composables/usePersonaSounds'

const { playAnswer } = usePersonaSounds('/sounds/norwegian-king-entry.mp3', '/sounds/norwegian-king-answer.mp3')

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
  randomImage.value = ''
}
</script>

<template>
  <!-- Royal blue & gold palace theme -->
  <div class="min-h-[80vh] rounded-xl overflow-hidden relative font-serif"
    style="background: linear-gradient(180deg, #0a1628 0%, #0d1f3c 40%, #0a1628 100%);">

    <!-- Gold shimmer top border -->
    <div class="absolute top-0 left-0 right-0 h-1" style="background: linear-gradient(90deg, transparent, #FFD700, #B8860B, #FFD700, transparent);"></div>
    <div class="absolute bottom-0 left-0 right-0 h-1" style="background: linear-gradient(90deg, transparent, #FFD700, #B8860B, #FFD700, transparent);"></div>

    <!-- LEFT architectural column (SVG) -->
    <div class="absolute left-0 top-0 bottom-0 w-14 pointer-events-none select-none flex flex-col items-center" style="opacity: 0.55;">
      <svg viewBox="0 0 56 600" preserveAspectRatio="none" xmlns="http://www.w3.org/2000/svg" class="w-full h-full">
        <!-- Capital (top) -->
        <rect x="4" y="0" width="48" height="8" rx="2" fill="#B8860B"/>
        <rect x="8" y="8" width="40" height="4" rx="1" fill="#FFD700"/>
        <rect x="12" y="12" width="32" height="6" rx="1" fill="#B8860B"/>
        <!-- Shaft flutes -->
        <rect x="18" y="18" width="4" height="540" rx="2" fill="#D4AF37"/>
        <rect x="26" y="18" width="4" height="540" rx="2" fill="#FFD700"/>
        <rect x="34" y="18" width="4" height="540" rx="2" fill="#D4AF37"/>
        <!-- Subtle column body -->
        <rect x="14" y="18" width="28" height="540" rx="0" fill="#C9A83080" />
        <!-- Base -->
        <rect x="12" y="558" width="32" height="6" rx="1" fill="#B8860B"/>
        <rect x="8" y="564" width="40" height="4" rx="1" fill="#FFD700"/>
        <rect x="4" y="568" width="48" height="8" rx="2" fill="#B8860B"/>
        <!-- Decorative rings on shaft -->
        <rect x="14" y="200" width="28" height="3" rx="1" fill="#FFD700" opacity="0.6"/>
        <rect x="14" y="380" width="28" height="3" rx="1" fill="#FFD700" opacity="0.6"/>
      </svg>
    </div>

    <!-- RIGHT architectural column (SVG, mirrored) -->
    <div class="absolute right-0 top-0 bottom-0 w-14 pointer-events-none select-none flex flex-col items-center" style="opacity: 0.55;">
      <svg viewBox="0 0 56 600" preserveAspectRatio="none" xmlns="http://www.w3.org/2000/svg" class="w-full h-full">
        <rect x="4" y="0" width="48" height="8" rx="2" fill="#B8860B"/>
        <rect x="8" y="8" width="40" height="4" rx="1" fill="#FFD700"/>
        <rect x="12" y="12" width="32" height="6" rx="1" fill="#B8860B"/>
        <rect x="18" y="18" width="4" height="540" rx="2" fill="#D4AF37"/>
        <rect x="26" y="18" width="4" height="540" rx="2" fill="#FFD700"/>
        <rect x="34" y="18" width="4" height="540" rx="2" fill="#D4AF37"/>
        <rect x="14" y="18" width="28" height="540" rx="0" fill="#C9A83080" />
        <rect x="12" y="558" width="32" height="6" rx="1" fill="#B8860B"/>
        <rect x="8" y="564" width="40" height="4" rx="1" fill="#FFD700"/>
        <rect x="4" y="568" width="48" height="8" rx="2" fill="#B8860B"/>
        <rect x="14" y="200" width="28" height="3" rx="1" fill="#FFD700" opacity="0.6"/>
        <rect x="14" y="380" width="28" height="3" rx="1" fill="#FFD700" opacity="0.6"/>
      </svg>
    </div>

    <!-- Royal header -->
    <div class="relative border-b px-16 py-5 flex items-center gap-4"
      style="background: linear-gradient(180deg, rgba(0,0,0,0.6) 0%, rgba(10,22,40,0.9) 100%); border-color: rgba(212,175,55,0.4);">

      <!-- Norwegian flag -->
      <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 22 16" class="flex-shrink-0 w-12 h-9 rounded shadow-lg" style="border: 1px solid rgba(212,175,55,0.5);">
        <rect width="22" height="16" fill="#EF2B2D"/>
        <rect x="6" y="0" width="4" height="16" fill="white"/>
        <rect x="0" y="6" width="22" height="4" fill="white"/>
        <rect x="7" y="0" width="2" height="16" fill="#002868"/>
        <rect x="0" y="7" width="22" height="2" fill="#002868"/>
      </svg>

      <div class="flex-1 text-center">
        <div class="flex items-center justify-center gap-3">
          <span class="text-3xl">👑</span>
          <h2 class="text-2xl font-black tracking-widest uppercase" style="font-family: Georgia, serif; color: #FFD700; text-shadow: 0 0 20px rgba(255,215,0,0.4);">
            Kong Harald Modus
          </h2>
          <span class="text-3xl">👑</span>
        </div>
        <p class="text-xs tracking-wider italic mt-1" style="color: #D4AF37;">
          «Alt er mulig med kongens velsignelse» — Kongeriket Norge 🇳🇴
        </p>
      </div>

      <button type="button" @click="router.push('/')"
        class="flex-shrink-0 text-sm italic transition-colors hover:opacity-100"
        style="color: rgba(212,175,55,0.5);"
        onmouseover="this.style.color='#FFD700'"
        onmouseout="this.style.color='rgba(212,175,55,0.5)'">
        ← Tilbake
      </button>
    </div>

    <!-- Content (padded for columns) -->
    <div class="relative px-16 py-6 space-y-6">

      <!-- Weather widget -->
      <div class="max-w-2xl mx-auto">
        <WeatherWidget
          persona="norwegian-king"
          theme-class="border-yellow-500/30 bg-black/40 text-yellow-100 font-serif"
        />
      </div>

      <!-- Input view -->
      <div v-if="!result" class="space-y-6 max-w-2xl mx-auto">

        <!-- Royal decree scroll -->
        <div class="rounded-xl p-5 text-center space-y-2 relative"
          style="background: rgba(255,215,0,0.04); border: 1px solid rgba(212,175,55,0.3);">
          <div class="absolute -top-3 left-1/2 -translate-x-1/2 px-4"
            style="background: #0d1f3c;">
            <span class="text-xs uppercase tracking-widest font-bold" style="color: #FFD700;">✦ Kongelig kunngjøring ✦</span>
          </div>
          <p class="text-sm italic leading-relaxed mt-2" style="color: #c8b882;">
            "Vi, Harald V, Rex Norvegiae, gir herved vår kongelige velsignelse til ditt foretak.
            Fortell oss hva du søker motivasjon for, og vi skal svare med visdom og verdighet."
          </p>
          <p class="text-xs" style="color: rgba(212,175,55,0.6);">— Hans Majestet Kong Harald V</p>
        </div>

        <!-- Input -->
        <div class="space-y-3">
          <label class="block font-bold text-lg tracking-wide" style="color: #FFD700; font-variant: small-caps;">
            👑 Din Kongelige Henvendelse
          </label>
          <textarea v-model="task"
            placeholder="Hva trenger du kongens motivasjon for? Skriv her, undersått..."
            maxlength="200" rows="4"
            class="w-full rounded-lg px-4 py-3 resize-none focus:outline-none text-sm transition-colors"
            style="background: rgba(0,0,0,0.4); border: 2px solid rgba(212,175,55,0.3); color: #c8b882;"
            onfocus="this.style.borderColor='#FFD700'"
            onblur="this.style.borderColor='rgba(212,175,55,0.3)'"
          />
          <div class="flex justify-between text-xs">
            <span class="italic" style="color: rgba(212,175,55,0.5);">Kongen lytter...</span>
            <span class="font-mono" style="color: rgba(212,175,55,0.4);">{{ task.length }}/200</span>
          </div>
        </div>

        <p v-if="error" class="text-red-400 italic text-sm">⚠ Kongelig feil: {{ error }}</p>

        <!-- Submit -->
        <div class="flex justify-center">
          <button type="button" :disabled="loading || !task.trim()" @click="submit"
            class="group relative disabled:opacity-40 disabled:cursor-not-allowed">
            <div class="absolute inset-0 rounded-xl blur-lg opacity-50 group-hover:opacity-80 transition-opacity" style="background: #FFD700;"></div>
            <div class="relative font-black text-lg px-10 py-4 rounded-xl tracking-wider transition-all transform group-hover:scale-105 shadow-lg"
              style="background: linear-gradient(135deg, #8B6914, #D4AF37, #FFD700, #D4AF37, #8B6914); color: #0a1628; font-variant: small-caps; border: 1px solid #FFD700;">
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

        <!-- Decree echo -->
        <div class="flex items-center justify-center gap-3 text-sm italic pb-3"
          style="border-bottom: 1px solid rgba(212,175,55,0.2); color: rgba(212,175,55,0.5);">
          <span>👑</span><span>Kongelig respons på: "{{ submittedTask }}"</span><span>👑</span>
        </div>

        <!-- King image — ornate picture frame -->
        <div v-if="randomImage" class="flex justify-center py-2">
          <!-- Outermost frame layer -->
          <div class="relative p-3 rounded" style="background: linear-gradient(135deg, #8B6914, #FFD700, #D4AF37, #8B6914, #FFD700, #8B6914); box-shadow: 0 0 40px rgba(255,215,0,0.25), inset 0 0 10px rgba(0,0,0,0.5);">
            <!-- Inner frame bevel -->
            <div class="relative p-1.5" style="background: #0a1628; border: 2px solid rgba(212,175,55,0.5);">
              <!-- Corner ornaments using pseudo-approach via absolute spans -->
              <img :src="randomImage" alt="Kong Harald"
                class="block max-h-72 object-cover"
                style="min-width: 180px;"
              />
              <!-- Corner decorations -->
              <div class="absolute top-0 left-0 w-6 h-6 flex items-center justify-center" style="color: #FFD700; font-size: 14px; line-height:1;">✦</div>
              <div class="absolute top-0 right-0 w-6 h-6 flex items-center justify-center" style="color: #FFD700; font-size: 14px; line-height:1;">✦</div>
              <div class="absolute bottom-0 left-0 w-6 h-6 flex items-center justify-center" style="color: #FFD700; font-size: 14px; line-height:1;">✦</div>
              <div class="absolute bottom-0 right-0 w-6 h-6 flex items-center justify-center" style="color: #FFD700; font-size: 14px; line-height:1;">✦</div>
            </div>
          </div>
        </div>
        <!-- Name plate below frame -->
        <div v-if="randomImage" class="flex justify-center -mt-2">
          <div class="px-6 py-1.5 text-xs font-bold italic tracking-widest rounded"
            style="background: linear-gradient(90deg, #8B6914, #D4AF37, #8B6914); color: #0a1628;">
            His Majesty Kong Harald V — Rex Norvegiae 🇳🇴
          </div>
        </div>

        <!-- Widget 1: Kongelig Proklamasjon -->
        <div class="rounded-lg overflow-hidden" style="background: rgba(13,31,60,0.8); border: 1px solid rgba(212,175,55,0.4);">
          <div class="px-5 py-3 flex items-center justify-between"
            style="background: linear-gradient(90deg, rgba(212,175,55,0.15), rgba(212,175,55,0.05), rgba(212,175,55,0.15)); border-bottom: 1px solid rgba(212,175,55,0.3);">
            <div class="flex items-center gap-2">
              <span>📜</span>
              <span class="font-bold uppercase tracking-widest text-sm" style="color: #FFD700;">Kongelig Proklamasjon</span>
            </div>
            <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 22 16" class="w-8 h-5 rounded" style="opacity:0.7; border: 1px solid rgba(212,175,55,0.3);">
              <rect width="22" height="16" fill="#EF2B2D"/>
              <rect x="6" y="0" width="4" height="16" fill="white"/>
              <rect x="0" y="6" width="22" height="4" fill="white"/>
              <rect x="7" y="0" width="2" height="16" fill="#002868"/>
              <rect x="0" y="7" width="22" height="2" fill="#002868"/>
            </svg>
          </div>
          <div class="p-6 text-center space-y-4">
            <p class="text-2xl font-black leading-snug italic" style="font-family: Georgia, serif; color: #FFD700;">
              "{{ result.headline }}"
            </p>
            <div class="flex items-center gap-4">
              <div class="flex-1 h-px" style="background: linear-gradient(to right, transparent, rgba(212,175,55,0.6), transparent);"></div>
              <span style="color: #D4AF37;">✦</span>
              <div class="flex-1 h-px" style="background: linear-gradient(to right, transparent, rgba(212,175,55,0.6), transparent);"></div>
            </div>
            <p class="leading-relaxed italic text-sm max-w-xl mx-auto" style="color: #c8b882;">
              {{ result.pep }}
            </p>
          </div>
        </div>

        <!-- Widget 2: Kongelig Arkiv -->
        <div class="rounded-lg overflow-hidden" style="background: rgba(13,31,60,0.8); border: 1px solid rgba(212,175,55,0.4);">
          <div class="px-5 py-3 flex items-center justify-between"
            style="background: linear-gradient(90deg, rgba(212,175,55,0.15), rgba(212,175,55,0.05), rgba(212,175,55,0.15)); border-bottom: 1px solid rgba(212,175,55,0.3);">
            <div class="flex items-center gap-2">
              <span>📚</span>
              <span class="font-bold uppercase tracking-widest text-sm" style="color: #FFD700;">Kongelig Arkiv — Visdomsperler</span>
            </div>
            <span class="text-xs px-2 py-0.5 rounded font-mono"
              style="background: rgba(212,175,55,0.15); color: #D4AF37; border: 1px solid rgba(212,175,55,0.3);">
              {{ result.facts.length }} fakta
            </span>
          </div>
          <div>
            <div v-for="(fact, i) in result.facts" :key="i"
              class="flex items-start gap-4 px-5 py-4 hover:bg-white/5 transition-colors"
              style="border-bottom: 1px solid rgba(212,175,55,0.08);">
              <span class="flex-shrink-0 mt-0.5" style="color: #D4AF37;">✦</span>
              <p class="text-sm leading-relaxed italic" style="color: #c8b882;">{{ fact }}</p>
            </div>
          </div>
        </div>

        <!-- Widget 3: Hoffets Anbefalinger -->
        <div class="rounded-lg overflow-hidden" style="background: rgba(13,31,60,0.8); border: 1px solid rgba(212,175,55,0.4);">
          <div class="px-5 py-3 flex items-center justify-between"
            style="background: linear-gradient(90deg, rgba(212,175,55,0.15), rgba(212,175,55,0.05), rgba(212,175,55,0.15)); border-bottom: 1px solid rgba(212,175,55,0.3);">
            <div class="flex items-center gap-2">
              <span>🏰</span>
              <span class="font-bold uppercase tracking-widest text-sm" style="color: #FFD700;">Hoffets Anbefalinger</span>
            </div>
            <span class="text-xs italic" style="color: rgba(212,175,55,0.6);">Fra Slottet 🇳🇴</span>
          </div>
          <div>
            <div v-for="(suggestion, i) in result.suggestions" :key="i"
              class="flex items-start gap-4 px-5 py-4 hover:bg-white/5 transition-colors"
              style="border-bottom: 1px solid rgba(212,175,55,0.08);">
              <div class="flex-shrink-0 w-7 h-7 rounded-full flex items-center justify-center font-black text-xs flex-shrink-0"
                style="background: linear-gradient(135deg, #8B6914, #FFD700); color: #0a1628;">
                {{ i + 1 }}
              </div>
              <p class="text-sm leading-relaxed italic" style="color: #c8b882;">{{ suggestion }}</p>
            </div>
          </div>
        </div>

        <!-- Sign-off -->
        <div class="text-center py-2 space-y-1">
          <p class="text-xs italic" style="color: rgba(212,175,55,0.4);">«Kongen befaler, folket handler.»</p>
          <div class="flex items-center justify-center gap-2 text-xs" style="color: rgba(212,175,55,0.35);">
            <span>🇳🇴</span><span>Kong Harald V — Kongehuset.no</span><span>🇳🇴</span>
          </div>
        </div>

        <!-- Reset -->
        <div class="flex justify-center pt-2">
          <button type="button" @click="reset" class="group relative">
            <div class="absolute inset-0 rounded-lg blur-sm opacity-40 group-hover:opacity-70 transition-opacity" style="background: #D4AF37;"></div>
            <div class="relative font-bold px-8 py-3 rounded-lg tracking-wider transition-all transform group-hover:scale-105 flex items-center gap-2 italic"
              style="background: linear-gradient(135deg, #8B6914, #D4AF37, #8B6914); color: #0a1628; border: 1px solid rgba(212,175,55,0.7);">
              👑 Ny Kongelig Henvendelse
            </div>
          </button>
        </div>
      </div>
    </div>
  </div>
</template>
