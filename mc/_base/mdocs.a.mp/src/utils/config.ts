const config = {
  baseApi: '',
  pictureUrl: '',
  baseUrl: '',
  loginUrl: '',
  cookie_domain: '',
  uploadUrl: '',
  mpBase: '',
  mpHost: '',
  baseLogin: '',
  signoutUrl: '',
  passwordUrl: '',
  handleUrl: ''
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

const mpBase = config.baseUrl ? config.baseUrl.replace(/\/$/, '') : ''
const mpHost = mpBase.replace(/^https?:\/\//, '')

config.mpBase = mpBase
config.mpHost = mpHost
config.cookie_domain = config.cookie_domain || mpHost
config.baseApi = `${mpBase}/api`
config.baseLogin = config.baseLogin || `${mpBase}/a/passport/mclogin`
config.signoutUrl = config.signoutUrl || `${mpBase}/a/passport/LoginOut`
config.passwordUrl = config.passwordUrl || `${mpBase}/a/pmsn`
config.handleUrl = config.handleUrl || `${mpBase}/a/publicpage/service`

export default config
