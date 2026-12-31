import { createRouter, createWebHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'

import operrouter from './models/operrouter'
import supportrouter from './models/supportrouter'
import mobilerouter from './models/mobile'

export const routes: Array<RouteRecordRaw> = [
  {
    path: '/a/mdocs/',
    redirect: '/a/mdocs/Oper/doclist',
  },
  ...operrouter,
  {
    path: '/a/mdocs/docDetail',
    component: () => import('@/views/Oper/Doc/DocDetail/index.vue'),
    meta: { name: 'docDetail', isUnLogin: true },
  },
  ...supportrouter,
  ...mobilerouter,
  {
    path: '/a/mdocs/404',
    component: () => import('@/views/error-page/404.vue'),
    meta: { isUnLogin: true },
  },
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
