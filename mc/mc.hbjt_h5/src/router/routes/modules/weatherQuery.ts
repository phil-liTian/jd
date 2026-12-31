/*
 * @Author: phil
 * @Date: 2025-06-10 17:49:53
 */
import type { RouteRecordRaw } from 'vue-router';

const routerPlanner: RouteRecordRaw = {
	// 这里是路由规划的逻辑
	name: 'weatherQuery',
	path: '/a/hbci/weatherQuery',
	component: () => import('@v/weatherQuery/index.vue'),
	meta: {
		title: '天气查询'
	},
	children: [
		{
			name: 'weatherMore',
			path: 'weatherMore',
			component: () => import('@v/weatherQuery/subPages/weatherMore.vue'),
			meta: {
				title: '更多天气'
			}
		}
	]
};

export default routerPlanner;
