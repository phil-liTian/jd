/*
 * @Author: phil
 * @Date: 2025-11-13 14:04:55
 */
// import { type RouteRecordRaw } from 'vue-router';

// // 路由配置
// const modules = import.meta.glob('./modules/*.ts', { eager: true });

// const routeModuleList: RouteRecordRaw[] = [];

// Object.keys(modules).forEach(key => {
//   const mod = (modules as Recordable)[key].default || {};
//   const modList = Array.isArray(mod) ? [...mod] : [mod];

//   routeModuleList.push(...modList);
// });

// export const routes = [...routeModuleList];

import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';

const modules: any = import.meta.glob('./modules/**/*.ts', { eager: true });

const routeModuleList: any[] = [];
console.log('routeModuleList', routeModuleList);


Object.keys(modules).forEach(key => {
  const mod = modules[key].default || {};
  const modList = Array.isArray(mod) ? [...mod] : [mod];
  routeModuleList.push(...modList);
});

export const routes: Array<RouteRecordRaw> = [...routeModuleList];

const router = createRouter({
  history: createWebHistory(),
  routes,
});


export default router;
