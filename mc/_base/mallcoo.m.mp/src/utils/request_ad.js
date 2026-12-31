import axios from 'axios'
import { MessageBox, Message } from 'element-ui'
import store from '@/store'
import common_ad from '@/utils/common_ad'
import { removeToken } from '@/utils/auth' // get token from cookie

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_BASE_API_CUSTOM, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { 'Content-Type': 'application/json' },
})

// request interceptor
service.interceptors.request.use(
  // function(config) {
  //   return config
  // },
  // function(error) {
  //   return Promise.reject(error)
  // },
  config => {
    // do something before request is sent

    if (store.getters.token) {
      // let each request carry token
    }

    return config
  },
  error => {
    // do something with request error
    return Promise.reject(error)
  },
)

// response interceptor
service.interceptors.response.use(
  /**
   * If you want to get http information such as headers or status
   * Please return  response => response
   */

  /**
   * Determine the request status by custom code
   * Here is just an example
   * You can also judge the status by HTTP Status Code
   */
  response => {
    // const res = response.data
    // return res

    if (response.data.m && response.data.m != 1) {
      if (response.data.m === 320 || response.data.m === 321) {
        //token失效或者登录状态异常，清除token
        removeToken()
        location.href = `${process.env.VUE_APP_M2_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
      } else {
        common_ad.showToast({
          title: response.data.e,
        })
      }
    } else if (response.data.Code && response.data.Code != 1) {
      if (response.data.Code === 320 || response.data.Code === 321) {
        //token失效或者登录状态异常，清除token
        removeToken()
        location.href = `${process.env.VUE_APP_M2_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
      } else {
        common_ad.showToast({
          title: response.data.Message,
        })
      }
    }
    return response
  },
  error => {
    common_ad.showToast({
      title: '网络请求失败',
    })
    return Promise.reject(error)
  },
)

export default function request(opts) {
  const params = { method: 'post', ...opts }
  return new Promise((resolve, reject) => {
    return service(params)
      .then(response => {
        resolve(response.data)
      })
      .catch(e => reject(e.data.e))
  })
}
