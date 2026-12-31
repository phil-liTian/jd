import axios from 'axios'
import Qs from 'qs'
import { showToast } from '@nutui/nutui'
import { gotoLogin } from './login'

// create an axios instance
const service = axios.create({
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
  paramsSerializer: function (params) {
    return Qs.stringify(params, { arrayFormat: 'brackets' })
  },
})

service.interceptors.request.use(
  config => {
    const controller = new AbortController() // 每个请求时都新生成一个AbortController实例
    config.signal = controller.signal // 设置请求的signal字段为new AbortController()的signal
    useUserStore().addRequest(controller)
    if (useUserStore().token) {
      // let each request carry token
    }
    return config
  },
  error => {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  response => {
    const res = response.data

    const code = res.Code || res.m
    const msg = res.Message

    if ([320, 321].includes(code)) {
      useUserStore()
        ?.resetToken()
        ?.then(() => {
          gotoLogin()
        })
    }

    return res
  },
  error => {
    showToast.text(error)
    return Promise.reject('')
  }
)

function request(opts: any): Promise<unknown> {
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
