import Vue from 'vue'
import VueRouter from 'vue-router'

const originalPush = VueRouter.prototype.push
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err)
}

Vue.use(VueRouter)

/* Layout */
import Layout from '@/layout'
import game from './modules/game'
import demo from './modules/demo'
import auth from './modules/auth'
import operator from './modules/operator'
import store from './modules/store'
import operationcenter from './modules/operationcenter'
import lottery from './modules/lottery'
import fortune from './modules/fortune'
import lipstick from './modules/lipstick'
import smash from './modules/smash'
import twist from './modules/twist'
import rotary from './modules/rotary'
import xbox from './modules/xbox'
import shake from './modules/shake'
import scratch from './modules/scratch'
import scroll from './modules/scroll'
import mission from './modules/mission'
import command from './modules/command'
import guess from './modules/guess'
import chanceoperate from './modules/chanceoperate'
import chancechannel from './modules/chancechannel'
import chancegiveorder from './modules/chancegiveorder'
import globalconfig from './modules/globalconfig'
import ims from './modules/ims'

export const constantRoutes = [
  {
    path: '/a/fun/404',
    component: () => import('@/views/404'),
    // hidden: true,
  },
  ...auth,
  game,
  ...demo,
  ...operator,
  {
    path: '/a/fun',
    component: Layout,
    redirect: '/a/fun/dashboard',
    children: [
      {
        path: 'dashboard',
        component: () => import('@/views/home/index.vue'),
        name: 'Dashboard',
        meta: { title: 'Dashboard', icon: 'dashboard', affix: true },
      },
    ],
  },
  ...store,
  operationcenter,
  lottery,
  fortune,
  lipstick,
  smash,
  twist,
  rotary,
  xbox,
  shake,
  scratch,
  scroll,
  mission,
  command,
  guess,
  chanceoperate,
  chancechannel,
  chancegiveorder,
  globalconfig,
  ims,
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/a/fun/404', hidden: true },
]

export const asyncRoutes = [
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/404', hidden: true },
]

export const routes = !window.__POWERED_BY_QIANKUN__ ? constantRoutes : constantRoutes.map(traverseRoutes)

function traverseRoutes(item) {
  if (item.path) {
    item.path = item.path.replace('/a/fun/', '/a/basic/fun/')
    if ( item.redirect ) {
      item.redirect = item.redirect.replace('/a/fun/', '/a/basic/fun/')
    }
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
    routes,
  })

const router = createRouter()

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter()
  router.matcher = newRouter.matcher // reset router
}

export default router
