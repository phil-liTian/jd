const formatTime = date => {
  const year = date.getFullYear()
  const month = date.getMonth() + 1
  const day = date.getDate()
  const hour = date.getHours()
  const minute = date.getMinutes()
  const second = date.getSeconds()

  return [year, month, day].map(formatNumber).join('/') + ' ' + [hour, minute, second].map(formatNumber).join(':')
}


//时间格式化
//@date:日期 Date
//@format:yyMMddmmHHss String
var dateFormat = function (date, format) {
  if (!(date instanceof Date)) {
    date = date.replace(/-/g, '/').replace('T', ' ');
    date = new Date(date);
  }

  var o = {
    "y+": date.getYear() + 1, //year
    "M+": date.getMonth() + 1, //month
    "d+": date.getDate(), //day
    "H+": date.getHours(), //hour
    "m+": date.getMinutes(), //minute
    "s+": date.getSeconds(), //second
    "q+": Math.floor((date.getMonth() + 3) / 3), //quarter
    "S": date.getMilliseconds() //millisecond
  }
  if (/(y+)/.test(format)) format = format.replace(RegExp.$1, (date.getFullYear() + "").substr(4 - RegExp.$1.length));
  for (var k in o)
    if (new RegExp("(" + k + ")").test(format))
      format = format.replace(RegExp.$1, RegExp.$1.length == 1 ? o[k] :
        ("00" + o[k]).substr(("" + o[k]).length));
  return format;
}

var formatNumber = n => {
  n = n.toString()
  return n[1] ? n : '0' + n
}
var dateSlotFromat = function (date) {
  if (date.indexOf('-')) {
    date = date.replace('-', '/').replace('-', '/')
  }
  var str = '';
  var oldTime = new Date(date);
  var nowTime = new Date();
  var difMinute = (nowTime - oldTime) / 1000 / 60;
  if (difMinute <= 1) {//1分钟内，显示刚刚
    return '刚刚';
  }

  if (difMinute <= 60) {//一个小时以内显示具体多少分钟
    return Math.round(difMinute) + '分钟前';
  }
  var difHour = difMinute / 60;
  if (difHour <= 24) {//一天内显示多少小时
    return Math.round(difHour) + '小时前';
  }

  var difDay = difHour / 24;
  if (difDay <= 3) {//三天以内显示具体多少天
    return Math.round(difDay) + '天前';
  }

  //显示年月日时分
  return date.substring(0, 16);
}

//判断是前天、昨天、今天、明天、后天
var judgeDate = function (d) {
  //var dateStr = d.split("-");
  //var date = new Date(Date.UTC(dateStr[0], dateStr[1], dateStr[2]));
  let date = new Date(d + '+0800');
  let dateYear = date.getFullYear();
  let dateMonth = date.getMonth() + 1;
  let dateDay = date.getDate();
  let today = new Date();
  let todayYear = today.getFullYear();
  let todayMonth = today.getMonth() + 1;
  let todayDay = today.getDate();
  if (dateYear == todayYear && dateMonth == todayMonth) {
    if (dateDay == todayDay - 2) {
      return "前天"
    } else if (dateDay == todayDay - 1) {
      return "昨天"
    } else if (dateDay == todayDay) {
      return "今天"
    } else if (dateDay == todayDay + 1) {
      return "明天"
    } else if (dateDay == todayDay + 2) {
      return "后天"
    } else {
      return dateYear + "-" + dateMonth + "-" + dateDay
    }
  } else {
    return dateYear + "-" + dateMonth + "-" + dateDay
  }
}

//获取昨天、前天、明天、后天的日期。
//昨天的日期，num就是-1， 前天的就是-2，依次类推。str表示年月日间的分割方式。
var getDay = function (num, str) {
  var today = new Date();
  var nowTime = today.getTime();
  var ms = 24 * 3600 * 1000 * num;
  today.setTime(parseInt(nowTime + ms));
  var oYear = today.getFullYear();
  var oMoth = (today.getMonth() + 1).toString();
  if (oMoth.length <= 1) oMoth = '0' + oMoth;
  var oDay = today.getDate().toString();
  if (oDay.length <= 1) oDay = '0' + oDay;
  return oYear + str + oMoth + str + oDay;
}

//秒杀，获取时间段
var getTimePeriod = function (num) {
  let data = {};
  if (num == 0) {
    data.start = "00:00:00"
    data.end = "01:59:59"
    data.period = 0
  } else if (num == 2) {
    data.start = "02:00:00"
    data.end = "03:59:59"
    data.period = 2
  } else if (num == 4) {
    data.start = "04:00:00"
    data.end = "05:59:59"
    data.period = 4
  } else if (num == 6) {
    data.start = "06:00:00"
    data.end = "07:59:59"
    data.period = 6
  } else if (num == 8) {
    data.start = "08:00:00"
    data.end = "09:59:59"
    data.period = 8
  } else if (num == 10) {
    data.start = "10:00:00"
    data.end = "11:59:59"
    data.period = 10
  } else if (num == 12) {
    data.start = "12:00:00"
    data.end = "13:59:59"
    data.period = 12
  } else if (num == 14) {
    data.start = "14:00:00"
    data.end = "15:59:59"
    data.period = 14
  } else if (num == 16) {
    data.start = "16:00:00"
    data.end = "17:59:59"
    data.period = 16
  } else if (num == 18) {
    data.start = "18:00:00"
    data.end = "19:59:59"
    data.period = 18
  } else if (num == 20) {
    data.start = "20:00:00"
    data.end = "21:59:59"
    data.period = 20
  } else if (num == 22) {
    data.start = "22:00:00"
    data.end = "23:59:59"
    data.period = 22
  }
  return data
}

// 根据生日获取年龄（周岁）
var getAgeByBirthday = function (val) {
  let currentYear = new Date().getFullYear() //当前的年份
  let calculationYear = new Date(val).getFullYear() //计算的年份
  const wholeTime = currentYear + val.substring(4) //周岁时间
  const calculationAge = currentYear - calculationYear //按照年份计算的年龄
  //判断是否过了生日
  if (new Date().getTime() > new Date(wholeTime).getTime()) {
    return calculationAge
  } else {
    // return calculationAge - 1
    // 这里不按照国标，适应自身系统
    return calculationAge
  }
}

//这个js记录了正确的js
//功能为从nginx返回的js，尽可能正确，时间差异为毫米级
var timeDiff = 0;//以毫秒为单位

var setTimeDiff = function (_timeDiff) {
  if (_timeDiff > 1000 || _timeDiff < - 1000) {
    timeDiff = _timeDiff;
  }
}
var getServerTime = function () {
  var serverTime = new Date(new Date().setMilliseconds(new Date().getMilliseconds() + timeDiff));
  return serverTime;
}

module.exports = {
  formatTime: formatTime,
  dateFormat: dateFormat,
  formatNumber: formatNumber,
  judgeDate: judgeDate,
  getDay: getDay,
  getTimePeriod: getTimePeriod,
  dateSlotFromat,
  getAgeByBirthday,
  setTimeDiff,
  getServerTime

}