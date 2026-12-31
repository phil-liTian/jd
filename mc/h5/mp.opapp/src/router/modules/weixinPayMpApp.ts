import Layout from '@/layout/index.vue'
const weixinPayMpApp = [
  // 运营层/微信支付公众号
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'weixin/payMpApp',
        name: 'weixinPayMpApp',
        component: () => import('@/views/weixin/payMpApp/index.vue'),
        meta: {
          title: '微信支付公众号',
          mall: false,
          PermissionName: '--',
        },
      },
      {
        path: 'weixin/payMpApp/authMiddle',
        name: 'weixinPayMpAppAuthMiddle',
        component: () => import('@/views/weixin/payMpApp/authMiddle.vue'),
        meta: {
          title: '微信支付公众号middle',
          mall: false,
          PermissionName: '--',
        },
      },
    ],
  },
]

export default weixinPayMpApp
