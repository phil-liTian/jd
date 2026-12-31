import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import sample from './modules/sample'
import market from './modules/market'
import configure from './modules/configure'
import projectpage from './modules/project'
import shoppage from './modules/shop'
import group from './modules/group'
import datalist from './modules/datalist'
import Layout from '@/layout/index.vue'

export const routes: Array<RouteRecordRaw> = [
  ...sample, 
  ...market, 
  ...configure, 
  ...projectpage,
  ...shoppage, 
  ...group, 
  ...datalist, 
  {
    path: '/workbench',
    name: 'Workbench',
    component: () => import('@/views/workbench/index.vue'),
    meta: { title: '工作台' }
  },
  { path: '/404', redirect: '/a/market/404' }
]

const router = createRouter({
  history: createWebHistory('/a/console/org'),
  routes,
})

export default router
