let MallcooApi = window.MallcooApi

let SiteHost = '//' + location.hostname
let tenantMode = (MallcooApi && MallcooApi.VUE_APP_config_tenantMode) || process.env.VUE_APP_config_tenantMode
let cookie_domain = (MallcooApi && MallcooApi.VUE_APP_config_domain) || process.env.VUE_APP_config_domain
let baseApi = (MallcooApi && MallcooApi.VUE_APP_config_biapi) || process.env.VUE_APP_config_biapi
let mpApi = (MallcooApi && MallcooApi.VUE_APP_config_mpapi) || process.env.VUE_APP_config_mpapi
let bimApi = (MallcooApi && MallcooApi.VUE_APP_config_bimapi) || process.env.VUE_APP_config_bimapi
let aiApi = (MallcooApi && MallcooApi.VUE_APP_config_aiApi) || process.env.VUE_APP_config_aiApi
let baseLogin = (MallcooApi && MallcooApi.VUE_APP_config_loginUrl) || process.env.VUE_APP_config_loginUrl
let changePwd = (MallcooApi && MallcooApi.VUE_APP_config_changePwd) || process.env.VUE_APP_config_changePwd
let mpUrl = (MallcooApi && MallcooApi.VUE_APP_config_mpUrl) || process.env.VUE_APP_config_mpUrl
let bigmanage = (MallcooApi && MallcooApi.VUE_APP_config_bimUrl) || process.env.VUE_APP_config_bimUrl
let mpmanage = (MallcooApi && MallcooApi.VUE_APP_config_mpmanage) || process.env.VUE_APP_config_mpmanage
let analysisUrl = (MallcooApi && MallcooApi.VUE_APP_config_analysisUrl) || process.env.VUE_APP_config_analysisUrl
let docsUrl = (MallcooApi && MallcooApi.VUE_APP_config_docsUrl) || process.env.VUE_APP_config_docsUrl

let mobileCode = (MallcooApi && MallcooApi.VUE_APP_config_mobileCode) || process.env.VUE_APP_config_mobileCode
// 是否代理
let isproxy = (MallcooApi && MallcooApi.VUE_APP_config_isproxy) || process.env.VUE_APP_config_isproxy
const analysisProxy = isproxy ? '/a/console/analysis' : ''
const dashboardProxy = isproxy ? '/a/console/dashboard' : ''
const manageProxy = isproxy ? '/a/console/bim' : ''

// 派生：从 mpUrl 派生短路径（斜杠 ≤3），长路径保留读 env
const mpBase = mpUrl ? mpUrl.replace(/\/$/, '') : ''
const mpHost = mpBase.replace(/^https?:\/\//, '')

// 派生覆盖：短路径从 mpUrl 派生，长路径仍读 env
if (mpUrl) {
  baseApi = `${mpBase}/api/bi/api`
  mpApi = mpBase
  bimApi = `${mpBase}/api/bim`
  aiApi = `${mpBase}/api/bi/api`
  baseLogin = `${mpBase}/a/passport/mclogin`
  bigmanage = `${mpBase}/a/bim`
  mpmanage = mpBase
  analysisUrl = mpBase
  // changePwd 斜杠 4（/a/pmsn/account/editpwd），保留读 env
  // docsUrl 斜杠 5（/a/mdocs/support/Doc/Detail/1/106），保留读 env
}

export default {
  tenantMode,
  SiteHost,
  baseApi,
  aiApi,
  mpApi,
  analysisUrl,
  docsUrl,
  baseLogin,
  changePwd,
  bigmanage,
  cookie_domain,
  bimApi,
  mpUrl,
  mpBase,
  mpHost,
  mpmanage,
  analysisProxy,
  dashboardProxy,
  manageProxy,
  mobileCode,
}
