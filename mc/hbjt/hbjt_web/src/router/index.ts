import { createRouter, createWebHistory, RouteRecordRaw } from 'vue-router';
import AuthUtils from '@/utils/auth';
import MALL from './mall';

export const routes:any = [
  {
    path: '/login',
    component: () => import('@/pages/Login.vue'),
    keepAlive: false,
  },
  {
    component: () => import('@/layouts/LzDefaultLayout.vue'),
    name: '首页',
    children: [
      {
        path: '/:pathMatch(.*)',
        name: '404',
        component: () => import('@/pages/NotFound.vue'),
      },
      {
        path: '/home',
        name: '首页',
        component: () => import('@/pages/Home.vue'),
      },
    ],
  },
  ...MALL,
];
const router = createRouter({
  history: createWebHistory(import.meta.env.VITE_APP_PUBLIC_PATH),
  routes,
});

router.beforeEach(async (to, from) => {
  if (!to.path.startsWith('/login')) {
    const isLogin = await AuthUtils.isLogin();
    if (!isLogin) {
      await AuthUtils.toLogin();
      // 返回 false 以取消导航
      return false;
    }
  }
  return true;
});
export default router;
