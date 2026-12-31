import Layout from '@/layout/index.vue'
const ProjectPage = [
  {
    path: '/',
    // path: '/a/org',
    component: Layout,
    redirect: '/project/index',
    children: [
      {
        path: 'project/index',
        name: 'ProjectList',
        component: () => import('@/views/project/index.vue'),
        meta: {
          title: '项目列表',
        },
      },
      {
        path: 'projectdetail',
        name: 'ProjectDetail',
        component: () => import('@/views/project/detail.vue'),
        meta: {
          title: '项目详情',

          activeMenu: 'ProjectList',
        },
      },
      {
        path: 'projectconfig',
        name: 'ProjectConfig',
        component: () => import('@/views/project/config.vue'),
        meta: {
          title: '项目配置',
          mall: true,
        },
      },
      {
        path: 'userAgreementEdit',
        name: 'userAgreementEdit',
        component: () => import('@/views/project/userAgreementEdit.vue'),
        meta: {
          title: '用户协议设置',
          mall: true,
          activeMenu: 'userAgreementEdit',
        },
      },
      {
        path: 'agreementConfirmList',
        name: 'agreementConfirmList',
        component: () => import('@/views/project/agreementConfirmList.vue'),
        meta: {
          title: '授权记录列表',
          mall: true,
          activeMenu: 'agreementConfirmList',
        },
      },
    ],
  },
]
export default ProjectPage
