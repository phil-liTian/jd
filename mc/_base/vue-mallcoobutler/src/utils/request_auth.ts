import axios from 'axios'
import qs from 'qs'
import { gotoLogin } from './login'
import { useUserStore } from '@/store/user'

const service = axios.create({
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
  paramsSerializer: function (params) {
    return qs.stringify(params, { arrayFormat: 'brackets' })
  },
})

service.interceptors.request.use(
  config => {
    const controller = new AbortController() // 每个请求时都新生成一个AbortController实例
    config.signal = controller.signal // 设置请求的signal字段为new AbortController()的signal
    useUserStore().addRequest(controller)
    return config
  },
  error => {
    return Promise.reject(error)
  }
)

service.interceptors.response.use(
  response => {
    const res = response.data
    const code = res.m
    const msg = res.e
    if (res.m === 1 || res.success) {
      return res
    }

    //1001：用户失效 （跳转登录）
    //1002：用户token错误或已过期 （跳转登录）
    //1003：登录密码过期 （跳转登录）

    if ([1001, 1002, 1003].includes(code)) {
      useUserStore()
        ?.resetToken()
        ?.then(() => {
          gotoLogin()
        })
    }

    return res
  },
  error => {
    showToast.fail(error.Message)
    return Promise.reject(error)
  }
)

function request(opts: any) {
  const opts_mixin = { method: 'post', ...opts }
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data)
      })
      .catch(e => reject(e))
  })
}

export default request
