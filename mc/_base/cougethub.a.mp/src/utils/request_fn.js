import axios from 'axios'
import { MessageBox, Message } from 'element-ui'
import store from '@/store'
import router from '@/router'
import config from '@/utils/config'

// create an axios instance
const service = axios.create({
  baseURL: config.baseApi, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { 'Content-Type': 'application/json' },
})

// request interceptor
service.interceptors.request.use(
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
    const res = response.data
    const code = res.m
    const $route = router.app.$route
    if(res.m == 1) {
      return res.d
    }else {
      if (code == 1004) {
        // 未权限
        router.replace({ path: '/a/cougethub/noauth', query: { mallID: $route.query.mallID } })
        return false
      }
      else if (code == 1001) {
        // 未登录
        location.href = `${config.login}/Login?callbackUrl=${encodeURIComponent(location.href)}`
      }
    }
  },
  error => {
    Message({
      message: error,
      type: 'error',
      duration: 5 * 1000,
    })
    return Promise.reject('')
  },
)

function request(opts) {
  const opts_mixin = { method: 'post', ...opts }
  if (store.getters.mallId) {
    opts_mixin.data.mallId = store.getters.mallId
  }
  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data)
      })
      .catch(e => reject(e))
  })
}

export default request
