/*
 * @Author: phil
 * @Date: 2026-09-02 20:18:31
 */
// 从环境变量获取配置（双源读取：优先 window.MallcooAPi，回退 import.meta.env）
const _window: any = window
const MallcooAPi = _window.MallcooAPi

const readEnv = (key: string) => {
  if (MallcooAPi && Object.keys(MallcooAPi || {}).length) {
    const v = MallcooAPi[`VUE_APP_${key}`]
    if (v) return v
  }
  return (import.meta as any).env[`VUE_APP_${key}`]
}

const local = readEnv('BASE_URL') || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  local,
  mpBase,
  mpHost,
  baseUrl: mpBase,
  baseApi: `${mpBase}/api`,
  baseLogin: `${mpBase}/a/passport`,
  pictureUrl: readEnv('PICTURE_URL') || '',
  cookie_domain: mpHost,
  mdomain: readEnv('M_DOMAIN') || '',
  uploadUrl: readEnv('UPLOAD_URL') || '',
  biUrl: mpHost ? `https://${mpHost}/a/bi/` : '',
}

export default config