import Layout from '@/layout/index.vue'

const survey = [
  {
    path: '/a/home/survey',
    component: Layout,
    children: [
      {
        path: 'list',
        name: 'surveyList',
        meta: {
          title: '问卷列表',
          PermissionName: 'SurveyList',
          mall: true,
          appId: 5,
        },
        component: () => import('@/views/survey/list.vue'),
      },
    ],
  },
  {
    path: '/a/home/survey',
    component: Layout,
    children: [
      {
        path: 'awards',
        name: 'surveyAwards',
        meta: {
          title: '奖励设置',
          activeMenu: 'surveyList',
          PermissionName: 'SurveyList',
          appId: 5,
        },
        component: () => import('@/views/survey/awards.vue'),
      },
    ],
  },
  {
    path: '/a/home/survey',
    component: Layout,
    children: [
      {
        path: 'awardList',
        name: 'surveyAwardList',
        meta: {
          title: '领奖列表',
          activeMenu: 'surveyList',
          PermissionName: 'SurveyList',
          appId: 5,
        },
        component: () => import('@/views/survey/awardList.vue'),
      },
    ],
  },
  {
    path: '/a/home/survey',
    component: Layout,
    children: [
      {
        path: 'manage',
        name: 'manage',
        meta: {
          title: '问卷账号管理',
          PermissionName: 'UnbindingList',
          appId: 5,
        },
        component: () => import('@/views/survey/manage.vue'),
      },
    ],
  },
]

export default survey
