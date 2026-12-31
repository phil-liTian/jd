import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const intercept: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/intercept',
    component: Layout,
    children: [
      {
        path: 'businessConfigList',
        name: 'businessConfigList',
        meta: {
          title: '业务配置列表',
          siteId: 124,
          permisstion: ['businessConfigList'],
        },
        component: () => import('@/views/intercept/businessConfigList.vue'),
      },
      {
        path: 'businessConfigEdit',
        name: 'businessConfigEdit',
        meta: {
          title: '业务配置编辑',
          siteId: 124,
          permisstion: ['businessConfigEdit'],
        },
        component: () => import('@/views/intercept/businessConfigEdit.vue'),
      },
    ],
  },
]

export default intercept
