/**
 * 路由处理模块
 */

// 获取当前路由
export function getCurrentRoute() {
  // 优先检查hash路由
  if (window.location.hash) {
    return window.location.hash.substring(1); // 去掉#号
  }

  // 如果没有hash，检查pathname
  return window.location.pathname;
}

// 路由匹配逻辑
export function isRouteMatch(menuUrl, currentRoute, item) {
  // 如果currentRoute包含数字，则将数字替换成空
  if (currentRoute && /\d/.test(currentRoute)) {
    currentRoute = currentRoute.replace(/\/\d+/g, '/');
  }

  if (menuUrl && /\d/.test(menuUrl)) {
    menuUrl = menuUrl.replace(/\/\d+/g, '/');
  }
  if (
    menuUrl?.includes(currentRoute) ||
    (item?.childUrlList && item.childUrlList.includes(currentRoute))
  ) {
    
    // 模型分析特殊处理, 用不同的code来区分不同类型高亮
    if (menuUrl.includes("a/console/analysis/template")) {
      if (menuUrl.includes(this.currentSearch.code)) {
        return true;
      } else {
        return false;
      }
    } else {
      return true;
    }
  }

  return false;
}

// 查找匹配的菜单项
export function findMatchingMenuItem(route, menuList) {
  if (!menuList || menuList.length === 0) {
    return null;
  }

  // 递归遍历所有菜单项进行匹配
  return findMatchingItemInList(menuList, route);
}

// 在菜单列表中查找匹配项
function findMatchingItemInList(menuList, route) {
  for (const menuItem of menuList) {
    // 检查当前菜单项
    if (isRouteMatch(menuItem.url, route, menuItem)) {
      return menuItem;
    }

    // 检查子菜单
    if (menuItem.childMenuList && menuItem.childMenuList.length > 0) {
      const childMatch = findMatchingItemInList(
        menuItem.childMenuList,
        route
      );
      if (childMatch) {
        return childMatch;
      }
    }
  }
  return null;
}

// 找到顶级菜单
export function findTopLevelMenu(menuItem, menuConfig) {
  // 如果当前就是顶级菜单
  const isTopLevel = menuConfig.menuList.some(
    (item) => item.id === menuItem.id
  );

  if (isTopLevel) {
    return menuItem;
  }

  // 在子菜单中查找
  for (const topMenu of menuConfig.menuList) {
    if (isItemInSubmenu(menuItem, topMenu.childMenuList)) {
      return topMenu;
    }
  }

  return null;
}

// 检查菜单项是否在子菜单中
function isItemInSubmenu(targetItem, submenuList) {
  if (!submenuList) return false;

  return submenuList.some((item) => {
    if (item.id === targetItem.id || item.menuId === targetItem.id) {
      return true;
    }
    if (item.childMenuList) {
      return isItemInSubmenu(targetItem, item.childMenuList);
    }
    return false;
  });
}

// 处理URL模板变量
export function processUrlTemplate(url) {
  const _match = location.search.match(/mallId=(\d+)/);
  const _match1 = location.search.match(/mallID=(\d+)/);
  const _match2 = location.search.match(/mallid=(\d+)/);
  const match = _match || _match1 || _match2;
  const mallId = match ? match[1] : "";

  return url.replace("{mallID}", mallId);
}

// 重写 history 方法来触发自定义事件
export function overrideHistoryMethods() {
  const originalPushState = history.pushState;
  const originalReplaceState = history.replaceState;

  history.pushState = function (...args) {
    const result = originalPushState.apply(this, args);
    window.dispatchEvent(new CustomEvent("historychange"));
    return result;
  };

  history.replaceState = function (...args) {
    const result = originalReplaceState.apply(this, args);
    window.dispatchEvent(new CustomEvent("historychange"));
    return result;
  };
}