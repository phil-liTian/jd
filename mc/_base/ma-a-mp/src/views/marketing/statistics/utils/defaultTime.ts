import dayjs from 'dayjs'

// 设置时间控件初始值
export const setDefaultDate = (plan: any) => {
  let dateArray = []
  if (plan.type == 1) {
    // 主动营销
    if (plan.oncePlan.exeType == 1) {
      // 立刻发送
      dateArray = [dayjs(plan.createTime).format('YYYY-MM-DD'), dayjs(plan.createTime).add(3, 'day').format('YYYY-MM-DD')]
      return dateArray
    }

    // 定时发送
    dateArray = [dayjs(plan.oncePlan.executeTime).format('YYYY-MM-DD'), dayjs(plan.oncePlan.executeTime).add(3, 'day').format('YYYY-MM-DD')]
    return dateArray
  }

  // 自动营销
  if (dayjs(plan.aplan.startTime).isAfter(dayjs())) {
    // 计划未开始
    dateArray = [dayjs().format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
    return dateArray
  }

  if (plan.aplan.endTime && dayjs(plan.aplan.endTime).isBefore(dayjs())) {
    // 计划已经结束
    if (dayjs(plan.aplan.endTime).isAfter(dayjs(plan.aplan.startTime).add(3, 'day'))) {
      // 结束时间和开始时间相差>=3天
      dateArray = [dayjs(plan.aplan.endTime).add(-3, 'day').format('YYYY-MM-DD'), dayjs(plan.aplan.endTime).format('YYYY-MM-DD')]
      return dateArray
    }

    // 结束时间和开始时间相差<=3天
    dateArray = [dayjs(plan.aplan.startTime).format('YYYY-MM-DD'), dayjs(plan.aplan.endTime).format('YYYY-MM-DD')]
    return dateArray
  }

  if (plan.aplan.status == 1) {
    // 状态为“启用”
    if (dayjs().isAfter(dayjs(plan.aplan.startTime).add(3, 'day'))) {
      // 当前时间与开始时间相差>=3天
      dateArray = [dayjs().add(-3, 'day').format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
      return dateArray
    }

    // 当前时间与开始时间相差<1个月
    dateArray = [dayjs(plan.aplan.startTime).format('YYYY-MM-DD'), dayjs().format('YYYY-MM-DD')]
    return dateArray
  }

  // 状态为“禁用”
  if (dayjs(plan.updateTime).isAfter(dayjs(plan.aplan.startTime).add(3, 'day'))) {
    // 更新时间和开始时间相差>=3天
    dateArray = [dayjs(plan.updateTime).add(-3, 'day').format('YYYY-MM-DD'), dayjs(plan.updateTime).format('YYYY-MM-DD')]
    return dateArray
  }

  // 更新时间和开始时间相差<1个月
  dateArray = [dayjs(plan.aplan.startTime).format('YYYY-MM-DD'), dayjs(plan.updateTime).format('YYYY-MM-DD')]
  return dateArray
}
