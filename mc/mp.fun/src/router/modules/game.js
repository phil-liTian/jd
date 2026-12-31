import Layout from '@/layout'
const game = {
  path: '/a/fun/game',
  component: Layout,
  redirect: '/a/fun/game/list',
  name: 'game',
  alwaysShow: true,
  meta: { title: '游戏配置', icon: 'contract' },
  children: [
    {
      path: 'list',
      name: 'gamelist',
      component: () => import('@/views/game/list'),
      meta: { title: '游戏配置列表', icon: 'dashboard' },
    },
  ],
}
export default game
