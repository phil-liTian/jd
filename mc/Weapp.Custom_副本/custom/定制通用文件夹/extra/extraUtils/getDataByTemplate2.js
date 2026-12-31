import {getModulesByName} from '../apis/common'
import parseTemplate from './parseTemplate'
export default function getData (c, n, k, o = {}) {
  const { configNo, name, keyList, options } = typeof c === 'object' ? c : {
    configNo: c,
    name: n,
    keyList: k,
    options: o,
  }
  const tempOptions = options && typeof options === 'boolean' ? {
    noShowLoading: options,
  } : {
    ...options,
  }
  return new Promise((resolve, reject) => {
    // console.log('%c ===>', 'font-size:20px;color:#5c5c;', tempOptions)
    getModulesByName({ configNo }, tempOptions).then((res) => {
      if(res?.d?.bizCode === 1 || res?.bizCode === 1){
        const data = res?.d?.data || res.data
        const { elementList, ...rest } = data?.find(n => n.name === name || n.moduleId === name) || {}
        resolve({
          ...rest,
          list: elementList?.map(n => parseTemplate(n,keyList)) || [],
        })
      }else {
        reject({
          show:false,
          list: [],
        })
      }
    }).catch((err) => {
      reject(err)
    })
  })
}
