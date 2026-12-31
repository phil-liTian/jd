const local = process.env.VUE_APP_local;
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local;

const config = {
  local,
  mpBase,
  authApi: `${mpBase}/api/pmsn/`,
  pmsnApi: `${mpBase}/api/pmsn/`,
  mpApi: `${mpBase}/api/home/`,
  pmsApi: `${mpBase}/api/pms/`,
  login: `${mpBase}/a/passport`,
};

export default config;
