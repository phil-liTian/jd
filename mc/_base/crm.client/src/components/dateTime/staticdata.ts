// 生成31天数组方法
const generate31DaysArray = () => {
  const daysArray = []
  for (let i = 1; i <= 31; i++) {
    daysArray.push({
      label: i.toString().padStart(2, '0') + '日',
      type: 'month',
      value: i
    })
  }
  return daysArray
}
// 生成12个月数组方法
const generate12MonthsArray = () => {
  const monthsArray = []
  for (let i = 1; i <= 12; i++) {
    monthsArray.push({
      label: i.toString().padStart(2, '0') + '月',
      type: 'month',
      value: i
    })
  }
  return monthsArray
}
const datajs = {
  // 固定时间
  absoluteDicts: [
    { label: '今天', type: 'day', value: 0 },
    { label: '昨天', type: 'day', value: -1 },
    { label: '明天', type: 'day', value: 1 },
    { label: '前天', type: 'day', value: -2 },
    { label: '后天', type: 'day', value: 2 },
    { label: '1周前', type: 'day', value: -7 },
    { label: '1周后', type: 'day', value: 7 },
    { label: '1个月前', type: 'day', value: -30 },
    { label: '1个月后', type: 'day', value: 30 },
    { label: '3个月前', type: 'day', value: -90 },
    { label: '3个月后', type: 'day', value: 90 }
  ],
  // 相对时间
  relativeDicts: [
    { label: '今天', type: 'day', value: 0 },
    { label: '昨天', type: 'day', value: -1 },
    { label: '明天', type: 'day', value: 1 },
    { label: '本周', type: 'week', value: 0 },
    { label: '上周', type: 'week', value: -1 },
    { label: '本月', type: 'month', value: 0 },
    { label: '上月', type: 'month', value: -1 },
    // { label: '本季度', type: 'month', value: -1 },
    // { label: '上季度', type: 'month', value: -1 },
    { label: '本年', type: 'year', value: 0 },
    { label: '去年', type: 'year', value: -1 },
    { label: '过去7天', type: 'day', value: -7 },
    { label: '过去14天', type: 'day', value: -14 },
    { label: '过去30天', type: 'day', value: -30 },
    { label: '过去60天', type: 'day', value: -60 },
    { label: '过去90天', type: 'day', value: -90 }
  ],
  weekDicts: [
    { label: '同日', type: 'week', value: 0 },
    { label: '周一', type: 'week', value: 1 },
    { label: '周二', type: 'week', value: 2 },
    { label: '周三', type: 'week', value: 3 },
    { label: '周四', type: 'week', value: 4 },
    { label: '周五', type: 'week', value: 5 },
    { label: '周六', type: 'week', value: 6 },
    { label: '周日', type: 'week', value: 7 }
  ],
  dayDicts: [{ label: '同日', type: 'day', value: 0 }, ...generate31DaysArray(), { label: '最后一日', type: 'day', value: -1 }],
  monthDicts: [{ label: '同月', type: 'month', value: 0 }, ...generate12MonthsArray()]
}
export default datajs
