const sample = [
  {
    path: '/a/publicpage/cropper',
    component: () => import('@/views/cropper/index.vue'),
    meta: { title: '帮助首页' },
  },
  {
    path: '/a/publicpage/cropperIndex',
    component: () => import('@/views/cropperIndex/index.vue'),
    meta: { title: '帮助首页' },
  },
]

export default sample
