import axios from 'axios'
import config from '@/utils/config'

const service = axios.create({
  baseURL: config.upload,
  timeout: 50000,
  headers: {
    'Content-Type': 'application/json',
    SSOCookie: document.cookie,
  },
})

const servicedown = axios.create({
  baseURL: config.upload,
  timeout: 50000,
  headers: {
    'Content-Type': 'application/json',
    SSOCookie: 'ec051478-0f40-41fb-8377-6c013baba427',
  },
})

const servicefile = axios.create({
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

export function UpFile(data: any, param: any): Promise<any> {
  return new Promise(function (resolve, reject) {
    return servicefile({
      method: 'post',
      data,
      url: param,
    })
      .then((res) => {
        resolve(res.data)
      })
      .catch((e) => reject(e))
  })
}
