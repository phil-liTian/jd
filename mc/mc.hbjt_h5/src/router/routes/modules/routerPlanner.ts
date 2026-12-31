/*
 * @Author: phil
 * @Date: 2025-05-06 14:02:35
 */
import type { RouteRecordRaw } from 'vue-router';

const routerPlanner: RouteRecordRaw = {
	// 这里是路由规划的逻辑
	name: 'routerPlanner',
	path: '/a/hbci/routerPlanner',
	component: () => import('@v/routerPlanner/index.vue'),
	meta: {
		title: '路线规划'
	},
	children: [
		// 服务区详情
		{
			name: 'ServiceList',
			path: 'serviceList',
			component: () =>
				import('@v/routerPlanner/subPages/service-list/index.vue'),
			meta: {
				title: '服务区列表'
			}
		},
		{
			name: 'serviceDetail',
			path: 'serviceDetail',
			component: () =>
				import('@v/routerPlanner/subPages/service-detail/index.vue'),
			meta: {
				title: '服务区详情'
			}
		},
		{
			name: 'scenicspotsList',
			path: 'scenicspotsList',
			component: () =>
				import('@v/routerPlanner/subPages/scenicspots-list/index.vue'),
			meta: {
				title: '魅力景区'
			}
		},
		{
			name: 'scenicpotsDetail',
			path: 'scenicpotsDetail',
			component: () =>
				import('@v/routerPlanner/subPages/scenicspots-detail/index.vue'),
			meta: {
				title: '文旅详情'
			}
		},
		{
			name: 'merchantDetail',
			path: 'merchantDetail',
			component: () =>
				import('@v/routerPlanner/subPages/merchantDetail/index.vue'),
			meta: {
				title: '商户详情'
			}
		},
		{
			name: 'passingPoint',
			path: 'passingPoint',
			component: () =>
				import('@v/routerPlanner/subPages/passingPoint/index.vue'),
			meta: {
				title: '途经点'
			}
		}
	]
};

export default routerPlanner;
