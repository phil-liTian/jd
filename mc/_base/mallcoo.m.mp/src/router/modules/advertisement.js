const advertisement = [
  {
    path: '/m/advertisement/index',
    name: 'index',
    component: () => import('@/views/advertisement/index'),
    meta: {
      title: '广告系统',
      auth: false,
    },
  },
  {
    path: '/m/advertisement/details',
    name: 'details',
    component: () => import('@/views/advertisement/details'),
    meta: {
      title: '广告详情', 
      auth: false,
    },
  },

  {
    path: '/m/advertisement/order/myOrder',
    name: 'myOrder',
    component: () => import('@/views/advertisement/order/myOrder'),
    meta: {
      title: '我的订单',
      auth: true,
    },
  },
  {
    path: '/m/advertisement/order/confirm',
    name: 'confirm',
    component: () => import('@/views/advertisement/order/confirm'),
    meta: {
      title: '订单确认',
      auth: true,
    },
  },
  {
    path: '/m/advertisement/order/payresult',
    name: 'payresult',
    component: () => import('@/views/advertisement/order/payresult'),
    meta: {
      title: '申请结果',
      auth: true,
    },
  },
  {
    path: '/m/advertisement/order/orderDetail',
    name: 'orderDetail',
    component: () => import('@/views/advertisement/order/orderDetail'),
    meta: {
      title: '订单详情',
      auth: true,
    },
  },
  {
    path: '/m/advertisement/order/swiftUpload',
    name: 'swiftUpload',
    component: () => import('@/views/advertisement/order/swiftUpload'),
    meta: {
      title: '汇款凭证上传',
      auth: true,
    },
  },
  {
    path: '/m/advertisement/order/dataUpload',
    name: 'dataUpload',
    component: () => import('@/views/advertisement/order/dataUpload'),
    meta: {
      title: '资料上传',
      auth: true,
    },
  },
]
export default advertisement
