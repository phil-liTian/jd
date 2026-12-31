import Layout from '@/layout/index.vue'
const Children = [
  // 加载父应用菜单组件的子应用页面
  {
    path: '/a',
    component: Layout,
    children: [
      // 基础数据
      {
        path: 'org/:page*',
        component: () => import('@/views/main-org.vue'),
        meta: {
          title: '基础数据',
        },
      },
      // 券
      {
        path: 'coupon/:page*',
        component: () => import('@/views/main-coupon.vue'),
        meta: {
          title: '券',
        },
      },
      // 券码导出
      {
        path: 'couponcodeexport/:page*',
        component: () => import('@/views/main-couponcodeexport.vue'),
        meta: {
          title: '券码导出',
        },
      },
      // 文档平台
      {
        path: 'mdocs/Oper/:page*',
        component: () => import('@/views/main-mdocs.vue'),
        meta: {
          title: '文档平台',
        },
      },
      // 下载中心
      {
        path: 'export/:page*',
        component: () => import('@/views/main-export.vue'),
        meta: {
          title: '下载中心',
        },
      },
      // 开放平台
      {
        path: 'open/:page*',
        component: () => import('@/views/main-open.vue'),
        meta: {
          title: '开放平台',
        },
      },
      // CRM
      {
        path: 'crm/:page*',
        component: () => import('@/views/main-crm.vue'),
        meta: {
          title: 'CRM',
        },
      },
      // CRM风控
      {
        path: 'crmrisk/:page*',
        component: () => import('@/views/main-crmrisk.vue'),
        meta: {
          title: 'CRM风控',
        },
      },
      // 会员权益
      {
        path: 'memberight/:page*',
        component: () => import('@/views/main-memberight.vue'),
        meta: {
          title: '会员权益',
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
      // 短信平台
      {
        path: 'smscenter/:page*',
        component: () => import('@/views/main-smscenter.vue'),
        meta: {
          title: '短信平台',
        },
      },
      // 消息中心
      {
        path: 'msg/:page*',
        component: () => import('@/views/main-msg.vue'),
        meta: {
          title: '消息中心',
        },
      },
      // CRM成长值
      {
        path: 'crmgrowth/:page*',
        component: () => import('@/views/main-crmgrowth.vue'),
        meta: {
          title: 'CRM成长值',
        },
      },
      // 车场
      {
        path: 'park/:page*',
        component: () => import('@/views/main-park.vue'),
        meta: {
          title: '车场',
        },
      },
      // 应用授权
      {
        path: 'opapp/:page*',
        component: () => import('@/views/main-opapp.vue'),
        meta: {
          title: '应用授权',
        },
      },
      // 邮件系统
      {
        path: 'email/:page*',
        component: () => import('@/views/main-email.vue'),
        meta: {
          title: '邮件系统',
        },
      },
    ],
  },
  // 父应用空白显示的子应用页面
  // 文档平台
  {
    path: '/a/mdocs/:page*',
    component: () => import('@/views/main-mdocs.vue'),
    meta: {
      title: '文档平台',
    },
  },
  // 营销系统
  {
    path: '/a/ims/:page*',
    component: () => import('@/views/main-ims.vue'),
    meta: {
      title: '营销系统',
    },
  },
  // 数据治理
  {
    path: '/a/skynet/:page*',
    component: () => import('@/views/main-skynet.vue'),
    meta: {
      title: '数据治理',
    },
  },
  // 数据面板
  {
    path: '/a/dashboard/:page*',
    component: () => import('@/views/main-dashboard.vue'),
    meta: {
      title: '数据面板',
    },
  },
  // 分析模型
  {
    path: '/a/analysis/:page*',
    component: () => import('@/views/main-analysis.vue'),
    meta: {
      title: '分析模型',
    },
  },
  // 基础配置管理
  {
    path: '/a/bim/:page*',
    component: () => import('@/views/main-bim.vue'),
    meta: {
      title: '基础配置管理',
    },
  },
]

export default Children
