//api
let _window = window

if (!_window.midendConfig) {
  console.error('window.midendConfig is not defined. Make sure config.js is loaded correctly.')
  _window.midendConfig = {} // Provide a default empty object to prevent further errors
}

//站点
let baseApi = _window.midendConfig.baseApi || ''
let uploadApi = _window.midendConfig.uploadApi || ''
let baseUrl = _window.midendConfig.baseUrl || ''
let baseLogin = _window.midendConfig.loginUrl || ''
let pictureUrl = _window.midendConfig.pictureUrl || ''
let cookie_domain = _window.midendConfig.domain || ''
let docUrl = _window.midendConfig.docUrl || ''
let bzlogUrl = _window.midendConfig.bzlogUrl || ''
let openApiUrl = _window.midendConfig.openApiUrl || ''
let publicKey = _window.midendConfig.publicKey || ''
let privateKey = _window.midendConfig.privateKey || ''
let appId = _window.midendConfig.appId || ''

// 新增 MallcooApi 相关变量
let accountInfo = _window.midendConfig.accountInfo || ''
let accountEditpwd = _window.midendConfig.accountEditpwd || ''
let loginOut = _window.midendConfig.loginOut || ''
let logoUrl = _window.midendConfig.logoUrl || ''
let getMenu = _window.midendConfig.getMenu || 'pmsn/frame/get/menu2'
let getBasic = _window.midendConfig.getBasic || 'pmsn/frame/get/basic'
let getPermission = _window.midendConfig.getPermission || 'pmsn/frame/user/get/permission'
let getCurr = _window.midendConfig.getCurr || 'pmsn/account/get/curr'

//测试环境
if (location.href.includes('-t') && _window.midendConfig.midend_t) {
  baseUrl = _window.midendConfig.midend_t.baseUrl || baseUrl
  baseApi = _window.midendConfig.midend_t.baseApi || baseApi
  uploadApi = _window.midendConfig.midend_t.uploadApi || uploadApi
  pictureUrl = _window.midendConfig.midend_t.pictureUrl || pictureUrl
  baseLogin = _window.midendConfig.midend_t.loginUrl || baseLogin
  cookie_domain = _window.midendConfig.midend_t.domain || cookie_domain
  docUrl = _window.midendConfig.midend_t.docUrl || docUrl
  bzlogUrl = _window.midendConfig.midend_t.bzlogUrl || bzlogUrl
  openApiUrl = _window.midendConfig.midend_t.openApiUrl || openApiUrl
  publicKey = _window.midendConfig.midend_t.publicKey || publicKey
  privateKey = _window.midendConfig.midend_t.privateKey || privateKey
  appId = _window.midendConfig.midend_t.appId || appId
  accountInfo = _window.midendConfig.midend_t.accountInfo || ''
  accountEditpwd = _window.midendConfig.midend_t.accountEditpwd || ''
  loginOut = _window.midendConfig.midend_t.loginOut || ''
  logoUrl = _window.midendConfig.midend_t.logoUrl || ''
  getMenu = _window.midendConfig.midend_t.getMenu || 'pmsn/frame/get/menu2'
  getBasic = _window.midendConfig.midend_t.getBasic || 'pmsn/frame/get/basic'
  getPermission = _window.midendConfig.midend_t.getPermission || 'pmsn/frame/user/get/permission'
  getCurr = _window.midendConfig.midend_t.getCurr || 'pmsn/account/get/curr'
}
//预发布环境
if (location.href.includes('-p') && _window.midendConfig.midend_p) {
  baseUrl = _window.midendConfig.midend_p.baseUrl || baseUrl
  baseApi = _window.midendConfig.midend_p.baseApi || baseApi
  uploadApi = _window.midendConfig.midend_p.uploadApi || uploadApi
  pictureUrl = _window.midendConfig.midend_p.pictureUrl || pictureUrl
  baseLogin = _window.midendConfig.midend_p.loginUrl || baseLogin
  cookie_domain = _window.midendConfig.midend_p.domain || cookie_domain
  docUrl = _window.midendConfig.midend_p.docUrl || docUrl
  bzlogUrl = _window.midendConfig.midend_p.bzlogUrl || bzlogUrl
  openApiUrl = _window.midendConfig.midend_p.openApiUrl || openApiUrl
  publicKey = _window.midendConfig.midend_p.publicKey || publicKey
  privateKey = _window.midendConfig.midend_p.privateKey || privateKey
  appId = _window.midendConfig.midend_p.appId || appId
  accountInfo = _window.midendConfig.midend_p.accountInfo || ''
  accountEditpwd = _window.midendConfig.midend_p.accountEditpwd || ''
  loginOut = _window.midendConfig.midend_p.loginOut || ''
  logoUrl = _window.midendConfig.midend_p.logoUrl || ''
  getMenu = _window.midendConfig.midend_p.getMenu || 'pmsn/frame/get/menu2'
  getBasic = _window.midendConfig.midend_p.getBasic || 'pmsn/frame/get/basic'
  getPermission = _window.midendConfig.midend_p.getPermission || 'pmsn/frame/user/get/permission'
  getCurr = _window.midendConfig.midend_p.getCurr || 'pmsn/account/get/curr'
}
//本地环境
if (process.env.NODE_ENV === 'development' && _window.midendConfig.midend_t) {
  baseApi = '/api'
  uploadApi = _window.midendConfig.midend_t.uploadApi || uploadApi
  baseUrl = _window.midendConfig.midend_t.baseUrl || baseUrl
  pictureUrl = _window.midendConfig.midend_t.pictureUrl || pictureUrl
  baseLogin = _window.midendConfig.midend_t.loginUrl || baseLogin
  cookie_domain = _window.midendConfig.midend_t.domain || cookie_domain
  docUrl = _window.midendConfig.midend_t.docUrl || docUrl
  bzlogUrl = _window.midendConfig.midend_t.bzlogUrl || bzlogUrl
  openApiUrl = _window.midendConfig.midend_t.openApiUrl || openApiUrl
  publicKey = _window.midendConfig.midend_t.publicKey || publicKey
  privateKey = _window.midendConfig.midend_t.privateKey || privateKey
  appId = _window.midendConfig.midend_t.appId || appId
  accountInfo = _window.midendConfig.midend_t.accountInfo || ''
  accountEditpwd = _window.midendConfig.midend_t.accountEditpwd || ''
  loginOut = _window.midendConfig.midend_t.loginOut || ''
  logoUrl = _window.midendConfig.midend_t.logoUrl || ''
  getMenu = _window.midendConfig.midend_t.getMenu || 'pmsn/frame/get/menu2'
  getBasic = _window.midendConfig.midend_t.getBasic || 'pmsn/frame/get/basic'
  getPermission = _window.midendConfig.midend_t.getPermission || 'pmsn/frame/user/get/permission'
  getCurr = _window.midendConfig.midend_t.getCurr || 'pmsn/account/get/curr'
}
export default {
  baseApi,
  uploadApi,
  pictureUrl,
  baseUrl,
  baseLogin,
  cookie_domain,
  docUrl,
  bzlogUrl,
  openApiUrl,
  publicKey,
  privateKey,
  appId,
  accountInfo,
  accountEditpwd,
  loginOut,
  logoUrl,
  getMenu,
  getBasic,
  getPermission,
  getCurr
}
