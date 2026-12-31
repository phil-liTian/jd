import axios from 'axios'
import { ElMessageBox, ElMessage, ElLoading } from 'element-plus'
import useGlobal from '@/stores/global'
const globalStore = useGlobal()
import { getToken, hashCode } from '@/utils/auth'
import BI_config from '@/utils/config'
const env = import.meta.env
const service = axios.create({
  baseURL: BI_config.baseApi, // api 的 base_url
  timeout: 160000, // 请求超时时间
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    'Accept-Language': 'zh-cn',
    'Mallcoo-BI-Source': 'dashboard2.0',
    'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
  },
})
service.interceptors.request.use(
  (config) => {
    config.cancelToken = new axios.CancelToken((cancel) => {
      globalStore.pushToken({
        cancelToken: cancel,
      })
    })

    let url = config.url
    if (
      ((url.includes('search') &&
        !url.includes('advance/search') &&
        !url.includes('complexreport/search') &&
        !window.location.pathname.includes('v3/dashboard')) ||
        url.includes('bookmark/') ||
        url.includes('entityList') ||
        url.includes('userProps') ||
        url.includes('projectLabels') ||
        url.includes('labelfile/upload')) &&
      !url.includes('/Dashboard/search')
    ) {
      startLoading()
    }

    return config
  },
  function (error) {
    return Promise.reject(error)
  },
)
service.interceptors.response.use(
  (response: any) => {
    let url = response.config.url
    if (url.includes('/dashboard/search') || url.includes('/advance/search')) {
      if (response.headers['r-traceid']) {
        postTrace(response.headers)
      }
    }

    if (
      (url.includes('search') && !url.includes('advance/search')) ||
      url.includes('bookmark') ||
      url.includes('entityList') ||
      url.includes('userProps') ||
      url.includes('projectLabels') ||
      url.includes('labelfile/upload') ||
      url.includes('feature')
    ) {
      endLoading()
    }

    if (response.data.code >= 20000 && response.data.data) {
      //销控
      MpGoHandle.init(response.data.data)
    }
    return response
  },
  (error) => {
    endLoading()
    if (error.response) {
      let url = error.response.config.url
      let data = error.response.data
      if (error.response.headers['r-traceid']) {
        postTrace(error.response.headers)
      }

      if (data.code === 401) {
        location.href = `${BI_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
      }
      if (data.code === 407) {
        location.href = `${data.data}?callbackUrl=${encodeURIComponent(location.href)}`
      }
      let code = hashCode(data.message)
      if (!globalStore.errorCounter.has(code)) {
        globalStore.errorCounter.add(code)
        if (
          (!url.includes('/dashboard/search') && !url.includes('/advance/search')) ||
          url.includes('bookmarkPosition') ||
          (url.includes('bookmark/') && error.response.config.method == 'delete')
        ) {
          //除了 apiv2/dashboard/search 的接口报错弹框提示
          ElMessageBox.alert(data.message, '提示', {
            confirmButtonText: '确定',
            type: 'warning',
            callback: () => {
              setTimeout(() => {
                globalStore.errorCounter.delete(code)
              }, 500)
            },
          })
        }
      }
    }
    // 接口异常
    return Promise.reject(error) // 返回接口返回的错误信息
  },
)

let postTrace = (headers: any) => {
  axios
    .post(
      `${BI_config.baseApi}/trace`,
      { referer: window.location.href, traceid: headers['r-traceid'] },
      {
        headers: {
          'Content-Type': 'application/json',
          'X-Requested-With': 'XMLHttpRequest',
          'R-TraceId': headers['r-traceid'],
        },
      },
    )
    .then(() => {})
}
//高级分析需要把 R-TraceId 串起来， 多个卡片请求的时候 为避免混乱 根据卡片id 放到对象里
let res_Header_arr = []
export default function request(opts: any) {
  let opts1 = { method: 'post', ...opts }
  if (globalStore.projectID) {
    service.defaults.headers['Mallcoo-BI-ProjectID'] = globalStore.projectID
  }
  if (globalStore.system) {
    service.defaults.headers['Mallcoo-BI-Source'] = `${globalStore.system}_dashboard2.0`
  }

  if (opts.loading) {
    startLoading()
  }

  //后续自定义分析 重复请求查询结果的时候要增加一个 上一次请求的traceid
  if (
    (opts.url.includes('/advance/search') && opts.url !== '/advance/search') ||
    (opts.url.includes('/complexreport/search') && opts.url !== '/complexreport/search')
  ) {
    const curlist = res_Header_arr.find((x) => {
      return opts.url.includes(x.requestid)
    })
    service.defaults.headers['R-TraceId'] = curlist && curlist.res_Header['r-traceid']
  } else {
    service.defaults.headers['R-TraceId'] = ''
  }

  return new Promise((resolve, reject) => {
    return service(opts1)
      .then((res: any) => {
        if (
          (opts1.url === '/dashboard/search' || opts1.url === '/advance/search' || opts1.url === '/complexreport/search') &&
          res.data.data &&
          res.data.data.requestID
        ) {
          const reqlist = {
            requestid: res.data.data.requestID,
            res_Header: res.headers,
          }
          res_Header_arr.push(reqlist)
        }
        if (!(res && res.data)) return
        resolve(res.data)
      })
      .catch((e) => {
        console.error(e)
        if (opts1.url.includes('/bookmark/') && opts1.method != 'delete') {
          resolve('')
        }
        reject(e)
      })
      .finally(() => {
        if (opts.loading) {
          endLoading()
        }
      })
  })
}

let loadingInstance: any = null
let needLoadingRequestCount = 0

export function startLoading() {
  if (needLoadingRequestCount === 0) {
    loadingInstance = ElLoading.service({
      fullscreen: true,
      background: 'rgba(0, 0, 0, 0.8)',
    })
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
