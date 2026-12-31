import Layout from '@/layout'
const guess = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'Guess',
  alwaysShow: true,
  meta: { title: '竞猜抽奖', icon: 'contract' },
  children: [
    {
      path: 'Guess/List',
      name: 'GuessList',
      component: () => import('@/views/lottery/guess/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Guess/Add',
      name: 'GuessAdd',
      hidden: true,
      component: () => import('@/views/lottery/guess/add'),
      meta: { title: '竞猜>', icon: 'dashboard', mall: true, activeMenu: 'GuessIndex'  },

    },
    {
      path: 'Guess/DrawList',
      name: 'GuessDrawList',
      component: () => import('@/views/lottery/guess/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },

    },
    {
      path: 'Guess/WinList',
      name: 'GuessWinList',
      component: () => import('@/views/lottery/guess/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType:20, titleId: '我的应用'  },

    },
    {
      path: 'Guess/GlobalConfig',
      name: 'GuessGlobalConfig',
      component: () => import('@/views/lottery/guess/globalconfig'),
      meta: { title: '竞猜抽奖>全局配置', icon: 'dashboard', mall: true , titleId: '我的应用' },
    },
    {
      path: 'Guess/Index',
      name: 'GuessIndex',
      component: () => import('@/views/lottery/guess/index'),
      meta: { title: '口红机', icon: 'dashboard', mall: true , lotteryType: 20 },
    },
  ],
}
export default guess
