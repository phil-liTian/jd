/*
 * @Author: phil
 * @Date: 2025-06-23 16:30:45
 */
import type { RouteRecordRaw } from 'vue-router';

const routerPlanner: Array<RouteRecordRaw> = [
	{
		name: 'aichat',
		path: '/a/hbci/aichat/index',
		component: () => import('../../../views/aichat/home.vue'),
		meta: {
			title: 'AI客服'
		}
	},
	{
		name: 'feedback',
		path: '/a/hbci/aichat/feedback',
		component: () => import('../../../views/aichat/feedback.vue'),
		meta: {
			title: '反馈结果'
		}
	}
];

export default routerPlanner;
