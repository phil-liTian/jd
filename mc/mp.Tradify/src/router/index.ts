/*
 * @Author: phil
 * @Date: 2025-08-08 17:10:58
 */
import type { App } from 'vue';
import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';
import routes from './routes/index.ts';
export * from './guard/index.ts';
export const router = createRouter({
	history: createWebHistory(),
	routes: routes as RouteRecordRaw[], // 这里可以添加你的路由配置
	// 严禁使用尾部斜线
	strict: true,
	scrollBehavior: () => ({ top: 0, left: 0 })
});

export const setupRouter = (app: App) => {
	app.use(router);
};
