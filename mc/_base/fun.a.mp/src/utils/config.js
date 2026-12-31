const local = process.env.VUE_APP_AUTHCONFIG
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const mLocal = process.env.VUE_APP_M
const mBase = mLocal ? (mLocal.endsWith('/') ? mLocal.slice(0, -1) : mLocal) : ''

const config = {
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/passport`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  authConfigApi: `${mpBase}/api/pmsn/frame/authConfig/current`,
  baseSysApi: `${mpBase}/api`,
  uploadFileApi: `${mpBase}/api/fun/Upload/ImportWinRecord`,
  couponMp: `${mpBase}/a/coupon`,
  mBase,
  gameUrl: `${mBase}/a/game`,
  lipstickUrl: `${mBase}/a/lipstickmachine/`,
}

export default config
