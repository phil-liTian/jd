/** When your routing table is too long, you can split it into small modules**/

import Layout from '@/layout'
const demo = [
  {
    path: '/a/fun/Mall/demo',
    name: 'MallDemo',
    component: Layout,
    meta: { title: '公共示例', icon: 'list' },
    redirect: '/Mall/demo/list1',
    alwaysShow: true,
    children: [
      {
        path: 'list1',
        name: 'MallDemoList1',
        component: () => import('@/views/demo/list'),
        meta: { title: '列表', icon: 'list', mall: true },
      },
      {
        path: 'list2',
        name: 'MallDemoList2',
        component: () => import('@/views/demo/list2'),
        meta: { title: '列表', icon: 'list', mall: true },
      },
    ],
  },
]
export default demo
