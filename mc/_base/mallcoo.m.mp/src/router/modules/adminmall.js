const adminmall = [
  {
    path: '/m/adminmall/sendgood',
    component: () => import('@/views/adminmall/sendgood'),
    meta: { title: '发货单', icon: 'list', auth: false, keepAlive: false },
  },
  {
    path: '/m/adminmall/deposit',
    component: () => import('@/views/adminmall/deposit'),
    meta: { title: '寄存单', icon: 'list', auth: false, keepAlive: false },
  },
  {
    path: '/m/adminmall/index',
    component: () => import('@/views/adminmall/index'),
    meta: { title: '定制详情', icon: 'list', auth: false, keepAlive: false },
  },
  {
    path: '/m/adminmall/list',
    component: () => import('@/views/adminmall/list'),
    meta: { title: '定制单列表', icon: 'list', auth: false, keepAlive: false },
  }
]
export default adminmall
