/**
 * 判断两个日期是否在一个月内
 * @param startDate 开始日期 (Date 对象或日期字符串)
 * @param endDate 结束日期 (Date 对象或日期字符串)
 * @returns boolean - 如果两个日期在一个月内返回 true，否则返回 false
 */
export function isWithinOneMonth(startDate: Date | string, endDate: Date | string): boolean {
  // 将输入转换为 Date 对象
  const start = new Date(startDate)
  const end = new Date(endDate)

  // 验证日期有效性
  if (isNaN(start.getTime()) || isNaN(end.getTime())) {
    throw new Error('无效的日期格式')
  }

  // 确保开始日期早于结束日期
  if (start > end) {
    return false
  }

  // 计算日期差（天数）
  const timeDiff = end.getTime() - start.getTime()
  const daysDiff = Math.ceil(timeDiff / (1000 * 3600 * 24))

  // 如果天数差超过 31 天，肯定不在一个月内
  if (daysDiff > 31) {
    return false
  }

  // 检查是否在同一个自然月内
  const startYear = start.getFullYear()
  const startMonth = start.getMonth()
  const endYear = end.getFullYear()
  const endMonth = end.getMonth()

  // 同一年同一个月
  if (startYear === endYear && startMonth === endMonth) {
    return true
  }

  // 相邻月份的情况（需要具体判断天数）
  if (startYear === endYear && endMonth - startMonth === 1) {
    return true
  }

  // 跨年的相邻月份（12月和1月）
  if (endYear - startYear === 1 && startMonth === 11 && endMonth === 0) {
    return true
  }

  // 其他情况（超过一个月）
  return false
}

/**
 * 判断日期区间是否有效（开始日期早于结束日期）
 * @param startDate 开始日期
 * @param endDate 结束日期
 * @returns boolean - 如果日期区间有效返回 true
 */
export function isValidDateRange(startDate: Date | string, endDate: Date | string): boolean {
  const start = new Date(startDate)
  const end = new Date(endDate)

  return start <= end
}

/**
 * 获取两个日期之间的天数差
 * @param startDate 开始日期
 * @param endDate 结束日期
 * @returns number - 天数差（包含结束日期）
 */
export function getDaysDifference(startDate: Date | string, endDate: Date | string): number {
  const start = new Date(startDate)
  const end = new Date(endDate)

  if (isNaN(start.getTime()) || isNaN(end.getTime())) {
    throw new Error('无效的日期格式')
  }

  if (start > end) {
    return 0
  }

  const timeDiff = end.getTime() - start.getTime()
  return Math.ceil(timeDiff / (1000 * 3600 * 24)) + 1
}
