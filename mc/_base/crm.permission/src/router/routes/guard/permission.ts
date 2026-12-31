import NProgress from 'nprogress';
import { useUserStoreWithOut } from '@s/modules/user';
import { ElMessage } from 'element-plus';
import checkPermission from '@u/checkPermission';
import { syncMpLayoutAttrs } from '@u/mp-layout-attrs';

NProgress.configure({ showSpinner: false });

interface menuO {
  appId: string | any;
  siteId: number | any;
  groupId: number;
  subGroupId: number;
  mallId: number;
  shopId: number;
}

const menu_data: menuO = {
  appId: '7', // 商场层：5, 运营层4, 集团层15
  siteId: '', // 站点siteId
  groupId: 0, // 集团Id
  subGroupId: 0,
  mallId: 0,
  shopId: 0,
};

// 路径前缀 → 所需权限点的映射
// 匹配规则：路由 path 以某个前缀开头时，需要对应的权限点
const pathPermissionMap: Array<{ prefix: string; permission: string }> = [
  { prefix: '/role', permission: 'system:base:config' },
  { prefix: '/organization', permission: 'system:base:config' },
  { prefix: '/account', permission: 'system:base:config' },
  { prefix: '/permission', permission: 'system:base:config' },
  { prefix: '/menu', permission: 'system:base:config' },
  { prefix: '/syspermission', permission: 'system:base:config' },
  { prefix: '/authconfig', permission: 'system:base:config' },
  { prefix: '/loginlog', permission: 'system:base:config' },
];

/**
 * 根据路径前缀映射获取当前路由所需的权限点
 */
function getPathPermission(path: string): string | undefined {
  const match = pathPermissionMap.find(item => path.startsWith(item.prefix));
  return match?.permission;
}

export function createPermission(router) {
  router.beforeEach(async (to, _from, next) => {
    // 注意：actions 不能解构后调用，否则会丢失 `this` 上下文，
    // 导致 store 内部 `this.xxx = ...` 赋值失败，进而把整个 Promise 链 reject 掉。
    const userStore = useUserStoreWithOut();

    NProgress.start();
    document.title = `${to.meta.title || ''} - 互动商场管理系统`;

    // 不区分大小写获取mallId参数
    const mallIdKey = Object.keys(to.query).find(key => key.toLowerCase() === 'mallid');
    const templateId = mallIdKey ? to.query[mallIdKey] : undefined;
    const mallId = Number(templateId);
    const permissions = to.meta.permission;

    menu_data.mallId = mallId;
    menu_data.siteId = to.meta.siteId;
    menu_data.groupId = to.query.mgroupID ? Number(to.query.mgroupID) : 0;
    if (to.meta.appId) {
      menu_data.appId = to.meta.appId;
    }

    userStore.setAppId(menu_data.appId);
    userStore.setMallId(mallId);

    // 同步 mall 等上下文到 mp-layout（app-id 固定 2000，由外壳拉一级菜单）
    syncMpLayoutAttrs({
      mallId,
      siteId: menu_data.siteId || 57,
      subGroupId: menu_data.subGroupId,
      shopId: menu_data.shopId,
    });

    // 微前端架构下，认证 token 由宿主应用(remoteApp/JDHttp)统一注入，
    // 子应用本地 cookie 不一定存在，因此不阻断后续流程。

    if (to.path === '/login') {
      next({ path: '/' });
      NProgress.done();
      return;
    }

    // 无权限页不需要再校验权限，直接放行
    if (to.path === '/403') {
      next();
      NProgress.done();
      return;
    }

    try {
      // 1) 菜单：当前 appId 没有菜单则拉取
      if (!userStore.iMenus[menu_data.appId]) {
        await userStore.getMenu(menu_data);
      }

      // 2) 用户信息：未获取过则拉取
      if (!userStore.iUserInfo || !Object.keys(userStore.iUserInfo).length) {
        await userStore.getUserInfo();
      }

      // 3) 权限信息：未获取过则拉取（与菜单/用户信息解耦）
      if (!userStore.iPermissions || !userStore.iPermissions.length) {
        await userStore.getPermission({});
      }

      // 4) 基础信息：有 mallId 且未获取过则拉取
      if (mallId && !userStore.basicInfo) {
        await userStore.getBasic({ MallID: mallId });
      }

      // 5) 路由级权限校验
      // 优先使用 meta.permission，其次使用路径前缀映射
      const requiredPermissions = permissions || (() => {
        const pathPerm = getPathPermission(to.path);
        return pathPerm ? [pathPerm] : undefined;
      })();

      if (requiredPermissions) {
        if (requiredPermissions.some((item: any) => checkPermission(item))) {
          next();
        } else {
          ElMessage.error('无访问权限');
          next('/403');
        }
      } else {
        next();
      }
    } catch (error: any) {
      console.error('[router-guard] permission flow error:', error);
      ElMessage.error(error?.message || error || '出现错误了');
      // location.href = `${config.HOME_URL}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`;
      NProgress.done();
      next(false);
    }
  });
}