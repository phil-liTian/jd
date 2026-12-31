import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import sample from './modules/sample'
import market from './modules/market'

export const routes: Array<RouteRecordRaw> = [...sample, ...market, { path: '/404', redirect: '/a/market/404' }].map((item) => {
  if ((window as any).__POWERED_BY_QIANKUN__) {
    return { ...item, path: item.path.replace('/a/marketing', '/a/basic/marketing') }
  }

  return item
})



const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
