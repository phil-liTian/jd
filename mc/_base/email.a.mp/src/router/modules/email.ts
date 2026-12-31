import Layout from '@/layout/index.vue'

import { RouteRecordRaw } from 'vue-router'

const Liteapp: Array<RouteRecordRaw> = [
  {
    path: '/a/email',
    component: Layout,
    redirect: '/a/email/emaillist',
    children: [
      {
        path: 'emaillist',
        name: 'EmailList',
        component: () => import('@/views/email/emaillist.vue'),
        meta: {
          title: '账号列表',
        },
      },
      {
        path: 'addemail',
        name: 'AddEmail',
        component: () => import('@/views/email/addemail.vue'),
        meta: {
          title: '添加账号',
          activeMenu: 'EmailList',
        },
      },
      {
        path: 'tpllist',
        name: 'TplList',
        component: () => import('@/views/email/tpllist.vue'),
        meta: {
          title: '模板管理',
        },
      },
      {
        path: 'addtpl',
        name: 'AddTpl',
        component: () => import('@/views/email/addtpl.vue'),
        meta: {
          title: '添加模板',
          activeMenu: 'TplList',
        },
      },
    ],
  },
]

export default Liteapp
