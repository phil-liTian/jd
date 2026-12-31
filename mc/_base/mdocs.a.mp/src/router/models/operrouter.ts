const operrouter = [
  {
    path: '/a/mdocs/Oper',
    name: 'OperLayout',
    component: () => import('@/layout/index.vue'),
    redirect: '/a/mdocs/Oper/doclist',
    children: [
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
