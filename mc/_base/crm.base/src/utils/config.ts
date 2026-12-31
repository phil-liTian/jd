const local = import.meta.env.VITE_APP_local;
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local;

const config = {
  local,
  mpBase,
  passwordUrl: `${mpBase}/a/pmsn`,
  logoutUrl: `${mpBase}/a/passport`,
};

export default config;
