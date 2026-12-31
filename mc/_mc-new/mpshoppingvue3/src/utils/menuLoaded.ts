import { routes as constantRoutes } from '../router/routes';
import  router  from '../router/index';
// import { store } from '../store';

// 拼接路由路径的函数
function concatRoutePaths(routes) {
  const fullPaths = [];

  function processRoute(route, parentPath = '') {
    // 如果有children，处理每个子路由
    if (route.children?.length > 0) {
      route.children.forEach(child => {
        // 拼接父路径和子路径
        const fullPath = parentPath ? parentPath + '/' : '' + (child.path || '');
        fullPaths.push({
          fullPath,
          meta: child.meta || {},
        });

        // 递归处理子路由的children
        if (child.children && child.children.length > 0) {
          processRoute(child, parentPath ? parentPath + '/' : '');
        }
      });
    }
  }

  // 处理所有路由
  routes.forEach(route => {
    processRoute(route, ''); // route.path || ''
  });

  return fullPaths;
}

// 获取所有完整路径
const fullRoutePaths = concatRoutePaths(constantRoutes);

// 监听点击菜单，本地切换路由
document.addEventListener('submenu-click', event => {
  const { url } = event.detail;

  // 检查URL是否包含拼接后的路径
  for (const item of fullRoutePaths) {
    // TODO 权限控制
    // console.log(url,'menuloadedddddd')
    if (url && url.includes(`${import.meta.env.BASE_URL}${item.fullPath}`)) {
      // 分离路径和查询参数
      const [, queryString] = url.split('?');

      // 解析查询参数
      let query = {};
      if (queryString) {
        const params = new URLSearchParams(queryString);
        query = Object.fromEntries(params.entries());
      }

      // 使用router.push跳转，包含查询参数
      router
        .push({
          path: `/a/shopping/${item.fullPath}`,
          query: query,
        })
        .catch(err => {
          console.error('路由跳转失败:', err);
        });
      break;
    }
  }
});

// document.addEventListener('menu-loaded', event => {
//   const { menuList } = event.detail;

//   // 使用store的setMenu方法设置菜单内容
//   if (menuList && menuList.length > 0) {
//     store.dispatch('user/setMenu', { MenuList: menuList });
//   }
// });
