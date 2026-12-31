import Layout from '@/layout'
const twist = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'twist',
  alwaysShow: true,
  meta: { title: '扭蛋机', icon: 'contract' },
  children: [
    {
      path: 'Twist/List',
      name: 'TwistList',
      component: () => import('@/views/lottery/twist/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true, titleId: '我的应用'  },

    },
    {
      path: 'Twist/Add',
      name: 'TwistAdd',
      hidden: true,
      component: () => import('@/views/lottery/twist/add'),
      meta: { title: '扭蛋机>', icon: 'dashboard', mall: true, activeMenu: 'TwistList' , titleId: '我的应用' },

    },
    {
      path: 'Twist/WinList',
      name: 'TwistWinList',
      component: () => import('@/views/lottery/twist/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 4, titleId: '我的应用'  },

    },
    {
      path: 'Twist/DrawList',
      name: 'TwistkDrawList',
      component: () => import('@/views/lottery/twist/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
  ],
}
export default twist
