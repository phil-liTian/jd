// components/mc-canlender_xtd/mc-canlender_xtd.js
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
// IsShowBG 为 true 时当天可点击；缺失或 false 时禁用。
function selfDisabled(value) {
  return !(value === true || value === 1 || value === '1' || value === 'true')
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
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _removeAllSelect() {
      this.setData({
        _hiddenCanlender: true,
      })
      if (this.data._selectedDate === '') return
      this.setData({
        _selectedDate: '',
      })
      //this.triggerEvent('select', { date: '' })
    },
    _sortUpDate(a, b) {
      return Date.parse(a) - Date.parse(b)
    },
    _filterContinuousDate(arr) {
      if (arr.length == 0 || arr.length == 1) return []

      let result = [],
        current = [arr[0]]
      let times1 = new Date(arr[0].split('-').join('/'))

      for (let i = 1, len = arr.length; i < len; i++) {
        let times2 = new Date(arr[i].split('-').join('/'))
        if (times2 - times1 == 86400000) {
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
    async _initData(date) {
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
      if (this.data._currentIdx == 0) {
        this.setData({
          'calendar.months': [currentMonth, nextMonth, prevMonth],
        })
        days = [currentMonthDays, nextMonthDays, prevMonthDays]
      } else if (this.data._currentIdx == 1) {
        this.setData({
          'calendar.months': [prevMonth, currentMonth, nextMonth],
        })
        days = [prevMonthDays, currentMonthDays, nextMonthDays]
      } else if (this.data._currentIdx == 2) {
        this.setData({
          'calendar.months': [nextMonth, prevMonth, currentMonth],
        })
        days = [nextMonthDays, prevMonthDays, currentMonthDays]
      }

      let list = this.data.activityDateList
      var n, m, x, i
      if (list.length > 0) {
        for (n in days) {
          for (m in days[n]) {
            for (x in days[n][m]) {
              for (i in list) {
                let showDate = common.dateFormat(days[n][m][x].showDate, 'yyyy/MM/dd')
                if (showDate == list[i].date) {
                  days[n][m][x].hasActivity = true
                  days[n][m][x].isDisabled = selfDisabled(list[i].IsShowBG)
                  if (days[n][m][x].isDisabled) days[n][m][x].isSelected = false
                  break
                }
              }
            }
          }
        }
      }

      this.setData({
        'calendar.year': year,
        'calendar.month': month,
        'calendar.day': day,
        'calendar.monthName': this.getMonthName(month - 1),
        'calendar.days': days,
      })
    },
    _setCalendarData(obj) {
      let dayWeekStart = new Date(obj.year, obj.month - 1, 1).getDay()
      // 跨年月份换算：12 月的下月是次年 1 月，1 月的上月是上一年 12 月
      let prevYear = obj.month === 1 ? obj.year - 1 : obj.year
      let prevMonth = obj.month === 1 ? 12 : obj.month - 1
      let nextYear = obj.month === 12 ? obj.year + 1 : obj.year
      let nextMonth = obj.month === 12 ? 1 : obj.month + 1
      let lastMonthDays = []
      for (let i = dayWeekStart - 1; i >= 0; i--) {
        lastMonthDays.push({
          year: prevYear,
          month: prevMonth,
          day: new Date(obj.year, obj.month - 1, -i).getDate(),
          isPrevDay: true,
          showDate: prevYear + '/' + prevMonth + '/' + new Date(obj.year, obj.month - 1, -i).getDate(),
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
          year: nextYear,
          month: nextMonth,
          day: i,
          isNextDay: true,
          showDate: nextYear + '/' + nextMonth + '/' + i,
        })
      }

      let calendar = []
      calendar = calendar.concat(lastMonthDays, currentMonthDays, nextMonthDays)

      let days = []
      for (let i = 0, len = calendar.length; i < len; i++) {
        calendar[i] = this._formatDateObj(calendar[i])
        if (i % 7 == 0) {
          days[parseInt(i / 7)] = new Array(7)
        }
        days[parseInt(i / 7)][i % 7] = calendar[i]
      }

      return days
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
      obj.hasActivity = false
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
          obj.hasActivity = true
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
    getActivityCalendarSignList(categoryID, subCategoryID) {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        CategoryID: categoryID,
        SubCategoryID: subCategoryID,
      }
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetxgzdActivityCalendarSignList`, postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            let list = res.d
            for (var i = 0; i < list.length; i++) {
              let date = common.dateFormat(list[i].ShowDate, 'yyyy/MM/dd')
              list[i].date = date
            }
            self.setData({
              activityDateList: list,
            })
            self.initActiveDay()
          }
        },
      })
    },
    async initActiveDay() {
      let calendar = this.data.calendar
      let list = this.data.activityDateList
      var n, m, x, i
      if (list.length > 0) {
        for (n in calendar.days) {
          for (m in calendar.days[n]) {
            for (x in calendar.days[n][m]) {
              for (i in list) {
                let showDate = common.dateFormat(calendar.days[n][m][x].showDate, 'yyyy/MM/dd')
                if (showDate == list[i].date) {
                  calendar.days[n][m][x].hasActivity = true
                  calendar.days[n][m][x].isDisabled = selfDisabled(list[i].IsShowBG)
                  if (calendar.days[n][m][x].isDisabled) calendar.days[n][m][x].isSelected = false
                  break
                }
              }
            }
          }
        }

        this.setData({
          calendar: calendar,
        })
      }
    },
    _tapDay(e) {
      let disabled = e.currentTarget.dataset.disabled,
        date = e.currentTarget.dataset.date,
        cross = e.currentTarget.dataset.cross,
        isCrossMonth = cross === true || cross === 'true'

      if (disabled) return

      // 点击跨月日期：切换到该日期所属月份的日历，并强制选中该日期
      if (isCrossMonth) {
        let monthIdx = this._findMonthIdxByDate(date)
        if (monthIdx > -1) {
          this.setData({
            _currentIdx: monthIdx,
          })
          this.markSelectedDay(date, monthIdx, true)
          return
        }
      }

      this.markSelectedDay(date)
    },
    _findMonthIdxByDate(date) {
      let arr = date.split('-')
      let year = parseInt(arr[0])
      let month = parseInt(arr[1])

      for (let i = 0; i < this.data.calendar.months.length; i++) {
        let m = this.data.calendar.months[i].split('-')
        if (parseInt(m[0]) == year && parseInt(m[1]) == month) return i
      }
      return -1
    },
    _resetSelection() {
      let days = this.data.calendar.days
      for (let month of days) {
        for (let week of month) {
          for (let day of week) {
            day.isSelected = false
          }
        }
      }
      this.setData({
        _selectedDate: '',
        'calendar.days': days,
      })
    },
    _confirmSelection() {
      this.setData({
        _hiddenCanlender: true,
      })
      this.triggerEvent('select', { date: this.data._selectedDate })
    },
    _reduceYear() {
      if (this.data.calendar.year == 0) return
      let year = this.data.calendar.year - 1,
        month = this.data.calendar.month,
        day = this.data.calendar.day

      this._initData(`${year}-${month}-${day}`)
    },
    _reduceMonth() {
      this._switchSwiperIdx('left')
    },
    _addYear() {
      let year = this.data.calendar.year + 1,
        month = this.data.calendar.month,
        day = this.data.calendar.day
      this._initData(`${year}-${month}-${day}`)
    },
    _addMonth() {
      this._switchSwiperIdx('right')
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

      if (direction == 'left') {
        this.setData({
          _currentIdx: idx == 0 ? maxIdx : idx - 1,
        })
      } else if (direction == 'right') {
        this.setData({
          _currentIdx: idx == maxIdx ? 0 : idx + 1,
        })
      }
    },
    markSelectedDay(day, monthIdx, forceSelect) {
      if (day == '') return

      let targetIdx = monthIdx === undefined ? this.data._currentIdx : monthIdx
      let arr = this.data.calendar.days[targetIdx]
      for (let item of arr) {
        for (let item2 of item) {
          if (`${item2.year}-${item2.month}-${item2.day}` == day) {
            item2.isSelected = forceSelect ? true : !item2.isSelected
            day = item2.isSelected ? day : ''
          } else {
            item2.isSelected = false
          }
        }
      }
      this.setData({
        _selectedDate: day,
        'calendar.days': this.data.calendar.days,
      })
      return day
    },
    getSiblingsMonth(type, date) {
      let arr = date.split('-'),
        year = parseInt(arr[0]),
        month = parseInt(arr[1]),
        day = parseInt(arr[2])

      if (type == 'prev') {
        month = month - 1
        if (month == 0) {
          year -= 1
          month = 12
        }
      } else if (type == 'next') {
        month = month + 1
        if (month == 13) {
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
