import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router'
import Service from './modules/service'
import Sample from './modules/sample'
import Cropper from './modules/cropper'
import Ai from './modules/ai'

const routes: Array<RouteRecordRaw> = [...Service, ...Sample, ...Cropper, ...Ai]

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
