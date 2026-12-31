import Layout from '@/layout'
const scroll = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'scroll',
  alwaysShow: true,
  meta: { title: '幸运滚滚乐', icon: 'contract' },
  children: [
    {
      path: 'Scroll/List',
      name: 'ScrollList',
      component: () => import('@/views/lottery/scroll/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true },

    },
    {
      path: 'Scroll/Add',
      name: 'ScrollAdd',
      hidden: true,
      component: () => import('@/views/lottery/scroll/add'),
      meta: { title: '幸运滚滚乐>', icon: 'dashboard', mall: true, activeMenu: 'ScrollIndex' },

    },
    {
      path: 'Scroll/WinList',
      name: 'ScrollWinList',
      component: () => import('@/views/lottery/scroll/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 8 },

    },
    {
      path: 'Scroll/DrawList',
      name: 'ScrollkDrawList',
      component: () => import('@/views/lottery/scroll/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true},
    },
    {
      path: 'Scroll/Index',
      name: 'ScrollIndex',
      component: () => import('@/views/lottery/scroll/index'),
      meta: { title: '幸运滚滚乐', icon: 'dashboard', mall: true, lotteryType: 9  },

    },
  ],
}
export default scroll
