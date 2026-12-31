/*
 * @Author: phil
 * @Date: 2025-11-25 11:26:45
 */
import type { RouteRecordRaw } from 'vue-router';

const roleRoutes: RouteRecordRaw[] = [
  {
    path: '/role',
    name: 'Role',
    component: () => import('@/views/role/index.vue'),
    meta: {
      title: '角色',
    },
  },
];

export default roleRoutes;
