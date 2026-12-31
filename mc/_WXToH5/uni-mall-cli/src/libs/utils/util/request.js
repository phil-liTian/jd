import axios from 'axios'
import store from '@/store/index'
import $common from '@/libs/utils/common'
import base from '../../../libs/utils/config/base'
import apiSecurity from './apiSecurity'
// import privacyApiInterceptor from './jsencrypt/privacyApiInterceptor'

// create an axios instance
const service = axios.create({
  withCredentials: true, // send cookies when cross-domain requests 注意：withCredentials和后端配置的cross跨域不可同时使用
  timeout: 6000, // request timeout
})

service.defaults.retryDelay = 1000

// request拦截器,在请求之前做一些处理
service.interceptors.request.use(
  (config) => {
    if (!config.headers) {
      config.headers = {}
    }

    // 获取安全请求头参数
    const signInfo = apiSecurity.getSecurityHeaders()
    config.headers = {
      ...config.headers,
      ...signInfo.headers,
    }

    if (store.state.token) {
      config.headers['Token'] = store.state.token
    }

    if (config.header) {
      config.headers = Object.assign(config.headers, config.header)
    }

    // 获取安全API URL
    const apiUrl = apiSecurity.getSecurityUrl(config.url)
    config.url = apiUrl

    // 记录当前页面的所有请求
    config.cancelToken = new axios.CancelToken((cancel) => {
      const cancelToken = [...store.getters.cancelToken, { method: config.method, url: config.url, cancel }]
      store.commit('base/setCancelToken', { index: '', cancelToken })
    })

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

    // 隐私字段解密
    // if (res.data.d?.bizCode !== undefined && res.data.d?.data !== undefined) {
    //   privacyApiInterceptor.decryptReponseData(res.config.encrypt_url, res.data.d.data)
    // } else if (res.data?.d !== undefined) {
    //   privacyApiInterceptor.decryptReponseData(res.config.encrypt_url, res.data.d)
    // }

    if (res.data.m === 1) {
      return res.data
    }
    /**
     * 用户状态拦截
     * 328用户不存在 320用户token错误或已过期 311用户不存在或已冻结
     */
    if (res.data.m === 320 || res.data.m === 311) {
      // 清除登录态
      store.commit('user/cleanStorage')
      store.commit('user/cleanSignStorage')
      // 去登录
      if (!res.config.cancelAuth) {
        if (getCurrentPages().length) {
          const $route = getCurrentPages()[getCurrentPages().length - 1]
          if ($route?.pageUrl) {
            $common.goAuthPage({ url: decodeURIComponent($route.pageUrl), routeType: 'replace' })
            return
          }
        }
        $common.goAuthPage({ routeType: 'replace' })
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

// 在main.js中放入这段自定义适配器的代码，就可以实现uniapp的app和小程序开发中能使用axios进行跨域网络请求，并支持携带cookie
axios.defaults.adapter = function (config) {
  return new Promise((resolve, reject) => {
    var settle = require('axios/lib/core/settle')
    var buildURL = require('axios/lib/helpers/buildURL')
    var baseURL = config.baseURL ? config.baseURL : ''
    const url = baseURL + buildURL(config.url, config.params, config.paramsSerializer)
    // 获取安全请求头参数
    const signInfo = apiSecurity.getSecurityHeaders()
    config.headers = {
      ...config.headers,
      ...signInfo.headers,
    }
    // 获取安全API URL
    const apiUrl = apiSecurity.getSecurityUrl(url)
    uni.request({
      method: config.method.toUpperCase(),
      url: apiUrl,
      header: config.headers,
      data: config.data,
      dataType: config.dataType,
      // #ifndef MP-ALIPAY
      responseType: config.responseType,
      // #endif
      sslVerify: config.sslVerify,
      complete: function complete(response) {
        response = {
          data: response.data,
          status: response.statusCode,
          errMsg: response.errMsg,
          header: response.header,
          config: config,
        }

        settle(resolve, reject, response)
      },
    })
  })
}

async function request(opts) {
  // 添加Header token
  const token = store.getters.token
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

  // 隐私字段加密
  // opts.encrypt_url = opts.url // 中间变量用于存原始请求地址，用于解密
  // const encryptOpts = privacyApiInterceptor.encryptRequestData(opts.url, opts.data)
  // opts.url = encryptOpts.url
  // opts.data = encryptOpts.data

  const opts_mixin = { baseURL: store.state.base.envConfig.baseURL, method: 'post', ...opts }
  // replaceOptsMixin(opts_mixin, 'tuan')
  // replaceOptsMixin(opts_mixin, 'hui')

  return service(opts_mixin)
}

// function replaceOptsMixin(opts, type) {
//   const isProd = base.getEnvConfig()?.env === 'production'
//   if (opts.url.startsWith(`api/${type}`)) {
//     opts.url = opts.url.replace(`api/${type}`, '')
//     opts.baseURL = `https://${type}api${isProd ? '' : '-t'}.mallcoo.cn`
//   }
// }

export default request
