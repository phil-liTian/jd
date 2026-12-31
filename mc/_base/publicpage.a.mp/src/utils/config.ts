const local = process.env.VUE_APP_local || process.env.VUE_APP_LOCAL || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  pic: process.env.VUE_APP_pic || '',
  upload: process.env.VUE_APP_upload || '',
  gift: process.env.VUE_APP_GIFT || `${mpBase}/a/aigcstream/`,
  gift1: process.env.VUE_APP_GIFT1 || `${mpBase}/a/gift/`,
  baseSysApi: process.env.VUE_APP_BASE_SYSAPI || '',
  baseSampleApi: process.env.VUE_APP_BASE_SAMPLEAPI || '',
  baseService: `${mpBase}/a/publicpage/service?mallID=10296`,
  baseCropper: `${mpBase}/a/publicpage/cropper`,
}

export default config
