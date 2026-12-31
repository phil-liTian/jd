import { routes } from "../router/index";
import router from "../router/index";
import store from "../store";

function concatRoutePaths(routes) {
  const fullPaths = [];
  function processRoute(route, parentPath = "") {
    if (route.children && route.children.length > 0) {
      route.children.forEach((child) => {
        const fullPath = parentPath + "/" + (child.path || "");
        fullPaths.push({ fullPath, meta: child.meta || {} });
        if (child.children && child.children.length > 0) {
          processRoute(child, fullPath + "/");
        }
      });
    }
  }
  routes.forEach((route) => { processRoute(route, route.path || ""); });
  return fullPaths;
}

const fullRoutePaths = concatRoutePaths(routes);

document.addEventListener("submenu-click", (event: CustomEvent) => {
  const { url } = event.detail;
  for (const item of fullRoutePaths) {
    if (url && url.includes(item.fullPath)) {
      const [, queryString] = url.split("?");
      let query = {};
      if (queryString) {
        const params = new URLSearchParams(queryString);
        query = Object.fromEntries(params.entries());
      }
      router.push({ path: item.fullPath, query: query }).catch((err) => { console.error("路由跳转失败:", err); });
      break;
    }
  }
});

document.addEventListener("menu-loaded", (event: CustomEvent) => {
  const { menuList } = event.detail;
  if (menuList && menuList.length > 0) {
    store.dispatch("user/setMenu", { menuList });
  }
});
