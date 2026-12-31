import axios from 'axios'
import config from '@/utils/config'

// create an axios instance
const service = axios.create({
  baseURL: config.upload,
  timeout: 50000, // request timeout
  headers: { 'Content-Type': 'multipart/form-data' },
})
const servicefile = axios.create({
  timeout: 50000, // request timeout
  withCredentials:true,
  headers: { 
  'Content-Type': 'multipart/form-data'
},
})


export function UpLoad(data) {
  return new Promise(function(resolve, reject) {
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

export function UpFile(data,param) {
  return new Promise(function(resolve, reject) {
    return servicefile({
      method: 'post',
      data,
      url:param
    })
      .then(res => {
        resolve(res.data)
      })
      .catch(e => reject(e))
  })
}

