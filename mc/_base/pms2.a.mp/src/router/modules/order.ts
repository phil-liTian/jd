import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const order: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/order',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'OrderManage',
        meta: {
          title: '合同订单管理',
          permisstion: ['CheckPmsOrderList'],
          keepAlive: true,
        },
        component: () => import('@/views/order/manage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/order',
    component: Layout,
    children: [
      {
        path: 'contract',
        name: 'OrderConstract',
        meta: {
          title: '合同列表',
          permisstion: ['CheckContractList'],
          keepAlive: true,
        },
        component: () => import('@/views/order/contract.vue'),
      },
    ],
  },
]

export default order
