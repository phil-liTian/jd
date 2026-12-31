import { constantRoutes } from "@/router";

function hasPermission(roles, route) {
  if (route.name) {
    return roles.some(role => route.name === role);
  } else {
    return true;
  }
}

export function filterAsyncRoutes(routes, roles) {
  const res = [];

  routes.forEach(route => {
    const tmp = { ...route };
    if (tmp.children) {
      tmp.children = filterAsyncRoutes(tmp.children, roles);
      if (tmp.children.length > 0) {
        res.push(tmp);
      }
    } else {
      if (hasPermission(roles, tmp)) {
        res.push(tmp);
      }
    }
  });

  return res;
}

let routeList = [];
if (Array.isArray(constantRoutes)) {
  constantRoutes.forEach(i => {
    let p = i.path;
    if (Array.isArray(i.children)) {
      i.children.forEach(j => {
        routeList.push({ ...j, path: `${p}/${j.path}` });
      });
    }
  });
}

const state = {
  routes: constantRoutes || [],
  routes_map: routeList,
  menu: routeList  // 初始化 menu 为 routeList
};

const mutations = {
  SET_ROUTES: (state, routes) => {
    state.routes = constantRoutes.concat(routes);
    state.menu = state.routes.filter(route => !route.hidden);  // 更新 menu
  },
  SET_MENU: (state, menu) => {
    state.menu = menu;
  }
};

const actions = {
  generateRoutes({ commit }, roles) {
    return new Promise(resolve => {
      let accessedRoutes = filterAsyncRoutes(constantRoutes, roles);
      commit("SET_ROUTES", accessedRoutes);
      resolve(accessedRoutes);
    });
  },
  setMenu({ commit }, menu) {
    commit('SET_MENU', menu);
  }
};

export default {
  namespaced: true,
  state,
  mutations,
  actions
};
