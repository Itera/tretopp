import { createRouter, createWebHistory } from 'vue-router'
import HomePage from '../pages/HomePage.vue'
import DevQaPage from '../pages/DevQaPage.vue'
import StatusPage from '../pages/StatusPage.vue'
import ChuckNorrisPage from '../pages/ChuckNorrisPage.vue'
import KongHaraldPage from '../pages/KongHaraldPage.vue'
import WeatherPage from '../pages/WeatherPage.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: HomePage },
    { path: '/dev-qa', name: 'dev-qa', component: DevQaPage },
    { path: '/chuck-norris', name: 'chuck-norris', component: ChuckNorrisPage },
    { path: '/kong-harald', name: 'kong-harald', component: KongHaraldPage },
    { path: '/status', name: 'status', component: StatusPage },
    { path: '/weather', name: 'weather', component: WeatherPage },
  ],
})

export default router
