const _window: any = window
const MallcooApi = _window.MallcooApi

let cookie_domain = (MallcooApi && MallcooApi.VUE_APP_config_domain) || process.env.VUE_APP_config_domain
let baseApi = _window.MallcooApi.VUE_APP_config_baseApi || process.env.VUE_APP_config_baseApi
let baseLogin = _window.MallcooApi.VUE_APP_config_loginUrl || process.env.VUE_APP_config_loginUrl
let accountEditpwd = _window.MallcooApi.VUE_APP_config_changePwd || process.env.VUE_APP_config_changePwd

export default {
  baseApi,
  baseLogin,
  accountEditpwd,
  cookie_domain,
}
