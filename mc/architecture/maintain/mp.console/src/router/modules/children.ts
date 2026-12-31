import Layout from '@/layout/index.vue'
const Children = [
  // 加载父应用菜单组件的子应用页面
  {
    path: '/a/console',
    component: Layout,
    children: [
      // 消费助手
      {
        path: 'assistant/:page*',
        component: () => import('@/views/main-assistant.vue'),
        meta: {
          title: '消费助手',
        },
      },
      // 风控中心
      {
        path: 'userriskcontrol/:page*',
        component: () => import('@/views/main-userriskcontrol.vue'),
        meta: {
          title: '用户黑名单',
        },
      },
      // 小票识别
      {
        path: 'photobonus/:page*',
        component: () => import('@/views/main-photobonus.vue'),
        meta: {
          title: '小票识别',
        },
      },
      // 小票识别 研发助手
      {
        path: 'ocrassist/:page*',
        component: () => import('@/views/main-ocrassist.vue'),
        meta: {
          title: '小票识别研发助手',
        },
      },
      // 积分换礼
      {
        path: 'gift/:page*',
        component: () => import('@/views/main-gift.vue'),
        meta: {
          title: '积分换礼',
        },
      },
      // 社群
      {
        path: 'community/:page*',
        component: () => import('@/views/main-community.vue'),
        meta: {
          title: '社群',
        },
      },
    ],
  },
  // 父应用空白显示的子应用页面
  // 小票识别
  {
    path: '/a/console/photobonus/identify',
    component: () => import('@/views/main-photobonus.vue'),
    meta: {
      title: '小票识别',
    },
  },
  {
    path: '/a/console/photobonus/riskscreen/index',
    component: () => import('@/views/main-photobonus.vue'),
    meta: {
      title: '风险筛查系统',
    },
  },
  {
    path: '/a/console/photobonus/mission/audit',
    component: () => import('@/views/main-photobonus.vue'),
    meta: {
      title: '票据审计系统',
    },
  },
  {
    path: '/a/console/photobonus/replenish/identify',
    component: () => import('@/views/main-photobonus.vue'),
    meta: {
      title: '补票票据审核',
    },
  },
]

export default Children
