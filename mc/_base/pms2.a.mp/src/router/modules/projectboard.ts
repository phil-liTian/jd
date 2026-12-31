import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const Projectboard: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/projectboard',
    component: Layout,
    children: [
      {
        path: 'index',
        name: 'Projectboard',
        meta: {
          title: '项目看板',
          activeMenu: 'operateList',
        },
        component: () => import('@/views/projectboard/index.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/projectboard',
    component: Layout,
    children: [
      {
        path: 'contract',
        name: 'contract',
        meta: {
          title: '关联合同列表',
        },
        component: () => import('@/views/projectboard/contract.vue'),
      },
    ],
  },
]

export default Projectboard
