import type { Router } from 'vue-router';
import { useTabsStore } from '@s/modules/tabs';
import { useUserStore } from '@s/modules/user';

export function setupRouterGuard(router: Router) {
  createBaseGuard(router);
}

function createBaseGuard(router: Router) {
  // 路由守卫
  router.beforeEach(async (to, _from, next) => {
    // 设置页面标题
    if (to.meta?.title) {
      document.title = `${to.meta.title} - Model Scope`;
    } else {
      document.title = 'Model Scope';
    }

    const userStore = useUserStore();
    const requiresModelScopeRead =
      to.path.startsWith('/evaluation/') || to.path.startsWith('/model/');
    if (requiresModelScopeRead && !userStore.authLoaded) {
      await userStore.loadAuth().catch(() => undefined);
    }

    // 只有权限接口已明确返回无 READ 权限时才拦截。
    // 加载失败时 auth 为 null，由后端业务接口执行最终鉴权。
    const hasConfirmedAuth =
      userStore.authLoaded && !userStore.authLoadFailed && userStore.auth !== null;
    if (requiresModelScopeRead && hasConfirmedAuth && !userStore.canReadScope) {
      next({ name: 'Home' });
      return;
    }
    // 多标签页：记录访问过的路由（关闭外壳的页面不入标签栏）
    if (to.meta?.layout !== false && to.name) {
      useTabsStore().addTab(to);
    }

    next();
  });
}
