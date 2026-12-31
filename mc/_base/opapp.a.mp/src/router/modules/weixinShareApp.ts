import Layout from '@/layout/index.vue'
const weixinShareApp = [
  // 运营层/共用微信公众号
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'weixin/shareApp',
        name: 'weixinShareApp',
        component: () => import('@/views/weixin/shareApp/index.vue'),
        meta: {
          title: '共用微信公众号',
          mall: false,
          PermissionName: '--',
        },
      },
      {
        path: 'weixin/shareApp/edit',
        name: 'weixinShareAppEdit',
        component: () => import('@/views/weixin/shareApp/edit.vue'),
        meta: {
          title: '共用微信公众号编辑',
          mall: false,
          activeMenu: 'weixinShareApp',
          PermissionName: '--',
        },
      },
    ],
  },
]

export default weixinShareApp
