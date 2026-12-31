const now_env = import.meta.env.VITE_APP_PACKAGE_ENV
const conf: any = { develop: '-t', pre: '', production: '' }
const isLocal = now_env === ''

if (isLocal) {
} else {
  const env: string = conf[now_env]
}

export default {}
