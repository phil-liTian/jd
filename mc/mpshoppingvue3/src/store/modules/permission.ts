import { routes as constantRoutes } from '@/router/routes'
import type { StateInfo, RoutesInfo } from '@/typedec/store'
import type { MutationTree, ActionTree, ActionContext } from 'vuex'
import type { RouteRecordRaw } from 'vue-router'

const routeList: RouteRecordRaw[] = []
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

const mutations: MutationTree<StateInfo> = {
  SET_ROUTES: (state: StateInfo, routes: RouteRecordRaw[]) => {
    state.routes = constantRoutes.concat(routes)
  },
}

const actions = {
  generateRoutes(context: ActionContext<string, unknown>): Promise<unknown> {
    return new Promise((resolve) => {
      const accessedRoutes: RoutesInfo[] = []
      context.commit('SET_ROUTES', accessedRoutes)
      resolve(accessedRoutes)
    })
  },
}

const actionssec: ActionTree<StateInfo, StateInfo> = {
  generateRoutes({ commit }: ActionContext<StateInfo, StateInfo>): Promise<unknown> {
    return new Promise((resolve) => {
      const accessedRoutes: Array<RouteRecordRaw> = []
      commit('SET_ROUTES', accessedRoutes)
      resolve(accessedRoutes)
    })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
  actionssec,
}