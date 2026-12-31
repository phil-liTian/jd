import axios from 'axios'
import store from '@/store'
import CryptoJS from "crypto-js"
import m_config from '@/utils/config'
import { ElMessageBox } from 'element-plus'
const service = axios.create({
  baseURL: m_config.baseApi, // api 的 base_url
  timeout: 150000, // 请求超时时间
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    'username': CryptoJS.AES.encrypt(store.state.user.name, '123'), //暂时添加
  },
})
service.interceptors.request.use(
  (config) => {
    return config
  },
  function (error) {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  (response: any) => {
    if (!response.data.m) return response

    if (response.data.m == 1) return response

    if ([1001, 1002].includes(response.data.m)) {
      location.href = `${m_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
      return Promise.reject(response.data)
    }
    ElMessageBox.confirm(response.data.msg, '提示', {
      confirmButtonText: '确定',
      showCancelButton: false,
      type: 'warning',
    }).then(() => { })
    return Promise.reject(response.data)
  },
  (error) => {
    if (error.response) {
      let data = error.response.data
      if (data.code === 401) {
        location.href = `${m_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
      }
    }
    // 接口异常
    ElMessageBox.confirm(error.response.data.msg, '提示', {
      confirmButtonText: '确定',
      showCancelButton: false,
      type: 'warning',
    }).then(() => { })
    // 接口异常
    return Promise.reject(error) // 返回接口返回的错误信息
  }
)

export default function request(opts: any) {
  return new Promise((resolve, reject) => {
    return service(opts)
      .then((res: any) => {
        if (res && res.data.d) {
          resolve(res.data.d)
        } else {
          resolve(res && res.data)
        }
      })
      .catch((e) => {
        reject(e)
      })
      .finally(() => { })
  })
}
