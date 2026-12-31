import Layout from '@/layout/index.vue'
const Market = [
  {
    path: '/a/marketing',
    component: Layout,
    redirect: '/a/marketing/index',
    children: [
      {
        path: 'index',
        name: 'MarketIndex',
        component: () => import('@/views/market/index.vue'),
        meta: {
          title: '营销活动',
          mall: true,
        },
      },
      {
        path: 'detail',
        name: 'MarketDetail',
        component: () => import('@/views/market/detail.vue'),
        meta: {
          title: '活动详情',
          mall: true,
          activeMenu: 'MarketIndex',
        },
      },
    ],
  },
]

export default Market
