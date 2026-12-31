import axios from 'axios'
import { ElMessage } from 'element-plus'
import config from '@/utils/config'
const service = axios.create({
  baseURL: '/api',
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
})

service.interceptors.request.use(
  (config) => {
    // if (store.getters.token) {
    // }

    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

service.interceptors.response.use(
  (response) => {

    const res = response.data
    const code = res.m
    const msg = res.e
    if (res.m === 1 || res.success) {
      return res
    }

    ElMessage({
      message: msg || 'Error',
      type: 'error',
      duration: 3 * 1000,
      onClose: () => {
        if (code === 1001 || code === 1002 || code === 1003) {
          location.href = `${config.loginUrl}/Login?callbackUrl=${encodeURIComponent(location.href)}`
          // useGlobalStore()
          //   .resetToken()
          //   .then(() => {
          //     location.href = `${config.loginUrl}/Login?callbackUrl=${encodeURIComponent(location.href)}`
          //   })
        }
      },
    })

    return res
  },
  (error) => {
    ElMessage({
      message: error.Message,
      type: 'error',
      duration: 5 * 1000,
    })
    return Promise.reject(error)
  }
)

function request (opts: any) {
  const opts_mixin = { method: 'post', ...opts }
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data)
      })
      .catch((e) => reject(e))
  })
}

export default request
