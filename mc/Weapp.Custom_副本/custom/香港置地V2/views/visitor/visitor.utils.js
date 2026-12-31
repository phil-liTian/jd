const WEEK_TEXTS = ['日', '一', '二', '三', '四', '五', '六']

function pad (value) {
  return value < 10 ? `0${value}` : String(value)
}

export function formatDateValue (date) {
  return `${date.getFullYear()}-${pad(date.getMonth() + 1)}-${pad(date.getDate())}`
}

export function formatDateText (value) {
  if (!value) return ''
  const parts = value.split('-')
  return `${Number(parts[0])}年${Number(parts[1])}月${Number(parts[2])}日`
}

function formatDateTime (date) {
  return `${formatDateValue(date)} ${pad(date.getHours())}:${pad(date.getMinutes())}:${pad(date.getSeconds())}`
}

export function buildVisitTimeRange (visitDate, currentTime) {
  const now = currentTime instanceof Date ? currentTime : new Date(currentTime || Date.now())
  const start = new Date(`${visitDate}T00:00:00`)
  const end = new Date(`${visitDate}T23:59:59`)
  if (Number.isNaN(start.getTime()) || Number.isNaN(end.getTime())) {
    throw new Error('访问日期无效')
  }
  if (start <= now) start.setTime(now.getTime() + 5 * 60 * 1000)
  if (end <= start) throw new Error('今日访问时间已结束，请选择其他日期')
  return {
    visitStartTime: formatDateTime(start),
    visitEndTime: formatDateTime(end),
  }
}

export function buildCalendar (year, month, selectedDate) {
  const firstDay = new Date(year, month - 1, 1)
  const start = new Date(year, month - 1, 1 - firstDay.getDay())
  const todayValue = formatDateValue(new Date())
  const days = []
  for (let index = 0; index < 42; index += 1) {
    const date = new Date(start)
    date.setDate(start.getDate() + index)
    const value = formatDateValue(date)
    days.push({
      value,
      day: date.getDate(),
      currentMonth: date.getMonth() === month - 1,
      disabled: value < todayValue,
      selected: value === selectedDate,
      today: value === todayValue,
    })
  }
  return {
    title: `${year}年${month}月`,
    year,
    month,
    weeks: WEEK_TEXTS,
    days,
  }
}

export function shiftMonth (year, month, offset) {
  const date = new Date(year, month - 1 + offset, 1)
  return { year: date.getFullYear(), month: date.getMonth() + 1 }
}

export function validateVisitors (visitors) {
  const visitor = visitors[0] || {}
  const name = String(visitor.name || '').trim()
  const phone = String(visitor.phone || '').trim()
  if (!name) return '请输入访客姓名'
  if (name.length > 32) return '访客姓名不能超过32个字符'
  if (!/^\d{1,20}$/.test(phone)) return '请输入1至20位数字手机号码'
  return ''
}

function parseDateTimeParts (value) {
  const match = String(value || '').match(/^(\d{4})-(\d{1,2})-(\d{1,2})[T\s](\d{1,2}):(\d{1,2})/)
  if (!match) return null
  return {
    year: Number(match[1]),
    month: Number(match[2]),
    day: Number(match[3]),
    hour: pad(Number(match[4])),
    minute: pad(Number(match[5])),
  }
}

function formatVisitTimeRange (startValue, endValue, visitDate) {
  const start = parseDateTimeParts(startValue)
  const end = parseDateTimeParts(endValue)
  if (!start || !end) return formatDateText(visitDate)
  const startDate = `${start.year}年${start.month}月${start.day}日`
  const endDate = `${end.year}年${end.month}月${end.day}日`
  const startTime = `${start.hour}:${start.minute}`
  const endTime = `${end.hour}:${end.minute}`
  if (startDate === endDate) return `${startDate} ${startTime}-${endTime}`
  return `${startDate} ${startTime} - ${endDate} ${endTime}`
}

export function decorateInvitation (item) {
  const visitors = item.visitors || []
  const firstVisitor = visitors[0] || {}
  const status = item.status === 'entered' ? 'entered' : 'pending'
  return {
    ...item,
    visitorName: firstVisitor.name || '访客',
    visitorPhone: firstVisitor.phone ? `+86 ${firstVisitor.phone}` : '',
    dateText: formatVisitTimeRange(item.visitStartTime, item.visitEndTime, item.visitDate),
    status,
    statusText: status === 'entered' ? '已入场' : '未入场',
  }
}
