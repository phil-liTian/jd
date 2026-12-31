//判断是否为空字符或null
export function isNullOrEmpty(value: any) {
  if (value == null || value == undefined || String.prototype.trim.call(value) === '' || (typeof value === 'string' && (value.toLowerCase() === 'undefined' || value.toLowerCase() === 'null'))) {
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
 * 根据文件链接判断文件类型
 * @param fileUrl 文件链接或文件名
 * @returns 返回文件类型：'video' | 'image' | 'audio' | 'document' | 'archive' | 'other'
 */
export const getFileTypeByUrl = (fileUrl: string): 'video' | 'image' | 'audio' | 'document' | 'archive' | 'other' => {
  if (!fileUrl || typeof fileUrl !== 'string') {
    return 'other'
  }

  // 获取文件扩展名
  const extension = fileUrl.toLowerCase().split('.').pop()?.toLowerCase() || ''

  // 视频文件扩展名
  const videoExtensions = ['mp4', 'avi', 'mov', 'wmv', 'flv', 'webm', 'mkv', '3gp', 'rm', 'rmvb', 'asf', 'divx', 'vob', 'ts', 'm4v', 'f4v']

  // 图片文件扩展名
  const imageExtensions = ['jpg', 'jpeg', 'png', 'gif', 'bmp', 'webp', 'svg', 'ico', 'tiff', 'tif', 'heic', 'heif', 'avif']

  // 音频文件扩展名
  const audioExtensions = ['mp3', 'wav', 'flac', 'aac', 'ogg', 'wma', 'm4a', 'opus', 'ape', 'ac3', 'dts']

  // 文档文件扩展名
  const documentExtensions = ['pdf', 'doc', 'docx', 'xls', 'xlsx', 'ppt', 'pptx', 'txt', 'rtf', 'csv', 'json', 'xml', 'html', 'htm', 'md']

  // 压缩文件扩展名
  const archiveExtensions = ['zip', 'rar', '7z', 'tar', 'gz', 'bz2', 'xz', 'iso', 'dmg', 'pkg']

  if (videoExtensions.includes(extension)) {
    return 'video'
  } else if (imageExtensions.includes(extension)) {
    return 'image'
  } else if (audioExtensions.includes(extension)) {
    return 'audio'
  } else if (documentExtensions.includes(extension)) {
    return 'document'
  } else if (archiveExtensions.includes(extension)) {
    return 'archive'
  } else {
    return 'other'
  }
}

/**
 * 判断文件是否为视频文件
 * @param fileUrl 文件链接或文件名
 * @returns 返回 true 表示是视频文件，false 表示不是视频文件
 */
export const isVideoFile = (fileUrl: string): boolean => {
  return getFileTypeByUrl(fileUrl) === 'video'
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
    if (detectedType === 'docx') {
      mimeType = 'application/vnd.openxmlformats-officedocument.wordprocessingml.document'
    } else if (detectedType === 'pdf') {
      mimeType = 'application/pdf'
    } else if (detectedType === 'zip') {
      mimeType = 'application/zip'
    } else if (detectedType === 'rar') {
      mimeType = 'application/x-rar-compressed'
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
/**
 * 时间工具类
 */

export interface TimeDifference {
  hours: number
  minutes: number
  seconds: number
  totalSeconds: number
  formatted: string
}

/**
 * 验证时间字符串格式
 */
export function isValidTimeString(timeStr: string): boolean {
  if (!timeStr) return false

  const pattern = /^\d{4}-\d{2}-\d{2} \d{2}:\d{2}:\d{2}$/
  if (!pattern.test(timeStr)) return false

  const date = new Date(timeStr.replace(' ', 'T'))
  return !isNaN(date.getTime())
}

/**
 * 计算时间差（基础版本）
 */
export function calculateTimeDifference(startTime: string, endTime: string): string {
  const result = calculateTimeDifferenceDetailed(startTime, endTime)
  return result.formatted
}

/**
 * 计算时间差（详细版本）
 */
export function calculateTimeDifferenceDetailed(startTime: string, endTime: string) {
  // 默认返回值
  const defaultResult = `--`

  if (!startTime || !endTime) {
    return defaultResult
  }

  // 验证时间格式
  if (!isValidTimeString(startTime) || !isValidTimeString(endTime)) {
    console.warn('时间格式无效:', { startTime, endTime })
    return defaultResult
  }

  try {
    const start = new Date(startTime.replace(' ', 'T'))
    const end = new Date(endTime.replace(' ', 'T'))

    if (isNaN(start.getTime()) || isNaN(end.getTime())) {
      return defaultResult
    }

    // 检查开始时间是否晚于结束时间
    if (start > end) {
      console.warn('开始时间不能晚于结束时间')
      return defaultResult
    }

    const diffInMs = end.getTime() - start.getTime()
    const totalSeconds = Math.floor(diffInMs / 1000)

    const hours = Math.floor(totalSeconds / 3600)
    const minutes = Math.floor((totalSeconds % 3600) / 60)
    const seconds = totalSeconds % 60

    let formatted = `${hours.toString()}小时${minutes.toString()}分${seconds.toString()}秒`
    if (formatted == `0小时0分0秒`) {
      return '--'
    }

    return formatted
  } catch (error) {
    console.error('计算时间差时发生错误:', error)
    return '--'
  }
}

/**
 * 将秒数转换为时分秒格式
 */
export function secondsToHMS(totalSeconds: number): string {
  const hours = Math.floor(totalSeconds / 3600)
  const minutes = Math.floor((totalSeconds % 3600) / 60)
  const seconds = totalSeconds % 60

  return [hours.toString().padStart(2, '0'), minutes.toString().padStart(2, '0'), seconds.toString().padStart(2, '0')].join(':')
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
