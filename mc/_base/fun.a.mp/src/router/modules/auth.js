/** When your routing table is too long, you can split it into small modules**/
/**
 * Code: 320  Message: "您还未开通此服务"
 * Code: 321  Message: "该项目未购买该插件"
 * x 您的系统已被冻结,请立即联系您的客户经理
 */

import Layout from '@/layout'
const demo = [
  {
    path: '/a/fun/nopurchased',
    component: Layout,
    children: [
      {
        path: 'index',
        component: () => import('@/views/auth/nopurchased'),
        meta: { title: '您还未开通此服务', icon: 'list', mall: true },
      },
    ],
    // hidden: true,
  },
  {
    path: '/a/fun/noauth',
    component: Layout,
    children: [
      {
        path: 'index',
        component: () => import('@/views/auth/noauth'),
        meta: { title: '暂无权限', icon: 'list' },
      },
      {
        path: 'mallIndex',
        component: () => import('@/views/auth/noauth'),
        meta: { title: '暂无权限', icon: 'list', mall: true },
      },
    ],
    // hidden: true,
  },
]
export default demo
