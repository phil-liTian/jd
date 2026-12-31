import Layout from '@/layout/index.vue'
const smsRecord = [
  {
    path: '/a/smscenter',
    component: Layout,
    children: [
      {
        path: 'smsRecord/index',
        component: () => import('@/views/smsRecord/index.vue'),
        name: 'smsRecordManageList',
        meta: { title: '短信日志', affix: true, mall: true },
      },
    ],
  },
]

export default smsRecord
