import {getModulesByName} from '../apis/common'
import parseTemplate from './parseTemplate'
export default function getData (templateName, name,keyList, noShowLoading = true) {
  return new Promise((resolve, reject) => {
    getModulesByName({templateName}, {
      noShowLoading,
    }).then((res) => {
      if(res?.d?.bizCode === 1 || res?.bizCode === 1){
        const data = res?.d?.data || res.data
        const {elementList,...rest} = data?.find(n => n.name === name || n.moduleId === name) || {}
        resolve({
          ...rest,
          list: elementList?.map(n => parseTemplate(n,keyList)),
        })
      }
    }).catch((err) => {
      reject(err)
    })
  })
}
