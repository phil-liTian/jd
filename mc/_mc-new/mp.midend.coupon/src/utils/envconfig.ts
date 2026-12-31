const envconfig: Record<string, string> = {
  // 公共 (各项目保持统一)
  local: '',
  upload: '',
  pic: '',
  cookie: '',
  mdomain: '',
  mpres: '',
};

for (const key in envconfig) {
  envconfig[key] = import.meta.env[`VITE_${key}`];
}
export default envconfig;
