// 礼品券展示日期；只格式化绝对时间，保留“领券后生效”等后端规则文案。
function formatGiftDateTime(value) {
  if (typeof value !== 'string') return ''
  const match = value.trim().match(/^(\d{4})[-/.](\d{1,2})[-/.](\d{1,2})[ T](\d{1,2}):(\d{2})(?::\d{2}(?:\.\d+)?)?$/)
  if (!match) return ''
  const [, year, month, day, hour, minute] = match.map(Number)
  const date = new Date(year, month - 1, day, hour, minute)
  if (date.getFullYear() !== year || date.getMonth() !== month - 1 || date.getDate() !== day || hour > 23 || minute > 59) return ''
  // 沿用设计稿：零点为“上午0:00”，正午为“下午12:00”。
  return `${year}年${month}月${day}日${hour < 12 ? '上午' : '下午'}${hour > 12 ? hour - 12 : hour}:${String(minute).padStart(2, '0')}`
}

function formatGiftValidity(start, end, fallback = '', separator = ' – ') {
  let first = formatGiftDateTime(start)
  let last = formatGiftDateTime(end)
  if (!first || !last) {
    const stamp = '(\\d{4}[-/.]\\d{1,2}[-/.]\\d{1,2}[ T]\\d{1,2}:\\d{2}(?::\\d{2})?)'
    const range = typeof fallback === 'string' && fallback.trim().match(new RegExp(`^${stamp}\\s*[–—~-]\\s*${stamp}$`))
    if (range) {
      first = formatGiftDateTime(range[1])
      last = formatGiftDateTime(range[2])
    }
  }
  return first && last ? first + separator + last : fallback
}

module.exports = { formatGiftDateTime, formatGiftValidity }
