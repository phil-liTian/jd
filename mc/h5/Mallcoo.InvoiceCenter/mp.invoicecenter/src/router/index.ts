import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import invoicecenter from './modules/invoicecenter'
import basicdataconfig from './modules/basicdataconfig'

export const constantRoutes: Array<RouteRecordRaw> = [...invoicecenter,...basicdataconfig]

export const routes = !(window as any).__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/invoicecenter', '/a/basic/invoicecenter')
  }
  if (item.children) {
    item.children.map(traverseRoutes)
  }
  return item
}


const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
