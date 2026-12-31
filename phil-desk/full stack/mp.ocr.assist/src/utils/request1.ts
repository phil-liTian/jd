import axios from 'axios'
import { useRoute } from 'vue-router'
import { ElMessageBox, ElMessage } from 'element-plus'
import { ElLoading } from 'element-plus'
import { getToken } from '@/utils/auth'
let route: any = null
import config from '@/utils/config'

const service = axios.create({
  baseURL: config.baseApi, // api 的 base_url
  timeout: 150000, // 请求超时时间
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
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
  requestCount--
  if (requestCount === 0) {
    loadingInstance.close()
  }
}

service.interceptors.request.use(
  (config) => {
    // if (!config.url?.includes('/MarketingPlan/GetMEPropOptions')) {
    //   showLoading()
    // }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  (response: any) => {
    hideLoading()
    return response.data
  },
  (error) => {
    hideLoading()
    if (error.response) {
      let data = error.response.data
    }
    // 接口异常
    ElMessageBox.confirm(error.response?.data?.message, '提示', {
      confirmButtonText: '确定',
      showCancelButton: false,
      type: 'warning',
    }).then(() => {})
    // 接口异常
    // return Promise.reject(error) // 返回接口返回的错误信息
    return error // 返回接口返回的错误信息
  }
)

export default function request(opts: any) {
  opts.method = opts.method || 'post'

  return new Promise((resolve, reject) => {
    return service(opts)
      .then((res: any) => {
        resolve(res && res.d ? res.d : null)
      })
      .catch((e) => {
        reject(e)
      })
      .finally(() => {})
  })
}
