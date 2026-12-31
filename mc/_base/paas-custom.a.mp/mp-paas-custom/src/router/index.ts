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



export default router;