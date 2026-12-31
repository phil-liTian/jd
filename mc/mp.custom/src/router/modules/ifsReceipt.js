import Layout from "@/layout";

const routes = [
	{
		path: '/a/custom/ifsReceipt',
		redirect: "/a/custom/ifsReceipt/activityList",
		component: Layout,
		children: [
			{
				path: 'activityList',
				name: 'ifsactivityList',
				component: () => import('@/views/ifsReceipt/activityList/index.vue'),
				meta: { title: '小票活动列表', affix: true, mall: true }
			},
			{
				path: 'receiptList',
				name: 'ifsreceiptList',
				component: () => import('@/views/ifsReceipt/receiptList/index.vue'),
				meta: { title: '消费小票列表', affix: true, mall: true }
			},
			{
				path: 'addReceipt',
				name: 'ifsaddReceipt',
				component: () => import('@/views/ifsReceipt/addReceipt/index.vue'),
				meta: { title: '消费小票录入', affix: true, mall: true }
			},
			{
				path: 'conciergeDesk',
				name: 'ifsconciergeDesk',
				component: () => import('@/views/ifsReceipt/conciergeDesk/index.vue'),
				meta: { title: '礼宾台维护', affix: true, mall: true }
			},
			{
				path: 'activityClass',
				name: 'ifsactivityClass',
				component: () => import('@/views/ifsReceipt/activityClass/index.vue'),
				meta: { title: '活动分类', affix: true, mall: true }
			}
		]
	}
]

export default routes