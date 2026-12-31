import type { Router } from 'vue-router';
import { createPermission } from './permission';

export function setupRouterGuard(router: Router) {
  createBaseGuard(router);
  // 处理权限
  createPermission(router);
}

function createBaseGuard(router: Router) {
  // 路由守卫
  router.beforeEach((to, from, next) => {
    console.log('TODO', from);

    // 设置页面标题
    if (to.meta?.title) {
      document.title = `${to.meta.title} - MP Template`;
    } else {
      document.title = 'MP Template';
    }

    next();
  });
}
