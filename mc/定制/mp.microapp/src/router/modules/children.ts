import Layout from '@/components/layout/index.vue'
import config from '@/utils/config'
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
    redirect: '/org/workbench',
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
          url: config.photobonus,
        },
      },
      {
        path: '/msg-cdp/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '消息中心2.0',
          name: 'msg-cdp',
          url: config.msg2,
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
          url: config.analysis,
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
          url: config.dashboard,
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
          url: config.bi,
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
          url: config.bim,
        },
      },
      {
        path: '/skynet/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '数据治理平台',
          name: 'skynet',
          url: config.skynet,
        },
      },
      {
        path: '/mdocs/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '文档平台',
          name: 'mdocs',
          url: config.mdocs,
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
          url: config.ims,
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
          url: config.home,
        },
      },
      {
        path: '/org/workbench',
        name: 'orgWorkbench',
        component: () => import('@/views/OrgWorkbench.vue'),
        meta: {
          title: '工作台',
          layout3: {
            paths: [/org\/workbench/],
            isExclude: false,
          },
        },
      },
      {
        path: '/org/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '项目基础配置功能',
          name: 'org',
          url: config.org,
          layout3: {
            //无左侧菜单，无header
            paths: [/org\/workbench/],
            isExclude: false,
          },
        },
      },
      {
        path: '/pmsn-cdp/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '基础管理',
          name: 'pmsn-cdp',
          url: config.pmsn,
        },
      },
      // 暂停注册短信子应用，恢复时同时启用 config.sms。
      // {
      //   path: '/smscenter-cdp/:page*',
      //   component: () => import('@/views/mode_vue.vue'),
      //   meta: {
      //     title: '短信配置',
      //     name: 'smscenter-cdp',
      //     url: config.sms,
      //   },
      // },
      {
        path: '/open2/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '开发平台',
          name: 'open2',
          url: config.open2,
        },
      },
      {
        path: '/email-cdp/:page*',
        component: () => import('@/views/mode_vue.vue'),
        meta: {
          title: '邮件营销管理',
          name: 'email-cdp',
          url: config.email,
        },
      }
    ],
  },
]

export default Children
