import Layout from '@/components/layout/index.vue'
const Children = [
  // 加载父应用菜单组件的子应用页面
  {
    path: '/landing',
    component: () => import('@/views/HomeView.vue'),
    meta: {
      title: 'landing',
    },
  },
  {
    path: '',
    component: Layout,
    redirect: '/transferpage',
    children: [
      {
        path: '/transferpage',
        name: 'transferpage',
        component: () => import('@/views/Transfer.vue'),
        meta: {
          title: '中转页',
        },
      },
      {
        path: '/callback',
        name: 'callback',
        component: () => import('@/views/Callback.vue'),
        meta: {
          title: '中转页',
        },
      },
      {
        path: '/workbench',
        name: 'workbench',
        component: () => import('@/views/Workbench.vue'),
        meta: {
          title: '工作台',
        },
      },
      {
        path: '/workbenchlist',
        name: 'workbenchlist',
        component: () => import('@/views/List.vue'),
        meta: {
          title: '列表页',
        },
      },
      {
        path: '/photobonus/:page*',
        component: () => import('@/views/mode_vite.vue'),
        meta: {
          title: '小票识别',
          name: 'photobonus',
          url: import.meta.env.VITE_APP_PHOTOBONUS,
        },
      },
      {
        path: '/msg-cdp/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '消息中心2.0',
          name: 'msg-cdp',
          url: import.meta.env.VITE_APP_MSG2,
          // layout1: { //无左侧菜单,有header
          //   paths: [/\/msg2\/index/,], //匹配路径的正则表达式
          //   isExclude: false, //是否排除
          // },
          // layout2: { //有左侧菜单，无header
          //   paths: [/\/msg2\/index/,],
          //   isExclude: false,
          // },
          layout3: {
            //无左侧菜单，无header
            paths: [/\/msg-cdp\/index/],
            isExclude: false,
          },
        },
      },
      {
        path: '/analysis/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '分析模型',
          name: 'analysis',
          url: import.meta.env.VITE_APP_ANALYSIS,
          layout2: {
            //有左侧菜单，无header
            paths: [],
            isExclude: true,
          },
          layout3: {
            //无左侧菜单，无header
            paths: [],
            isExclude: false,
          },
        },
      },
      {
        path: '/dashboard/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '数据面板',
          name: 'dashboard',
          url: import.meta.env.VITE_APP_DASHBOARD,
          layout1: {
            //无左侧菜单,有header
            paths: [], //匹配路径的正则表达式
            isExclude: false, //是否排除
          },
          layout2: {
            //有左侧菜单，无header
            paths: [],
            isExclude: true,
          },
          layout3: {
            //无左侧菜单，无header
            paths: [/\/Mobile/],
            isExclude: false,
          },
        },
      },
      {
        path: '/bi/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '数据面板',
          name: 'bi',
          url: import.meta.env.VITE_APP_BI,
          layout2: {
            //有左侧菜单，无header
            paths: [],
            isExclude: true,
          },
        },
      },
      {
        path: '/bim/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '系统管理',
          name: 'bim',
          url: import.meta.env.VITE_APP_BIM,
        },
      },
      {
        path: '/skynet/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '数据治理平台',
          name: 'skynet',
          url: import.meta.env.VITE_APP_SKYNET,
        },
      },
      {
        path: '/mdocs/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '文档平台',
          name: 'mdocs',
          url: import.meta.env.VITE_APP_MDOCS,
          layout3: {
            //无左侧菜单，无header
            paths: [
              /\/mdocs\/support/,
              /\/mdocs\/docDetail/,
              /\/mdocs\/Support/,
              /\/mdocs\/Doc\/Home/,
              /\/mdocs\/Doc/,
            ],
            isExclude: false,
          },
        },
      },
      {
        path: '/ims/:page*',
        component: () => import('@/views/mode_vite.vue'),
        meta: {
          title: '智能运营',
          name: 'ims',
          url: import.meta.env.VITE_APP_IMS,
          layout2: {
            //有左侧菜单，无header
            paths: [/\/ims\/v2\/*/],
            isExclude: false,
          },
          layout3: {
            //无左侧菜单，无header
            paths: [/\/ims\/v2\/marketingPlan\/planEdit/],
            isExclude: false,
          },
        },
      },
      {
        path: '/home/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '项目基础配置功能',
          name: 'home',
          url: import.meta.env.VITE_APP_HOME,
        },
      },
      {
        path: '/org/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '项目基础配置功能',
          name: 'org',
          url: import.meta.env.VITE_APP_ORG,
        },
      },
      {
        path: '/pmsn-cdp/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '基础管理',
          name: 'pmsn-cdp',
          url: import.meta.env.VITE_APP_PMSN,
        },
      },
      {
        path: '/smscenter-cdp/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '短信配置',
          name: 'smscenter-cdp',
          url: import.meta.env.VITE_APP_SMS,
        },
      },
      {
        path: '/open2/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '开发平台',
          name: 'open2',
          url: import.meta.env.VITE_APP_OPEN2,
        },
      },
      {
        path: '/email-cdp/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '邮件营销管理',
          name: 'email-cdp',
          url: import.meta.env.VITE_APP_EMAIL,
        },
      },
    ],
  },
]

export default Children
