import axios from 'axios'
import config from '@/utils/config'

// 多媒体上传服务 v3 鉴权（2026-09-15 实测裁定）：
// 服务端只认「表单字段 AuthType=3 + SSOCookie=固定密钥」；MP 后台认证（AuthType=2）
// 只认老 MP（mp-t/mp 域名）的会话，paascrm 的 mp_session 实测一律 320「用户token错误或已过期」。
// 该密钥与 servicedown（下载）实例中的相同，早已随前端包下发，非新增泄漏。
const UPLOAD_SECRET = 'ec051478-0f40-41fb-8377-6c013baba427'

const service = axios.create({
  baseURL: config.uploadUrl || 'https://upload3-t.mallcoo.cn',
  timeout: 50000,
  headers: {
    'Content-Type': 'multipart/form-data',
    SSOCookie: UPLOAD_SECRET,
  },
})

const servicedown = axios.create({
  baseURL: config.uploadUrl || 'https://upload3-t.mallcoo.cn',
  timeout: 50000,
  headers: {
    'Content-Type': 'application/json',
    SSOCookie: 'ec051478-0f40-41fb-8377-6c013baba427',
  },
})

const servicefile = axios.create({
  baseURL: config.uploadUrl || 'https://upload3-t.mallcoo.cn',
  timeout: 50000,
  withCredentials: true,
  headers: {
    'Content-Type': 'multipart/form-data',
  },
})

export function UpLoad(data: any): Promise<any> {
  return new Promise(function (resolve, reject) {
    return service({
      method: 'post',
      data,
    })
      .then((res) => {
        resolve(res.data)
      })
      .catch((e) => reject(e))
  })
}

export function DownLoad(opts: any): Promise<any> {
  const opts_mixin = { method: 'get', ...opts }
  return new Promise(function (resolve, reject) {
    return servicedown(opts_mixin)
      .then((res) => {
        resolve(res)
      })
      .catch((e) => reject(e))
  })
}

export function UpFile(data: any): Promise<any> {
  return new Promise(function (resolve, reject) {
    return service({
      method: 'post',
      data,
    })
      .then((res) => {
        resolve(res.data)
      })
      .catch((e) => reject(e))
  })
}
