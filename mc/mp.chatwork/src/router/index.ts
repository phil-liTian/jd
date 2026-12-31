/*
 * @Author: phil
 * @Date: 2025-05-23 09:47:56
 */
import { createRouter, createWebHistory, type RouteRecordRaw } from 'vue-router'

const modules = import.meta.glob('./modules/**/*.ts', { eager: true })

const routeModuleList: RouteRecordRaw[] = []

Object.values(modules).forEach((module) => {
  const mod = (module as { default?: unknown }).default || {}
  const modList = Array.isArray(mod) ? [...mod] : [mod]
  routeModuleList.push(...modList)
})

export const routes: Array<RouteRecordRaw> = routeModuleList

const router = createRouter({
  history: createWebHistory(),
  routes,
})

export default router
