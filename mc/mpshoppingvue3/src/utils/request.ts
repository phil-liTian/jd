import axios from 'axios'
import { useRoute } from 'vue-router'
// import { ElMessageBox, ElMessage } from 'element-plus'
// import { ElLoading } from 'element-plus'
// import { getToken } from '@/utils/auth'
let route: any = null
import config from '@/utils/config'
let isHasGo = false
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
let showTimer: any = null
let hideTimer: any = null
// 延迟显示：过滤掉极快的请求，避免 loading 一闪而过
const SHOW_DELAY = 200
// 延迟隐藏：计数归零后等待一小段时间，期间若有新请求则取消隐藏，避免 loading 频繁开关导致页面频闪
const HIDE_DELAY = 300

// 显示 loading 动画
function showLoading() {
  // 新请求进来，取消任何待执行的隐藏
  if (hideTimer) {
    clearTimeout(hideTimer)
    hideTimer = null
  }
  requestCount++
  // 仅在首个请求时触发延迟显示
  if (requestCount === 1 && !loadingInstance && !showTimer) {
    showTimer = setTimeout(() => {
      showTimer = null
      loadingInstance = ElLoading.service({
        fullscreen: true,
        background: 'rgba(0, 0, 0, 0.8)',
      })
    }, SHOW_DELAY)
  }
}

// 隐藏 loading 动画
function hideLoading() {
  requestCount = Math.max(0, requestCount - 1)
  if (requestCount > 0) return
  // 计数归零：取消可能待执行的显示，延迟隐藏
  if (showTimer) {
    clearTimeout(showTimer)
    showTimer = null
  }
  if (hideTimer) clearTimeout(hideTimer)
  hideTimer = setTimeout(() => {
    if (loadingInstance) {
      loadingInstance.close()
      loadingInstance = null
    }
    hideTimer = null
  }, HIDE_DELAY)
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
    console.log(response,'请求了接口')
    if(response.data.m  > 20000){
      if(!isHasGo){
        isHasGo = true
        window.MpGoHandle && window.MpGoHandle.init(response.data)
      }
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
