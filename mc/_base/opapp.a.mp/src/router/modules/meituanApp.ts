import Layout from '@/layout/index.vue'
const meituanApp = [
  // 项目层/授权管理/美团应用授权
  {
    path: '/a/opapp',
    component: Layout,
    children: [
      {
        path: 'meituan/app',
        name: 'meituanAppAuth',
        component: () => import('@/views/meituan/app/index.vue'),
        meta: {
          title: '美团应用授权',
          mall: true,
          PermissionName: 'MeituanAppAuth',
        },
      },
      {
        path: 'meituan/app/authMiddlev2',
        name: 'meituanAppAuthMiddle',
        component: () => import('@/views/meituan/app/authMiddlev2.vue'),
        meta: {
          title: '美团应用授权middle',
          mall: true,
          PermissionName: 'MeituanAppAuth',
        },
      },
    ],
  },
]

export default meituanApp
