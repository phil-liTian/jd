/*
 * @Author: phil
 * @Date: 2025-07-17 14:53:16
 */
export function numberValue(l) {
  if (lte(l, Number.MAX_SAFE_INTEGER)) {
    const longl = Long.fromValue(l)
    return longl.toNumber()
  } else {
    console.log(l, "is large than Number.MAX_SAFE_INTEGER, do nothing")
    return l
  }
}

export function timeFormat(date) {
  if (!date) return ""
  if (typeof date === "object") {
    date = numberValue(date)
  }
  let newtime
  let nowtime = new Date()
  // if (date.constructor !== Date) {
  //     date = new Date(date.replace(/\-/g, '/')) // 解决ios日期显示NAN问题
  //  }
  date = new Date(date)
  // 获取消息发送时间
  let Y = date.getFullYear()
  let M = date.getMonth() + 1 < 10 ? "0" + (date.getMonth() + 1) : date.getMonth() + 1
  let D = date.getDate() < 10 ? "0" + date.getDate() : date.getDate()
  let W = date.getDay()
  let H = date.getHours() < 10 ? "0" + date.getHours() : date.getHours()
  let Min = date.getMinutes() < 10 ? "0" + date.getMinutes() : date.getMinutes()
  // 获取当前时间
  let nowY = nowtime.getFullYear()
  let nowM = nowtime.getMonth() + 1 < 10 ? "0" + (nowtime.getMonth() + 1) : nowtime.getMonth() + 1
  let nowD = nowtime.getDate() < 10 ? "0" + nowtime.getDate() : nowtime.getDate()
  let isWeek = Math.abs(date - nowtime) < 7 * 24 * 3600 * 1000
  if (Y < nowY) {
    // 去年
    newtime = Y + "-" + M + "-" + D + " " + H + ":" + Min
  } else {
    if (Y === nowY && M === nowM && nowD - D <= 7) {
      // 昨天
      if (nowD - D === 1) {
        newtime = "昨天" + " " + H + ":" + Min
      } else if (nowD === D) {
        // 当天
        newtime = H + ":" + Min
      } else {
        W = W == 0 ? 7 : W
        // 一周内
        newtime = ["星期一", "星期二", "星期三", "星期四", "星期五", "星期六", "星期天"][W - 1] + " " + H + ":" + Min
      }
    } else {
      // 一年内
      newtime = M + "-" + D + " " + H + ":" + Min
    }
  }
  return newtime
}
