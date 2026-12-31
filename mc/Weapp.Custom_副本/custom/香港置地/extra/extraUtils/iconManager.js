import {getModulesByName} from '../apis/common'
import parseTemplate from './parseTemplate'

export default async function getIcon (name, modulesName) {
  try {
    const res = await getModulesByName({
      configNo: 'tagManager',
    }, {
      noShowLoading: true,
    })
    if (res.d.bizCode !== 1) {
      return
    }
    const nameArr = name instanceof Array ? name : [name] || []
    const item = res.d.data?.find(n => n.name === modulesName)?.elementList?.find(n => nameArr.some(m => m === n.name || m === n?.property?.level?.value))

    return parseTemplate(item, ['icon', 'shadowImage', 'color', 'levelIcon', 'tagBarPhoto']) || {}
  }catch (e){
    return  {}
  }
  
}
