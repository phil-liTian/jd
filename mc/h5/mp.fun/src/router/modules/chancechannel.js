import Layout from '@/layout'
const chancechannel = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'chancechannel',
  alwaysShow: true,
  meta: { title: '机会渠道', icon: 'contract' },
  children: [
    {
      path: 'ChanceChannel/List',
      name: 'ChanceChannelList',
      component: () => import('@/views/lottery/chancechannel/list'),
      meta: { title: '机会渠道列表', icon: 'dashboard' },

    },
  ],
}
export default chancechannel
