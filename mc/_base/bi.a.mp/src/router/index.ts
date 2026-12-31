import { createRouter, createWebHistory } from 'vue-router'
import BI_config from '@/utils/config'
import { getToken } from '@/utils/auth' // get token from cookie

export const routes = [
  {
    path: '/',
    name: 'appinner',
    component: () => import('@/views/appinner.vue'),
    redirect: `${BI_config.bidataProxy}/list`,
    meta: { name: '落地页' },
    children: [
      {
        path: 'list',
        name: 'List',
        component: () => import('@/views/List/index.vue'),
        meta: { name: '列表页', system: 'bi' },
      },
      // 数据面板（复杂报表）
      {
        path: '',
        name: 'menuLayout',
        component: () => import('@/components/layout/index.vue'),
        meta: { name: 'layout' },
        children: [
          {
            path: '',
            name: 'CndashboardLayout',
            component: () => import('@/views/Layout/CndashboardLayout.vue'),
            children: [
              {
                path: 'dashboard',
                name: 'dashboard',
                component: () => import('@/views/Cndashboard/index.vue'),
                meta: { name: 'dashboard', system: 'bi', code: 'dashboard' },
              },
            ],
          },
        ],
      },
      // 复杂报表图表搭建
      {
        path: '',
        name: 'UnNavLayout',
        component: () => import('@/components/layout/index.vue'),
        meta: { name: 'unnavlayout' },
        children: [
          {
            path: '',
            name: 'CnChartLayout',
            component: () => import('@/views/Layout/CnChartLayout.vue'),
            children: [
              {
                path: 'analysis',
                name: 'analysis',
                component: () => import('@/views/CnChart/index.vue'),
                meta: { name: 'CnChart', system: 'bi', code: 'analysis' },
                children: [
                  {
                    path: 'complexreport',
                    name: 'complexreport',
                    component: () => import('@/views/CnChart/preparation/index.vue'),
                    meta: { name: '数据准备', system: 'bi', code: 'analysis' },
                  },
                  {
                    path: 'complexreport/edit',
                    name: 'complexreportedit',
                    component: () => import('@/views/CnChart/edit/index.vue'),
                    meta: { name: '数据编辑', system: 'bi', code: 'analysis' },
                  },
                  {
                    path: 'complexreport/preview',
                    name: 'complexreportpreview',
                    component: () => import('@/views/CnChart/preview/index.vue'),
                    meta: { name: '数据预览', system: 'bi', code: 'analysis' },
                  },
                ],
              },
            ],
          },
        ],
      },
    ],
  },
]
const router = createRouter({
  history: createWebHistory('/a/bi'),
  routes,
})

router.beforeEach((to: any, from: any, next) => {
  // 如果是数据面板 新增属性 data-pagetype='dashboard'
  if (to.path == '/dashboard') {
    document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-pagetype', 'dashboard')
  } else {
    document.querySelector(`${!window.__MICRO_APP_ENVIRONMENT__ ? 'html' : 'micro-app-body'}`).setAttribute('data-pagetype', '')
  }
  const hasToken = getToken()
  if (hasToken) {
    next()
  } else {
    location.href = `${BI_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
  }
})

export default router
