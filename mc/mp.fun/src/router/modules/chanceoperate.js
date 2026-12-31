import Layout from '@/layout'
const chanceoperate = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'chanceoperate',
  alwaysShow: true,
  meta: { title: '机会操作记录', icon: 'contract' },
  children: [
    {
      path: 'ChanceOperate/List',
      name: 'ChanceOperateList',
      component: () => import('@/views/lottery/chanceoperate/list'),
      meta: { title: '机会操作记录列表', icon: 'dashboard', mall: true },

    },
  ],
}
export default chanceoperate
