import { StateInfo, SideBarInfo } from '@/typedec/store'
import { MutationTree, ActionTree } from 'vuex'

import Cookies from 'js-cookie'
const sidebarstatus: string | undefined = Cookies.get('sidebarStatus')

const state = {
  sidebar: {
    opened: sidebarstatus ? !!+sidebarstatus : true,
    withoutAnimation: false,
  },
  device: 'desktop',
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
  OPEN_SIDEBAR: (state: any) => {
    //Cookies.set("sidebarStatus", 1);
    state.sidebar.opened = true
    state.sidebar.withoutAnimation = true
  },
  TOGGLE_DEVICE: (state, device: string) => {
    state.device = device
  },
}

const actions: ActionTree<StateInfo, StateInfo> = {
  toggleSideBar({ commit }) {
    commit('TOGGLE_SIDEBAR')
  },
  closeSideBar({ commit }, data: SideBarInfo) {
    commit('CLOSE_SIDEBAR', data.withoutAnimation)
  },
  toggleDevice({ commit }, device: string) {
    commit('TOGGLE_DEVICE', device)
  },
  openSideBar(context: any) {
    context.commit('OPEN_SIDEBAR')
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
