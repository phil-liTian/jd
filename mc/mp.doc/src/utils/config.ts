//api
let _window: any = window

let baseApi = _window.midendConfig.baseApi
let uploadApi = _window.midendConfig.uploadApi

//站点
let baseUrl = _window.midendConfig.baseUrl
let baseLogin = _window.midendConfig.loginUrl
let passwordUrl = _window.midendConfig.passwordUrl
let pictureUrl = _window.midendConfig.pictureUrl
let cookie_domain = _window.midendConfig.domain
let mpPath = _window.midendConfig.mpPath

//测试环境
if (location.href.includes('mp-t') && _window.midendConfig.midend_t) {
  baseUrl = _window.midendConfig.midend_t.baseUrl
  baseApi = _window.midendConfig.midend_t.baseApi
  uploadApi = _window.midendConfig.midend_t.uploadApi
  baseUrl = _window.midendConfig.midend_t.baseUrl
  baseLogin = _window.midendConfig.midend_t.loginUrl
  passwordUrl = _window.midendConfig.midend_t.passwordUrl
  cookie_domain = _window.midendConfig.midend_t.domain
}
//预发布环境
if (location.href.includes('mp-p') && _window.midendConfig.midend_p) {
  baseUrl = _window.midendConfig.midend_p.baseUrl
  baseApi = _window.midendConfig.midend_p.baseApi
  uploadApi = _window.midendConfig.midend_p.uploadApi
  baseUrl = _window.midendConfig.midend_p.baseUrl
  baseLogin = _window.midendConfig.midend_p.loginUrl
  passwordUrl = _window.midendConfig.midend_p.passwordUrl
  cookie_domain = _window.midendConfig.midend_p.domain
}
//本地环境
if (process.env.NODE_ENV === 'development' && _window.midendConfig.midend_t) {
  baseApi = '/api'
  uploadApi = _window.midendConfig.midend_t.uploadApi
  baseUrl = _window.midendConfig.midend_t.baseUrl
  baseLogin = _window.midendConfig.midend_t.loginUrl
  passwordUrl = _window.midendConfig.midend_t.passwordUrl
  cookie_domain = _window.midendConfig.midend_t.domain
}

export default {
  baseApi,
  uploadApi,
  pictureUrl,
  baseUrl,
  baseLogin,
  passwordUrl,
  cookie_domain,
  mpPath,
}
