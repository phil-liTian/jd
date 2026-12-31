import { createRouter, createWebHistory } from 'vue-router'
import children from './modules/children'

export const routes = [...children]

const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    ...children,
  ]
})

export default router
