import Layout from '@/layout'
const chancegiveorder = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'chancegiveorder',
  alwaysShow: true,
  meta: { title: '机会订单发放', icon: 'contract' },
  children: [
    {
      path: 'ChanceGiveOrder/List',
      name: 'ChanceGiveOrderList',
      component: () => import('@/views/lottery/chancegiveorder/list'),
      meta: { title: '机会订单发放列表', icon: 'dashboard', mall: true },

    },
  ],
}
export default chancegiveorder
