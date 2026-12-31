import { createRouter, createWebHistory } from 'vue-router'

const routes = [
  {
    path: '/',
    name: 'Home',
    component: () => import('../views/Home.vue'),
  },
  {
    path: '/base',
    name: 'Base',
    component: () => import('../views/Base.vue'),
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
