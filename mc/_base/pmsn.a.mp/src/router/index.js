import Vue from 'vue'
import VueRouter from 'vue-router'

const originalPush = VueRouter.prototype.push
VueRouter.prototype.push = function push (location) {
  return originalPush.call(this, location).catch((err) => err)
}

Vue.use(VueRouter)

/* Layout */
import Layout from '@/layout'

import auth from './modules/auth'
import account from './modules/account'
import thirdUser from './modules/thirdUser'
import role from './modules/role'
import permission from './modules/permission'
import authconfig from './modules/authconfig'
import loginlog from './modules/loginlog'
import organization from './modules/organization'
import menu from './modules/menu'
import rediret from './modules/rediret'
import syspermission from './modules/syspermission'
import project from './modules/project'
import organizationV2 from './modules/organizationV2'
export const constantRoutes = [
  ...auth,
  ...account,
  ...thirdUser,
  ...role,
  ...permission,
  ...authconfig,
  ...loginlog,
  ...organization,
  ...organizationV2,
  ...menu,
  ...syspermission,
  ...rediret,
  ...project,
  {
    path: '/auth/index',
    component: () => import('@/views/auth/index'),
  },
  { path: '/', redirect: '/account/info', hidden: true },
  { path: '*', redirect: '/404', hidden: true },
  {
    path: '/404',
    component: Layout,
    redirect: '/404/index',
    children: [
      {
        path: 'index',
        component: () => import('@/views/404'),
        meta: { title: '用户管理', icon: 'list', PermissionName: '--' },
      },
    ],
    hidden: true,
  },

]

export const asyncRoutes = [
  // 404 page must be placed at the end !!!
  // { path: '*', redirect: '/404', hidden: true },
]

const createRouter = () =>
  new VueRouter({
    mode: 'history', // require service support
    scrollBehavior: () => ({ y: 0 }),
    routes: constantRoutes,
    base: '/a/pmsn/',
  })

const router = createRouter()

// Detail see: https://github.com/vuejs/vue-router/issues/1234#issuecomment-357941465
export function resetRouter () {
  const newRouter = createRouter()
  router.matcher = newRouter.matcher // reset router
}

export default router
