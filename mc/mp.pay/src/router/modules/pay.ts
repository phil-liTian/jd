import Layout from '@/layout/index.vue'
import { qiankunWindow } from 'vite-plugin-jd-qiankun'

import { RouteRecordRaw } from 'vue-router'

const basicUrl = qiankunWindow.__POWERED_BY_QIANKUN__ ? '/a/basic/pay' : '/a/pay'

const Liteapp: Array<RouteRecordRaw> = [
  {
    path: basicUrl,
    component: Layout,
    redirect: basicUrl + '/offlineorder',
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
