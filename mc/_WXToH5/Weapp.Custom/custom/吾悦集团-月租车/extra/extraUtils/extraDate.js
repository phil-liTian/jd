/*
 * @Author: Do not edit
 * @Date: 2022-02-17 16:01:15
 * @LastEditors: lqiao
 * @LastEditTime: 2022-02-17 16:42:20
 * @FilePath: \Weapp.Custom\custom\吾悦月租车\extra\extraUtils\extraDate.js
 * @Description: 定制时间处理
 */
const common = require('../../utils/common.js')
//获取昨天、前天、明天、后天的日期。
//昨天的日期，num就是-1， 前天的就是-2，依次类推。str表示年月日间的分割方式。
var getDay = function(num = '1', str = '-', date) {
  if (!date) date = new Date()
  else date = new Date(date.replace(/-/g, '/'))
  var nowTime = date.getTime()
  var ms = 24 * 3600 * 1000 * num
  date.setTime(parseInt(nowTime + ms))
  var oYear = date.getFullYear()
  var oMoth = (date.getMonth() + 1).toString()
  if (oMoth.length <= 1) oMoth = '0' + oMoth
  var oDay = date.getDate().toString()
  if (oDay.length <= 1) oDay = '0' + oDay
  return oYear + str + oMoth + str + oDay
}
/**
 * @description 添加月份，返回日期
 * @param {要增加月数} mouth
 * @param {日期间隔符} str
 * @param {日期} date
 * @returns
 */
function getMonth(mouth = '1', str = '-', date) {
  if (!date) date = new Date()
  else date = new Date(date.replace(/-/g, '/'))
  var y = date.getFullYear()
  var m = date.getMonth()
  var nextY = y
  var nextM = m
  var nextD = date.getDate()
  //如果当前月+增加的月>11 这里之所以用11是因为 js的月份从0开始
  if (m + mouth > 11) {
    nextY = y + 1
    nextM = parseInt(m + mouth) - 12
  } else {
    nextM = date.getMonth() + mouth
  }
  const newMouthDays = daysInMonth(nextY, nextM)
  const oldMouthDays = daysInMonth(y, m)
  // 如果nextD大于当月最大则取当月最大的那一天 || nextD等于续租月份最大天数，则按照新月份包月
  nextD = nextD > newMouthDays || nextD === oldMouthDays ? newMouthDays : nextD
  return common.dateFormat(new Date(nextY, nextM, nextD), 'yyyy-MM-dd')
}
/**
 * @description 获取当月最大天数
 * @param {年份} year
 * @param {月份} month
 * @returns
 */
function daysInMonth(year, month) {
  if (month === 1) {
    if (year % 4 === 0 && year % 100 !== 0) return 29
    else return 28
  } else if ((month <= 6 && month % 2 === 0) || (month > 6 && month % 2 === 1)) return 31
  else return 30
}
/**
 * @description 获取起止日期
 * @param {添加的月份} mouth
 * @param {是否为结束日期} end
 * @param currentDate
 * @param day 日期
 * @returns
 */
function addMonth(mouth, end = true, currentDate = Date.now(), day) {
  let date = new Date(currentDate)
  var y = date.getFullYear()
  var m = date.getMonth()
  var nextY = y
  var nextM = m
  //如果当前月+增加的月>11 这里之所以用11是因为 js的月份从0开始
  if (m + mouth > 11) {
    nextY = y + 1
    nextM = parseInt(m + mouth) - 12
  } else {
    nextM = date.getMonth() + mouth
  }
  var daysInNextMonth = end ? daysInMonth(nextY, nextM) : 1
  if (day) {
    day = Math.min(day, daysInMonth(nextY, nextM) + 1)
  }

  return common.dateFormat(new Date(nextY, nextM, day || daysInNextMonth), 'yyyy-MM-dd')
}
/**
 * @description 获取续费开始日期
 * @param {*} preDate
 * @returns
 */
function getRenewalDate(preDate) {
  if (preDate) return getDay(1, '-', preDate)
}
/**
 * @description 获取续费结束日期
 * @param {*} preDate
 * @param {*} mouth
 * @returns
 */
function getRenewalEndDate(preDate, mouth) {
  if (preDate) return getMonth(mouth, '-', preDate)
}
function getStartDate(type, preDate) {
  if (type === 2) {
    return getRenewalDate(preDate)
  } /* 当日生效 */
  if (type === 3) {
    return getDay(0, '-', preDate)
  }
  /* 次日生效 */
  if (type === 4) {
    return getDay(1, '-', preDate)
  }
  const month = type ? 1 : 0
  return addMonth(month, false)
}
function getEndDate(type, mouth, preDate) {
  if (type === 2) {
    return getRenewalEndDate(preDate, mouth)
  }
  /* 当日生效 */
  if (type === 3) {
    const startDate = getDay(0, '/', preDate)
    return getDay(-1, '-', addMonth(mouth, false, startDate, new Date(startDate).getDate())?.replace(/-/g, '/'))
  }
  /* 次日生效 */
  if (type === 4) {
    const startDate = getDay(1, '/', preDate)
    return getDay(-1, '-', addMonth(mouth, false, startDate, new Date(startDate).getDate())?.replace(/-/g, '/'))
  }
  const month = type ? mouth : mouth - 1
  return addMonth(month)
}
export function getMouthDate(type, mouth, preDate = '') {
  const startDate = getStartDate(type, preDate),
    endDate = getEndDate(type, mouth, preDate)
  return {
    startDate,
    endDate,
  }
}
