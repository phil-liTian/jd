import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import sample from './modules/sample'
import liteapp from './modules/member'

export const constantRoutes: Array<RouteRecordRaw> = [...sample, ...liteapp, { path: '/404', redirect: '/a/memberright/404' }]

export const routes = !(window as any).__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item: any) {
  if (item.path) {
    item.path = item.path.replace('/a/memberight', '/a/basic/memberight')
    if ( item.redirect ) {
      item.redirect = item.redirect.replace('/a/memberight/', '/a/basic/memberight/')
    }
  }
  if (item.children) {
    item.children.map(traverseRoutes)
  }
  return item
}

console.log('routes', routes);


const router = createRouter({
  history: createWebHistory(),
  routes: routes,
})

export default router
