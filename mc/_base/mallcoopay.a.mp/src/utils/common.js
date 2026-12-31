function signFigures(num, rank) {
  rank = rank || 10
  if (!num) return 0
  const sign = num / Math.abs(num)
  const number = num * sign
  const temp = rank - 1 - Math.floor(Math.log10(number))
  let ans = 0.0
  if (temp > 0) {
    ans = parseFloat(number.toFixed(temp))
  } else if (temp < 0) {
    ans = Math.round(number / Math.pow(10, temp)) * temp
  } else {
    ans = Math.round(number)
  }
  return ans * sign
}

function priceToYuan(price, canUseInt = false) {
  if (canUseInt) {
    const value = parseFloat(price / 100.0)
    if (!value.toString().split('.')[1]?.length) {
      return value
    } else {
      return parseFloat(price / 100.0).toFixed(2)
    }
  } else {
    return parseFloat(price / 100.0).toFixed(2)
  }
}

// 时间格式化
// @date:日期 Date
// @format:yyMMddmmHHss String
function dateFormat(date, format) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, '/').replace('T', ' ')
    date = new Date(date)
  }

  const o = {
    'y+': date.getYear() + 1, // year
    'M+': date.getMonth() + 1, // month
    'd+': date.getDate(), // day
    'H+': date.getHours(), // hour
    'm+': date.getMinutes(), // minute
    's+': date.getSeconds(), // second
    'q+': Math.floor((date.getMonth() + 3) / 3), // quarter
    S: date.getMilliseconds(), // millisecond
  }
  if (/(y+)/.test(format)) {
    format = format.replace(RegExp.$1, `${date.getFullYear()}`.substr(4 - RegExp.$1.length))
  }
  for (const k in o) {
    if (new RegExp(`(${k})`).test(format)) {
      format = format.replace(RegExp.$1, RegExp.$1.length == 1 ? o[k] : `00${o[k]}`.substr(`${o[k]}`.length))
    }
  }
  return format
}

function getEnv() {
  const env = process.env.NODE_ENV == 'production' ? '' : '-t'
  return env
}

function isNum(num) {
  let reg = /^[1-9]+[0-9]*$/
  return reg.test(num)
}

function isNumByTwo(num) {
  let reg = /^(([1-9][0-9]*)|(([0]\.\d{1,2}|[1-9][0-9]*\.\d{1,2})))$/
  return reg.test(num)
}

// 区分中英文，中文占2，英文占1
function getLength(str) {
  if (str == null) return 0
  if (typeof str != 'string') {
    str += ''
  }
  return str.replace(/[^\x00-\xff]/g, '01').length
}

export default {
  signFigures,
  priceToYuan,
  dateFormat,
  getEnv,
  isNum,
  isNumByTwo,
  getLength,
}
