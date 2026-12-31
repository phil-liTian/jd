import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
import qs from 'qs'
import config from '@/utils/config'

// create an axios instance
const service = axios.create({
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
  paramsSerializer: function (params) {
    return qs.stringify(params, { arrayFormat: 'brackets' })
  },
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

    const code = res.m || res.code
    const msg = res.e
    if (code == 1) {
      // 包含bizCode内容, 单独返回{ bizCode, data, msg }
      // if (res.d?.bizCode) {
      //   // if (res.d.bizCode !== 1) {
      //   //   ElMessage({
      //   //     message: res.d.msg,
      //   //     type: 'error',
      //   //     duration: 3 * 1000,
      //   //   })
      //   // }
      //   return res.d
      // }
      return res.d
    }

    // 包含bizCode内容, 单独返回{ bizCode, data, msg }
    if (res.d?.bizCode) {
      if (res.d.bizCode !== 1) {
        ElMessage({
          message: res.d.msg,
          type: 'error',
          duration: 3 * 1000,
        })
      }
      return res.d
    }

    if ([1001, 1002, 1003].includes(code)) {
      store.dispatch('user/resetToken').then(() => {
        location.href = `${config.passport}/Login?callbackUrl=${encodeURIComponent(location.href)}`
      })
    } else {
      ElMessage({
        message: msg,
        type: 'error',
        duration: 3 * 1000,
      })
    }

    return res
  },
  (error) => {
    ElMessage({
      message: error,
      type: 'error',
      duration: 3 * 1000,
    })
    return Promise.reject('')
  }
)

function request(opts: any): Promise<unknown> {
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
