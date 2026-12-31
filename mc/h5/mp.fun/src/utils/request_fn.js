import axios from 'axios'
import { MessageBox, Message } from 'element-ui'
import store from '@/store'
import router from '@/router'

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_BASE_API, // url = base url + request url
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


    if (code == 1) {
      return res
    }

    if (code == 320) {
      // 未购买此服务
      router.replace({ path: '/a/fun/noauth/index', query: { mallID: $route.query.mallID } })
    } else if (code == 321) {
      // 未购买此服务
      router.replace({ path: '/a/fun/nopurchased/index', query: { mallID: $route.query.mallID, pid: res.serialNo } })
    } else if (code >= 20000){
      //销控
        MpGoHandle.init(res)
    }
    return res
    // if the custom code is not 20000, it is judged as an error.
    // if (res.m !== 1) {
    //   Message({
    //     message:res.e || 'Error',
    //     type: 'error',
    //     duration: 5 * 1000,
    //   })

    //   // 50008: Illegal token; 50012: Other clients logged in; 50014: Token expired;
    //   if (res.m === 50008 || res.m === 50012 || res.m === 50014) {
    //     // to re-login
    //     MessageBox.confirm('You have been logged out, you can cancel to stay on this page, or log in again', 'Confirm logout', {
    //       confirmButtonText: 'Re-Login',
    //       cancelButtonText: 'Cancel',
    //       type: 'warning',
    //     }).then(() => {
    //       store.dispatch('user/resetToken').then(() => {
    //         location.reload()
    //       })
    //     })
    //   }
    //   return Promise.reject(new Error(res.e || 'Error'))
    // }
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
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data)
      })
      .catch(e => reject(e))
  })
}

export default request
