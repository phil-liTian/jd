const sample = [
  {
    path: '/a/publicpage/sample',
    component: () => import('@/views/sample/index.vue'),
    meta: { title: '帮助首页' },
  },
  {
    path: '/a/publicpage/cropperSample',
    component: () => import('@/views/sample/cropperIndex.vue'),
    meta: { title: '上传文件' },
  },
]

export default sample
