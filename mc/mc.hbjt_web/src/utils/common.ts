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

/**
 * 下载Excel文件
 * @param data 文件数据 (Blob, ArrayBuffer 或 URL)
 * @param filename 文件名（带扩展名，如 'report.xlsx'）
 * @param type 文件类型（可选，默认自动识别）
 */
export const downloadExcel = (data: Blob | ArrayBuffer | string, filename: string, type?: 'xls' | 'xlsx'): void => {
  try {
    // 自动检测文件类型
    const detectedType = type || filename?.split('.').pop()?.toLowerCase()
    let mimeType = ''
    if(detectedType === 'docx'){
      mimeType='application/vnd.openxmlformats-officedocument.wordprocessingml.document'
    }else if(detectedType === 'pdf'){
      mimeType='application/pdf'
    }else if(detectedType === 'zip'){
      mimeType='application/zip'
    }else if(detectedType === 'rar'){
      mimeType='application/x-rar-compressed'
    }
    
    let blob: Blob

    if (typeof data === 'string') {
      // 处理URL情况
      const link = document.createElement('a')
      link.href = data
      link.download = filename
      link.click()
      return
    } else if (data instanceof ArrayBuffer) {
      blob = new Blob([data], { type: mimeType })
    } else {
      blob = data
    }

    // 创建下载链接
    const url = window.URL.createObjectURL(blob)
    const link = document.createElement('a')
    link.href = url
    link.download = filename
    document.body.appendChild(link)
    link.click()

    // 清理
    setTimeout(() => {
      document.body.removeChild(link)
      window.URL.revokeObjectURL(url)
    }, 100)
  } catch (error) {}
}