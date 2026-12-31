import axios from 'axios'
import { Message } from 'element-ui'
import store from '@/store'
import router from '@/router'

let isHasGo = false;

// create an axios instance
const service = axios.create({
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
    const code = res.m || res.code || res.Code
    const $route = router.app.$route
    if (code != undefined) {
      if (code == 320) {
        // 没有权限
        router.replace({ name: 'noauthIndex', query: { mallID: $route.query.mallID } })
      } else if (code == 321) {
        // 未购买此服务
        router.replace({ name: 'nopurchasedIndex', query: { mallID: $route.query.mallID, pid: res.serialNo } })
      } else if (code > 20000) {
        if(!isHasGo) {
          isHasGo=true;
           // 销控
          MpGoHandle.init(res)
        } 
      }

      return res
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
  if (store.getters.mallInfo.MallID) {
    opts_mixin.data.MallID = store.getters.mallInfo.MallID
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
