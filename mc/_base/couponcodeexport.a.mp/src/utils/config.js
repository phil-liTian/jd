const mpUrl = process.env.VUE_APP_MP_URL;
const mUrl = process.env.VUE_APP_M_URL;

const mpBase = mpUrl && mpUrl.endsWith("/") ? mpUrl.slice(0, -1) : mpUrl;
const mBase = mUrl && mUrl.endsWith("/") ? mUrl.slice(0, -1) : mUrl;

const config = {
  mpUrl,
  mUrl,
  login: `${mpBase}/a/passport`,
  couponMp: `${mpBase}/a/coupon/`,
  liteappMp: `${mpBase}/a/liteapp/`,
  couponUrl: `${mBase}/a/coupon/`,
  sysApi: process.env.VUE_APP_BASE_SYSAPI || process.env.VUE_APP_BASE_API
};

export default config;
