import BI_config from '@/utils/config'
import { getToken } from '@/utils/auth'
import axios from 'axios'
import { ElMessageBox } from 'element-plus'

var service = axios.create({
  baseURL: BI_config.bimApi,
  timeout: 160000,
  headers: {
    'Content-Type': 'application/json',
    'X-Requested-With': 'XMLHttpRequest',
    'Accept-Language': 'zh-cn',
    'Mallcoo-BI-Source': 'BI2.0',
    'Mallcoo-BI-Authorization': 'mp_session=' + getToken() || '',
    Authorization: 'mp_session=' + getToken() || ''
  }
})
service.interceptors.request.use(
  function (config) {
    return config
  },
  function (error) {
    return Promise.reject(error)
  }
)

service.interceptors.response.use(
  (response) => {
    postTrace(response.headers)
    return response
  },
  (error) => {
    error.response && postTrace(error.response.headers)
    if (error.response) {
      let data = error.response.data
      if (data.code === 401) {
        location.href = `${BI_config.baseLogin}?callbackUrl=${encodeURIComponent(location.href)}`
      }
      ElMessageBox.alert(data.message, '提示', {
        confirmButtonText: '确定',
        type: 'warning'
      })
    }
    return Promise.reject(error) // 返回接口返回的错误信息
  }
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
          'R-TraceId': headers['r-traceid']
        }
      }
    )
    .then((res) => {})
}

export default function request(opts, type) {
  let opts1 = { method: type, ...opts }
  return new Promise((resolve, reject) => {
    return service(opts1)
      .then((res) => {
        resolve(res.data)
      })
      .catch((e) => {
        console.error(e)
        reject(e)
      })
  })
}
