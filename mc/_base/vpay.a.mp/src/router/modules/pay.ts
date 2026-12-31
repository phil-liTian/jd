import Layout from '@/layout/index.vue'

import { RouteRecordRaw } from 'vue-router'

const Liteapp: Array<RouteRecordRaw> = [
  {
    path: '/a/vpay',
    component: Layout,
    redirect: '/a/vpay/offlineorder',
    children: [
      {
        path: 'offlineorder',
        name: 'LiteappIndex',
        component: () => import('@/views/mall/offline/order.vue'),
        meta: {
          title: '支付即积分平台通知记录',
          mall: true,
        },
      },
    ],
  },
]

export default Liteapp
