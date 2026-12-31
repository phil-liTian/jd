import defaultSettings from '@/settings'

const { showSettings, fixedHeader, sidebarLogo } = defaultSettings

const state = {
  showSettings: showSettings,
  fixedHeader: fixedHeader,
  sidebarLogo: sidebarLogo,
  // 环境变量
  env: 'production',
  // -t | -p
  env_show: '',
}

const mutations = {
  CHANGE_SETTING: (state, { key, value }) => {
    if (Object.prototype.hasOwnProperty.call(state, key)) {
      state[key] = value
    }
  },
  EVN: (state, { env, env_show }) => {
    state.env = env
    state.env_show = env_show
  },
}

const actions = {
  changeSetting({ commit }, data) {
    commit('CHANGE_SETTING', data)
  },
  changeEnv({ commit }, data) {
    let env = 'production'
    let env_show = ''
    if (data.indexOf('mp-t') > -1) {
      env = 'test'
      env_show = '-t'
    } else if (data.indexOf('mp-p') > -1) {
      env = 'pre'
      env_show = '-p'
    }
    commit('EVN', { env, env_show })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
