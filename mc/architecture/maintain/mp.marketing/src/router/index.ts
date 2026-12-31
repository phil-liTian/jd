import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import sample from './modules/sample'
import market from './modules/market'

export const routes: Array<RouteRecordRaw> = [...sample, ...market, { path: '/404', redirect: '/a/market/404' }]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
