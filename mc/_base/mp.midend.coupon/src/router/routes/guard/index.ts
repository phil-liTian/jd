import type { Router, RouteLocationRaw } from 'vue-router';
import { useUserStoreWithOut } from '@s/modules/user';
import { checkPermission } from '@/utils/permission';
import { getCookie } from '@/utils/storage';

/** 登录态 cookie 名（与基座 SSO 写入的 mp_session 一致；v.mp.mallcoo.cn 同源同 cookie） */
const TOKEN_COOKIE_KEY = 'mp_session';
/** 403 兜底路由名（src/views/nopermission/index.vue 由文件路由生成） */
const NO_PERMISSION_ROUTE = 'NoPermission';

export function setupRouterGuard(router: Router) {
  createBaseGuard(router);
}

function createBaseGuard(router: Router) {
  // 路由守卫
  router.beforeEach(async (to, _from, next) => {
    // 设置页面标题
    if (to.meta?.title) {
      document.title = `${to.meta.title} - CRM Template`;
    } else {
      document.title = 'CRM Template';
    }

    const userStore = useUserStoreWithOut();
    const token = getCookie(TOKEN_COOKIE_KEY);
    // to.name 在 typed-router 下是严格联合类型，兜底路由按字符串比对即可
    const toName = to.name as string | symbol | undefined;
    const goNoPermission: RouteLocationRaw = { name: NO_PERMISSION_ROUTE };

    // 无 token → 登录由基座负责，子应用直接跳 403 页
    if (!token) {
      if (toName === NO_PERMISSION_ROUTE) return next();
      return next(goNoPermission);
    }

    // 首次导航懒加载用户信息 + 权限点（失败不阻塞导航）
    if (!userStore.permissionLoaded) {
      try {
        await userStore.getUserInfo();
      } catch {
        /* ignore */
      }
      try {
        await userStore.getPermission();
      } catch {
        /* ignore */
      }
    }

    // 403 页本身放行，避免死循环
    if (toName === NO_PERMISSION_ROUTE) return next();

    // meta.permission 数组，OR 语义：命中任一码即放行；缺省=不校验
    const permission = to.meta?.permission as string[] | undefined;
    if (permission && permission.length) {
      const ok = permission.some(code => checkPermission(code));
      return ok ? next() : next(goNoPermission);
    }

    next();
  });
}
