function defaulTime(now, d) {
  now.setDate(now.getDate() + d)
  return now
}
//计算n月后的日期
function diffMonth(n) {
  var dt = new Date()
  dt.setMonth(dt.getMonth() + Number(n))
  return dt
}

module.exports = {
  defaulTime: defaulTime,
  diffMonth: diffMonth,
}
