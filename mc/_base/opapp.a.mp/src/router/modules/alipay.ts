import Layout from '@/layout/index.vue'
const alipay = [
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'alipay/app',
        name: 'alipayApp',
        component: () => import('@/views/alipay/app/index.vue'),
        meta: {
          title: '支付宝第三方授权',
          mall: false,
          // 默认为--，指定仅为了解决当没有菜单直接url访问时页面体验更好（多一项配置，不大建议）
          PermissionName: 'AliAppAuthList',
        },
      },
      {
        path: 'alipay/app/edit',
        name: 'alipayAppEdit',
        component: () => import('@/views/alipay/app/edit.vue'),
        meta: {
          title: '支付宝第三方授权编辑',
          mall: false,
          activeMenu: 'alipayApp',
          PermissionName: 'AliAppAuthEdit',
        },
      },
    ],
  },
]

export default alipay
