//api
let _window: any = window

//站点
let baseApi = _window.midendConfig.baseApi
let host = _window.midendConfig.host
let domain = _window.midendConfig.domain
let loginUrl = _window.midendConfig.loginUrl
let passportUrl = _window.midendConfig.passportUrl
let picUrl = _window.midendConfig.picUrl
let thirdApi_mp_domain=_window.midendConfig.thirdApi_mp_domain

//测试环境
if (location.href.includes('-t') && _window.midendConfig.midend_t) {
  baseApi = _window.midendConfig.midend_t.baseApi
  host = _window.midendConfig.midend_t.host
  domain = _window.midendConfig.midend_t.domain
  loginUrl = _window.midendConfig.midend_t.loginUrl
  passportUrl = _window.midendConfig.midend_t.passportUrl
  picUrl = _window.midendConfig.midend_t.picUrl
  thirdApi_mp_domain=_window.midendConfig.midend_t.thirdApi_mp_domain
}
//预发布环境
if (location.href.includes('-p') && _window.midendConfig.midend_p) {
  baseApi = _window.midendConfig.midend_p.baseApi
  host = _window.midendConfig.midend_p.host
  domain = _window.midendConfig.midend_p.domain
  loginUrl = _window.midendConfig.midend_p.loginUrl
  passportUrl = _window.midendConfig.midend_p.passportUrl
  picUrl = _window.midendConfig.midend_p.picUrl
  thirdApi_mp_domain=_window.midendConfig.midend_p.thirdApi_mp_domain
}
//本地环境
if (process.env.NODE_ENV === 'development' && _window.midendConfig.midend_t) {
  baseApi = _window.midendConfig.midend_t.baseApi
  host = _window.midendConfig.midend_t.host
  domain = _window.midendConfig.midend_t.domain
  loginUrl = _window.midendConfig.midend_t.loginUrl
  passportUrl = _window.midendConfig.midend_t.passportUrl
  picUrl = _window.midendConfig.midend_t.picUrl
  thirdApi_mp_domain=_window.midendConfig.midend_t.thirdApi_mp_domain
}
export default {
  baseApi,
  host,
  domain,
  loginUrl,
  passportUrl,
  picUrl,
  thirdApi_mp_domain
}
