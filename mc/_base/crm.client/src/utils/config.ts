const config = {
  local: '',
  upload: '',
  uploadUrl: 'https://upload3.mallcoo.cn',
  pic: '',
  cookie: '',
  track: '',
  local_h5: '',
}

for (const key in config) {
  config[key] = Object.keys(window?.MallcooAPi || {})?.length ? window.MallcooAPi[`VITE_${key}`] : import.meta.env[`VITE_${key}`]
}

export default config
