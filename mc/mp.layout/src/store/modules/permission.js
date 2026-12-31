
const state = {
  routes_map: [],
  routes: []
}

const mutations = {
  SET_ROUTES: (state, routes) => {
    // state.routes = constantRoutes.concat(routes);
  },
  SET_ROUTES_MAP: (state, constantRoutes) => {
    let routeList = []
    constantRoutes.forEach(i => {
      let p = i.path;
      i.children &&
        i.children.forEach(j => {
          routeList.push({ ...j, path: j.path.includes(p) ? `${j.path}` : `${p}/${j.path}`, fullpath: `${p}/${j.path}` });
        });
    });
    state.routes_map = routeList
  },
}

const actions = {
  
}

export default {
  namespaced: true,
  state,
  mutations,
  actions
}
