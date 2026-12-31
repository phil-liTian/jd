import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import invoicecenter from './modules/invoicecenter'
import basicdataconfig from './modules/basicdataconfig'

export const routes: Array<RouteRecordRaw> = [...invoicecenter,...basicdataconfig]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
