import axios from 'axios'
import store from '@/store'

// create an axios instance
const service = axios.create({
  baseURL: process.env.VUE_APP_UPLOAD_API, // url = base url + request url
  timeout: 50000, // request timeout
  // headers: { 'Content-Type': 'multipart/form-data' },
  headers: {
    'Content-Type': 'multipart/form-data',
    'SSOCookie': document.cookie
  },
  // headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
})
const servicefile = axios.create({
  // baseURL: process.env.VUE_APP_UPLOADFILE_API, // url = base url + request url
  timeout: 50000, // request timeout
  withCredentials: true,
  headers: {
    'Content-Type': 'multipart/form-data'
  },
})


export function UpLoad(data) {
  return new Promise(function (resolve, reject) {
    // axios
    //   .post('https://upload.mallcoo.cn', data, { headers: { 'Content-Type': false } })
    //   .then(res => {
    //     resolve(res)
    //   })
    //   .catch(e => reject(e))
    return service({
        method: 'post',
        data,
      })
      .then(res => {
        resolve(res.data)
      })
      .catch(e => reject(e))
  })
}

export function UpFile(data, param) {
  return new Promise(function (resolve, reject) {
    return servicefile({
        method: 'post',
        data,
        url: param
      })
      .then(res => {
        resolve(res.data)
      })
      .catch(e => reject(e))
  })
}