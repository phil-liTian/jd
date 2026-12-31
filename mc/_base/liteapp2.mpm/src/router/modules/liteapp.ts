import Layout from '@/layout/index.vue'

import { RouteRecordRaw } from 'vue-router'

const Liteapp: Array<RouteRecordRaw> = [
  {
    path: '/a/liteapp2',
    component: Layout,
    redirect: '/a/liteapp2/index',
    children: [
      {
        path: 'index',
        name: 'LiteappIndex',
        component: () => import('@/views/liteapp/index.vue'),
        meta: {
          title: '平台隐私协议管理',
          mall: true,
          titleId: '项目配置',
        },
      },
      {
        path: 'editfield',
        name: 'EditField',
        component: () => import('@/views/liteapp/editfield.vue'),
        meta: {
          title: '隐私字段配置',
          mall: true,
          titleId: '项目配置',
        },
      },
      {
        path: 'editagreement',
        name: 'EeditAgreement',
        component: () => import('@/views/liteapp/editagreement.vue'),
        meta: {
          title: '隐私协议配置',
          mall: true,
          titleId: '项目配置',
        },
      },
    ],
  },
]

export default Liteapp
