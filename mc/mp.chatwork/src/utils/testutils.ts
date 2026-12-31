/**
 * 防抖函数
 * 在事件被触发n秒后再执行回调，如果在这n秒内又被触发，则重新计时
 * @param func 需要防抖的函数
 * @param wait 延迟时间（毫秒）
 * @param immediate 是否立即执行
 * @returns 返回防抖后的函数
 */
export function debounce<T extends (...args: any[]) => any>(func: T, wait: number, immediate: boolean = false): (...args: Parameters<T>) => void {
  let timeout: ReturnType<typeof setTimeout> | null = null

  return function (this: any, ...args: Parameters<T>) {
    const context = this
    const later = function () {
      timeout = null
      if (!immediate) {
        func.apply(context, args)
      }
    }

    const callNow = immediate && !timeout

    if (timeout) {
      clearTimeout(timeout)
    }

    timeout = setTimeout(later, wait)

    if (callNow) {
      func.apply(context, args)
    }
  }
}

/**
 * 防抖函数（Promise版本）
 * 返回一个Promise，在防抖结束后resolve
 * @param func 需要防抖的函数
 * @param wait 延迟时间（毫秒）
 * @param immediate 是否立即执行
 * @returns 返回防抖后的函数，返回Promise
 */
export function debounceAsync<T extends (...args: any[]) => any>(func: T, wait: number, immediate: boolean = false): (...args: Parameters<T>) => Promise<ReturnType<T>> {
  let timeout: ReturnType<typeof setTimeout> | null = null

  return function (this: any, ...args: Parameters<T>): Promise<ReturnType<T>> {
    return new Promise((resolve, reject) => {
      const context = this
      const later = function () {
        timeout = null
        if (!immediate) {
          try {
            const result = func.apply(context, args)
            resolve(result)
          } catch (error) {
            reject(error)
          }
        }
      }

      const callNow = immediate && !timeout

      if (timeout) {
        clearTimeout(timeout)
      }

      timeout = setTimeout(later, wait)

      if (callNow) {
        try {
          const result = func.apply(context, args)
          resolve(result)
        } catch (error) {
          reject(error)
        }
      }
    })
  }
}

/**
 * 节流函数
 * 在指定时间内只执行一次函数
 * @param func 需要节流的函数
 * @param wait 等待时间（毫秒）
 * @returns 返回节流后的函数
 */
export function throttle<T extends (...args: any[]) => any>(func: T, wait: number): (...args: Parameters<T>) => void {
  let timeout: ReturnType<typeof setTimeout> | null = null
  let previous = 0

  return function (this: any, ...args: Parameters<T>) {
    const context = this
    const now = Date.now()

    if (!previous) {
      previous = now
    }

    const remaining = wait - (now - previous)

    if (remaining <= 0 || remaining > wait) {
      if (timeout) {
        clearTimeout(timeout)
        timeout = null
      }
      previous = now
      func.apply(context, args)
    } else if (!timeout) {
      timeout = setTimeout(() => {
        previous = Date.now()
        timeout = null
        func.apply(context, args)
      }, remaining)
    }
  }
}

/**
 * Lodash风格的节流函数
 * 支持更多配置选项，功能更完善
 * @param func 需要节流的函数
 * @param wait 等待时间（毫秒）
 * @param options 配置选项
 * @param options.leading 是否在节流开始前立即执行
 * @param options.trailing 是否在节流结束后执行
 * @returns 返回节流后的函数
 */
export function throttleLodash<T extends (...args: any[]) => any>(
  func: T,
  wait: number,
  options?: {
    leading?: boolean
    trailing?: boolean
  }
): (...args: Parameters<T>) => void {
  const { leading = true, trailing = true } = options || {}

  let timeout: ReturnType<typeof setTimeout> | null = null
  let lastArgs: Parameters<T> | null = null
  let lastThis: any
  let result: ReturnType<T>
  let lastCallTime: number | null = null
  let lastInvokeTime = 0

  function invokeFunc(time: number) {
    const args = lastArgs!
    const thisArg = lastThis

    lastArgs = null
    lastThis = null
    lastInvokeTime = time
    result = func.apply(thisArg, args)
    return result
  }

  function leadingEdge(time: number) {
    lastInvokeTime = time
    timeout = setTimeout(timerExpired, wait)
    return leading ? invokeFunc(time) : result
  }

  function remainingWait(time: number) {
    const timeSinceLastCall = time - (lastCallTime || 0)
    const timeSinceLastInvoke = time - lastInvokeTime
    const timeWaiting = wait - timeSinceLastCall

    return Math.min(timeWaiting, wait - timeSinceLastInvoke)
  }

  function shouldInvoke(time: number) {
    const timeSinceLastCall = time - (lastCallTime || 0)
    const timeSinceLastInvoke = time - lastInvokeTime

    return lastCallTime === null || timeSinceLastCall >= wait || timeSinceLastCall < 0 || timeSinceLastInvoke >= wait
  }

  function timerExpired() {
    const time = Date.now()
    if (shouldInvoke(time)) {
      return trailingEdge(time)
    }
    timeout = setTimeout(timerExpired, remainingWait(time))
  }

  function trailingEdge(time: number) {
    timeout = null

    if (trailing && lastArgs) {
      return invokeFunc(time)
    }
    lastArgs = null
    lastThis = null
    return result
  }

  function cancel() {
    if (timeout !== null) {
      clearTimeout(timeout)
    }
    lastInvokeTime = 0
    lastArgs = null
    lastCallTime = null
    lastThis = null
    timeout = null
  }

  function flush() {
    return timeout === null ? result : trailingEdge(Date.now())
  }

  function pending() {
    return timeout !== null
  }

  function throttled(this: any, ...args: Parameters<T>) {
    const time = Date.now()
    const isInvoking = shouldInvoke(time)

    lastArgs = args
    lastThis = this
    lastCallTime = time

    if (isInvoking) {
      if (timeout === null) {
        return leadingEdge(lastCallTime)
      }
      timeout = setTimeout(timerExpired, wait)
      return leading ? invokeFunc(lastCallTime) : result
    }

    if (timeout === null) {
      timeout = setTimeout(timerExpired, wait)
    }

    return result
  }

  throttled.cancel = cancel
  throttled.flush = flush
  throttled.pending = pending

  return throttled
}

/**
 * 时间处理工具函数
 * 提供时间格式化、相对时间显示等功能
 */
export class TimeUtils {
  /**
   * 格式化时间
   * @param date 日期对象或时间戳
   * @param format 格式化模板，默认 'YYYY-MM-DD HH:mm:ss'
   * @returns 格式化后的时间字符串
   */
  static format(date: Date | number | string, format: string = 'YYYY-MM-DD HH:mm:ss'): string {
    const d = new Date(date)

    if (isNaN(d.getTime())) {
      throw new Error('Invalid date')
    }

    const year = d.getFullYear()
    const month = String(d.getMonth() + 1).padStart(2, '0')
    const day = String(d.getDate()).padStart(2, '0')
    const hours = String(d.getHours()).padStart(2, '0')
    const minutes = String(d.getMinutes()).padStart(2, '0')
    const seconds = String(d.getSeconds()).padStart(2, '0')

    return format.replace('YYYY', String(year)).replace('MM', month).replace('DD', day).replace('HH', hours).replace('mm', minutes).replace('ss', seconds)
  }

  /**
   * 获取相对时间（类似于"刚刚"、"5分钟前"）
   * @param date 日期对象或时间戳
   * @returns 相对时间字符串
   */
  static fromNow(date: Date | number | string): string {
    const d = new Date(date)
    const now = new Date()
    const diff = now.getTime() - d.getTime()

    if (diff < 0) {
      return '未来'
    }

    const seconds = Math.floor(diff / 1000)
    const minutes = Math.floor(seconds / 60)
    const hours = Math.floor(minutes / 60)
    const days = Math.floor(hours / 24)
    const months = Math.floor(days / 30)
    const years = Math.floor(months / 12)

    if (seconds < 10) return '刚刚'
    if (seconds < 60) return `${seconds}秒前`
    if (minutes < 60) return `${minutes}分钟前`
    if (hours < 24) return `${hours}小时前`
    if (days < 30) return `${days}天前`
    if (months < 12) return `${months}个月前`
    return `${years}年前`
  }

  /**
   * 检查是否为有效日期
   * @param date 日期对象或时间戳
   * @returns 是否为有效日期
   */
  static isValid(date: Date | number | string): boolean {
    const d = new Date(date)
    return !isNaN(d.getTime())
  }

  /**
   * 添加指定的时间量
   * @param date 原始日期
   * @param amount 数量
   * @param unit 时间单位 ('year' | 'month' | 'day' | 'hour' | 'minute' | 'second')
   * @returns 新的日期对象
   */
  static add(date: Date | number | string, amount: number, unit: 'year' | 'month' | 'day' | 'hour' | 'minute' | 'second'): Date {
    const d = new Date(date)

    if (!this.isValid(d)) {
      throw new Error('Invalid date')
    }

    switch (unit) {
      case 'year':
        d.setFullYear(d.getFullYear() + amount)
        break
      case 'month':
        d.setMonth(d.getMonth() + amount)
        break
      case 'day':
        d.setDate(d.getDate() + amount)
        break
      case 'hour':
        d.setHours(d.getHours() + amount)
        break
      case 'minute':
        d.setMinutes(d.getMinutes() + amount)
        break
      case 'second':
        d.setSeconds(d.getSeconds() + amount)
        break
      default:
        throw new Error('Invalid time unit')
    }

    return d
  }

  /**
   * 获取两个日期之间的差异
   * @param date1 日期1
   * @param date2 日期2
   * @param unit 返回单位 ('year' | 'month' | 'day' | 'hour' | 'minute' | 'second')
   * @returns 差异值
   */
  static diff(date1: Date | number | string, date2: Date | number | string, unit: 'year' | 'month' | 'day' | 'hour' | 'minute' | 'second' = 'day'): number {
    const d1 = new Date(date1)
    const d2 = new Date(date2)

    if (!this.isValid(d1) || !this.isValid(d2)) {
      throw new Error('Invalid date')
    }

    const diffMs = d1.getTime() - d2.getTime()
    const diffSeconds = Math.floor(diffMs / 1000)
    const diffMinutes = Math.floor(diffSeconds / 60)
    const diffHours = Math.floor(diffMinutes / 60)
    const diffDays = Math.floor(diffHours / 24)

    switch (unit) {
      case 'second':
        return diffSeconds
      case 'minute':
        return diffMinutes
      case 'hour':
        return diffHours
      case 'day':
        return diffDays
      case 'month':
        return Math.floor(diffDays / 30)
      case 'year':
        return Math.floor(diffDays / 365)
      default:
        throw new Error('Invalid time unit')
    }
  }

  /**
   * 获取一天的开始时间
   * @param date 日期
   * @returns 当天的开始时间（00:00:00）
   */
  static startOfDay(date: Date | number | string): Date {
    const d = new Date(date)
    d.setHours(0, 0, 0, 0)
    return d
  }

  /**
   * 获取一天的结束时间
   * @param date 日期
   * @returns 当天的结束时间（23:59:59）
   */
  static endOfDay(date: Date | number | string): Date {
    const d = new Date(date)
    d.setHours(23, 59, 59, 999)
    return d
  }
}
