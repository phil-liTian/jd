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

const mutations = {
  CHANGE_SETTING: (state: any, data: any) => {
    const { key, value } = data
    if (Object.prototype.hasOwnProperty.call(state, key)) {
      state[key] = value
    }
  },
  EVN: (state: any, data: any) => {
    const { env, envShow } = data
    state.env = env
    state.env_show = envShow
  },
}

const actions = {
  changeSetting(context: any, data: any) {
    context.commit('CHANGE_SETTING', data)
  },
  changeEnv(context: any, data: string) {
    let env = 'production'
    let envShow = ''
    if (data.indexOf('mp-t') > -1) {
      env = 'test'
      envShow = '-t'
    } else if (data.indexOf('mp-p') > -1) {
      env = 'pre'
      envShow = '-p'
    }
    context.commit('EVN', { env, envShow })
  },
}

export default {
  namespaced: true,
  state,
  mutations,
  actions,
}
