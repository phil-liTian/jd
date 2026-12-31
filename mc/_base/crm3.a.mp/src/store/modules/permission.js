import { constantRoutes, asyncRoutes } from "@/router";
/**
 * Use meta.role to determine if the current user has permission
 * @param roles
 * @param route
 */
function hasPermission(roles, route) {
  if (route.name) {
    return roles.some(role => route.name === role);
  } else {
    return true;
  }
}

/**
 * Filter asynchronous routing tables by recursion
 * @param routes asyncRoutes
 * @param roles
 */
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

const routeList = [];
constantRoutes.forEach(i => {
  const p = i.path;
  i.children &&
    i.children.forEach(j => {
      routeList.push({ ...j, path: window.MallcooApi.urlAgent + `${p}/${j.path}` });
    });
});

const state = {
  routes: constantRoutes,
  routes_map: routeList,
};

const mutations = {
  SET_ROUTES: (state, routes) => {
    state.routes = constantRoutes.concat(routes);
  },
};

const actions = {
  generateRoutes({ commit }, roles) {
    return new Promise(resolve => {
      let accessedRoutes;
      // if (roles.includes('admin')) {
      accessedRoutes = asyncRoutes || [];
      // } else {
      //   accessedRoutes = filterAsyncRoutes(asyncRoutes, roles)
      // }
      commit("SET_ROUTES", accessedRoutes);
      resolve(accessedRoutes);
    });
  },
};

export default {
  namespaced: true,
  state,
  mutations,
  actions,
};
