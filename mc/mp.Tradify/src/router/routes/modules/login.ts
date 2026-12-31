/*
 * @Author: phil
 * @Date: 2025-08-08 17:10:58
 */
import type { RouteRecordRaw } from 'vue-router';

const Login: Array<RouteRecordRaw> = [
	{
		path: '/login',
		name: 'login',
		component: () => import('@v/login/index.vue')
	},
	{
		path: '/auth',
		name: 'auth',
		component: () => import('@v/login/index.vue')
	},
	{
		path: '/order',
		name: 'order',
		component: () => import('@v/order/index.vue'),
		meta: {
			title: '订单中心',
			backName: 'order'
		},
		children: [
			{
				path: '/order/detail',
				name: 'orderDetail',
				component: () => import('@v/order/subPages/detail.vue')
			}
		]
	}
];

export default Login;
