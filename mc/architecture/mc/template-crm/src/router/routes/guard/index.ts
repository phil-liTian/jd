import type { Router } from 'vue-router';

export function setupRouterGuard(router: Router) {
  createBaseGuard(router);
}

function createBaseGuard(router: Router) {
  // 路由守卫
  router.beforeEach((to, from, next) => {
    // 设置页面标题
    if (to.meta?.title) {
      document.title = `${to.meta.title} - CRM Template`;
    } else {
      document.title = 'CRM Template';
    }

    next();
  });
}
