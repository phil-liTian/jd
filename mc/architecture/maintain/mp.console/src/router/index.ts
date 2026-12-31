import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import children from './modules/children'

export const routes: Array<RouteRecordRaw> = [...children, { path: '/404', redirect: '/a/market/404' }]

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/a/console',
      component: () => import('@/views/workbench.vue'),
      meta: {
        title: '工作台',
      },
    },
    ...routes,
  ],
})

export default router
