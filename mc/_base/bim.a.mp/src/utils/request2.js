import axios from 'axios'
import { Loading } from 'element-ui'
import Vue from 'vue'
import { getToken } from '@/utils/auth'
import config from './config'
axios.defaults.withCredentials = true
let myv = new Vue()
const base_api = process.env.NODE_ENV === 'development' ? process.env.VUE_APP_BASE_API_1 : ''
var service = axios.create({
  baseURL: config.biapi + base_api,
  timeout: 160000,
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    'Mallcoo-BI-Source': 'BI2.0',
    'Accept-Language': 'zh-cn',
    'Mallcoo-BI-ProjectID': '0',
    'Project-Type': 'cdp',
    'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
  },
})

service.interceptors.request.use(
  function(config) {
    return config
  },
  function(error) {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  response => {
    endLoading()
    return response
  },
  error => {
    endLoading()
    let data = error.response.data
    if (data.code === 401) {
      location.href = `${config.loginUrl}?callbackUrl=${encodeURIComponent(location.href)}`
      return
    }
    myv.$alert(data.message, '提示', {
      confirmButtonText: '确定',
      type: 'error',
    })
    // 接口异常
    return Promise.reject(error) // 返回接口返回的错误信息
  }
)

export default function request(opts) {
  let opts1 = { method: 'post', ...opts }
  service.defaults.headers['Accept-Language'] = 'zh-cn'
  service.defaults.headers['Mallcoo-BI-ProjectID'] = opts.projectID || '0'
  if (opts.loading) {
    startLoading()
  }
  return new Promise((resolve, reject) => {
    return service(opts1)
      .then(res => {
        resolve(res.data)
      })
      .catch(e => {
        reject(e)
      })
  })
}

let loadingInstance
let needLoadingRequestCount = 0

export function startLoading() {
  if (needLoadingRequestCount === 0) {
    loadingInstance = Loading.service({
      fullscreen: true,
      background: 'rgba(0, 0, 0, 0.8)',
    })
  }
  needLoadingRequestCount++
}

export function endLoading() {
  if (needLoadingRequestCount <= 0) return
  needLoadingRequestCount--
  if (needLoadingRequestCount === 0 && loadingInstance) {
    loadingInstance.close()
  }
}
