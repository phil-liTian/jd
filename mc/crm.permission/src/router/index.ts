/*
 * @Author: phil
 * @Date: 2026-01-19 19:57:34
 */
import { createRouter, createWebHistory } from 'vue-router';
import { routes } from './routes/index';
import type { App } from 'vue';

console.log('1231');


// export const router = () => {

// }

// export const setupRouter = () => {

// }

// 创建路由实例
export const router = createRouter({
  history: createWebHistory(),
  routes,
  scrollBehavior: () => ({ top: 0, left: 0 }),
});

export function setupRouter(app: App<Element>) {
  console.log('123');
  
  app.use(router);
}
