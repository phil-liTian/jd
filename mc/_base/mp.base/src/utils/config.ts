/*
 * @Author: phil
 * @Date: 2026-09-01 12:43:00
 */
const local = process.env.VUE_APP_local || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

// 图片域名（同时作为“团购/活动详情”接口的基础域名，两者复用同一域名）
const picBase = process.env.VUE_APP_pic
// 如果 env 中显式配置了 tuanbaseurl（例如开发环境使用独立域名），则以其为准；
// 否则默认在图片域名后拼接 /a/tuan（生产环境即为此形式，避免重复配置域名）
const tuanBaseUrl = `${mpBase}/a/tuan`

const config = {
  local,
  mpBase,
  mpHost,
  cookie_domain: mpHost,
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/LoginOut`,
  passwordUrl: `${mpBase}/a/passport`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  payconfigUrl: `${mpBase}/a/commpage/pay`,
  mapsrcUrl: `${mpBase}/a/commpage/bdmap`,
  commpageUrl: `${mpBase}/a/commpage`,
  picBase,
  tuanBaseUrl,
}

export default config