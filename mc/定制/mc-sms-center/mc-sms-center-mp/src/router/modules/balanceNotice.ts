import Layout from '@/layout/index.vue'
const balanceNotice = [
  {
    path: '/a/smscenter',
    component: Layout,
    children: [
      {
        path: 'balanceNotice/List',
        component: () => import('@/views/balanceNotice/list.vue'),
        name: 'balanceNoticeList',
        meta: { title: '通知配置', affix: true, mall: true },
      },
      {
        path: 'balanceNotice/Edit',
        component: () => import('@/views/balanceNotice/edit.vue'),
        name: 'balanceNoticeEdit',
        meta: { title: '通知配置-编辑', affix: true, mall: true ,activeMenu: "balanceNoticeList"},
      },
    ],
  },
]

export default balanceNotice
