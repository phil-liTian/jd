import Layout from '@/layout'
const rotary = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'rotary',
  alwaysShow: true,
  meta: { title: '大转盘', icon: 'contract' },
  children: [
    {
      path: 'Rotary/List',
      name: 'RotaryList',
      component: () => import('@/views/lottery/rotary/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true  },

    },
    {
      path: 'Rotary/Add',
      name: 'RotaryAdd',
      hidden: true,
      component: () => import('@/views/lottery/rotary/add'),
      meta: { title: '幸运大转盘>', icon: 'dashboard', mall: true, activeMenu: 'RotaryIndex'  },

    },
    {
      path: 'Rotary/WinList',
      name: 'RotaryWinList',
      component: () => import('@/views/lottery/rotary/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 5 , titleId: '我的应用' },

    },
    {
      path: 'Rotary/DrawList',
      name: 'RotarykDrawList',
      component: () => import('@/views/lottery/rotary/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
    {
      path: 'Rotary/Index',
      name: 'RotaryIndex',
      component: () => import('@/views/lottery/rotary/index'),
      meta: { title: '幸运大转盘', icon: 'dashboard', mall: true, lotteryType: 5  },

    },
  ],
}
export default rotary
