import Layout from '@/layout/index.vue'
const Group = [
  {
    path: '/a/console/datalist',
    // path: '/a/org/datalist',
    component: Layout,
    redirect: '/list',
    children: [
      {
        path: 'list',
        name: 'dataList',
        component: () => import('@/views/datalist/index.vue'),
        meta: {
          title: '基础数据字典管理',
        },
      },
    ],
  },
]

export default Group
