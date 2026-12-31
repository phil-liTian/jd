import type { RouteRecordRaw } from 'vue-router';

const demoRoutes: RouteRecordRaw[] = [
  {
    path: '/demo',
    name: 'Demo',
    component: () => import('@/views/demo/DemoPage.vue'),
    meta: {
      title: '演示页面',
    },
  },
];

export default demoRoutes;
