import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import weixinMpApp from './modules/weixinMpApp'
import weixinMini from './modules/weixinMini'
import weixinConfig from './modules/weixinConfig'
import weixinShareApp from './modules/weixinShareApp'
import weixinPayMpApp from './modules/weixinPayMpApp'
import yunshanfu from './modules/yunshanfu'
import alipay from './modules/alipay'
import douyinMini from './modules/douyinMini'
import meituanApp from './modules/meituanApp'

export const constantRoutes: Array<RouteRecordRaw> = [
  ...weixinMpApp,
  ...weixinMini,
  ...weixinConfig,
  ...weixinShareApp,
  ...weixinPayMpApp,
  ...alipay,
  ...yunshanfu,
  ...douyinMini,
  ...meituanApp,
  { path: '/404', redirect: '/a/market/404' },
]

export const routes = !(window as any).__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item: any) {
  if (item.path) {
    item.path = item.path.replace('/a/opapp', '/a/basic/opapp')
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
