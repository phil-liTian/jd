import Layout from '@/layout'
const command = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'command',
  alwaysShow: true,
  meta: { title: '口令抽奖', icon: 'contract' },
  children: [
    {
      path: 'Command/List',
      name: 'CommandList',
      component: () => import('@/views/lottery/command/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Command/Add',
      name: 'CommandAdd',
      hidden: true,
      component: () => import('@/views/lottery/command/add'),
      meta: { title: '口令抽奖>', icon: 'dashboard', mall: true, activeMenu: 'CommandIndex'},

    },
    {
      path: 'Command/WinList',
      name: 'CommandWinList',
      component: () => import('@/views/lottery/command/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 5 , titleId: '我的应用' },

    },
    {
      path: 'Command/DrawList',
      name: 'CommandkDrawList',
      component: () => import('@/views/lottery/command/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
    {
      path: 'Command/Index',
      name: 'CommandIndex',
      component: () => import('@/views/lottery/command/index'),
      meta: { title: '口令抽奖', icon: 'dashboard', mall: true , lotteryType: 11 },
    },
  ],
}
export default command
