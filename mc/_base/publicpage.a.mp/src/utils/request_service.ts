import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
const service = axios.create({
  baseURL: '', // url = base url + request url
  withCredentials: true, // send cookies when cross-domain requests
  timeout: 50000, // request timeout
})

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
    const e = res.e ? res.e : res.Message

    if (code == 1) {
      return res
    }

    ElMessage({
      message: e,
      type: 'error',
      duration: 5 * 1000,
    })

    return res
  },
  (error) => {
    ElMessage({
      message: error,
      type: 'error',
      duration: 5 * 1000,
    })
    return Promise.reject('')
  }
)

function request(opts: object): any {
  const opts_mixin: object = { method: 'post', ...opts }
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data: any) => {
        resolve(data)
      })
      .catch((e) => reject(e))
  })
}

export default request
