let config = {
  localMode: '',
  cookie: '',
  tenantMode: '',
  isproxy: '',
  mpUrl: '',
  analysisProxy: '',
  dashboardProxy: '',
  manageProxy: '',
  mobileCode: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VUE_APP_config_${key}`] : process.env[`VUE_APP_config_${key}`]
}

const mpUrl = config.mpUrl

// 同值合并

config.analysisUrl = mpUrl
config.dashboardUrl = mpUrl
config.bigmanage = mpUrl
config.mpmanage = mpUrl

// 路径派生：env 只管理主域名，带 /api/*、/a/* 路径的 URL 统一从 mpUrl 拼接
config.baseApi = `${mpUrl}/api/bi/api`
config.bimApi = `${mpUrl}/api/bim`
config.aiApi = `${mpUrl}/api/aiapi`
config.dawnApi = `${mpUrl}/api/dawn`
config.baseLogin = `${mpUrl}/a/passport/mclogin`
config.changePwd = `${mpUrl}/a/console/pmsn/account/editpwd`
config.docsUrl = `${mpUrl}/a/mdocs/Support/Detail?docType=2&docID=247`

export default config
