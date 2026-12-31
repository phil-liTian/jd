import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
import Qs from 'qs'
const hiddenError = ref(false)
// create an axios instance
const service = axios.create({
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
  paramsSerializer: function (params) {
    return Qs.stringify(params, { arrayFormat: 'brackets' })
  },
})

// 定义请求数量计数器
let requestCount = 0
let loadingInstance: any = null
// 显示 loading 动画
function showLoading() {
  if (requestCount === 0) {
    loadingInstance = ElLoading.service({
      fullscreen: true,
      background: 'rgba(0, 0, 0, 0.8)',
    })
  }
  requestCount++
}
// 隐藏 loading 动画
function hideLoading() {
  if (loadingInstance) {
    requestCount--
    if (requestCount === 0) {
      loadingInstance.close()
      loadingInstance = null
    }
  }
}

service.interceptors.request.use(
  (config: any) => {
    // console.log(config, 'config')
    const isLoading = config?.showLoading
    if (isLoading) {
      showLoading()
    }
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
  (response: any) => {
    // console.log(response, 'respons')
    const isLoading = response?.config?.showLoading
    if (isLoading) {
      hideLoading()
    }
    const res = response.data

    const code = res.m
    const msg = res.e 

    if (code == 1) {
      // 包含bizCode内容, 单独返回{ bizCode, data, msg }
      if (!isNullOrEmpty(res.d?.bizCode)) {
        if (res.d.bizCode !== 1 && !hiddenError.value) {
          ElMessage({
            message: res.d?.msg,
            type: 'error',
            duration: 3 * 1000,
          })
        }
        return res.d
      }
      return res
    }

    // 包含bizCode内容, 单独返回{ bizCode, data, msg }
    if (!isNullOrEmpty(res.d?.bizCode)) {
      if (res.d.bizCode !== 1 && !hiddenError.value) {
        ElMessage({
          message: res.d?.msg,
          type: 'error',
          duration: 3 * 1000,
        })
      }
      return res.d
    }

    if (msg) {
      if (!hiddenError.value) {
        ElMessage({
          message: msg,
          type: 'error',
          duration: 3 * 1000,
        })
      }
    } else {
      return res
    }
  },
  (error) => {
    const isLoading = error.response?.config?.showLoading
    if (isLoading) {
      hideLoading()
    }
    if (!hiddenError.value) {
      ElMessage({
        message: error,
        type: 'error',
        duration: 3 * 1000,
      })
    }

    return Promise.reject('')
  }
)

function request(opts: any): Promise<unknown> {
  const opts_mixin = { method: 'post', ...opts }
  // console.log(opts_mixin, 'request')
  service.defaults.headers["mallId"]=store.getters.mallId  || 0
  hiddenError.value = opts_mixin?.hiddenError || false
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data)
      })
      .catch((e) => {
        reject(e)
      })
  })
}

export default request
