import Layout from '@/layout/index.vue'
const smsTools = [
  {
    path: '/a/smscenter',
    component: Layout,
    children: [
      {
        path: 'smsTools/send',
        component: () => import('@/views/smsTools/send.vue'),
        name: 'SmsToolsSend',
        meta: { title: '模拟发送', affix: true, mall: true },
      },
    ],
  },
]

export default smsTools
