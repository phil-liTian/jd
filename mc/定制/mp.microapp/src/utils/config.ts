const local = import.meta.env.VITE_APP_LOCAL
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local

const config = {
  local,
  upload: import.meta.env.VITE_APP_UPLOAD,
  picRoot: import.meta.env.VITE_APP_PIC_ROOT,
  cookieDomain: import.meta.env.VITE_APP_COOKIE_DOMAIN,
  bimApi: import.meta.env.VITE_APP_BIM_API || `${mpBase}/api/bim`,

  password: `${mpBase}/a/passport`,
  pmsnApi: `${mpBase}/a/pmsn`,
  photobonus: import.meta.env.VITE_APP_PHOTOBONUS || `${mpBase}/a/photobonus/`,
  msg2: import.meta.env.VITE_APP_MSG2 || `${mpBase}/a/msg-cdp/`,
  analysis: import.meta.env.VITE_APP_ANALYSIS || `${mpBase}/a/analysis/`,
  dashboard: import.meta.env.VITE_APP_DASHBOARD || `${mpBase}/a/dashboard/`,
  bi: import.meta.env.VITE_APP_BI || `${mpBase}/a/bi/`,
  bim: import.meta.env.VITE_APP_BIM || `${mpBase}/a/bim/`,
  skynet: import.meta.env.VITE_APP_SKYNET || `${mpBase}/a/skynet/`,
  mdocs: import.meta.env.VITE_APP_MDOCS || `${mpBase}/a/mdocs/`,
  ims: import.meta.env.VITE_APP_IMS || `${mpBase}/a/ims/`,
  home: import.meta.env.VITE_APP_HOME || `${mpBase}/a/home/`,
  org: import.meta.env.VITE_APP_ORG || `${mpBase}/a/org/`,
  pmsn: import.meta.env.VITE_APP_PMSN || `${mpBase}/a/pmsn-cdp/`,
  // sms: import.meta.env.VITE_APP_SMS || `${mpBase}/a/smscenter-cdp/`,
  open2: import.meta.env.VITE_APP_OPEN2 || `${mpBase}/a/open2/`,
  email: import.meta.env.VITE_APP_EMAIL || `${mpBase}/a/email-cdp/`,
  userMp: (import.meta.env.VITE_APP_USER || '').replace(/\/$/, ''),
}

export default config
