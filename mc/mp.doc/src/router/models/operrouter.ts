const operrouter = [
  {
    path: '/a/mdocs/Oper',
    name: 'OperLayout',
    component: () => import('@/views/Oper/Layout.vue'),
    redirect: '/a/mdocs/Oper/doclist',
    children: [
      {
        path: 'doctest',
        name: 'doctest',
        component: () => import('@/views/Oper/Doc/List/doctest.vue'),
        meta: { name: 'doctest', mall: true },
      },
      {
        path: 'doclist',
        name: 'doclist',
        component: () => import('@/views/Oper/Doc/List/index.vue'),
        meta: { name: 'doclist' },
      },
      {
        path: 'Markdown',
        name: 'Markdown',
        component: () => import('@/views/Oper/Doc/Markdown/index.vue'),
        meta: { name: 'Markdown', activeMenu: 'doclist' },
      },
      {
        path: 'DocsServiceList',
        name: 'DocsServiceList',
        component: () => import('@/views/Oper/Doc/DocsServiceList/index.vue'),
        meta: { name: 'DocsServiceList' },
      },
    ],
  },
]

export default operrouter
