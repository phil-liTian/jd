
const state = {
  routes: [],
  routes_map: []
};

const mutations = {
  SET_ROUTES: (state, routes) => {
    state.routes = constantRoutes.concat(routes);
  },
  SET_ROUTELIST (state, constantRoutes) {
    let routeList = []
    constantRoutes.forEach(i => {
      let p = i.path;
      i.children &&
        i.children.forEach(j => {
          routeList.push({ ...j, path: j.path.includes(p) ? `${j.path}` : `${p}/${j.path}`, fullpath: `${p}/${j.path}` });
        });
    });
    state.routes_map = routeList
    state.routes = constantRoutes
  },
};

const actions = {
  generateRoutes ({ commit }, roles) {
    return new Promise(resolve => {
      let accessedRoutes;
      // if (roles.includes('admin')) {
      accessedRoutes = [];
      // } else {
      //   accessedRoutes = filterAsyncRoutes(asyncRoutes, roles)
      // }
      commit("SET_ROUTES", accessedRoutes);
      resolve(accessedRoutes);
    });
  }
};

export default {
  namespaced: true,
  state,
  mutations,
  actions
};
