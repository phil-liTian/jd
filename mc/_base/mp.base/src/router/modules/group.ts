import Layout from '@/layout/index.vue'
const Group = [
  {
    path: '/a/console/group',
    // path: '/a/org/group',
    component: Layout,
    redirect: '/list',
    children: [
      {
        path: 'list',
        name: 'groupList',
        component: () => import('@/views/group/list.vue'),
        meta: {
          title: '集团列表',
        },
      },
      {
        path: 'detail',
        name: 'groupDetail',
        component: () => import('@/views/group/detail.vue'),
        meta: {
          title: '集团新增',

          activeMenu: 'groupList',
        },
      },
      {
        path: 'userAgreement',
        name: 'groupUserAgreement',
        component: () => import('@/views/group/useragreement.vue'),
        meta: {
          title: '用户协议设置',
          activeMenu: 'groupUserAgreement',
        },
      },
    ],
  },
]
export default Group
