import axios from 'axios'
import { useUserStore } from '@/stores/user'
import { goAuthPage } from './route'
import Qs from 'qs'
import 'vant/es/toast/style'

// create an axios instance
const service = axios.create({
  withCredentials: true, // send cookies when cross-domain requests 注意：withCredentials和后端配置的cross跨域不可同时使用
  timeout: 6000, // request timeout
  paramsSerializer: function (params) {
    return Qs.stringify(params, { arrayFormat: 'brackets' })
  },
})

service.defaults.retryDelay = 1000

// request拦截器,在请求之前做一些处理
service.interceptors.request.use(
  (config) => {
    const userStore = useUserStore()
    if (userStore.token) {
      config.headers['Token'] = userStore.token
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)

//配置成功后的拦截器
service.interceptors.response.use(
  (res) => {
    if (!res.data) {
      return
    }
    if (res.data.m === 1) {
      return res.data
    }
    /**
     * 用户状态拦截
     * 328用户不存在 320用户token错误或已过期 311用户不存在或已冻结
     */
    const userStore = useUserStore()
    if (res.data.m === 320 || res.data.m === 311) {
      // 清除登录态
      userStore.cleanStorage()
      userStore.cleanSignStorage()
      // 去登录
      if (!res.config.cancelAuth) {
        goAuthPage({ url: location.href })
      }
    }
    // 接口不支持用户冻结状态330，暂时无法展示 /v/index/404?c=303
    return res.data
    // return Promise.reject(res.data)
  },
  (err) => {
    var config = err.config
    // 如果配置不存在或未设置重试选项，则拒绝
    if (config?.retry === undefined) return Promise.reject({})

    // 设置变量以跟踪重试次数
    config.__retryCount = config.__retryCount || 0

    // 判断是否超过总重试次数
    if (config.__retryCount >= config.retry) {
      // 返回错误并退出自动重试
      return Promise.reject({})
    }

    // 增加重试次数
    config.__retryCount += 1

    //打印当前重试次数
    // console.log(config.url + ' 自动重试第' + config.__retryCount + '次')

    // 创建新的Promise
    var backoff = new Promise(function (resolve) {
      setTimeout(function () {
        resolve()
      }, config.retryDelay || 1)
    })

    // 返回重试请求
    return backoff.then(function () {
      return service(config)
    })
  }
)

async function request(opts) {
  // 添加Header token
  const userStore = useUserStore()
  const token = userStore.token
  if (token) {
    if (Object.prototype.toString.call(opts.data) === '[object Object]') {
      if (opts.data.Header) {
        opts.data.Header['Token'] = token
      } else {
        opts.data.Header = {
          Token: token,
        }
      }
    }
  }
  const opts_mixin = { baseURL: '/', method: 'post', ...opts }

  return service(opts_mixin)
}

export default request
