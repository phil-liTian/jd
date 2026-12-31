const ai = [
  {
    path: '/a/publicpage/ai',
    component: () => import('@/views/ai/index.vue'),
    meta: { title: 'ai助手' },
  },
  {
    path: '/a/publicpage/aitest',
    component: () => import('@/views/ai/test.vue'),
    meta: { title: 'ai助手调用演示' },
  },
]

export default ai
