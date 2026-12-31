import Layout from '@/layout/index.vue'
// 商场层/授权管理/应用授权管理
const weixinMpApp = [
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'weixin/mpApp',
        name: 'weixinMpApp',
        component: () => import('@/views/weixin/mpApp/index.vue'),
        meta: {
          title: '应用授权管理',
          mall: true,
          PermissionName: 'WeixinMpConfigEdit',
        },
      },
      // 以下是各类授权中间跳转页
      {
        path: 'weixin/mpApp/authMiddle',
        name: 'weixinMpAppAuthMiddle',
        component: () => import('@/views/weixin/mpApp/authMiddle.vue'),
        meta: {
          title: '微信服务号授权middle',
          mall: true,
          PermissionName: 'WeixinMpConfigEdit',
        },
      },
      {
        path: 'meituan/authMiddle',
        name: 'meituanAuthMiddle',
        component: () => import('@/views/meituan/authMiddle.vue'),
        meta: {
          title: '点评授权middle',
          mall: true,
          PermissionName: 'WeixinMpConfigEdit',
        },
      },
      {
        path: 'taobao/authMiddle',
        name: 'taobaoAuthMiddle',
        component: () => import('@/views/taobao/authMiddle.vue'),
        meta: {
          title: '淘宝授权middle',
          mall: true,
          PermissionName: 'WeixinMpConfigEdit',
        },
      },
    ],
  },
]

export default weixinMpApp
