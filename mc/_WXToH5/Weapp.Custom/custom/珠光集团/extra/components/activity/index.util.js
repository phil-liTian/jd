/**
 * 图片字段取值工具函数
 * 兼容各接口返回的图片字段名
 */
export function pickImage (item) {
  return (
    item.imageUrl ||
    item.MainPic ||
    item.Picture ||
    (Array.isArray(item.Pictures) && item.Pictures[0]) ||
    item.Image ||
    item.MainPicture ||
    item.Photo ||
    item.PhotoSmall ||
    item.HeadImage ||
    ''
  )
}

/**
 * 格式化日期范围
 * 兼容 .NET 时间戳 /Date(xxx)/ 与 ISO 字符串
 */
export function formatDateRange (item) {
  if (item.dateRange) return item.dateRange
  const fmt = ts => {
    if (!ts) return ''
    let t = ts
    if (typeof ts === 'string') {
      const datePattern = '\\/Date\\((\\d+)\\)\\/'
      const m = new RegExp(datePattern).exec(ts)
      if (m) t = +m[1]
      else t = new Date(ts).getTime()
    }
    if (!t || isNaN(t)) return ''
    const d = new Date(t)
    const pad = n => (n < 10 ? `0${n}` : `${n}`)
    return `${d.getFullYear()}.${pad(d.getMonth() + 1)}.${pad(d.getDate())}`
  }
  const start = fmt(item.StartTime || item.startTime)
  const end = fmt(item.EndTime || item.endTime)
  return start && end ? `${start}-${end}` : start || end || ''
}