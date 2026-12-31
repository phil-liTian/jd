import { router } from '@r/index';
import { useUserStoreWithOut } from '@s/modules/user';

// 从 vue-router 实例获取所有路由的完整路径
function getAllRoutePaths() {
  return router.getRoutes().map((route: { path: any; meta: any }) => ({
    path: route.path,
    meta: route.meta ?? {},
  }));
}

// 监听子菜单点击事件，执行路由跳转
document.addEventListener('submenu-click', event => {
  const { url } = (event as CustomEvent<{ url: string }>).detail;
  if (!url) return;

  const allPaths = getAllRoutePaths();

  for (const item of allPaths) {
    if (url.includes(item.path)) {
      const [, queryString] = url.split('?');
      const query: Record<string, string> = {};
      if (queryString) {
        new URLSearchParams(queryString).forEach((val, key) => {
          query[key] = val;
        });
      }

      router.push({ path: item.path, query }).catch(err => {
        console.error('路由跳转失败:', err);
      });
      break;
    }
  }
});

// 监听菜单加载完成事件，同步菜单数据到 store
document.addEventListener('menu-loaded', event => {
  const { menuList } = (event as CustomEvent<{ menuList: unknown[] }>).detail;

  if (menuList && menuList.length > 0) {
    const userStore = useUserStoreWithOut();
    userStore.setMenu(menuList);
  }
});
