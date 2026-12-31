export const CLEANING_PRICE = '169.9'

export const CLEANING_DESCRIPTION = '我们为客人提供额外单次清扫服务。如您需要预约，可通过本页面提交申请，并选择期望的服务日期及时间。我们会根据实际情况安排上门的时间，尽可能满足您选择的日期及时间。\n请注意：申请提交后，请至公寓前台，与工作人员确认具体的服务时间及费用，最终安排以工作人员确认为准。'

function pad (value) {
  return value < 10 ? `0${value}` : String(value)
}

export function formatDateValue (date) {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`
}

export function formatDateText (value, showYear = false) {
  if (!value) return ''
  const parts = String(value).split('-')
  if (parts.length < 3) return value
  return showYear
    ? `${parts[0]}年${Number(parts[1])}月${Number(parts[2])}日`
    : `${Number(parts[1])}月${Number(parts[2])}日`
}

export function formatCreatedDate (value) {
  if (!value) return ''
  const date = new Date(value)
  if (Number.isNaN(date.getTime())) return ''
  return `${date.getFullYear()}年${date.getMonth() + 1}月${date.getDate()}日`
}

export function formatMobileText (value) {
  const mobile = String(value || '').trim()
  if (!mobile) return ''
  const parts = mobile.split('-')
  if (parts.length > 1) return `+${parts[0]} ${parts.slice(1).join('-')}`
  const phone = mobile.replace(/\D/g, '')
  return `+86 ${/^86\d{11}$/.test(phone) ? phone.slice(2) : phone}`
}

export function getAvailableDates (startDate = new Date()) {
  const dates = []
  const today = new Date(startDate)
  today.setHours(0, 0, 0, 0)
  for (let offset = 1; offset <= 14; offset += 1) {
    const date = new Date(today)
    date.setDate(today.getDate() + offset)
    dates.push(formatDateValue(date))
  }
  return dates
}

export function normalizeRelation (relations) {
  const relation = Array.isArray(relations) && relations.length ? relations[0] : {}
  return {
    residentId: String(relation.residentId || relation.ResidentId || ''),
    apartmentId: String(relation.apartmentId || relation.ApartmentId || ''),
    apartmentName: relation.apartmentBrandName || relation.ApartmentBrandName || '以当前会员入住信息为准',
    roomNo: relation.roomNumber || relation.RoomNumber || relation.roomNo || relation.RoomNo || relation.roomName || relation.RoomName || '提交后由系统确认',
  }
}

export function decorateOrder (order) {
  if (!order) return null
  return {
    ...order,
    mobileText: formatMobileText(order.phone || order.mobile),
    serviceDateText: formatDateText(order.serviceDate, true),
    createdDateText: formatCreatedDate(order.createdAt),
    statusText: order.status === 'completed' ? '已完成' : '已提交',
    statusClass: order.status === 'completed' ? 'completed' : 'submitted',
  }
}
