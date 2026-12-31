import Layout from '@/layout/index.vue'
const douyinMini = [
  // 项目层/授权管理/抖音小程序授权
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'douyin/mini',
        name: 'douyinMiniAuth',
        component: () => import('@/views/douyin/mini/index.vue'),
        meta: {
          title: '抖音小程序授权',
          mall: true,
          PermissionName: 'DouyinMiniAuth',
        },
      },
      {
        path: 'douyin/mini/authMiddle',
        name: 'douyinMiniAuthMiddle',
        component: () => import('@/views/douyin/mini/authMiddle.vue'),
        meta: {
          title: '抖音小程序授权middle',
          mall: true,
          PermissionName: 'DouyinMiniAuth',
        },
      },
    ],
  },
]

export default douyinMini
