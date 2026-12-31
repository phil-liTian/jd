import Layout from '@/layout'
const prize = {
  path: '/a/fun/Store',
  component: Layout,
  name: 'prizecenter',
  alwaysShow: true,
  meta: { title: '奖品中心', icon: 'contract' },
  children: [
    {
      path: 'Prize/List',
      name: 'prizeManage',
      component: () => import('@/views/prizecenter/prize/list'),
      meta: { title: '奖品管理', icon: 'dashboard', mall: true },
    },

    {
      path: 'Prize/Add',
      name: 'prizeAdd',
      component: () => import('@/views/prizecenter/prize/add'),
      hidden: true,
      meta: { title: '奖品新增', icon: 'dashboard', mall: true, activeMenu: 'prizeManage' },
    },
  ],
}
export default prize
