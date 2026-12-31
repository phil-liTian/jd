const config: Record<string, string> = {
  // 公共 (各项目保持统一)
  local: '',
  upload: '',
  pic: '',
  cookie: '',
  track: '',
  mdomain: '',
  download: '',
  // 业务类 (以下为举例，可按规范根据实际情况自行定义)
  coupon: '',
  mpres: '',
  transfer: '',
  user: '',
  plugin: '',
  modelengine: '',
};

const injectedConfig = window.MallcooAPi;
for (const key in config) {
  config[key] =
    injectedConfig && Object.keys(injectedConfig).length
      ? injectedConfig[`VITE_${key}`] || ''
      : import.meta.env[`VITE_${key}`] || '';
}
export default config;
