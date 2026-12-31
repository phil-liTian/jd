import Layout from '@/layout/index.vue'
const Sample = [
  {
    path: '/a/console/base',
    // path: '/a/org/base',
    component: Layout,
    children: [
      {
        path: 'sampleindex',
        name: 'SampleIndex',
        component: () => import('@/views/sample/index.vue'),
        meta: {
          title: '页面示例',
        },
      },
      {
        path: 'sampledetail',
        name: 'SampleDetail',
        component: () => import('@/views/sample/detail.vue'),
        meta: {
          title: '页面示例',
          mall: true,
        },
      },
    ],
  },
]
export default Sample
