import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
// create an axios instance
const service = axios.create({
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
    // 如果是文件流响应(blob或arraybuffer)，直接返回，不走统一的错误处理
    if (response.config.responseType === 'blob' || response.config.responseType === 'arraybuffer') {
      return response.data
    }
    
    const res = response.data
    const code = res.m || res.code
    const msg = res.e

    if (code == 1 || res.success) {
      return res
    }

    //1009：用户无功能权限（跳转无权限页面）
    if ([1009].includes(code)) {
      ;(window as any).MpGoHandle.init(res)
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
      duration: 5 * 1000,
    })
    return Promise.reject('')
  }
)

function request(opts: any, opts2?: any): Promise<unknown> {
  const opts_mixin = { method: 'post', ...opts }

  // 此处特殊处理，MA接口(ims3.0)需要需要传headers
  const projectID = opts2?.projectID || 0
  if (projectID) {
    service.defaults.headers.common['Projectid'] = projectID
  }

  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data)
      })
      .catch((e) => reject(e))
  })
}

export default request
