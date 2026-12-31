const local = process.env.VUE_APP_local || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: process.env.VUE_APP_COOKIE_DOMAIN || mpHost,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  pluginUrl: process.env.VUE_APP_MALL_PLUGIN_URL || `${mpBase}/a/plugin/`,
  bimUrl: `${mpBase}/a/console/bim`,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/loginOut`,
  passwordUrl: `${mpBase}/a/pmsn-cdp/account/editpwd`,
  accountInfoUrl: `${mpBase}/a/pmsn-cdp/account/info`,
  logoutUrl: `${mpBase}/api/passport/home/logout`,
  baseUrl: mpBase,
  propOptions: {
    baseUrl: mpBase,
    signoutUrl: `${mpBase}/a/passport/loginOut`,
    passwordUrl: `${mpBase}/a/pmsn-cdp/account/editpwd`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
  },
}

export default config
