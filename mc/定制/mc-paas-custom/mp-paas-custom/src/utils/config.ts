// 双源读取：优先 window.MallcooAPi（基座注入），回退 import.meta.env（.env 文件）
const readEnv = (key: string) => {
  const w = (window as any)?.MallcooAPi
  return w && Object.keys(w || {}).length ? w[key] : (import.meta as any).env[key]
}

const local = readEnv('VITE_local') || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

const config = {
  // 公共 (各项目保持统一)
  local,
  mpBase,
  mpHost,
  upload: readEnv('VITE_upload') || '',
  pic: readEnv('VITE_pic') || '',
  cookie: mpHost,
  cookie_domain: mpHost,
  track: readEnv('VITE_track') || '',
  // 业务类
  coupon: `${mpBase}/a/coupon`,
  mpres: readEnv('VITE_mpres') || '',
  transfer: readEnv('VITE_transfer') || '',
  user: readEnv('VITE_user') || '',
  plugin: readEnv('VITE_plugin') || '',
  liteApp: readEnv('VITE_liteApp') || '',
  mhost: readEnv('VITE_mhost') || '',
  // 派生：同主域 MP 三级子域扁平化
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/loginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
  handleUrl: `${mpBase}/a/publicpage/service`,
  commpageUrl: `${mpBase}/a/commpage`,
}

export default config
