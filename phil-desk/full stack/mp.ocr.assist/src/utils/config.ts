// 环境配置
let _window: any = window
let envConfig = _window.envConfig
let projectEnv = envConfig.projectEnv

//站点
let baseUrl = envConfig.baseUrl
let baseApi = envConfig.baseApi
let baseLogin = envConfig.loginUrl
let accountEditpwd = envConfig.accountEditpwd
let cookie_domain = envConfig.domain
let pictureUrl = envConfig.pictureUrl
let bimurl = envConfig.bimurl
let mpurl = envConfig.mpurl
let upload = envConfig.upload

//测试环境
if (location.href.includes('-t.') && envConfig.mp_t) {
  baseUrl = envConfig.mp_t.baseUrl
  baseApi = envConfig.mp_t.baseApi
  baseLogin = envConfig.mp_t.loginUrl
  accountEditpwd = envConfig.mp_t.accountEditpwd
  cookie_domain = envConfig.mp_t.cookie_domain
  pictureUrl = envConfig.mp_t.pictureUrl
  bimurl = envConfig.mp_t.bimurl
  mpurl = envConfig.mp_t.mpurl
  upload = envConfig.mp_t.upload
}
//预发布环境
if (location.href.includes('-p.') && envConfig.mp_p) {
  baseUrl = envConfig.mp_p.baseUrl
  baseApi = envConfig.mp_p.baseApi
  baseLogin = envConfig.mp_p.loginUrl
  accountEditpwd = envConfig.mp_p.accountEditpwd
  cookie_domain = envConfig.mp_p.cookie_domain
  pictureUrl = envConfig.mp_p.pictureUrl
  bimurl = envConfig.mp_p.bimurl
  mpurl = envConfig.mp_p.mpurl
  upload = envConfig.mp_p.upload
}
//本地环境
if (import.meta.env.MODE === 'development' && envConfig.mp_t) {
  baseUrl = envConfig.mp_t.baseUrl
  baseApi = '/api'
  baseLogin = envConfig.mp_t.loginUrl
  accountEditpwd = envConfig.mp_t.accountEditpwd
  cookie_domain = envConfig.mp_t.cookie_domain
  pictureUrl = envConfig.mp_t.pictureUrl
  bimurl = envConfig.mp_t.bimurl
  mpurl = envConfig.mp_t.mpurl
  upload = envConfig.mp_t.upload
}

export default {
  projectEnv,
  baseUrl,
  baseApi,
  baseLogin,
  accountEditpwd,
  cookie_domain,
  pictureUrl,
  bimurl,
  mpurl,
  upload,
}
