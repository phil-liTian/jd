const local = process.env.VUE_APP_local;
const mpBase = local.endsWith('/') ? local.slice(0, -1) : local;

const config = {
  local,
  login: `${mpBase}/a/passport`,
  msgApi: `${mpBase}/a/msg/`,
  parkApi: `${mpBase}/api/park/`,
  medalSrc: `${mpBase}/a/medal/list`,
  plugin: `${mpBase}/a/plugin`,
  game: process.env.VUE_APP_GAME,
  tagSrc: process.env.VUE_APP_TAG_SRC,
};

export default config;
