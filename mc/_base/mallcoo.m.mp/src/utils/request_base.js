import axios from "axios"
import { Toast } from "vant"
import store from "@/store"
import { removeToken } from "@/utils/auth"

// create an axios instance
const service = axios.create({
  withCredentials: false,
  timeout: 15000,
  headers: { "Content-Type": "application/json" },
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
    const code = res.m || res.Code
    const errMsg = res.e || res.Message || "Error"

    // 处理m接口
    if (code === 1) {
      return res
    } else {
      if (code) {
        if (code === 320 || code === 321 || code === 602 || code === 1001) {
          //token失效或者登录状态异常，清除token
          removeToken()
          Toast(errMsg)
          location.href = `${process.env.VUE_APP_M2_LOGIN}/Login?callbackUrl=${encodeURIComponent(location.href)}`
          return
        }
        return res
      } else {
        errMsg ? Toast(errMsg) : console.log("错误")
      }
      return Promise.reject(new Error(errMsg))
    }
  },
  error => {
    error.e || error.Message ? Toast(error.e || error.Message || "Error") : console.log("接口错误")
    return Promise.reject(error)
  },
)

function request(opts) {
  const opts_mixin = { method: "post", ...opts }
  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data)
      })
      .catch(e => reject(e))
  })
}

export default request
