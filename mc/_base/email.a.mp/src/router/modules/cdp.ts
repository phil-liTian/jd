import Layout from '@/layout/index.vue'

import { RouteRecordRaw } from 'vue-router'

// cdp 邮件页面路由：与 mall 隔离，前缀 /a/email/cdp，name 加 Cdp 前缀，meta.cdp 标记
const cdp: Array<RouteRecordRaw> = [
  {
    path: '/a/email/cdp',
    component: Layout,
    redirect: '/a/email/cdp/emaillist',
    children: [
      {
        path: 'emaillist',
        name: 'CdpEmailList',
        component: () => import('@/views/cdp/email/emaillist.vue'),
        meta: {
          title: '账号列表',
          cdp: true,
        },
      },
      {
        path: 'addemail',
        name: 'CdpAddEmail',
        component: () => import('@/views/cdp/email/addemail.vue'),
        meta: {
          title: '添加账号',
          activeMenu: 'CdpEmailList',
          cdp: true,
        },
      },
      {
        path: 'tpllist',
        name: 'CdpTplList',
        component: () => import('@/views/cdp/email/tpllist.vue'),
        meta: {
          title: '模板管理',
          cdp: true,
        },
      },
      {
        path: 'addtpl',
        name: 'CdpAddTpl',
        component: () => import('@/views/cdp/email/addtpl.vue'),
        meta: {
          title: '添加模板',
          activeMenu: 'CdpTplList',
          cdp: true,
        },
      },
    ],
  },
]

export default cdp