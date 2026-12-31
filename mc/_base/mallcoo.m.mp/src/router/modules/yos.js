const router = [
  {
    path: '/m/yos/shopping/customservice',
    component: () => import('@/views/yos/shopping/customservice'),
    meta: { title: '订货单列表', icon: 'list', auth: true, keepAlive: true },
  },
]
export default router
