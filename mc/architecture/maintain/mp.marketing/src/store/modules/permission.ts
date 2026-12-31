import { routes as constantRoutes } from '@/router'

function hasPermission(roles: any, route: any) {
  if (route.name) {
    return roles.some((role: any) => route.name === role)
  } else {
    return true
  }
}

export function filterAsyncRoutes(routes: any, roles: any) {
  const res: Array<any> = []
  routes.forEach((route: any) => {
    const tmp = { ...route }
    if (tmp.children) {
      tmp.children = filterAsyncRoutes(tmp.children, roles)
      if (tmp.children.length > 0) {
        res.push(tmp)
      }
    } else {
      if (hasPermission(roles, tmp)) {
        res.push(tmp)
      }
    }
  })

  return res
}

const routeList: any[] = []
constantRoutes.forEach((i) => {
  const p = i.path
  i.children &&
    i.children.forEach((j) => {
      routeList.push({ ...j, path: `${p}/${j.path}` })
    })
})

const state = {
  routes: constantRoutes,
  routes_map: routeList,
}

const mutations = {
  SET_ROUTES: (state: any, routes: any) => {
    state.routes = constantRoutes.concat(routes)
  },
}

const actions = {
  generateRoutes(context: any) {
    return new Promise((resolve) => {
      const accessedRoutes: any[] = []
      context.commit('SET_ROUTES', accessedRoutes)
      resolve(accessedRoutes)
    })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
