import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import operrouter from './models/operrouter'
import supportrouter from './models/supportrouter'
import mobilerouter from './models/mobile'

export const constantRoutes: Array<RouteRecordRaw> = [
  {
    path: '/a/mdocs/',
    redirect: '/a/mdocs/Oper/doclist',
  },
  ...operrouter,
  {
    path: '/a/mdocs/docDetail',
    component: () => import('@/views/Oper/Doc/DocDetail/index.vue'),
    meta: { name: 'docDetail' },
  },
  ...supportrouter,
  ...mobilerouter,
  {
    path: '/a/mdocs/404',
    component: () => import('@/views/error-page/404.vue'),
  },
]


export const routes = !(window as any).__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item: any) {
  if (item.path) {
    item.path = item.path.replace('/a/mdocs/', '/a/basic/mdocs/')
    // transBaseUrl(item.path, 'mdocs') 
    if ( item.redirect ) {
      item.redirect = item.redirect.replace('/a/mdocs/', '/a/basic/mdocs/')
    }
    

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
