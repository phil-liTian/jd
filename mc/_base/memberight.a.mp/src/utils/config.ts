const local = process.env.VUE_APP_LOCAL || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/passport`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  commpageUrl: `${mpBase}/a/commpage`,
  imsNewUrl: mpBase,
  vipUrl: process.env.VUE_APP_VIP || `${mpBase}/api/vip/`,
  imsUrl: `${mpBase}/a/ims`,
  tuanUrl: `${mpBase}/a/tuan/`,
  giftUrl: `${mpBase}/a/gift/`
}

export default config
