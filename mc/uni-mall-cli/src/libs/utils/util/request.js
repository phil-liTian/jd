import axios from 'axios'
import store from '@/store/index'
import $common from '@/libs/utils/common'

const calculateMD5 = (body, timestamp) => {
  const CryptoJS = require('../extra_library/crypto-js.min')
  try {
    const publicKey = 'a3f7b9c1d2e4f5g6h7'
    const privateKey = 'K7xP2-'
    const combinedString = `${publicKey}${timestamp}${privateKey}${JSON.stringify(body)}`
    return CryptoJS.MD5(combinedString).toString()
  } catch (error) {
    return ''
  }
}

// create an axios instance
const service = axios.create({
  withCredentials: true, // send cookies when cross-domain requests 注意：withCredentials和后端配置的cross跨域不可同时使用
  timeout: 6000, // request timeout
})

service.defaults.retryDelay = 1000

// request拦截器,在请求之前做一些处理
service.interceptors.request.use(
  (config) => {
    if (store.state.token) {
      config.headers['Token'] = store.state.token
    }
    
    // 检查是否为 upload 接口，如果是则跳过处理（imgUtil.js 已设置所有必要的 headers）
    const isUploadRequest = config.url && config.url.includes('a/upload3/UpLoad/UpLoadBase64')
    
    if (!isUploadRequest) {
      // 只对非上传接口添加 publickey, timestamp 和 sign
      const timestamp = Date.now()
      const publicKey = 'a3f7b9c1d2e4f5g6h7'
      config.headers['PublicKey'] = publicKey
      config.headers['Timestamp'] = timestamp
      config.headers['Sign'] = calculateMD5(config.data, timestamp)
    }
    // 请求时间戳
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
      // 去登录
      if (!res.config.cancelAuth) {
        $common.goAuthPage()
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
    uni.request({
      method: config.method.toUpperCase(),
      url: baseURL + buildURL(config.url, config.params, config.paramsSerializer),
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
  const opts_mixin = { baseURL: store.state.base.envConfig.baseURL, method: 'post', ...opts }

  return service(opts_mixin)
}

export default request
