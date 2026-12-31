/*
 * @Descripttion:
 * @Author: yangbinbin
 * @Date: 2021-02-20 11:43:46
 * @LastEditors: yangbinbin
 * @LastEditTime: 2024-03-27 16:16:13
 */
import Vue from "vue"
import VueRouter from "vue-router"

const originalPush = VueRouter.prototype.push
VueRouter.prototype.push = function push(location) {
  return originalPush.call(this, location).catch(err => err)
}

Vue.use(VueRouter)

/* Layout */
import auth from "./modules/auth"

// 应用市场 移动端端
import appstore from "./modules/appstore"

//广告系统
import advertisement from "./modules/advertisement"

//猫管家后台
import adminmall from "./modules/adminmall"

// 消费助手客服工作台
import assistant from "./modules/assistant"
//yod后台页面-智齿
import yos from "./modules/yos"

// AI小票
import bill from './modules/bill'

export const constantRoutes = [
  {
    path: "/m/404",
    component: () => import("@/views/404"),
    // hidden: true,
  },
  ...auth,
  ...appstore,
  ...advertisement,
  ...adminmall,
  ...assistant,
  ...yos,
  ...bill,
  // 404 page must be placed at the end !!!
  { path: "*", redirect: "/m/404", hidden: true },
]

export const asyncRoutes = [
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/404', hidden: true },
]

const createRouter = () =>
  new VueRouter({
    mode: "history", // require service support
    scrollBehavior(to, from, savedPosition) {
      if (savedPosition) {
        return savedPosition
      } else {
        if (from.meta.keepAlive) {
          from.meta.savedPosition = document.body.scrollTop
        }
        return { x: 0, y: to.meta.savedPosition || 0 }
      }
    },
    routes: constantRoutes,
  })

const router = createRouter()

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter() {
  const newRouter = createRouter()
  router.matcher = newRouter.matcher // reset router
}

export default router
