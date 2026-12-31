import Layout from '@/layout'
const smash = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'smash',
  alwaysShow: true,
  meta: { title: '砸金蛋', icon: 'contract' },
  children: [
    {
      path: 'Smash/List',
      name: 'SmashList',
      component: () => import('@/views/lottery/smash/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Smash/Add',
      name: 'SmashAdd',
      hidden: true,
      component: () => import('@/views/lottery/smash/add'),
      meta: { title: '砸金蛋>', icon: 'dashboard', mall: true, activeMenu: 'SmashIndex' },

    },
    {
      path: 'Smash/WinList',
      name: 'SmashWinList',
      component: () => import('@/views/lottery/smash/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 3, titleId: '我的应用'  },

    },
    {
      path: 'Smash/DrawList',
      name: 'SmashkDrawList',
      component: () => import('@/views/lottery/smash/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
    {
      path: 'Smash/Index',
      name: 'SmashIndex',
      component: () => import('@/views/lottery/smash/index'),
      meta: { title: '砸金蛋', icon: 'dashboard', mall: true , lotteryType: 3 },
    },
  ],
}
export default smash
