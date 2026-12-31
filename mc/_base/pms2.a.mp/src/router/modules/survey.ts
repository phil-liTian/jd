import { RouteRecordRaw } from 'vue-router'
import Layout from '@/layout/index.vue'

const productMaint: Array<RouteRecordRaw> = [
  {
    path: '/a/pms2/survey',
    component: Layout,
    children: [
      {
        path: 'list',
        name: 'surveyList',
        meta: {
          title: '问卷列表',
          appId: '5',
          siteId: 103,
          permisstion: ['SurveyList'],
        },
        component: () => import('@/views/survey/list.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/survey',
    component: Layout,
    children: [
      {
        path: 'awards',
        name: 'surveyAwards',
        meta: {
          title: '奖励设置',
          activeMenu: 'surveyList',
          appId: '5',
          siteId: 103,
          permisstion: ['SurveyList'],
        },
        component: () => import('@/views/survey/awards.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/survey',
    component: Layout,
    children: [
      {
        path: 'awardList',
        name: 'surveyAwardList',
        meta: {
          title: '领奖列表',
          activeMenu: 'surveyList',
          appId: '5',
          siteId: 103,
          permisstion: ['SurveyList'],
        },
        component: () => import('@/views/survey/awardList.vue'),
      },
    ],
  },
  {
    path: '/a/pms2/survey',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'manage',
        meta: {
          title: '问卷账号管理',
          appId: '4',
          siteId: 103,
          permisstion: ['UnbindingList'],
        },
        component: () => import('@/views/survey/manage.vue'),
      },
    ],
  },
]

export default productMaint
