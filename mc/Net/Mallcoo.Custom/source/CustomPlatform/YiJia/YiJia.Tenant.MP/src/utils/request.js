import axios from 'axios'
import { Loading } from 'element-ui'
import router from '@/router'
import { getToken } from '@/utils/auth'


var service = axios.create({
  baseURL: process.env.VUE_APP_BASE_API,
  timeout: 160000,
  headers: { 'Content-Type': 'application/json' },
})

service.interceptors.request.use(
  function(config) {
    
    let mp_session = getToken()
    //console.log(mp_session)
    if (mp_session) {
      config.headers['mp-session'] = mp_session
    }
    return config
  },
  function(error) {
    return Promise.reject(error)
  }
)

service.interceptors.response.use(
  response => {
    endLoading()
    if (response.data && response.data.m == -101) {
      location.reload()
    } else {
      if (response.data.m != 1) {
        response.data.d = [];
      }
      return response
    }
  },
  error => {
    endLoading()
    // 接口异常
    return Promise.reject(error) // 返回接口返回的错误信息
  }
)

export default function request(opts) {
  //console.log('param',opts)
  if(typeof(opts.data)!='undefined' && (typeof(opts.data.Loading) == 'undefined' || opts.data.Loading)){
    startLoading()
  }
  let opts1 = { method: 'post', ...opts }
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
    loadingInstance = Loading.service({ fullscreen: true })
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
