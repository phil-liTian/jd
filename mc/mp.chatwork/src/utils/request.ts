import axios from 'axios'
import store from '@/store'
import { ElMessageBox } from 'element-plus'
import { ElLoading } from 'element-plus'
import { useMessage } from '@/hooks/web/useMessage'
import { copyText } from '@/utils/copyText'
import { mallId } from '@/utils/const'
const route: any = null
import config from '@/utils/config'
const { createErrorModal, ElMessage } = useMessage()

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
    if (config.data && !config.data?.mallId && !config?.url?.includes('difyMessage/getMessageList')) {
      // 每个接口都必须传mallId, 这里统一处理
      let _mallId = mallId
      if (store.getters.mallId) {
        _mallId = store.getters.mallId
      }
      config.data.mallId = _mallId
    }

    // 给猫酷助手和工单接口加appCode
    if (config.data && (config?.url?.includes('api/mkassist') || config?.url?.includes('workOrderConfig/') || config?.url?.includes('workOrder/'))) {
      config.data.appCode = store.state.app.appCode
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

    if ([5000].includes(response.data.m)) {
      createErrorModal({
        message: response.data?.e,
        title: '温馨提示',
        center: false,
        customClass: 'jt-request-custom-message',
        confirmButtonText: '拷贝',
      }).then(() => {
        copyText(response.data?.e)
      })

      return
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
      // let data = error.response.data
    }
    // 接口异常
    if (error.response?.data?.message) {
      ElMessageBox.confirm(error.response?.data?.message || '', '提示', {
        confirmButtonText: '确定',
        showCancelButton: false,
        type: 'warning',
      }).then((err) => {
        console.log('err', err)
      })
    }
    // 接口异常
    // return Promise.reject(error) // 返回接口返回的错误信息
    return error // 返回接口返回的错误信息
  }
)

export default function request<T>(opts: any): Promise<T> {
  opts.method = opts.method || 'post'
  // route = route || useRoute()
  // 此处需要传headers
  // const projectID = route.query.projectID || opts.extraData?.projectID
  // if (projectID) {
  //   service.defaults.headers.common['Projectid'] = Number(projectID)
  // }

  return new Promise((resolve, reject) => {
    return service(opts)
      .then((res: any) => {
        let data = (res && res.data) || res
        // 可返回完整数据
        if (opts.returnOrigin) {
          return resolve(res as T)
        }
        if (data.d?.bizCode) {
          data = data.d.data
          resolve(data as T)
        } else {
          ElMessage({
            message: data.d?.msg || '请求失败',
            type: 'error',
          })

          reject(data)
        }
      })
      .catch((e) => {
        reject(e)
      })
      .finally(() => {
        console.log('eee')
      })
  })
}
