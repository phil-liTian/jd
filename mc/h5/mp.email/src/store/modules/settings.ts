import { StateInfo } from '@/typedec/store'
import { MutationTree, ActionTree } from 'vuex'

import defaultSettings from '@/settings'

const { fixedHeader, sidebarLogo } = defaultSettings

const state = {
  fixedHeader: fixedHeader,
  sidebarLogo: sidebarLogo,
  // 环境变量
  env: 'production',
  // -t | -p
  env_show: '',
}

const mutations: MutationTree<StateInfo> = {
  CHANGE_SETTING: (state, data) => {
    const { key, value } = data
    if (Object.prototype.hasOwnProperty.call(state, key)) {
      state[key] = value
    }
  },
  EVN: (state, data) => {
    const { env, envShow } = data
    state.env = env
    state.env_show = envShow
  },
}

const actions: ActionTree<StateInfo, StateInfo> = {
  changeSetting({ commit }, data: Record<string, unknown>) {
    commit('CHANGE_SETTING', data)
  },
  changeEnv({ commit }, locationhost: string) {
    let env = 'production'
    let envShow = ''
    if (locationhost.indexOf('mp-t') > -1) {
      env = 'test'
      envShow = '-t'
    } else if (locationhost.indexOf('mp-p') > -1) {
      env = 'pre'
      envShow = '-p'
    }
    commit('EVN', { env, envShow })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
