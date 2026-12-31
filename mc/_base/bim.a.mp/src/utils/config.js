const config = {
  picroot: '',
  bimapi: '',
  pmsnUrl: '',
  loginUrl: '',
  changePwd: '',
  dashboardUrl: '',
  dashboardProxy: '',
  cookie: '',
  tenantMode: '',
  manageProxy: '',
  mpUrl: ''
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VUE_APP_config_${key}`] : process.env[`VUE_APP_config_${key}`]
}

config.pmsnUrl = config.mpUrl + '/a/console/pmsn'
config.loginUrl = config.mpUrl + '/a/passport/mclogin'
config.bimapi = config.bimapi || `${config.mpUrl}/api/bim`
config.dashboardUrl = config.mpUrl
config.biapi = config.mpUrl + '/api/bi/api'
config.baseApi = config.mpUrl
config.autotrackapi = '/api/autotrack/api'


export default config
