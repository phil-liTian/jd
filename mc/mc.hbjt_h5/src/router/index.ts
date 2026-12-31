/*
 * @Author: phil
 * @Date: 2025-05-20 11:47:56
 */
import type { App } from 'vue';
import { createRouter, createWebHistory } from 'vue-router';
import type { RouteRecordRaw } from 'vue-router';
import routes from './routes';
const router = createRouter({
	history: createWebHistory(),
	routes: routes as RouteRecordRaw[], // 这里可以添加你的路由配置
	// 严禁使用尾部斜线
	strict: true,
	scrollBehavior: () => ({ top: 0, left: 0 })
});

router.beforeEach((to, from, next) => {
	if (to.meta.title) {
		document.title = to.meta.title as string;
	}

	if (
		from.path === '/a/hbci/weatherQuery/weatherMore' &&
		to.path === '/a/hbci/weatherQuery'
	) {
		// 从 weatherMore 页面返回 weatherQuery 页面
		if (!to.query?.lat) {
			to.query = {
				...from.query
			};
		}
	}
	next();
});
// router.afterEach((to) => {
// 	// document.title = (to.meta.title || '路径规划') as string;
// });

export const setupRouter = (app: App) => {
	app.use(router);
};
