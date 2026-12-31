import Layout from '@/layout/index.vue'
const configure = [
  {
    path: '/a/console/configure',
    // path: '/a/org/configure',
    component: Layout,
    redirect: '/mallCategory',
    children: [
      {
        path: 'mallCategory',
        name: 'mallCategory',
        component: () => import('@/views/configure/mallCategory.vue'),
        meta: {
          title: '业态配置',
          mall: true,
        },
      },
      {
        path: 'mallCategoryAdd',
        name: 'mallCategoryAdd',
        component: () => import('@/views/configure/mallCategoryAdd.vue'),
        meta: {
          title: '新增业态',
          mall: true,
        },
      },
      {
        path: 'floorConfig',
        name: 'floorConfig',
        component: () => import('@/views/configure/floorConfig.vue'),
        meta: {
          title: '楼层配置',
          mall: true,
          activeMenu: 'floorConfig',
        },
      },
      {
        path: 'blockConfig',
        name: 'blockConfig',
        component: () => import('@/views/configure/blockConfig.vue'),
        meta: {
          title: '街区配置',
          mall: true,
          activeMenu: 'blockConfig',
        },
      },
      {
        path: 'blockFloorConfig',
        name: 'blockFloorConfig',
        component: () => import('@/views/configure/blockFloorConfig.vue'),
        meta: {
          title: '街区楼层配置',
          mall: true,
          activeMenu: 'blockFloorConfig',
        },
      },
    ],
  },
]
export default configure
