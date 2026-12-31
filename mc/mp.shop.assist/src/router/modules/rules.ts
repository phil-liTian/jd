import type { RouteRecordRaw } from 'vue-router'
// import Layout from '@/layout/index.vue'
import { flattenRouter } from '@/utils/index'
import qyPermisstion from '@/utils/permission_config'
const useLayout = false // 是否使用layout，使用基座为false



// 对话配置
const dialogRoute = [
  {
    path: 'dialogconfig',
    name: 'DialogConfigIndex',
    component: () => import('@/views/dialogconfig/index.vue'),
    meta: {
      title: '对话技能',
    },
  },
  {
    path: 'chatrecommend',
    name: 'ChatRecommend',
    component: () => import('@/views/dialogconfig/chatrecommend.vue'),
    meta: {
      title: '对话推荐',
    },
  },
]

// 人工客服
const serviceRoute = [
  {
    path: 'seatmanage',
    name: 'CustomServiceManage',
    component: () => import('@/views/customservice/seatmanage.vue'),
    meta: {
      title: '坐席管理',
    },
  },
  {
    path: 'seatconfig',
    name: 'CustomServiceConfig',
    component: () => import('@/views/customservice/seatconfig.vue'),
    meta: {
      title: '坐席配置',
    },
  },
  {
    path: 'basicconfig',
    name: 'CustomServiceBasic',
    component: () => import('@/views/customservice/basicconfig.vue'),
    meta: {
      title: '基础配置',
    },
  },
  {
    path: 'workspace',
    name: 'CustomServiceWorkspace',
    component: () => import('@/views/customservice/workspace.vue'),
    meta: {
      title: '客服工作台',
    },
  },
]

// 知识库管理
const knowledgeRoute = [
  {
    path: 'Kbmconfigindex',
    name: 'KbmConfigIndex',
    component: () => import('@/views/kbmconfig/index.vue'),
    meta: {
      title: '知识库配置',
    },
  },
  {
    path: 'Kbmconfigqaindex',
    name: 'KbmConfigQaindex',
    component: () => import('@/views/kbmconfig/qaindex.vue'),
    meta: {
      title: '问答优化',
    },
  },
]

// 数据统计
const AccountRoute = [
  {
    path: 'accountindex',
    name: 'AccountIndex',
    component: () => import('@/views/account/index.vue'),
    meta: {
      title: '数据统计',
    },
  },
  {
    path: 'biindex',
    name: 'BiIndex',
    component: () => import('@/views/account/biIndex.vue'),
    meta: {
      title: '数据统计',
    },
  },
]

// 会话记录
const sessionRoute = [
  {
    path: 'sessionrecording',
    name: 'SessionRecording',
    component: () => import('@/views/session/recording.vue'),
    meta: {
      title: '会话记录',
    },
  },
  {
    path: 'sessionrecordingdetail',
    name: 'sessionrecordingdetail',
    component: () => import('@/views/session/details.vue'),
    meta: {
      title: '消息记录',
    },
  },
]

// 基础配置
const basicconfigRoute = [
  {
    path: 'basicapplication',
    name: 'BasicConfigApplication',
    component: () => import('@/views/basicconfig/application.vue'),
    meta: {
      title: '基础配置',
    },
  },
  {
    path: 'advancedconfig',
    name: 'BasicConfigAdvancedconfig',
    component: () => import('@/views/basicconfig/advancedconfig.vue'),
    meta: {
      title: '高级配置',
    },
  },
  {
    path: 'commonproblems',
    name: 'commonProblems',
    component: () => import('@/views/basicconfig/commonproblems.vue'),
    meta: {
      title: '常见问题',
      activeMenu: 'BasicConfigApplication'
    },
  },
]

// 工单配置
const workRoute = [
  {
    path: 'baseconfig',
    name: 'baseconfig',
    component: () => import('@/views/workOrder/baseconfig.vue'),
    meta: {
      title: '工单基础配置',
    },
  },
  {
    path: 'worklist',
    name: 'worklist',
    component: () => import('@/views/workOrder/worklist.vue'),
    meta: {
      title: '客诉工单列表',
    },
  },
  {
    path: 'workdetail',
    name: 'workdetail',
    component: () => import('@/views/workOrder/workdetail.vue'),
    meta: {
      title: '处理工单',
    },
  },
  {
    path: 'userquery',
    name: 'userquery',
    component: () => import('@/views/workOrder/userQuery.vue'),
    meta: {
      title: '用户信息查询',
    },
  },
]

export const children = [...dialogRoute, ...serviceRoute, ...knowledgeRoute, ...AccountRoute, ...sessionRoute, ...basicconfigRoute,...workRoute]


const _children = children.map(item => ({
  ...item,
  name: `${item.name}_frame`,
  path: item.path.replace('/console', ''),
}))

let routerData = [
  {
    path: '/a/console/assistant',
    meta: {
      title: '消费助手',
    },
    children,
  },

  {
    path: '/a/assistant',
    meta: {
      title: '消费助手',
    },
    children: _children
  },
]
console.log('routerData', routerData);


if (!useLayout) {
  routerData = flattenRouter(routerData)
}

const data: Array<RouteRecordRaw> = routerData

export default data
