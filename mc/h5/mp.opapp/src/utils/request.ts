import axios from 'axios'
import { ElMessage } from 'element-plus'
import store from '@/store'
import router from '@/router'

// create an axios instance
const service = axios.create({
  baseURL: '/api/opapp/',
  withCredentials: true,
  timeout: 50000,
  headers: { 'Content-Type': 'application/json' },
})

service.interceptors.request.use(
  (config) => {
    if (store.getters.token) {
      // let each request carry token
    }
    return config
  },
  (error) => {
    return Promise.reject(error)
  }
)
service.interceptors.response.use(
  (response) => {
    const res = response.data
    const { m, d = {}, e } = res
    if (m === 1) {
      return d
    }

    const $route = router.currentRoute.value
    const query: any = {}
    const mallID = $route.query.mallID
    const mgroupID = $route.query.mgroupID
    if (mallID) {
      query.mallID = mallID
    }
    if (mgroupID) {
      query.mgroupID = mgroupID
    }
    if (
      [
        21000, 21001, 21002, 21003, 21010, 21011, 21012, 21013,
        //1字开头的，以下是mp后台迁移首页跳转的权限、异常页面跳转
        1004, 1005, 1006, 1007, 1008,
        // 1009,
        21004, 21014,
      ].includes(m)
    ) {
      MpGoHandle.init(res)
    } else if (m === 1009) {
      // 没权限
      router.replace({ path: '/a/opapp/noauth/index', query })
    } else if (m === 321) {
      // 未购买此服务
      router.replace({
        path: '/a/opapp/nopurchased/index',
        query: { ...query, pid: d },
      })
    } else {
      ElMessage({
        message: e,
        type: 'error',
        duration: 5 * 1000,
      })
    }

    return Promise.reject('')
  },
  (error) => {
    ElMessage({
      message: error,
      type: 'error',
      duration: 5 * 1000,
    })
    return Promise.reject('')
  }
)

function request(opts: any) {
  const opts_mixin = { method: 'post', ...opts }
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data)
      })
      .catch((e) => reject(e))
  })
}

export function requestGet(url: string) {
  const opts: any = { url: url }
  const opts_mixin = { method: 'get', ...opts }
  return new Promise(function (resolve, reject) {
    return service(opts_mixin)
      .then((data) => {
        resolve(data)
      })
      .catch((e) => {
        reject(e)
      })
  })
}

export default request
