const local = process.env.VUE_APP_local
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local

const config = {
  local,
  login: `${mpBase}/a/passport`,
  couponMp: `${mpBase}/a/coupon`,
  link: mpBase,
  upload: process.env.VUE_APP_upload,
  pic: process.env.VUE_APP_pic,
  cookie: mpBase,
  baseApi: process.env.VUE_APP_BASE_API,
  baseApi2: process.env.VUE_APP_BASE_API2,
}

export default config
