import Layout from '@/layout'
const lottery = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'lipStick',
  alwaysShow: true,
  meta: { title: '口红机管理', icon: 'contract' },
  children: [
    {
      path: 'Lipstick/Config',
      name: 'LipstickConfig',
      component: () => import('@/views/lottery/lipstick/config'),
      meta: { title: '全局配置', icon: 'dashboard', mall: true , titleId: '我的应用' },
    },
    {
      path: 'Lipstick/PassRecordList',
      name: 'PassRecordList',
      component: () => import('@/views/lottery/lipstick/passrecordlist'),
      meta: { title: '闯关纪录', icon: 'dashboard', mall: true, titleId: '我的应用'  },
    },
    {
      path: 'Lipstick/List',
      name: 'LipstickList',
      component: () => import('@/views/lottery/lipstick/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Lipstick/Add',
      name: 'LipstickAdd',
      hidden: true,
      component: () => import('@/views/lottery/lipstick/add'),
      meta: { title: '口红机>', icon: 'dashboard', mall: true, activeMenu: 'LipstickIndex'},

    },
    {
      path: 'Lipstick/WinList',
      name: 'LipstickWinList',
      component: () => import('@/views/lottery/lipstick/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 2, titleId: '我的应用'  },

    },
    {
      path: 'Lipstick/DrawList',
      name: 'LipstickDrawList',
      component: () => import('@/views/lottery/lipstick/drawdist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
    {
      path: 'Lipstick/Index',
      name: 'LipstickIndex',
      component: () => import('@/views/lottery/lipstick/index'),
      meta: { title: '口红机', icon: 'dashboard', mall: true , lotteryType: 2 },
    },
  ],
}
export default lottery
