import Vue from 'vue'
import VueRouter from 'vue-router'

const originalPush = VueRouter.prototype.push
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err)
}

Vue.use(VueRouter)

import cougethub from './modules/cougethub'

export const constantRoutes = [
  ...cougethub,
  {
    path: '/a/cougethub/404',
    component: () => import('@/views/404'),
    // hidden: true,
  },
  // { path: '*', redirect: '/a/cougethub/404', hidden: true },
]

export const asyncRoutes = [
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/404', hidden: true },
]

export const routes = !window.__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/cougethub', '/a/basic/cougethub')
  }
  if (item.children) {
    item.children.map(traverseRoutes)
  }
  return item
}

const createRouter = () =>
  new VueRouter({
    mode: 'history', // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: routes,
  })

const router = createRouter()

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter()
  router.matcher = newRouter.matcher // reset router
}

export default router
