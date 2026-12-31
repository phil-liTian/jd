import axios from 'axios'
import { Loading } from 'element-ui'
import BI_config from '@/utils/config'
import { getToken, setToken } from '@/utils/auth'
import Vue from 'vue'
import router from '@/router'
let myv = new Vue({ router })

let res_Header = {}

var service = axios.create({
  baseURL: BI_config.baseApi,
  timeout: 160000,
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    'Mallcoo-BI-Source': 'BI2.0',
    'Project-Type': 'cdp',
    'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
  },
})

service.interceptors.request.use(
  config => {
    let url = config.url
    if (
      ((url.includes('search') && !url.includes('advance/search')) ||
        url.includes('bookmark/') ||
        url.includes('entityList') ||
        url.includes('userProps') ||
        url.includes('projectLabels') ||
        url.includes('labelfile/upload') ||
        url.includes('metadata')) &&
      !url.includes('/Dashboard/search')
    ) {
      startLoading()
    }
    return config
  },
  function(error) {
    if (process.env.NODE_ENV === 'production') return Promise.reject(error)
  }
)
service.interceptors.response.use(
  response => {
    let url = response.config.url
    if (url.includes('/search')) {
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
      url.includes('feature') ||
      url.includes('metadata')
    ) {
      endLoading()
    }
    if (response.data.code >= 20000 && response.data.data) {
      //销控
      // MpGoHandle.init(response.data.data)
    }
    // 数据没有权限 403 跳转无权限页面
    if (response.data.code == 403) {
      myv.$router.push({ path: `${BI_config.analysisProxy}/404` })
      return
    }
    return response
  },
  error => {
    endLoading()
    if (error.response) {
      if (error.response.headers['r-traceid']) {
        postTrace(error.response.headers)
      }
      let data = error.response.data
      if (data.code === 401) {
        location.href = `${BI_config.baseLogin}?callbackUrl=${encodeURIComponent(location.origin + location.pathname)}`
      }
      if (error.response.config.url.includes('/labelfile/upload') && error.response.status == '413') {
        myv.$alert('导入文件过大!', '提示', {
          confirmButtonText: '确定',
        })
      } else {
        if (!error.response.config.url.includes('/advance/metadata/') && !error.response.config.url.includes('/Dashboard/search')) {
          // 如果是 blob 需转换成对象
          if (error.response.config.responseType == 'blob') {
            var reader = new FileReader()
            reader.onload = function(event) {
              var text = event.target.result
              var json = JSON.parse(text)
              myv.$alert(json.message, '提示', {
                confirmButtonText: '确定',
              })
            }
            reader.readAsText(data)
          } else {
            myv.$alert(data.message, '提示', {
              confirmButtonText: '确定',
            })
          }
        }
      }
    }
    // 接口异常
    if (process.env.NODE_ENV === 'production') return Promise.reject(error) // 返回接口返回的错误信息
  }
)

let postTrace = headers => {
  axios
    .post(
      `${BI_config.baseApi}/trace`,
      { referer: window.location.href },
      {
        headers: {
          'Content-Type': 'application/json',
          'X-Requested-With': 'XMLHttpRequest',
          'R-TraceId': headers['r-traceid'],
        },
      }
    )
    .then(res => {})
}

export default function request(opts) {
  let opts1 = { method: 'post', ...opts }
  service.defaults.headers['Mallcoo-BI-ProjectID'] = Vue.headers && Vue.headers['Mallcoo-BI-ProjectID']
  if (Vue.headers && Vue.headers['Mallcoo-BI-Source']) {
    service.defaults.headers['Mallcoo-BI-Source'] = Vue.headers && Vue.headers['Mallcoo-BI-Source']
  }
  service.defaults.headers['Accept-Language'] = (Vue.headers && Vue.headers['Accept-Language']) || 'zh-cn'

  if (opts.loading) {
    startLoading()
  }
  //后续自定义分析 重复请求查询结果的时候要增加一个 上一次请求的traceid
  if (opts.url.includes('/api/advance/search') && opts.url !== '/api/advance/search') {
    service.defaults.headers['R-TraceId'] = res_Header && res_Header['r-traceid']
  }
  // AI接口 /aigc/definition/generate 返回定义后，search查询请求头R-TraceId 为该接口r-traceid
  // 如果请求头 AI-Definition 为true 则为ai 返回的定义请求
  else if (opts.url === '/behavior/search' && Vue.headers && Vue.headers['AI-Definition']) {
    service.defaults.headers['R-TraceId'] = res_Header && res_Header['r-traceid']
  } else {
    service.defaults.headers['R-TraceId'] = ''
  }

  return new Promise((resolve, reject) => {
    return service(opts1)
      .then(res => {
        if (opts1.url === '/api/advance/search' || opts1.url.includes('aigc/definition/generate')) {
          res_Header = res.headers
        }
        if (opts.isResolveHeader) {
          resolve(res)
        } else if (res && res.data) resolve(res.data)
      })
      .catch(e => {
        if (process.env.NODE_ENV === 'production') reject(e)
      })
      .finally(e => {
        if (opts.loading) {
          endLoading()
        }
      })
  })
}

let loadingInstance
let needLoadingRequestCount = 0

export function startLoading() {
  if (needLoadingRequestCount === 0) {
    loadingInstance = Loading.service({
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
