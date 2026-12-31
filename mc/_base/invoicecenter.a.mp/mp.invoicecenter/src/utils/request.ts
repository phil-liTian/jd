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
    const res = response.data
    const code = res.m || res.code
    const msg = res.e
    
    if (code == 1 || res.success) {
      return res
    }

    //1009：用户无功能权限（跳转无权限页面）
    if ([1009,21002,21003].includes(code) || code>21000) {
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

function request(opts: any): Promise<unknown> {
  const opts_mixin = { method: "post", ...opts };
  if (store.getters.mallId) {
    opts_mixin.data.MallID = store.getters.mallId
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
