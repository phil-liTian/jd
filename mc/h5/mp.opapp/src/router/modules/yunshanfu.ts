import Layout from '@/layout/index.vue'
const yunshanfu = [
  // 商场层/授权管理/云闪付授权
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'yunshanfu',
        name: 'yunshanfuAuth',
        component: () => import('@/views/yunshanfu/index.vue'),
        meta: {
          title: '云闪付授权',
          mall: true,
          PermissionName: 'YunShanFuAppConfigEdit',
        },
      },
    ],
  },
]

export default yunshanfu
