// 格式化日期
export function formatTime(date) {
  const year = date.getFullYear()
  let month = date.getMonth() + 1
  let day = date.getDate()
  let hour = date.getHours()
  let minute = date.getMinutes()
  let second = date.getSeconds()
  if (month < 10) {
    month = '0' + month
  }
  if (day < 10) {
    day = '0' + day
  }
  if (hour < 10) {
    hour = '0' + hour
  }
  if (minute < 10) {
    minute = '0' + minute
  }
  if (second < 10) {
    second = '0' + second
  }
  return {
    year: year,
    month: month,
    day: day,
    ymd: year + '-' + month + '-' + day,
    dateTime: year + '-' + month + '-' + day + ' ' + hour + ':' + minute,
    completeDate: year + '-' + month + '-' + day + ' ' + hour + ':' + minute + ':' + second,
  }
}
