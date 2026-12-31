// 服务端能力优先，旧接口继续按原排队状态判断。
export function canCancelQueueOrder (order = {}) {
  if (typeof order.canCancel === 'boolean') return order.canCancel
  const status = order.status === undefined ? order.queueStatus : order.status
  return status === 2 || status === 7
}

// 日期字符串统一兼容微信 iOS 的 Date 解析方式。
export function reservationTime (value) {
  const date = value ? new Date(String(value).replace(/-/g, '/').replace('T', ' ')) : new Date()
  return Number.isNaN(date.getTime()) ? new Date() : date
}
