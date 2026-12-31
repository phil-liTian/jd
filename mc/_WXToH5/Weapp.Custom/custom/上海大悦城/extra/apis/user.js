import instance from './instance'
import { customV3BaseUrl, customV3Options } from './apiConfig'
export const getIdCheck = data => {
  return new Promise((resolve, reject) => {
    instance(`${customV3BaseUrl}/CYDYC/GetIdCheckV2`, data, false, customV3Options).then(res => {
      if (res.d.bizCode === 1) {
        resolve(true)
      }else{
        reject({
          data,
          code: 1,
        })
      }
    }).catch((e) => {
      reject(e)
    })
  })
}