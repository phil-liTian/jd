export const PrivacyType = {
  1: '平台模板',
  2: '自定义',
}

export const MiniAppType = {
  1: '微信小程序',
  2: '支付宝小程序',
  3: '云闪付小程序',
}

export const ConcatOptions = [
  { value: 1, name: '邮箱' },
  { value: 2, name: '手机号' },
  { value: 3, name: 'QQ号' },
  { value: 4, name: '微信号' },
]

export const mSysfunction = {
  //使用已有商场隐私协议
  customPrivacyType: 2,
}

export function to(promise: Promise<any>): Promise<any> {
  return promise
    .then((data) => {
      return [null, data]
    })
    .catch((err) => [err])
}
export function useDebounce<T = unknown>(fn: (...args: any[]) => T, delay = 500) {
  const timerId = ref<any>(null)

  return (...args: any[]) => {
    if (timerId.value) {
      clearTimeout(timerId.value)
    }

    timerId.value = setTimeout(() => {
      fn(...args)
      timerId.value = null
    }, delay)
  }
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
