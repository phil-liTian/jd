import { createRouter, createWebHistory } from 'vue-router'
import { routes } from 'vue-router/auto-routes'
import { useUserStore } from '@/store/modules/user'
import { ElMessage } from 'element-plus'

const customRoutes = [
  {
    path: '/403',
    name: 'Forbidden',
    component: () => import('@/pages/403.vue'),
    meta: { title: '无权限访问', hidden: true, requiresAuth: false },
  },
]

const router = createRouter({
  history: createWebHistory('/a/demo/'),
  routes: [...routes, ...customRoutes],
})

const whiteList = ['/login', '/register', '/403']

router.beforeEach(async (to, _from, next) => {
  const userStore = useUserStore()
  const hasToken = !!userStore.token

  if (whiteList.includes(to.path)) {
    if (hasToken && to.path === '/login') {
      next('/')
    } else {
      next()
    }
    return
  }

  if (!hasToken) {
    next(`/login?redirect=${to.path}`)
    return
  }

  if (!userStore.userInfo) {
    try {
      await userStore.fetchUserInfo()
      next({ ...to, replace: true })
    } catch {
      userStore.logout()
      next(`/login?redirect=${to.path}`)
    }
    return
  }

  const requiredPermission = to.meta?.permission as string | undefined
  if (requiredPermission && !userStore.hasPermission(requiredPermission)) {
    ElMessage.warning('无权访问该页面')
    next('/403')
    return
  }

  next()
})

export default router
