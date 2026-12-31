import axios from 'axios'
import env_config from '@/utils/config'
import { ElMessageBox } from 'element-plus'
import Cookies from 'js-cookie'

const service = axios.create({
  baseURL: env_config.baseApi, // api 的 base_url
  timeout: 150000, // 请求超时时间
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    Source: Cookies.get('source'),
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
      location.href = `${env_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
      return Promise.reject(response.data)
    }
    ElMessageBox.confirm(response.data.e, '提示', {
      confirmButtonText: '确定',
      roundButton: true,
      showCancelButton: false,
      type: 'warning',
    }).then(() => {})
    return Promise.reject(response.data)
  },
  (error) => {
    if (error.response) {
      let data = error.response.data
      if (data.code === 401) {
        location.href = `${env_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
      }
    }
    // 接口异常
    ElMessageBox.confirm(error.response.data.e, '提示', {
      confirmButtonText: '确定',
      showCancelButton: false,
      type: 'warning',
    }).then(() => {})
    // 接口异常
    return Promise.reject(error) // 返回接口返回的错误信息
  }
)

export default function request(opts: any) {
  return new Promise((resolve, reject) => {
    return service(opts)
      .then((res: any) => {
        if (res && res.data && res.data.hasOwnProperty('d')) {
          resolve(res.data.d)
        } else {
          resolve(res && res.data)
        }
      })
      .catch((e) => {
        reject(e)
      })
      .finally(() => {})
  })
}
