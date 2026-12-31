//判断是否为空字符或null
export function isNullOrEmpty(value: any) {
  if (
    value == null ||
    value == undefined ||
    String.prototype.trim.call(value) === '' ||
    (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))
  ) {
    return true
  } else {
    return false
  }
}
//useModel
const cacheMap = new WeakMap()
export function useVModel(props: any, propName: any, emit: any) {
  return computed({
    get() {
      const propValue = props[propName]
      if (typeof propValue === 'object' && propValue !== null) {
        if (cacheMap.has(propValue)) {
          return cacheMap.get(propValue)
        }
        const proxy = new Proxy(propValue, {
          get(target, key) {
            return Reflect.get(target, key)
          },
          set(target, key, value) {
            emit('update:' + propName, {
              ...target,
              [key]: value,
            })
            return true
          },
        })
        cacheMap.set(propValue, proxy)
        return proxy
      } else {
        return propValue
      }
    },
    set(val) {
      emit('update:' + propName, val)
    },
  })
}
import store from "@/store"
/**
 * 导出功能集中处理
 */
export function handlerExportCommon(res:any) {
  let tipsObj = { type: 'success', text: '' }
  if (res?.bizCode === 1 || res.Code === 1) {
    tipsObj.text = '任务生成成功, 是否前往下载中心?'
  } else  {
    const errormsg = isNullOrEmpty(res?.msg || res?.Message)?'':(res?.msg || res?.Message)
    tipsObj = { type: 'success', text:errormsg  + '任务生成成功, 是否前往下载中心?' }
  } 
  ElMessageBox({
    title: '提示',
    message: tipsObj.text,
    type: tipsObj.type === 'error' ? 'error' : 'success',
    showCancelButton: true,
    center: true,
  }).then(() => {
    // 跳转到下载中心
    const url = `${config.local}/a/shopping/DownLoadCenter/Index?mallID=${store.getters.mallId}`
    if(store.getters.shopId > 0){
      url+ '&shopId='+store.getters.shopId
    }
    window.open(url)
   
    console.log('跳转到下载中心')
  })
}