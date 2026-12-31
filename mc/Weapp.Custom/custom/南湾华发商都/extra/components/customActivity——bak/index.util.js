export function pickImage (item) {
  return (
    item.imageUrl ||
    item.PhotoDefault ||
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

export function formatDateRange (item) {
  if (item.dateRange) return item.dateRange
  const fmt = ts => {
    if (!ts) return ''
    let t = ts
    if (typeof ts === 'string') {
      const m = new RegExp('\\/Date\\((\\d+)\\/').exec(ts)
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
