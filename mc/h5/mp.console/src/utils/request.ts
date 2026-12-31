import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'

// create an axios instance
const service = axios.create({
  baseURL: '/api/console/',
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
})

service.interceptors.request.use(
  (config) => {
    if (store.getters.token) {
      // let each request carry token
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  (response) => {
    const res = response.data
    const { m, d = {}, e } = res
    if (m === 1) {
      return d
    }

    ElMessage({
      message: e,
      type: 'error',
      duration: 3 * 1000,
    })

    return Promise.reject('')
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
