import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const Projectboard: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/visit',
    component: Layout,
    children: [
      {
        path: 'taskManage',
        name: 'taskManage',
        meta: {
          title: '拜访任务管理',
          keepAlive: true,
          permisstion: ['CheckVisitJobList'],
        },
        component: () => import('@/views/visit/taskManage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/visit',
    component: Layout,
    children: [
      {
        path: 'taskCreate',
        name: 'taskCreate',
        meta: {
          title: '拜访任务管理',
          activeMenu: 'taskManage',
        },
        component: () => import('@/views/visit/taskCreate.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/visit',
    component: Layout,
    children: [
      {
        path: 'execute',
        name: 'execute',
        meta: {
          title: '拜访任务管理',
          activeMenu: 'taskManage',
        },
        component: () => import('@/views/visit/execute.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/visit',
    component: Layout,
    children: [
      {
        path: 'question',
        name: 'question',
        meta: {
          title: '拜访任务管理',
          activeMenu: 'taskManage',
        },
        component: () => import('@/views/visit/question.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/visit',
    component: Layout,
    children: [
      {
        path: 'recordManage',
        name: 'recordManage',
        meta: {
          title: '拜访记录管理',
          permisstion: ['CheckVisitNoteList_Opt', 'CheckVisitNoteList_Area', 'CheckVisitNoteList_Head'],
          keepAlive: true,
        },
        component: () => import('@/views/visit/recordManage.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/visit',
    component: Layout,
    children: [
      {
        path: 'recordCreate',
        name: 'recordCreate',
        meta: {
          title: '拜访记录管理',
          activeMenu: 'recordManage',
        },
        component: () => import('@/views/visit/recordCreate.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/visit',
    component: Layout,
    children: [
      {
        path: 'recordInfo',
        name: 'recordInfo',
        meta: {
          title: '查看拜访记录',
          activeMenu: 'recordManage',
        },
        component: () => import('@/views/visit/recordInfo.vue'),
      },
    ],
  },
]

export default Projectboard
