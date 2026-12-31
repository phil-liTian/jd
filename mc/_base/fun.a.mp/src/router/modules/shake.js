import Layout from '@/layout'
const shake = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'shake',
  alwaysShow: true,
  meta: { title: '摇一摇', icon: 'contract' },
  children: [
    {
      path: 'Shake/List',
      name: 'ShakeList',
      component: () => import('@/views/lottery/shake/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true },

    },
    {
      path: 'Shake/Add',
      name: 'ShakeAdd',
      hidden: true,
      component: () => import('@/views/lottery/shake/add'),
      meta: { title: '幸运摇一摇>', icon: 'dashboard', mall: true, activeMenu: 'ShakeIndex' },

    },
    {
      path: 'Shake/WinList',
      name: 'ShakeWinList',
      component: () => import('@/views/lottery/shake/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 7 },

    },
    {
      path: 'Shake/DrawList',
      name: 'ShakekDrawList',
      component: () => import('@/views/lottery/shake/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true},
    },
    {
      path: 'Shake/Index',
      name: 'ShakeIndex',
      component: () => import('@/views/lottery/shake/index'),
      meta: { title: '幸运摇一摇', icon: 'dashboard', mall: true, lotteryType: 7  },

    },
  ],
}
export default shake
