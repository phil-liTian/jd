import { type RouteRecordRaw } from 'vue-router';

// 路由配置
const modules = import.meta.glob('./modules/*.ts', { eager: true });

const routeModuleList: RouteRecordRaw[] = [];

Object.keys(modules).forEach(key => {
  const mod = (modules as Recordable)[key].default || {};
  const modList = Array.isArray(mod) ? [...mod] : [mod];

  routeModuleList.push(...modList);
});

export const routes = [...routeModuleList];
