/**
 * 时间戳处理函数
 * 支持处理各种日期格式，根据输入返回需要的日期格式
 *
 * @param timestamp - 时间戳或日期字符串（支持多种格式）
 * @param format - 输出格式，如 'yyyy-mm-dd hh:mm:ss' 或 'yyyy-mm-dd'
 * @returns 格式化后的日期字符串
 *
 * @example
 * formatTimestamp(1640995200000, 'yyyy-mm-dd hh:mm:ss') // '2022-01-01 00:00:00'
 * formatTimestamp('2022-01-01', 'yyyy-mm-dd') // '2022-01-01'
 * formatTimestamp('2022/01/01 12:30:45', 'yyyy-mm-dd hh:mm:ss') // '2022-01-01 12:30:45'
 */
export function formatTimestamp(timestamp: string | number | Date, format: string = 'yyyy-mm-dd hh:mm:ss'): string {
  let date: Date

  // 处理各种输入格式
  if (timestamp instanceof Date) {
    date = timestamp
  } else if (typeof timestamp === 'number') {
    // 处理时间戳（支持秒级和毫秒级）
    date = new Date(timestamp > 9999999999 ? timestamp : timestamp * 1000)
  } else if (typeof timestamp === 'string') {
    // 处理字符串格式，替换各种分隔符
    const normalizedTimestamp = timestamp
      .replace(/年|月|日/g, '-')
      .replace(/时|分/g, ':')
      .replace(/秒/g, '')
      .replace(/\//g, '-')
      .replace(/\s+/g, ' ')
      .trim()

    date = new Date(normalizedTimestamp)
  } else {
    throw new Error('Invalid timestamp format')
  }

  // 验证日期有效性
  if (isNaN(date.getTime())) {
    throw new Error('Invalid date')
  }

  // 格式化函数
  const padZero = (num: number): string => num.toString().padStart(2, '0')

  const year = date.getFullYear()
  const month = padZero(date.getMonth() + 1)
  const day = padZero(date.getDate())
  const hours = padZero(date.getHours())
  const minutes = padZero(date.getMinutes())
  const seconds = padZero(date.getSeconds())

  // 根据格式返回结果
  let result = format.toLowerCase()

  // 替换年份
  result = result.replace(/yyyy/g, year.toString())
  result = result.replace(/yy/g, year.toString().slice(-2))

  // 替换月份
  result = result.replace(/mm/g, month)
  result = result.replace(/m/g, (date.getMonth() + 1).toString())

  // 替换日期
  result = result.replace(/dd/g, day)
  result = result.replace(/d/g, date.getDate().toString())

  // 替换小时
  result = result.replace(/hh/g, hours)
  result = result.replace(/h/g, date.getHours().toString())

  // 替换分钟
  result = result.replace(/ii/g, minutes)
  result = result.replace(/i/g, date.getMinutes().toString())

  // 替换秒
  result = result.replace(/ss/g, seconds)
  result = result.replace(/s/g, date.getSeconds().toString())

  return result
}

/**
 * 获取当前时间戳
 * @param unit - 时间单位，'ms' 表示毫秒，'s' 表示秒
 * @returns 时间戳
 */
export function getCurrentTimestamp(unit: 'ms' | 's' = 'ms'): number {
  const now = Date.now()
  return unit === 's' ? Math.floor(now / 1000) : now
}

/**
 * 日期字符串验证函数
 * @param dateString - 日期字符串
 * @returns 是否为有效日期
 */
export function isValidDate(dateString: string): boolean {
  const date = new Date(dateString)
  return !isNaN(date.getTime())
}

/**
 * 时间戳转换函数（支持多种输入格式）
 * @param input - 输入的时间戳或日期字符串
 * @returns 标准Date对象
 */
export function parseToDate(input: string | number | Date): Date {
  if (input instanceof Date) {
    return input
  }

  if (typeof input === 'number') {
    return new Date(input > 9999999999 ? input : input * 1000)
  }

  if (typeof input === 'string') {
    // 处理中文字符
    const normalizedInput = input
      .replace(/年|月|日/g, '-')
      .replace(/时|分/g, ':')
      .replace(/秒/g, '')
      .replace(/\//g, '-')
      .replace(/\s+/g, ' ')
      .trim()

    const date = new Date(normalizedInput)
    if (isNaN(date.getTime())) {
      throw new Error('Invalid date string format')
    }
    return date
  }

  throw new Error('Invalid input type')
}

/**
 * 格式化时间差1
 * @param startTime - 开始时间2
 * @param endTime - 结束时间（默认为当前时间1
 * @returns 格式化的时间差字符串1
 */
export function formatTimeDiff(startTime: string | number | Date, endTime?: string | number | Date): string {
  const start = parseToDate(startTime)
  const end = endTime ? parseToDate(endTime) : new Date()

  const diff = Math.abs(end.getTime() - start.getTime())
  const seconds = Math.floor(diff / 1000)
  const minutes = Math.floor(seconds / 60)
  const hours = Math.floor(minutes / 60)
  const days = Math.floor(hours / 24)

  if (days > 0) {
    return `${days}天${hours % 24}小时${minutes % 60}分钟`
  } else if (hours > 0) {
    return `${hours}小时${minutes % 60}分钟`
  } else if (minutes > 0) {
    return `${minutes}分钟${seconds % 60}秒`
  } else {
    return `${seconds}秒`
  }
}

// 默认导出
export default {
  formatTimestamp,
  getCurrentTimestamp,
  isValidDate,
  parseToDate,
  formatTimeDiff,
}
