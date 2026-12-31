const local = process.env.VUE_APP_LOCAL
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
  couponMp: `${mpBase}/a/coupon`,
  userCenter: `${mpBase}/a/user`,

  // API 路径前缀
  baseApi: '/api',
  baseSysApi: '/api',
  baseMedailApi: '/api/medal',

  // 默认图片路径
  defaultLogoPic: `sp_mall/79/1e/70/24-46c0-492a-bab5-a6ff5a3e24df.png`,
  defaultBackgroundPic: 'sp_mall/7f/1e/7c/79-3d85-4887-9c63-dc6f96573d37.png',
}

export default config
