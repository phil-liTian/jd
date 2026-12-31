/*
 * @Author: phil
 * @Date: 2025-11-25 11:26:45
 */
import type { RouteRecordRaw } from 'vue-router';

const roleRoutes: RouteRecordRaw[] = [
  {
    path: '/user',
    name: 'User',
    component: () => import('@/views/user/index.vue'),
    meta: {
      title: '用户',
    },
  },
];

export default roleRoutes;
