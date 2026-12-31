/**
 * 获取日期标签（今天、明天、后天、周几）
 * @param {Date|string} date - 目标日期对象或日期字符串
 * @returns {string} 返回对应的标签
 */
export function getDateLabel (date) {
  const weekDays = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
  
  let targetDate
  
  // 处理入参，支持 Date 对象或日期字符串
  if (typeof date === 'string') {
    // iOS 兼容性处理：将 - 替换为 /
    const iosCompatibleDateStr=date.replace(/-/g,'/')
    targetDate = new Date(iosCompatibleDateStr)
  } else if (date instanceof Date) {
    targetDate = date
  } else {
    return ''
  }
  
  // 检查日期是否有效
  if (isNaN(targetDate.getTime())) {
    return ''
  }
  
  // 获取今天的日期（只比较年月日，忽略时分秒）
  const today = new Date()
  const todayDateOnly=new Date(today.getFullYear(),today.getMonth(),today.getDate())
  const targetDateOnly = new Date(targetDate.getFullYear(), targetDate.getMonth(), targetDate.getDate())
  
  // 计算天数差
  const timeDiff = targetDateOnly.getTime() - todayDateOnly.getTime()
  const dayDiff = Math.round(timeDiff / (1000 * 60 * 60 * 24))
  
  // 根据天数差返回对应标签
  if (dayDiff === 0) {
    return '今天'
  } else if (dayDiff === 1) {
    return '明天'
  } else if (dayDiff === 2) {
    return '后天'
  } else {

    // 其他情况返回星期
    return weekDays[targetDate.getDay()]
  }
}
