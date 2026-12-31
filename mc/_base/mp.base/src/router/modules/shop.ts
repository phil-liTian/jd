import Layout from '@/layout/index.vue'
const ProjectPage = [
  {
    path: '/a/console/shop',
    // path: '/a/org/shop',
    component: Layout,
    redirect: '/shop/list',
    children: [
      {
        path: 'list',
        name: 'ShopList',
        component: () => import('@/views/shop/index.vue'),
        meta: {
          title: '商户列表',
        },
      },
      {
        path: 'detail',
        name: 'ShopDetail',
        component: () => import('@/views/shop/detail.vue'),
        meta: {
          title: '商户详情',
          activeMenu: 'ShopList',
        },
      },
      {
        path: 'idmanage',
        name: 'Idmanage',
        component: () => import('@/views/shop/idmanage.vue'),
        meta: {
          title: '商户外部id管理',
          activeMenu: 'Idmanage',
        },
      },
    ],
  },
]

export default ProjectPage
