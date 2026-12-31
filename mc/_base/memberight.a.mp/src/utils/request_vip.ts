import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
import config from '@/utils/config'
// create an axios instance
const service = axios.create({
  baseURL: config.vipUrl, // url = base url + request url
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
})

service.interceptors.request.use(
  (config) => {
    if (store.getters.token) {
      // let each request carry token
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  (response) => {
    const res = response.data
    const code = res.m || res.code
    const msg = res.e

    if (code == 1 || res.success) {
      return res
    }

    //1009：用户无功能权限（跳转无权限页面）
    if ([1009].includes(code)) {
      ;(window as any).MpGoHandle.init(res)
    } else {
      ElMessage({
        message: msg,
        type: 'error',
        duration: 3 * 1000,
      })
    }
    return res
  },
  (error) => {
    ElMessage({
      message: error,
      type: 'error',
      duration: 5 * 1000,
    })
    return Promise.reject('')
  }
)

function request(opts: any): Promise<unknown> {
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
