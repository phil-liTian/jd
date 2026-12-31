import Layout from '@/layout'
const fortune = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'fortune',
  alwaysShow: true,
  meta: { title: '抽奖管理', icon: 'contract' },
  children: [
    {
      path: 'Fortune/List',
      name: 'fortuneManage',
      component: () => import('@/views/lottery/fortune/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true , titleId: '我的应用' },
    },
    {
      path: 'Fortune/Add',
      name: 'fortuneAdd',
      hidden: true,
      component: () => import('@/views/lottery/fortune/add'),
      meta: { title: '幸运抽奖>', icon: 'dashboard', mall: true ,activeMenu: 'FortuneIndex'},
    },
    {
      path: 'Fortune/WinList',
      name: 'winrecordManage',
      component: () => import('@/views/lottery/fortune/winrecordlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true,lotteryType:1, titleId: '我的应用'  },
    },
    {
      path: 'DrawRecord/List',
      name: 'DrawRecordManage',
      component: () => import('@/views/lottery/fortune/drawrecordlist'),
      meta: { title: '抽奖记录', icon: 'dashboard' ,mall:true, titleId: '我的应用' },
    },
    {
      path: 'Fortune/Index',
      name: 'FortuneIndex',
      component: () => import('@/views/lottery/fortune/index'),
      meta: { title: '幸运抽奖', icon: 'dashboard', mall: true , lotteryType: 1 },
    },

  ],
}
export default fortune
