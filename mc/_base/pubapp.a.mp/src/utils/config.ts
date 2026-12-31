const readEnv = (key: string) => {
  const w = (window as any)?.MallcooAPi
  return w && Object.keys(w || {}).length ? w[`VITE_${key}`] : (import.meta as any).env[`VITE_${key}`]
}

// —— 同主域 MP 统一派生（原 .env 中 VITE_local / VITE_cookie / VITE_liteApp 均来自 CM_DOMAIN_MP）——
const local = readEnv('local') || ''
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local
const mpHost = mpBase.replace(/^https?:\/\//, '')

// 兼容：若运行时仍显式注入了 VITE_cookie / VITE_liteApp，则优先使用；否则由 mpHost/mpBase 派生。
const cookie = readEnv('cookie') || mpHost
const liteApp = readEnv('liteApp') || (mpBase ? `${mpBase}/a/liteapp` : '')

const config: any = {
  local,
  mpBase,
  mpHost,
  upload: readEnv('upload') || '',
  pic: readEnv('pic') || '',
  cookie,
  cookie_domain: cookie,
  track: readEnv('track') || '',
  coupon: readEnv('coupon') || '',
  mpres: readEnv('mpres') || '',
  transfer: readEnv('transfer') || '',
  user: readEnv('user') || '',
  plugin: readEnv('plugin') || '',
  liteApp,
  mLocal: readEnv('mLocal') || '',
  loginUrl: `${mpBase}/a/passport`,
  signoutUrl: `${mpBase}/a/passport/loginOut`,
  passwordUrl: `${mpBase}/a/pmsn`,
}

export default config