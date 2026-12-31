import axios from 'axios'
import { useRoute } from 'vue-router'
// import { ElMessageBox, ElMessage } from 'element-plus'
// import { ElLoading } from 'element-plus'
// import { getToken } from '@/utils/auth'
let route: any = null
import config from '@/utils/config'
import store from '@/stores'
let mallId: number = store.getters.mallId
const service = axios.create({
  withCredentials: true,
  timeout: 50000, // 请求超时时间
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
    console.log(123)
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  (response: any) => {
    console.log(response)
    const isLoading = response?.config?.extraData?.showLoading === undefined || response?.config?.extraData?.showLoading
    if (isLoading) {
      hideLoading()
    }
    // 接口异常提示
    // 接口异常提示
    if (response.data instanceof Blob) {
      //blob文件 直接返回
      return response
    }

    if ([1001, 1002].includes(response.data.m)) {
      location.href = `${config.local}/a/passport/Login?callbackUrl=${encodeURIComponent(location.href)}`
      return Promise.reject(response.data)
    }
    const res = response.data
    const code = res.m || res.code
    const msg = res.e

    if (code == 1 || res.success) {
      return res
    }
    ElMessage({
      message: msg,
      type: 'error',
      duration: 3 * 1000,
    })
    return res
  },
  (error) => {
    const isLoading = error.response?.config?.extraData?.showLoading === undefined || error.response?.config?.extraData?.showLoading
    if (isLoading) {
      hideLoading()
    }
    if (error.response) {
      let data = error.response.data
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
  // route = route || useRoute()
  // 此处需要传headers
  // const projectID = route.query.projectID || opts.extraData?.projectID
  // if (projectID) {
  //   service.defaults.headers.common['Projectid'] = Number(projectID)
  // }
    if (mallId && opts.method == "post") {
    opts.data.MallID = mallId
  }
  if (mallId && opts.method == "get") {
    opts.params.MallID = mallId
  }
  // opts.data.MallID = mallId

  return new Promise((resolve, reject) => {
    return service(opts)
      .then((res: any) => {
        let data = (res && res.data) || res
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
