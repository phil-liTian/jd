/** When your routing table is too long, you can split it into small modules**/
/**
 */

const appstore = [
  {
    path: '/m/appstore/home/index',
    component: () => import('@/views/appstore/home/index'),
    meta: { title: '应用市场', icon: 'list', auth: false, keepAlive: true },
    // hidden: true,
  },
  {
    path: '/m/appstore/home/experience',
    component: () => import('@/views/appstore/home/experience'),
    meta: { title: '应用市场', icon: 'list', auth: false, keepAlive: true },
    // hidden: true,
  },
  {
    path: '/m/appstore/home/detail',
    component: () => import('@/views/appstore/home/detail'),
    meta: { title: '', icon: 'detail', auth: false ,id: '', sn: ''},
    // hidden: true,
  }
]
export default appstore
