const mobilerouter = [
  {
    path: '/a/mdocs/mobile',
    name: 'mobileLayout',
    component: () => import('@/views/Mobile/Layout.vue'),
    children: [
      {
        path: 'home',
        name: 'home',
        component: () => import('@/views/Mobile/Home/index.vue'),
        meta: { name: 'mobiletHome', },
      },{
        path: 'detail',
        name: 'detail',
        component: () => import('@/views/Mobile/Details/index.vue'),
        meta: { name: 'mobileDetail', },
      },
    ],
  },
]

export default mobilerouter
