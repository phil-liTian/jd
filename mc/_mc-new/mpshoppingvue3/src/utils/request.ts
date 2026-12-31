import axios from 'axios'
import { useRoute } from 'vue-router'
// import { ElMessageBox, ElMessage } from 'element-plus'
// import { ElLoading } from 'element-plus'
// import { getToken } from '@/utils/auth'
let route: any = null
import config from '@/utils/config'

const service = axios.create({
  withCredentials: true,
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
  if (loadingInstance) {
    requestCount--
    if (requestCount === 0) {
      loadingInstance.close()
      loadingInstance = null
    }
  }
}

service.interceptors.request.use(
  (config) => {
    const isLoading = config.extraData?.showLoading === undefined || config.extraData?.showLoading
    if (isLoading) {
      showLoading()
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  (response: any) => {
    const isLoading = response?.config?.extraData?.showLoading === undefined || response?.config?.extraData?.showLoading
    if (isLoading) {
      hideLoading()
    }
    // 接口异常提示
    // 接口异常提示
    if ([1001, 1002].includes(response.data.m)) {
      location.href = `${config.local}/a/passport/login?callbackUrl=${encodeURIComponent(location.href)}`
      return Promise.reject(response.data)
    }

    // return Promise.reject(response.data)
    return response.data
  },
  (error) => {
    const isLoading = error.response?.config?.extraData?.showLoading === undefined || error.response?.config?.extraData?.showLoading
    if (isLoading) {
      hideLoading()
    }
    if (error.response) {
      const data = error.response.data
    }
    // 接口异常
    if (error.response?.data?.message) {
      ElMessageBox.confirm(error.response?.data?.message || '', '提示', {
        confirmButtonText: '确定',
        showCancelButton: false,
        type: 'warning',
      }).then(() => {})
    }
    // 接口异常
    // return Promise.reject(error) // 返回接口返回的错误信息
    return error // 返回接口返回的错误信息
  }
)

export default function request(opts: any) {
  opts.method = opts.method || 'post'
  route = route || useRoute()
  // 此处需要传headers
  // const projectID = route.query.projectID || opts.extraData?.projectID
  // if (projectID) {
  //   service.defaults.headers.common['Projectid'] = Number(projectID)
  // }

  return new Promise((resolve, reject) => {
    return service(opts)
      .then((res: any) => {
        const data = (res && res.data) || res
        // if (data.d?.bizCode) {
        //   data = data.d
        // }
        resolve(data)
      })
      .catch((e) => {
        reject(e)
      })
      .finally(() => {})
  })
}
