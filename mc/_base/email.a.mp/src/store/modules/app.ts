import { StateInfo, SideBarInfo } from '@/typedec/store'
import { MutationTree, ActionTree } from 'vuex'

import Cookies from 'js-cookie'
const sidebarstatus: string | undefined = Cookies.get('sidebarStatus')

const state = {
  sidebar: {
    opened: true,
    withoutAnimation: false,
  },
  device: 'desktop',
  catch_components: []
}

const mutations: MutationTree<StateInfo> = {
  TOGGLE_SIDEBAR: (state) => {
    state.sidebar.opened = !state.sidebar.opened
    state.sidebar.withoutAnimation = false
    if (state.sidebar.opened) {
      Cookies.set('sidebarStatus', '1')
    } else {
      Cookies.set('sidebarStatus', '0')
    }
  },
  CLOSE_SIDEBAR: (state, withoutAnimation: boolean) => {
    Cookies.set('sidebarStatus', '0')
    state.sidebar.opened = false
    state.sidebar.withoutAnimation = withoutAnimation
  },
  TOGGLE_DEVICE: (state, device: string) => {
    state.device = device
  },
  ADDCACHE_COMPONENT: (state, data) => {
    state.catch_components = data;
  },
  DELETECACHE_COMPONENT: (state, data) => {
    state.catch_components.some((item, index, arr) => {
      if (item === data) {
        arr.splice(index, 1);
      }
    });
  }

}

const actions: ActionTree<StateInfo, StateInfo> = {
  toggleSideBar ({ commit }) {
    commit('TOGGLE_SIDEBAR')
  },
  closeSideBar ({ commit }, data: SideBarInfo) {
    commit('CLOSE_SIDEBAR', data.withoutAnimation)
  },
  toggleDevice ({ commit }, device: string) {
    commit('TOGGLE_DEVICE', device)
  },
  cacheComponent ({ commit }, data) {
    commit("ADDCACHE_COMPONENT", data);
  },
  deleteComponent ({ commit }, data) {
    commit("DELETECACHE_COMPONENT", data);
  }
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
