import Layout from '@/layout'
const mission = {
  path: '/a/fun/Lottery',
  component: Layout,
  name: 'mission',
  alwaysShow: true,
  meta: { title: '任务抽奖', icon: 'contract' },
  children: [
    {
      path: 'Mission/List',
      name: 'missionList',
      component: () => import('@/views/lottery/mission/list'),
      meta: { title: '活动管理', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Mission/Add',
      name: 'MissionAdd',
      hidden: true,
      component: () => import('@/views/lottery/mission/add'),
      meta: { title: '任务抽奖>', icon: 'dashboard', mall: true, activeMenu: 'MissionIndex' },

    },
    {
      path: 'Mission/WinList',
      name: 'missionWinList',
      component: () => import('@/views/lottery/mission/winlist'),
      meta: { title: '中奖记录', icon: 'dashboard', mall: true, lotteryType: 10 , titleId: '我的应用' },

    },
    {
      path: 'Mission/GlobalConfig',
      name: 'missionGlobalConfig',
      component: () => import('@/views/lottery/mission/globalconfig'),
      meta: { title: '任务抽奖>全局配置', icon: 'dashboard', mall: true , titleId: '我的应用' },

    },
    {
      path: 'Mission/DrawList',
      name: 'MissionDrawList',
      component: () => import('@/views/lottery/mission/drawlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
    {
      path: 'Mission/JoinList',
      name: 'MissionJoinList',
      component: () => import('@/views/lottery/mission/missionjoinlist'),
      meta: { title: '参与记录', icon: 'dashboard', mall: true, titleId: '我的应用' },
    },
    {
      path: 'Mission/Index',
      name: 'MissionIndex',
      component: () => import('@/views/lottery/mission/index'),
      meta: { title: '任务抽奖', icon: 'dashboard', mall: true , lotteryType: 10 },
    },
  ],
}
export default mission
