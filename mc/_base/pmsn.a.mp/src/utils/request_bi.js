import axios from 'axios'
import { Message } from 'element-ui'
import store from '@/store'
import { getToken } from '@/utils/auth'
import config from '@/utils/config'

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_bi,
  // baseURL: process.env.VUE_APP_PMSN, // url = base url + request url
  // withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    'Mallcoo-BI-Source': 'BI2.0',
    'Accept-Language': 'zh-cn',
    'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
  },
})

// request interceptor
service.interceptors.request.use(
  (config) => {
    // do something before request is sent

    if (store.getters.token) {
      // let each request carry token
    }
    return config
  },
  (error) => {
    // do something with request error
    return Promise.reject(error)
  }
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
  (response) => {
    const res = response.data
    const code = res.code
    const msg = res.message

    if (code === 200) {
      return res
    }
    Message({
      message: msg || 'Error',
      type: 'error',
      duration: 3 * 1000,
      onClose: () => {
        if (code === 1001 || code === 1002 || code === 1003) {
          store.dispatch('user/resetToken').then(() => {
            const href = window.MallcooApi.loginUrl
            location.href = href || `${config.login}/login?callbackUrl=${encodeURIComponent(location.href)}`
          })
        }
      },
    })

    return res
  },
  (error) => {
    if (error.response.config.url.includes('/user?') && error.response.data.code == -1) {
      return Promise.reject('')
    } else {
      Message({
        message: error,
        type: 'error',
        duration: 5 * 1000,
      })
      return Promise.reject('')
    }
  }
)

function request(opts) {
  const opts_mixin = { ...opts }
  if (store.getters.mallInfo.MallID) {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID
  }
  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data)
      })
      .catch((e) => reject(e))
  })
}

export default request
