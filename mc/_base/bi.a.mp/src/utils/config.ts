let _window: any = window

// 是否代理
const analysisProxy = '/a/console/analysis'
const dashboardProxy = '/a/console/dashboard'
const manageProxy = '/a/console/bim'
const bidataProxy = ''

let SiteHost = '//' + location.hostname
let tenantMode = import.meta.env.VITE_APP_config_tenantMode
let cookie_domain = import.meta.env.VITE_APP_config_domain
let mpUrl = import.meta.env.VITE_APP_LOCAL || import.meta.env.VITE_APP_config_mpUrl

// 路径派生：斜杠 ≤3 个的短路径从 mpUrl 拼接，斜杠 >3 个的完整地址保留在 .env
let baseApi = `${mpUrl}/api/bi/api`
let bimApi = `${mpUrl}/api/bim`
let baseLogin = `${mpUrl}/a/passport/mclogin`
let changePwd = import.meta.env.VITE_APP_config_accountEditpwd

export default {
  tenantMode,
  SiteHost,
  baseApi,
  analysisUrl: mpUrl,
  dashboardUrl: mpUrl,
  baseLogin,
  changePwd,
  bigmanage: mpUrl,
  cookie_domain,
  bimApi,
  mpUrl,
  mpmanage: mpUrl,
  analysisProxy,
  dashboardProxy,
  manageProxy,
  bidataProxy,
}
