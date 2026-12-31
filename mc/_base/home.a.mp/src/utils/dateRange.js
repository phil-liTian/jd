/**
 * 统一时间范围处理工具
 * 用于规范查询和导出的时间参数，默认1个月，最大2个月
 */

/**
 * 获取默认时间范围（最近1个月）
 * @returns {string[]} 返回 [开始日期, 结束日期] 数组，格式：YYYY-MM-DD
 */
export function getDefaultDateRange() {
  const endDate = new Date()
  const startDate = new Date()
  startDate.setMonth(startDate.getMonth() - 1) // 默认1个月
  
  return [
    formatDate(startDate),
    formatDate(endDate)
  ]
}

/**
 * 获取最近7天的时间范围
 * @returns {string[]} 返回 [开始日期, 结束日期] 数组，格式：YYYY-MM-DD
 */
export function getRecent7DaysRange() {
  const endDate = new Date()
  const startDate = new Date()
  startDate.setDate(startDate.getDate() - 7)
  
  return [
    formatDate(startDate),
    formatDate(endDate)
  ]
}

/**
 * 验证时间范围是否超过最大限制（2个月）
 * @param {string[]} dateRange - 时间范围数组 [开始日期, 结束日期]
 * @returns {boolean} 是否在允许范围内
 */
export function validateDateRange(dateRange) {
  if (!dateRange || !Array.isArray(dateRange) || dateRange.length !== 2) {
    return false
  }
  
  const [startDateStr, endDateStr] = dateRange
  const startDate = new Date(startDateStr)
  const endDate = new Date(endDateStr)
  
  if (isNaN(startDate.getTime()) || isNaN(endDate.getTime())) {
    return false
  }
  
  // 计算时间差（天数）
  const timeDiff = endDate.getTime() - startDate.getTime()
  const dayDiff = timeDiff / (1000 * 3600 * 24)
  
  // 最大允许2个月（约60天）
  return dayDiff <= 60
}

/**
 * 格式化日期为 YYYY-MM-DD 格式
 * @param {Date} date - 日期对象
 * @returns {string} 格式化后的日期字符串
 */
export function formatDate(date) {
  const year = date.getFullYear()
  const month = String(date.getMonth() + 1).padStart(2, '0')
  const day = String(date.getDate()).padStart(2, '0')
  return `${year}-${month}-${day}`
}

/**
 * 获取时间范围参数（用于API请求）
 * 统一处理查询和导出的时间参数格式
 * @param {string[]} dateRange - 时间范围数组 [开始日期, 结束日期]
 * @param {Object} options - 可选配置
 * @param {string} options.startKey - 开始时间参数的键名，默认 'startDate'
 * @param {string} options.endKey - 结束时间参数的键名，默认 'endDate'
 * @param {boolean} options.useSingleDate - 是否只使用开始日期（兼容现有API），默认 false
 * @returns {Object} 格式化后的时间参数对象
 */
export function getDateRangeParams(dateRange, options = {}) {
  const {
    startKey = 'startDate',
    endKey = 'endDate',
    useSingleDate = false
  } = options
  
  if (!dateRange || !Array.isArray(dateRange) || dateRange.length !== 2) {
    return {}
  }
  
  const [startDate, endDate] = dateRange
  
  // 验证时间范围
  if (!validateDateRange(dateRange)) {
    console.warn('时间范围超过最大限制（2个月），将使用默认范围')
    const defaultRange = getDefaultDateRange()
    return getDateRangeParams(defaultRange, options)
  }
  
  if (useSingleDate) {
    // 兼容只使用开始日期的API（如现有API）
    return {
      sharingDate: startDate
    }
  }
  
  return {
    [startKey]: startDate,
    [endKey]: endDate
  }
}

/**
 * 自动修正时间范围（如果超过限制则调整为默认范围）
 * @param {string[]} dateRange - 时间范围数组
 * @returns {string[]} 修正后的时间范围
 */
export function autoCorrectDateRange(dateRange) {
  if (!validateDateRange(dateRange)) {
    return getDefaultDateRange()
  }
  return dateRange
}

/**
 * 获取时间范围描述文本
 * @param {string[]} dateRange - 时间范围数组
 * @returns {string} 描述文本
 */
export function getDateRangeDescription(dateRange) {
  if (!dateRange || !Array.isArray(dateRange) || dateRange.length !== 2) {
    return '未知时间范围'
  }
  
  const [startDate, endDate] = dateRange
  return `${startDate} 至 ${endDate}`
}