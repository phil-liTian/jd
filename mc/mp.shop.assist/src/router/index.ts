/*
 * @Author: phil
 * @Date: 2025-07-16 14:28:07
 */
import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';

const modules: any = import.meta.globEager('./modules/**/*.ts');

const routeModuleList: any[] = [];

Object.keys(modules).forEach((key) => {
  const mod = modules[key].default || {};
  const modList = Array.isArray(mod) ? [...mod] : [mod];
  routeModuleList.push(...modList);
});

export const routes: Array<RouteRecordRaw> = [...routeModuleList]

const router = createRouter({
  history: createWebHistory(),
  routes
});

router.afterEach((to) => {
  // 通知基座子应用路由已更新
  if( window.isAssistantFrame ) return

  ;(window as any).eventCenterForAssist?.dispatch({
    type: 'updateRoute',
    data: {
      path: to.fullPath,
    },
  })
})

export default router;