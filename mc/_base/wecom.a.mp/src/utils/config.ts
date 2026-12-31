const local = process.env.VUE_APP_LOCAL || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  audioRoot: process.env.VUE_APP_AUDIO_ROOT,
  uploadApi: process.env.VUE_APP_UPLOAD_API,
  picRoot: process.env.VUE_APP_PIC_ROOT,
  videoRoot: process.env.VUE_APP_VIDEO_ROOT,
  mDomain: process.env.VUE_APP_M_DOMAIN,
  mpresPath: process.env.VUE_APP_MPRES_PATH,
  // 同主域名派生路径
  userDomain: `${mpBase}/a/user`,
  couponDomain: `${mpBase}/a/coupon`,
  liteapp: `${mpBase}/a/liteapp`,
  invite: `${mpBase}/a/invite`,
  tuan: `${mpBase}/a/tuan`,
  shopping: `${mpBase}/a/shopping`,
}

export default config