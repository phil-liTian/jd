import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
import m_config from '@/utils/config'

// create an axios instance
const service = axios.create({
  baseURL: m_config.baseApi, // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
  headers: { 'Content-Type': 'application/json' },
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
  (response) => {
    const res = response.data
    const code = res.m
    const msg = res.e
    if (res.m === 1 || res.success) {
      return res
    }

    ElMessage({
      message: msg || 'Error',
      type: 'error',
      duration: 3 * 1000,
      onClose: () => {
        if (code === 1001 || code === 1002 || code === 1003) {
          store.dispatch('user/resetToken').then(() => {
            location.href = `${m_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
          })
        }
      },
    })

    return res
  },
  (error) => {
    ElMessage({
      message: error.Message,
      type: 'error',
      duration: 5 * 1000,
    })
    return Promise.reject(error)
  }
)

function request(opts: any) {
  const opts_mixin = { method: 'post', ...opts }
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data)
      })
      .catch((e) => reject(e))
  })
}

export default request
