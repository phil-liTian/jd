import dayjs from 'dayjs'

const absoluteJS = {
  getDateTimeValue({ item, dateTimeType }) {
    if (!item || !item.type || item.value === undefined) {
      return null
    }
    let startDate, endDate

    switch (item.type) {
      case 'day':
        // 根据value计算目标日期
        const targetDate = dayjs().add(item.value, 'day')
        // 设置开始时间为当天的 00:00:00
        startDate = targetDate.startOf('day')
        // 设置结束时间为当天的 23:59:59
        endDate = targetDate.endOf('day')
        break
      case 'week':
        // 根据value计算目标周
        const targetWeek = dayjs().add(item.value, 'week')
        // 设置开始时间为本周的第一天（周一）的 00:00:00
        startDate = targetWeek.startOf('week')
        // 设置结束时间为本周的最后一天（周日）的 23:59:59
        endDate = targetWeek.endOf('week')
        break
      default:
        return null
    }

    // 返回时间区间
    if (dateTimeType === 'datetime') {
      return [startDate.format('YYYY-MM-DD HH:mm:ss'), endDate.format('YYYY-MM-DD HH:mm:ss')]
    } else {
      return [startDate.format('YYYY-MM-DD'), endDate.format('YYYY-MM-DD')]
    }
  }
}

export default absoluteJS
