import axios from 'axios'

/* global config */
const service = axios.create({
  baseURL: config.upload,
  timeout: 50000,
  headers: {
    'Content-Type': 'multipart/form-data',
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

export function UpLoad (data: any): Promise<any> {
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

export function DownLoad (opts: any): Promise<any> {
  const optsMixin = { method: 'get', ...opts }
  return new Promise(function (resolve, reject) {
    return servicedown(optsMixin)
      .then((res) => {
        resolve(res)
      })
      .catch((e) => reject(e))
  })
}

export function UpFile (data: any): Promise<any> {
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
