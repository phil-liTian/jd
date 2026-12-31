import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
// cdp 业务请求实例：与 mall 隔离，携带 Project-Type: cdp 头
const service = axios.create({
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json', 'Project-Type': 'cdp' },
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
    const code = res.m
    const msg = res.e

    if (code == 1) {
      return res
    }

    ElMessage({
      message: msg,
      type: 'error',
      offset: 250,
      duration: 3 * 1000,
    })

    return res
  },
  (error) => {
    ElMessage({
      message: error,
      type: 'error',
      offset: 250,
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