import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(),
  routes: [
    {
      path: '/a/ims/v2',
      name: 'layout',
      component: () => import('@/views/Layout.vue'),
      children: [
        {
          path: 'error',
          name: 'error',
          component: () => import('@/views/error/index.vue'),
          meta: { name: '', hideLayout: true, hideSiderBar: true },
        },
        {
          path: 'list',
          name: 'list',
          component: () => import('@/views/list/index.vue'),
          meta: { name: '', hideSiderBar: true },
        },
        {
          path: 'testOnly',
          name: 'testOnly',
          component: () => import('@/views/testOnly/index.vue'),
          meta: { name: '内部测试专用', hideSiderBar: true },
        },
        {
          path: 'testPluginOld',
          name: 'testPluginOld',
          component: () => import('@/views/testPluginOld/index.vue'),
          meta: { name: '插件测试', hideSiderBar: true },
        },
        {
          path: 'marketingPlan',
          name: 'marketingPlan',
          component: () => import('@/views/marketing/index.vue'),
          children: [
            {
              path: 'planList',
              name: 'planList',
              component: () => import('@/views/marketing/planList/index.vue'),
              meta: { name: '', permission: [1] },
            },
            {
              path: 'planEdit',
              name: 'planEdit',
              component: () => import('@/views/marketing/planEdit/index.vue'),
              meta: { name: '营销计划编辑', hideLayout: true, permission: [9] },
            },
            {
              path: 'planLogs',
              name: 'planLogs',
              component: () => import('@/views/marketing/planLogs/index.vue'),
              meta: { name: '', activeMenu: 'planList' },
            },
            {
              path: 'planLogsIframe',
              name: 'planLogsIframe',
              component: () => import('@/views/marketing/planLogs/iframe.vue'),
              meta: { name: '', activeMenu: '', hideLayout: true },
            },
            {
              path: 'subscriptionLogs',
              name: 'subscriptionLogs',
              component: () => import('@/views/marketing/subscriptionLogs/index.vue'),
              meta: { name: '事件订阅日志', permission: [21], activeMenu: 'planList' },
            },
            {
              path: 'statistics',
              name: 'statistics',
              component: () => import('@/views/marketing/statistics/index.vue'),
              meta: { name: '营销统计', activeMenu: 'planList' },
            },
            {
              path: 'statisticsDetail',
              name: 'statisticsDetail',
              component: () => import('@/views/marketing/statistics/detail.vue'),
              meta: { name: '营销统计明细', activeMenu: 'planList' },
            },
            {
              path: 'statisticsDetailIframe',
              name: 'statisticsDetailIframe',
              component: () => import('@/views/marketing/statistics/iframe.vue'),
              meta: { name: '', activeMenu: '', hideLayout: true },
            },
            {
              path: 'noticeList',
              name: 'noticeList',
              component: () => import('@/views/marketing/noticeList/index.vue'),
              meta: { name: '运营计划列表', permission: [3] },
            },
            {
              path: 'noticeEdit',
              name: 'noticeEdit',
              component: () => import('@/views/marketing/noticeEdit/index.vue'),
              meta: { name: '运营计划编辑', hideLayout: true, permission: [9] },
            },
            {
              path: 'noticeLogs',
              name: 'noticeLogs',
              component: () => import('@/views/marketing/noticeLogs/index.vue'),
              meta: { name: '运营计划日志', activeMenu: 'noticeList' },
            },
            {
              path: 'statisticsNotice',
              name: 'statisticsNotice',
              component: () => import('@/views/marketing/statistics/notice.vue'),
              meta: { name: '运营统计', activeMenu: 'noticeList' },
            },
          ],
        },
        {
          path: 'helpCenter',
          name: 'helpCenter',
          children: [
            {
              path: 'errorCheck',
              name: 'errorCheck',
              component: () => import('@/views/helpCenter/errorCheck.vue'),
              meta: { name: '异常排查指引' },
            },
            {
              path: 'resendMaterials',
              name: 'resendMaterials',
              component: () => import('@/views/helpCenter/resendMaterials.vue'),
              meta: { name: '营销资源补发', permission: [15] },
            },
            {
              path: 'purchaseTraceability',
              name: 'purchaseTraceability',
              component: () => import('@/views/helpCenter/purchaseTraceability.vue'),
              meta: { name: '消费满赠追溯', permission: [5] },
            },
            {
              path: 'shoppingTraceability',
              name: 'shoppingTraceability',
              component: () => import('@/views/helpCenter/shoppingTraceability.vue'),
              meta: { name: '电商营销追溯', permission: [5] },
            },
            {
              path: 'tuanTraceability',
              name: 'tuanTraceability',
              component: () => import('@/views/helpCenter/tuanTraceability.vue'),
              meta: { name: '团购营销追溯', permission: [5] },
            },
          ],
        },
        {
          path: 'systemSetting',
          name: 'systemSetting',
          children: [
            {
              path: 'couponInventoryAlert',
              name: 'couponInventoryAlert',
              component: () => import('@/views/systemSetting/couponInventoryAlert.vue'),
              meta: { name: '券库存预警方式', permission: [7] },
            },
            {
              path: 'pushLimit',
              name: 'pushLimit',
              component: () => import('@/views/systemSetting/pushLimit.vue'),
              meta: { name: '全局推送限制', permission: [6] },
            },
            {
              path: 'pushLimitLogs',
              name: 'pushLimitLogs',
              component: () => import('@/views/systemSetting/pushLimitLogs.vue'),
              meta: { name: '操作日志', permission: [6], activeMenu: 'pushLimit' },
            },
            {
              path: 'baseConfig',
              name: 'baseConfig',
              component: () => import('@/views/systemSetting/baseConfig/index.vue'),
              meta: { name: '功能配置', permission: [20] },
            },
            {
              path: 'blacklist',
              name: 'blacklist',
              component: () => import('@/views/systemSetting/blackList.vue'),
              meta: { name: '黑名单配置', permission: [25] },
            },
            {
              path: 'thirdPartyBenefitConfig',
              name: 'thirdPartyBenefitConfig',
              component: () => import('@/views/systemSetting/thirdPartyBenefitConfig.vue'),
              meta: { name: '第三方权益配置', permission: [27] },
            },
          ],
        },
        {
          path: 'operationLogs',
          name: 'operationLogs',
          children: [
            {
              path: 'index',
              name: 'operationLogsIndex',
              component: () => import('@/views/operationLogs/index.vue'),
              meta: { name: '操作日志', activeMenu: 'planList' },
            },
          ],
        },
        {
          path: 'eventConfig',
          name: 'eventConfig',
          children: [
            {
              path: 'list',
              name: 'eventConfigList',
              component: () => import('@/views/eventConfig/list.vue'),
              meta: { name: '营销事件配置', permission: [19] },
            },
            {
              path: 'edit',
              name: 'eventConfigEdit',
              component: () => import('@/views/eventConfig/edit.vue'),
              meta: { name: '营销事件编辑', permission: [19], activeMenu: 'eventConfigList' },
            },
          ],
        },
        {
          path: 'userPropConfig',
          name: 'userPropConfig',
          children: [
            {
              path: 'list',
              name: 'userPropConfigList',
              component: () => import('@/views/userPropConfig/list.vue'),
              meta: { name: '用户属性配置', permission: null, hideSiderBar: true },
            },
            {
              path: 'edit',
              name: 'userPropConfigEdit',
              component: () => import('@/views/userPropConfig/edit.vue'),
              meta: { name: '用户属性编辑', permission: null, activeMenu: 'userPropConfigList', hideSiderBar: true },
            },
          ],
        },
      ],
    },
    // 404
  ],
})
export default router
