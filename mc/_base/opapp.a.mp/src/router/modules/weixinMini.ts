import Layout from '@/layout/index.vue'
const weixinMini = [
  // 项目层/授权管理/微信小程序授权
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'weixin/mini',
        name: 'weixinMiniAuth',
        component: () => import('@/views/weixin/mini/index.vue'),
        meta: {
          title: '微信小程序授权',
          mall: true,
          PermissionName: 'WeixinMpConfigEdit',
        },
      },
      {
        path: 'weixin/mini/authMiddle',
        name: 'weixinMiniAuthMiddle',
        component: () => import('@/views/weixin/mini/authMiddle.vue'),
        meta: {
          title: '微信小程序授权middle',
          mall: true,
          PermissionName: 'WeixinMpConfigEdit',
        },
      },
    ],
  },
]

export default weixinMini
