import { constantRoutes } from "../router/index";
import router from "../router/index";
import store from "../store";

// 拼接路由路径的函数
function concatRoutePaths(routes) {
  const fullPaths = [];
  function normalize(parentPath, childPath) {
    // 子路由 path 若以 "/" 开头则为绝对路径，直接使用；否则与父路径拼接
    if (childPath && childPath.startsWith("/")) {
      return childPath;
    }
    return (parentPath + "/" + (childPath || "")).replace(/\/{2,}/g, "/");
  }

  function processRoute(route, parentPath = "") {
    if (route.children && route.children.length > 0) {
      route.children.forEach((child) => {
        const fullPath = normalize(parentPath, child.path);
        fullPaths.push({
          fullPath,
          meta: child.meta || {},
        });

        if (child.children && child.children.length > 0) {
          processRoute(child, fullPath);
        }
      });
    }
  }

  routes.forEach((route) => {
    processRoute(route, route.path || "");
  });
  return fullPaths;
}

const fullRoutePaths = concatRoutePaths(constantRoutes);

document.addEventListener("submenu-click", (event) => {
  const { url } = event.detail;

  for (const item of fullRoutePaths) {
    if (url && url.includes(item.fullPath)) {
      const [, queryString] = url.split("?");

      let query = {};
      if (queryString) {
        const params = new URLSearchParams(queryString);
        query = Object.fromEntries(params.entries());
      }

      router
        .push({
          path: item.fullPath,
          query: query,
        })
        .catch((err) => {
          console.error("路由跳转失败:", err);
        });
      break;
    }
  }
});

document.addEventListener("menu-loaded", (event) => {
  const { menuList } = event.detail;

  if (menuList && menuList.length > 0) {
    store.dispatch("user/setMenu", { MenuList: menuList });
  }
});
