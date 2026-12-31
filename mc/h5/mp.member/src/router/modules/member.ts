import Layout from '@/layout/index.vue'

import { RouteRecordRaw } from 'vue-router'

const Liteapp: Array<RouteRecordRaw> = [
  {
    path: '/a/memberight',
    component: Layout,
    redirect: '/a/memberight/configures',
    children: [
      {
        path: 'configures',
        name: 'configures',
        component: () => import('@/views/member/configures.vue'),
        meta: {
          title: '会员权益配置',
          mall: true,
        },
      },
      {
        path: 'configuresedit',
        name: 'configuresedit',
        component: () => import('@/views/member/configuresedit.vue'),
        meta: {
          title: '编辑权益',
          mall: true,
          activeMenu: 'configures'
        },
      },
      {
        path: 'configuresview',
        name: 'configuresview',
        component: () => import('@/views/member/configuresview.vue'),
        meta: {
          title: '查看权益',
          mall: true,
          activeMenu: 'configures'
        },
      },





      //付费会员 START
      {
        path: 'privilegelist',
        name: 'privilegelist',
        component: () => import('@/views/vipprivilege/privilegelist.vue'),
        meta: {
          title: '付费会员权益管理',
          mall: true,
        },
      },
      {
        path: 'privilegeedit',
        name: 'privilegeedit',
        component: () => import('@/views/vipprivilege/privilegeedit.vue'),
        meta: {
          title: '付费会员权益编辑',
          mall: true,
          activeMenu: 'privilegelist'
        }
      },

      //退单列表
      {
        path: 'refundlist',
        name: 'refundlist',
        component: () => import('@/views/viprefund/refundlist.vue'),
        meta: {
          title: '付费会员退单列表',
          mall: true,
        },
      },

      //退单详情
      {
        path: 'refunddetail',
        name: 'refunddetail',
        component: () => import('@/views/viprefund/refunddetail.vue'),
        meta: {
          title: '付费会员退单详情',
          mall: true,
        },
      },
        //付费会员END
    ],
  },
]

export default Liteapp
