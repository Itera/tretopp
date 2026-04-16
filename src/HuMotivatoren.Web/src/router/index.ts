import { createRouter, createWebHistory } from 'vue-router'
import HomePage from '../pages/HomePage.vue'
import DevQaPage from '../pages/DevQaPage.vue'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { path: '/', name: 'home', component: HomePage },
    { path: '/dev-qa', name: 'dev-qa', component: DevQaPage },
  ],
})

export default router
