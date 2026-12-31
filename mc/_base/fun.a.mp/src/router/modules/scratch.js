import Layout from '@/layout'
const scratch = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'scratch',
  alwaysShow: true,
  meta: { title: '大转盘', icon: 'contract' },
  children: [
    {
      path: 'Scratch/List',
      name: 'ScratchList',
      component: () => import('@/views/lottery/scratch/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true },

    },
    {
      path: 'Scratch/Add',
      name: 'ScratchAdd',
      hidden: true,
      component: () => import('@/views/lottery/scratch/add'),
      meta: { title: '幸运刮刮乐>', icon: 'dashboard', mall: true, activeMenu: 'ScratchIndex' },

    },
    {
      path: 'Scratch/WinList',
      name: 'ScratchWinList',
      component: () => import('@/views/lottery/scratch/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 8 },

    },
    {
      path: 'Scratch/DrawList',
      name: 'ScratchkDrawList',
      component: () => import('@/views/lottery/scratch/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true},
    },
    {
      path: 'Scratch/Index',
      name: 'ScratchIndex',
      component: () => import('@/views/lottery/scratch/index'),
      meta: { title: '幸运刮刮乐', icon: 'dashboard', mall: true, lotteryType: 8  },

    },
  ],
}
export default scratch
