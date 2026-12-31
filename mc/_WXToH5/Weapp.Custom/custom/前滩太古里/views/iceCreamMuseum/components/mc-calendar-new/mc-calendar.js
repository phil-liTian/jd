// components/mc-canlender_xtd/mc-canlender_xtd.js
const common = require('../../../../utils/common.js')
import { getRect } from '../../../../extra/extraUtils/extraUtils'
import { salesCountByDayRange } from '../../../../extra/apis/iceCreamMuseum/index'
import { getActivityCalendarSignList } from '../../../../extra/apis/active'
const lunarCalendar = require('./calendar')
import moment from '../moment.min'
moment.suppressDeprecationWarnings = true
function getDateList(start, end, list = []) {
  const next = moment(start)
    .add(1, 'day')
    .format('YYYY/MM/DD')
  if (next <= end) {
    list.push({
      IsShowBG: true,
      IsSignIn: false,
      ShowDate: next,
    })
    return getDateList(next, end, list)
  }
  return list
}

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //可点击的日期
    activeDays: {
      type: Array,
      value: [],
      observer: function(val) {
        this.setData({
          _selectedDate: '',
          _activeDays: val.sort(this._sortUpDate),
        })
      },
    },
    initActiveDays: {
      type: Boolean,
      value: false,
      observer: function(val) {
        this.setData({
          _getActiveDays: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    today2Top: 0, // 展开状态
    _hiddenCanlender: true,
    _activeDays: [],
    _continuousDays: [],
    _currentIdx: 0,
    _selectedDate: '',
    calendar: {
      year: '',
      month: '',
      monthName: '',
      weeks: ['日', '一', '二', '三', '四', '五', '六'],
      day: '',
      days: [],
      months: [],
    },
    _getActiveDays: false,
    activityDateList: [],
    showMore: false,
    showBrand: false,
  },

  /**
   * 组件的方法列表
   */
  attached() {
    // const dates = new Date()
    // const curDate = common.dateFormat(dates, 'd')
    // if (curDate < 15) {
    //   this.setData({
    //     showMore: false,
    //   })
    // } else {
    //   this.setData({
    //     showMore: true,
    //   })
    // }
  },
  methods: {
    brandLast() {
      this.setData({
        showMore: !this.data.showMore,
      })
    },
    _removeAllSelect() {
      this.setData({
        _hiddenCanlender: true,
      })
      if (this.data._selectedDate === '') return
      this.setData({
        _selectedDate: '',
      })
      this.triggerEvent('select', { date: '' })
    },
    _sortUpDate(a, b) {
      return Date.parse(a) - Date.parse(b)
    },
    _filterContinuousDate(arr) {
      if (arr.length === 0 || arr.length === 1) return []

      let result = [],
        current = [arr[0]]
      let times1 = new Date(arr[0].split('-').join('/'))

      for (let i = 1, len = arr.length; i < len; i++) {
        let times2 = new Date(arr[i].split('-').join('/'))
        if (times2 - times1 === 86400000) {
          current.push(arr[i])
        } else {
          result.push([].concat(current))
          current = []
          current.push(arr[i])
        }
        if (i == len - 1) {
          result.push([].concat(current))
        }
        times1 = times2
      }

      return result
    },
    _stopPageScroll() {
      return
    },
    _initCalendar() {
      this.setData({
        _continuousDays: this._filterContinuousDate(this.data._activeDays),
      })

      if (this.data._selectedDate) {
        this._initData(this.data._selectedDate)
      } else {
        let date = new Date(),
          year = date.getFullYear(),
          month = date.getMonth() + 1,
          day = date.getDate()
        this._initData(`${year}-${month}-${day}`)
      }
    },
    _initData(date) {
      let arr = date.split('-'),
        year = parseInt(arr[0]),
        month = parseInt(arr[1]),
        day = parseInt(arr[2])

      let currentMonth = date
      let prevMonth = this.getSiblingsMonth('prev', date)
      let nextMonth = this.getSiblingsMonth('next', date)

      let prev = prevMonth.split('-')
      let next = nextMonth.split('-')
      let prevMonthDays = this._setCalendarData({
        year: parseInt(prev[0]),
        month: parseInt(prev[1]),
      })

      let currentMonthDays = this._setCalendarData({
        year: year,
        month: month,
      })

      let nextMonthDays = this._setCalendarData({
        year: parseInt(next[0]),
        month: parseInt(next[1]),
      })

      let days = []
      if (+this.data._currentIdx === 0) {
        this.setData({
          'calendar.months': [currentMonth, nextMonth, prevMonth],
        })
        days = [currentMonthDays, nextMonthDays, prevMonthDays]
      } else if (+this.data._currentIdx === 1) {
        this.setData({
          'calendar.months': [prevMonth, currentMonth, nextMonth],
        })
        days = [prevMonthDays, currentMonthDays, nextMonthDays]
      } else if (+this.data._currentIdx === 2) {
        this.setData({
          'calendar.months': [nextMonth, prevMonth, currentMonth],
        })
        days = [nextMonthDays, prevMonthDays, currentMonthDays]
      }

      let list = this.data.activityDateList

      for (var n in days) {
        for (var m in days[n]) {
          for (var x in days[n][m]) {
            let showDate = common.dateFormat(days[n][m][x].showDate, 'yyyy/MM/dd')
            const item = list.find(n => showDate === n.date)
            if (item) {
              days[n][m][x].IsSignIn = item.IsSignIn
              days[n][m][x].bgClass = item.bgClass
              days[n][m][x].saleClass = item.saleClass
              days[n][m][x].IsStop = item.IsStop
              days[n][m][x].isGrey = item.isGrey
            } else {
              days[n][m][x].isGrey = true
            }
          }
        }
      }
      this.setData(
        {
          'calendar.year': year,
          'calendar.month': month,
          'calendar.day': day,
          'calendar.monthName': this.getMonthName(month - 1),
          'calendar.days': days,
        },
        () => {
          Promise.all([getRect(this, '.calendar-months'), getRect(this, '.calendar-day-today')]).then(res => {
            const [content, today] = res
            this.setData({
              today2Top: today?.bottom - content?.top,
            })
          })
        },
      )
    },
    _setCalendarData(obj) {
      let gregorianFestivals = {
        '0101': '元旦',
        '0214': '情人节',
        '0308': '妇女节',
        '0312': '植树节',
        '0401': '愚人节',
        '0501': '劳动节',
        '0512': '护士节',
        '0601': '儿童节',
        '0701': '建党节',
        '0801': '建军节',
        '0910': '教师节',
        '1001': '国庆节',
        '1101': '万圣节',
        '1224': '平安夜',
        '1225': '圣诞节',
      }
      let lunarFestivals = {
        腊月三十: '除夕',
        正月初一: '春节',
        正月十五: '元宵节',
        五月初五: '端午节',
        七月初七: '七夕节',
        八月十五: '中秋节',
        九月初九: '重阳节',
      }
      let dayWeekStart = new Date(obj.year, obj.month - 1, 1).getDay()
      let lastMonthDays = []
      for (let i = dayWeekStart - 1; i >= 0; i--) {
        lastMonthDays.push({
          year: obj.year,
          month: obj.month - 1,
          day: new Date(obj.year, obj.month - 1, -i).getDate(),
          isPrevDay: true,
          showDate: obj.year + '/' + (obj.month - 1) + '/' + new Date(obj.year, obj.month - 1, -i).getDate(),
        })
      }

      let currentMonthDays = []
      let totalDays = new Date(obj.year, obj.month, 0).getDate()

      for (let i = 1; i <= totalDays; i++) {
        currentMonthDays.push({
          year: obj.year,
          month: obj.month,
          day: i,
          showDate: obj.year + '/' + obj.month + '/' + i,
        })
      }

      let nextMonthDays = []
      var nextDisplayDay = 6 * 7 - currentMonthDays.length - lastMonthDays.length
      for (let i = 1; i <= nextDisplayDay; i++) {
        nextMonthDays.push({
          year: obj.year,
          month: obj.month + 1,
          day: i,
          isNextDay: true,
          showDate: obj.year + '/' + (obj.month + 1) + '/' + i,
        })
      }

      let calendar = []
      calendar = calendar.concat(lastMonthDays, currentMonthDays, nextMonthDays)

      let days = []
      for (let i = 0, len = calendar.length; i < len; i++) {
        calendar[i] = this._formatDateObj(calendar[i])
        //添加 阳历假日
        let festvalM = calendar[i].month < 10 ? '0' + calendar[i].month : calendar[i].month
        let festvalD = calendar[i].day < 10 ? '0' + calendar[i].day : calendar[i].day
        let fesDate = `${festvalM}${festvalD}`
        calendar[i].fesDate = fesDate
        //周 节假日 父亲节等
        calendar[i].weekfesName = this.judgeFestival(calendar[i].year, calendar[i].month, calendar[i].day)
        //24节气
        calendar[i].fesTermsName = this.judgesolarTerms(calendar[i].year, calendar[i].month, calendar[i].day)

        //阳历假日
        for (let j in gregorianFestivals) {
          if (j == calendar[i].fesDate) {
            calendar[i].fesName = gregorianFestivals[j]
          }
        }
        //农历假日
        const lunarM = lunarCalendar.calendar.solar2lunar(calendar[i].year, calendar[i].month, calendar[i].day).IMonthCn
        const lunarD = lunarCalendar.calendar.solar2lunar(calendar[i].year, calendar[i].month, calendar[i].day).IDayCn
        calendar[i].lunarDate = `${lunarM}${lunarD}`
        for (let j in lunarFestivals) {
          if (j == calendar[i].lunarDate) {
            calendar[i].lunarFesName = lunarFestivals[j]
          }
        }

        if (i % 7 == 0) {
          days[parseInt(i / 7)] = new Array(7)
        }
        days[parseInt(i / 7)][i % 7] = calendar[i]
      }

      return days
    },

    judgeFestival(y, m, d) {
      let wFtv = new Array(
        '0420 复活节', //在每年春分月圆之后第一个星期日 耶穌受難節是復活節前一个星期五
        '0520 母亲节', //每年5月的第二个星期日
        '0950 世界心脏日', //最后一个星期日
        '0630 父亲节', //每年公历6月的第三个星期日
        '1144 感恩节', //11月的第四个星期四庆祝感恩节
      )
      for (let i in wFtv) {
        if (wFtv[i].match(/^(\d{2})(\d)(\d)([\s\*])(.+)$/))
          if (Number(RegExp.$1) == m) {
            let firstWeek = new Date(y + '/' + m + '/' + '01').getDay()
            var tmp1 = Number(RegExp.$2)
            var tmp2 = Number(RegExp.$3)
            if (tmp1 < 5) {
              let day = (firstWeek > tmp2 ? 7 : 0) + 7 * (tmp1 - 1) + tmp2 - firstWeek + 1
              if (d == day) {
                return RegExp.$5
              }
            } else {
              tmp1 -= 5
              let nowMonthTime = new Date(y + '/' + m + '/' + '01').getTime()
              let nextMonthTime = new Date(y + '/' + (m + 1) + '/' + '01').getTime()
              let countDays = (nextMonthTime - nowMonthTime) / 24 / 60 / 60 / 1000
              var tmp3 = (firstWeek + countDays - 1) % 7 //当月最后一天星期几
              let day = countDays - tmp3 - 7 * tmp1 + tmp2 - (tmp2 > tmp3 ? 7 : 0)
              if (d == day) {
                return RegExp.$5
              }
            }
          }
      }
    },
    //24节气
    judgesolarTerms(y, m, d) {
      var solarTerm = new Array(
        '小寒',
        '大寒',
        '立春',
        '雨水',
        '惊蛰',
        '春分',
        '清明',
        '谷雨',
        '立夏',
        '小满',
        '芒种',
        '夏至',
        '小暑',
        '大暑',
        '立秋',
        '处暑',
        '白露',
        '秋分',
        '寒露',
        '霜降',
        '立冬',
        '小雪',
        '大雪',
        '冬至',
      )
      var sTermInfo = new Array(
        0,
        21208,
        42467,
        63836,
        85337,
        107014,
        128867,
        150921,
        173149,
        195551,
        218072,
        240693,
        263343,
        285989,
        308563,
        331033,
        353350,
        375494,
        397447,
        419210,
        440795,
        462224,
        483532,
        504758,
      )
      var mon = m - 1
      var solarTerms = ''
      // while (solarTerms == "") {
      var sotmp1 = new Date(31556925974.7 * (y - 1900) + sTermInfo[mon * 2 + 1] * 60000 + Date.UTC(1900, 0, 6, 2, 5))
      var sotmp2 = sotmp1.getUTCDate() //根据世界时返回一个月 (UTC) 中的某一天
      if (sotmp2 == d) {
        solarTerms = solarTerm[mon * 2 + 1]
        return solarTerms
      }
      sotmp1 = new Date(31556925974.7 * (y - 1900) + sTermInfo[mon * 2] * 60000 + Date.UTC(1900, 0, 6, 2, 5))
      sotmp2 = sotmp1.getUTCDate()
      if (sotmp2 == d) {
        solarTerms = solarTerm[mon * 2]
        return solarTerms
      }
    },
    _formatDateObj(obj) {
      let year = obj.year,
        month = obj.month,
        day = obj.day

      let d = new Date(),
        nowYear = d.getFullYear(),
        nowMonth = d.getMonth() + 1,
        nowDay = d.getDate()

      obj.isDisabled = true
      obj.isWeekend = false
      obj.isToDay = false
      obj.isSelected = false
      obj.isStart = false
      obj.isCenter = false
      obj.isEnd = false

      let curWeek = new Date(year, month - 1, day).getDay()
      if (curWeek == 0 || curWeek == 6) {
        obj.isWeekend = true
      }

      if (year == nowYear && month == nowMonth && day == nowDay) {
        obj.isToDay = true
      }

      if (`${year}-${month}-${day}` == this.data._selectedDate) {
        obj.isSelected = true
      }

      let c_date = `${year}-${month < 10 ? '0' + month : month}-${day < 10 ? '0' + day : day}`

      for (let item of this.data._activeDays) {
        if (item == c_date) {
          obj.isDisabled = false
        }
      }

      for (let item of this.data._continuousDays) {
        if (item.includes(c_date)) {
          let i = item.indexOf(c_date)
          let len = item.length

          if (i == 0 && len > 1) {
            obj.isStart = true
          }

          if (i == len - 1 && len > 1) {
            obj.isEnd = true
          }

          if (i > 0 && i < len - 1) {
            obj.isCenter = true
          }
        }
      }
      return obj
    },
    _tapMask() {
      this.setData({
        _hiddenCanlender: true,
      })
      this.triggerEvent('cancel')
    },
    showCalendar(categoryID, subCategoryID) {
      this.setData({
        _hiddenCanlender: false,
        activityDateList: [],
      })
      this._initCalendar()
      if (this.data._getActiveDays) {
        this.getActivityCalendarSignList(categoryID, subCategoryID)
      }
    },
    //获取当前年月日的时间戳
    _getLongTime() {
      let curdate = new Date()
      let year = curdate.getFullYear()
      let month = curdate.getMonth() + 1
      let dayOne = curdate.getDate()
      let curDateOne = `${year}/${month}/${dayOne}`
      let timeLg = new Date(curDateOne).getTime()

      return timeLg
    },

    getActivityCalendarSignList(categoryID, subCategoryID) {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        CategoryID: categoryID,
        SubCategoryID: subCategoryID,
        IsShowSession: true,
      }
      Promise.all([
        salesCountByDayRange({
          startDay: moment().format('YYYY-MM-DD'),
          endDay: moment()
            .add('2', 'month')
            .endOf('month')
            .format('YYYY-MM-DD'),
        }),
        getActivityCalendarSignList(postData),
      ]).then(([activeCountObjRes, res]) => {
        const activeCountObj = activeCountObjRes?.d || {}
        const activeCountList = Object.keys(activeCountObj)?.map(key => ({ date: key?.replace(/-/g, '/'), count: activeCountObj[key] }))
        let curDat = self._getLongTime() //当天日期  年月日
        // eslint-disable-next-line eqeqeq
        if (res?.d) {
          let list = res.d
          const lastItem = list[list.length - 1]
          const nextLastDate = moment(lastItem.ShowDate).add(1, 'day')
          const nextNextMonthList = getDateList(moment(lastItem.ShowDate).format('YYYY/MM/DD'), nextLastDate.endOf('month').format('YYYY/MM/DD'))
          list = list.concat(nextNextMonthList)
          for (var i = 0; i < list.length; i++) {
            let date = common.dateFormat(list[i].ShowDate, 'yyyy/MM/dd')
            let fesMonth = common.dateFormat(list[i].ShowDate, 'MM')
            let fesDay = common.dateFormat(list[i].ShowDate, 'dd')
            list[i].fesDate = `${fesMonth}${fesDay}`
            list[i].date = date
            const itemDateTime = new Date(date).getTime()
            const noShowDateTime = new Date('2022/07/30 23:59:59').getTime()
            list[i].datetime = itemDateTime
            const item = list[i] || {}
            item.IsHasSession = activeCountList?.some(n => n.date === item.date && n.count > 0)
            item.IsStop = !activeCountList?.some(n => n.date === item.date)
            item.IsHasSession = item.isStop ? false : activeCountList?.some(n => n.date === item.date && n.count > 0)
            //在活动期间内
            if (itemDateTime < noShowDateTime) {
              item.isGrey = true
            } else if (!item.IsHasSession && curDat <= itemDateTime) {
              item.saleClass = 'stopSale'
              item.isGrey = true
            } else if (curDat === itemDateTime) {
              //在售
              item.isGrey = false
              list[i].saleClass = 'onSale'
            } else if (curDat < itemDateTime) {
              item.isGrey = false
              //预售
              list[i].saleClass = 'readySale'
            } else {
              item.isGrey = true
            }
            if (i == 0) {
              if (list[i + 1].IsShowBG) {
                list[i].bgClass = 'calendar-day-start'
              } else {
                list[i].bgClass = 'calendar-day-only'
              }
            } else {
              if (list[i - 1].IsShowBG) {
                list[i].bgClass = 'calendar-day-middle'
                if (i < list.length - 1) {
                  if (!list[i + 1].IsShowBG) {
                    list[i].bgClass = 'calendar-day-end'
                  }
                } else {
                  list[i].bgClass = 'calendar-day-end'
                }
              } else {
                list[i].bgClass = 'calendar-day-start'
                if (i < list.length - 1) {
                  if (!list[i + 1].IsShowBG) {
                    list[i].bgClass = 'calendar-day-only'
                  }
                } else {
                  list[i].bgClass = 'calendar-day-only'
                }
              }
            }
          }
          self.setData({
            activityDateList: list,
          })
          self.initActiveDay()
        }
      })
    },
    initActiveDay() {
      let calendar = this.data.calendar
      let list = this.data.activityDateList
      const { days } = calendar
      for (var n in days) {
        for (var m in days[n]) {
          for (var x in days[n][m]) {
            let showDate = common.dateFormat(days[n][m][x].showDate, 'yyyy/MM/dd')
            const item = list.find(n => showDate === n.date)
            if (item) {
              days[n][m][x].IsSignIn = item.IsSignIn
              days[n][m][x].bgClass = item.bgClass
              days[n][m][x].saleClass = item.saleClass
              days[n][m][x].IsStop = item.IsStop
              days[n][m][x].isGrey = item.isGrey
            } else {
              days[n][m][x].isGrey = true
            }
          }
        }
      }
      this.setData({
        calendar: calendar,
      })
    },
    _tapDay(e) {
      let disabled = e.currentTarget.dataset.disabled,
        date = e.currentTarget.dataset.date,
        selected = e.currentTarget.dataset.selected

      // if (disabled) return

      this.markSelectedDay(date)
      this.setData({
        _hiddenCanlender: true,
      })
      this.triggerEvent('select', { date: date, selected: selected })
    },
    _reduceYear() {
      if (this.data.calendar.year == 0) return
      let year = this.data.calendar.year - 1,
        month = this.data.calendar.month,
        day = this.data.calendar.day

      this._switchSwiperIdx('left')
      this._initData(`${year}-${month}-${day}`)
    },
    _reduceMonth() {
      let year = this.data.calendar.year,
        month = this.data.calendar.month,
        day = this.data.calendar.day,
        prev = this.getSiblingsMonth('prev', `${year}-${month}-${day}`)

      this._switchSwiperIdx('left')
      this._initData(prev)
    },
    _addYear() {
      let year = this.data.calendar.year + 1,
        month = this.data.calendar.month,
        day = this.data.calendar.day

      this._switchSwiperIdx('right')
      this._initData(`${year}-${month}-${day}`)
    },
    _addMonth() {
      let year = this.data.calendar.year,
        month = this.data.calendar.month,
        day = this.data.calendar.day,
        next = this.getSiblingsMonth('next', `${year}-${month}-${day}`)
      this._switchSwiperIdx('right')
      this._initData(next)
    },
    _calendarSwiperChange(e) {
      this.setData({
        _currentIdx: e.detail.current,
      })
      let date = this.data.calendar.months[this.data._currentIdx]
      this._initData(date)
    },
    _switchSwiperIdx(direction) {
      let idx = this.data._currentIdx
      let maxIdx = this.data.calendar.days.length - 1

      if (direction === 'left') {
        this.setData({
          _currentIdx: +idx === 0 ? maxIdx : idx - 1,
        })
      } else if (direction === 'right') {
        this.setData({
          _currentIdx: +idx === +maxIdx ? 0 : idx + 1,
        })
      }
    },
    markSelectedDay(day) {
      if (day === '') return
      let isFound = false

      let arr = this.data.calendar.days[this.data._currentIdx]
      for (let item of arr) {
        for (let item2 of item) {
          if (`${item2.year}-${item2.month}-${item2.day}` === day) {
            if (item2.isSelected) {
              item2.isSelected = false
            } else {
              item2.isSelected = true
            }

            isFound = true
          } else {
            item2.isSelected = false
          }
        }
      }

      if (!isFound) return

      this.setData({
        _selectedDate: day,
        'calendar.days': this.data.calendar.days,
      })
    },
    getSiblingsMonth(type, date) {
      let arr = date.split('-'),
        year = parseInt(arr[0]),
        month = parseInt(arr[1]),
        day = parseInt(arr[2])

      if (type === 'prev') {
        month = month - 1
        if (+month === 0) {
          year -= 1
          month = 12
        }
      } else if (type === 'next') {
        month = month + 1
        if (+month === 13) {
          year += 1
          month = 1
        }
      }

      let days = new Date(year, month, 0).getDate()
      if (day > days) day = days

      return `${year}-${month}-${day}`
    },
    getMonthName(month) {
      let monthName = ['一月', '二月', '三月', '四月', '五月', '六月', '七月', '八月', '九月', '十月', '十一月', '十二月']
      return monthName[month]
    },
  },
})
