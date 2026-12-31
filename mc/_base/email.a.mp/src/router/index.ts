import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import sample from './modules/sample'
import email from './modules/email'
import cdp from './modules/cdp'

export const constantRoutes: Array<RouteRecordRaw> = [...sample, ...email, ...cdp, { path: '/404', redirect: '/a/email/404' }]

export const routes = !window.__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/email', '/a/basic/email')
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
