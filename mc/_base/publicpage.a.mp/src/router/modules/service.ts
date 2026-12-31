const service = [
  {
    path: '/a/publicpage/service',
    component: () => import('@/views/service/index.vue'),
    meta: { title: '帮助首页' },
  },
  {
    path: '/a/publicpage/servicedetail',
    name: 'ServiceDetail',
    component: () => import('@/views/service/detail.vue'),
    meta: { title: '帮助详情' },
  },
]
export default service
