/*
 * @Author: phil
 * @Date: 2026-09-16 15:01:00
 */
const local = process.env.VUE_APP_LOCAL || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  pic: process.env.VUE_APP_PIC_ROOT,
  upload: process.env.VUE_APP_UPLOAD_API,
  tuanBase: mpBase + '/a/tuan',
  tuanApiBase: mpBase + '/api/tuan',
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/passport`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  payIframeSrc: `${mpBase}/a/commpage/pay`,
}

export default config
