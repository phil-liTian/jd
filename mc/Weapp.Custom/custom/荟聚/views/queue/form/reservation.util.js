import { reservationTime } from '../../../extra/extraUtils/queueReservation'

export function reservationSessions (list = [], serverTime) {
  const now = reservationTime(serverTime)
  const time = `${String(now.getHours()).padStart(2, '0')}:${String(now.getMinutes()).padStart(2, '0')}:${String(now.getSeconds()).padStart(2, '0')}`
  return list.filter(item => item.endTime > time).map(item => ({
    ...item,
    preStart: item.startTime > time,
    canSelect: item.remainingQuota > 0 && (item.canReserve || item.canQueue),
    statusText: item.startTime > time ? '可预约' : '可排队',
    isActive: false,
  }))
}

export function reservationPoints (queueDetail, level, count) {
  if (!queueDetail.feeSetting.enablePayBonus) return 0
  if (queueDetail.firstQueueFree && level.cardLevel === 2) return 0
  return count * (level.bonus || 0)
}
