const supportrouter = [
  {
    path: '/a/mdocs/Support',
    name: 'SupportLayout',
    component: () => import('@/views/Support/Layout.vue'),
    children: [
      {
        path: 'Detail',
        name: 'SupportDetail',
        component: () => import('@/views/Support/Details/index.vue'),
        meta: { name: 'supportDetail' },
      },
    ],
  },
  {
    path: '/a/mdocs/Doc',
    name: 'DocHome',
    component: () => import('@/views/Doc/Home/index.vue'),
    redirect: `/a/mdocs/Doc/Home`,
    children: [
      {
        path: 'Home',
        name: 'DocHome',
        component: () => import('@/views/Doc/Home/index.vue'),
        meta: { name: 'Home', isUnLogin: true },
      },
    ],
  },
  {
    path: '/a/mdocs/Doc',
    name: 'supportdocLayout',
    component: () => import('@/views/Support/Layout.vue'),
    children: [
      {
        path: 'Detail',
        name: 'DocDetail',
        component: () => import('@/views/Doc/Details/index.vue'),
        meta: { name: 'supportDetail', isUnLogin: true },
        children: [
          {
            path: 'Tools',
            name: 'Tools',
            component: () => import('@/views/Doc/Details/tools/index.vue'),
            meta: { name: 'Tools', isUnLogin: true },
          },
        ],
      },
    ],
  },
]

export default supportrouter
