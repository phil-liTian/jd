/*
 * @Author: phil
 * @Date: 2026-09-01 13:56:38
 */
const local = process.env.VUE_APP_LOCAL
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  plugin_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/Login`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
  imgPath: process.env.VUE_APP_PIC_ROOT,
  uploadUrl: process.env.VUE_APP_UPLOAD_API,
  baseUrl: mpBase,
  propOptions: {
    baseUrl: mpBase,
    menuApi: '',
    signoutUrl: `${mpBase}/a/passport/Login`,
    passwordUrl: `${mpBase}/a/pmsn`,
    handleUrl: `${mpBase}/a/publicpage/service`,
    imgPath: process.env.VUE_APP_PIC_ROOT,
  },
}

export default config
