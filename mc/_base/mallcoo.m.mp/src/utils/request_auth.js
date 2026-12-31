import axios from 'axios'
import { MessageBox, Message } from 'element-ui'
import store from '@/store'

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_BASE_API2, // url = base url + request url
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
    if (res.m === 1) {
      return res
    }

    // if the custom code is not 20000, it is judged as an error.
    if (res.m !== 1) {
      Message({
        message: res.Message || 'Error',
        type: 'error',
        duration: 5 * 1000,
      })

      return Promise.reject(new Error(res.Message || 'Error'))
    }
  },
  error => {
    Message({
      message: error.Message,
      type: 'error',
      duration: 5 * 1000,
    })
    return Promise.reject(error)
  },
)

function request(opts) {
  const opts_mixin = { method: 'post', ...opts }
  return new Promise(function(resolve, reject) {
    return service(opts_mixin)
      .then(data => {
        resolve(data)
      })
      .catch(e => reject(e))
  })
}

export default request
