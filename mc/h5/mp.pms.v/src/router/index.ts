import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import demo from './modules/demo'
import applys from './modules/applys'
import order from './modules/order'
import product from './modules/product'
import productMaint from './modules/productMaint'
import survey from './modules/survey'
import projectboard from './modules/projectboard'
import aigc from './modules/aigc'
import intercept from './modules/intercept'
import visit from './modules/visit'
import recharge from './modules/recharge'
import customer from './modules/customer'

export const routes: Array<RouteRecordRaw> = [
  ...demo,
  ...applys,
  ...order,
  ...product,
  ...productMaint,
  ...survey,
  ...projectboard,
  ...aigc,
  ...intercept,
  ...visit,
  ...recharge,
  ...customer,
]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
