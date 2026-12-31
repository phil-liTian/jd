import Layout from '@/layout'
const lottery = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'lottery',
  alwaysShow: true,
  meta: { title: '活动管理', icon: 'contract' },
  children: [
    {
      path: 'Game/Index',
      name: 'GameIndex',
      component: () => import('@/views/lottery/game/index'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true ,game:'rotary', titleId: '我的应用' },
    },
  ],
}
export default lottery
