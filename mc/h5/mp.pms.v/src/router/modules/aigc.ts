import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const aigc: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/aigc',
    component: Layout,
    children: [
      {
        path: 'scenario',
        name: 'Scenario',
        meta: {
          title: '场景管理',
          siteId: 104,
          permisstion: ['scenarioList'],
        },
        component: () => import('@/views/aigc/scenario.vue'),
      },
      {
        path: 'config',
        name: 'Config',
        meta: {
          title: '场景配置',
          siteId: 104,
          permisstion: ['scenarioEdit'],
        },
        component: () => import('@/views/aigc/config.vue'),
      },
      //权限
      {
        path: 'textHistory',
        name: 'TextHistory',
        meta: {
          title: '对话历史列表',
          siteId: 104,
          permisstion: ['pmsTextHistory'],
        },
        component: () => import('@/views/aigc/textHistory.vue'),
      },
      {
        path: 'textHistoryDetail',
        name: 'TextHistoryDetail',
        meta: {
          title: '对话历史详情',
          siteId: 104,
          permisstion: ['pmsTextHistory'],
        },
        component: () => import('@/views/aigc/textHistoryDetail.vue'),
      },
    ],
  },
]

export default aigc
