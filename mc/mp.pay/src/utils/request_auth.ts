import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'

const service = axios.create({
  baseURL: import.meta.env.VITE_APP_AUTH_API,
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
})

service.interceptors.request.use(
  (config) => {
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
    if (res.m === 1 || res.success) {
      return res
    }

    //1001：用户失效 （跳转登录）
    //1002：用户token错误或已过期 （跳转登录）
    //1003：登录密码过期 （跳转登录）

    if ([1001, 1002, 1003].includes(code)) {
      store.dispatch('user/resetToken').then(() => {
        location.href = `${import.meta.env.VITE_APP_LOGIN}/login?callbackUrl=${encodeURIComponent(location.href)}`
      })
    } else {
      ;(window as any).MpGoHandle.init(res)
    }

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

function request(opts: any) {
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
