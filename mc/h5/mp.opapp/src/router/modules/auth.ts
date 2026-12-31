/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该商场未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from '@/layout/index.vue'
const auth = [
  {
    path: '/a/opapp/nopurchased',
    component: Layout,
    children: [
      {
        path: 'index',
        component: () => import('@/views/auth/nopurchased.vue'),
        meta: { title: '您还未开通此服务', icon: 'list', PermissionName: '--' },
      },
    ],
  },
  {
    path: '/a/opapp/noauth',
    component: Layout,
    children: [
      {
        path: 'index',
        component: () => import('@/views/auth/noauth.vue'),
        meta: { title: '暂无权限', icon: 'list', PermissionName: '--' },
      },
    ],
  },
]
export default auth
