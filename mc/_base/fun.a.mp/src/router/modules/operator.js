/** When your routing table is too long, you can split it into small modules**/

import Layout from '@/layout'
const operator = [
  {
    path: '/a/fun/Test',
    name: 'Test',
    component: Layout,
    meta: { title: '运营层示例', icon: 'list' },
    redirect: '/Test/list1',
    alwaysShow: true,
    children: [
      {
        path: 'list1',
        name: 'testlist',
        component: () => import('@/views/operator/test/list/index'),
        meta: { title: '列表', icon: 'list' },
      },
    ],
  },
]
export default operator
