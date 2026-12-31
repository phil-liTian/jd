import Layout from '@/layout'
const Xbox = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'Xbox',
  alwaysShow: true,
  meta: { title: '盲盒', icon: 'contract' },
  children: [
    {
      path: 'Xbox/GlobalConfig',
      name: 'XboxGlobalConfig',
      component: () => import('@/views/lottery/xbox/globalconfig'),
      meta: { title: '盲盒机>全局配置', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Xbox/List',
      name: 'XboxList',
      component: () => import('@/views/lottery/xbox/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Xbox/Add',
      name: 'XboxAdd',
      hidden: true,
      component: () => import('@/views/lottery/xbox/add'),
      meta: { title: '盲盒>', icon: 'dashboard', mall: true, activeMenu: 'XboxIndex' },

    },
    {
      path: 'Xbox/WinList',
      name: 'XboxWinList',
      component: () => import('@/views/lottery/xbox/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType:6, titleId: '我的应用'  },

    },
    {
      path: 'Xbox/DrawList',
      name: 'XboxDrawList',
      component: () => import('@/views/lottery/xbox/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
    {
      path: 'Xbox/Index',
      name: 'XboxIndex',
      component: () => import('@/views/lottery/xbox/index'),
      meta: { title: '盲盒', icon: 'dashboard', mall: true , lotteryType: 6 },

    },
  ]
}
export default Xbox
