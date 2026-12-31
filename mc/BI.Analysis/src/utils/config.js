let SiteHost = window.MallcooApi.SiteHost
let tenantMode = window.MallcooApi.tenantMode
//api
let baseApi = window.MallcooApi.biapi
let aiApi = window.MallcooApi.aiapi

//站点
let baseLogin = window.MallcooApi.loginUrl
let changePwd = window.MallcooApi.accountEditpwd
let mpUrl = window.MallcooApi.mpUrl
let bigmanage = window.MallcooApi.bimUrl
let cookie_domain = window.MallcooApi.domain
let mpmanage = window.MallcooApi.mpmanage
let analysisUrl = window.MallcooApi.analysisUrl
let dashboardUrl = window.MallcooApi.dashboardUrl
let docsUrl = window.MallcooApi.docsUrl

// 是否代理
const analysisProxy = window.MallcooApi.isproxy ? '/v2/analysis' : ''
const dashboardProxy = window.MallcooApi.isproxy ? '/v2/dashboard' : ''
const manageProxy = window.MallcooApi.isproxy ? '/v2' : ''

//本地 测试环境 预发布环境
if (['development', 'test', 'simulation'].includes(process.env.VUE_APP_ENV)) {
  cookie_domain = process.env.VUE_APP_config_domain
  baseLogin = process.env.VUE_APP_config_loginUrl
  changePwd = process.env.VUE_APP_config_accountEditpwd
  mpUrl = process.env.VUE_APP_config_mpUrl
  bigmanage = process.env.VUE_APP_config_bimUrl
  mpmanage = process.env.VUE_APP_config_mpmanage
  analysisUrl = process.env.VUE_APP_config_analysisUrl
  dashboardUrl = process.env.VUE_APP_config_dashboardUrl
  docsUrl = process.env.VUE_APP_config_docsUrl
  baseApi = process.env.VUE_APP_config_biapi
  aiApi = process.env.VUE_APP_config_aiapi
}
//本地
export default {
  tenantMode,
  baseApi,
  aiApi,
  baseLogin,
  SiteHost,
  analysisUrl,
  dashboardUrl,
  docsUrl,
  changePwd,
  mpUrl,
  bigmanage,
  cookie_domain,
  mpmanage,
  analysisProxy,
  dashboardProxy,
  manageProxy,
}
