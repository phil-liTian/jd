// components/mc-calendar/mc-calendar.js
const common = require('../../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    _hiddenCanlender: false,
    _currentIdx: 0,
    _rangeStart: '', // 范围开始日期 yyyy-MM-dd
    _rangeEnd: '',   // 范围结束日期 yyyy-MM-dd
    calendar: {
      year: '',
      month: '',
      monthName: '',
      weeks: ['日', '一', '二', '三', '四', '五', '六'],
      day: '',
      days: [],
      months: [],
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _stopPageScroll() {
      return
    },

    _sortUpDate(a, b) {
      return Date.parse(a) - Date.parse(b)
    },

    _initCalendar() {
      let date = new Date(),
        year = date.getFullYear(),
        month = date.getMonth() + 1,
        day = date.getDate()
      this._initData(`${year}-${month}-${day}`)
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

      let months = []
      let days = []
      if (this.data._currentIdx == 0) {
        months = [currentMonth, nextMonth, prevMonth]
        days = [currentMonthDays, nextMonthDays, prevMonthDays]
      } else if (this.data._currentIdx == 1) {
        months = [prevMonth, currentMonth, nextMonth]
        days = [prevMonthDays, currentMonthDays, nextMonthDays]
      } else if (this.data._currentIdx == 2) {
        months = [nextMonth, prevMonth, currentMonth]
        days = [nextMonthDays, prevMonthDays, currentMonthDays]
      }

      // 合并为一次 setData，避免多次渲染导致闪烁
      this.setData({
        'calendar.year': year,
        'calendar.month': month,
        'calendar.day': day,
        'calendar.monthName': this.getMonthName(month - 1),
        'calendar.months': months,
        'calendar.days': days,
      })
    },

    _setCalendarData(obj) {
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
        calendar[i] = this._formatDateObj(calendar[i], i % 7)
        if (i % 7 == 0) {
          days[parseInt(i / 7)] = new Array(7)
        }
        days[parseInt(i / 7)][i % 7] = calendar[i]
      }

      return days
    },

    _formatDateObj(obj, idx2) {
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
      obj.isRangeStart = false
      obj.isRangeCenter = false
      obj.isRangeEnd = false
      obj.isRangeSingle = false
      obj.isRowFirst = idx2 === 0 // 是否在行首（周日）
      obj.isRowLast = idx2 === 6  // 是否在行尾（周六）

      let curWeek = new Date(year, month - 1, day).getDay()
      if (curWeek == 0 || curWeek == 6) {
        obj.isWeekend = true
      }

      if (year == nowYear && month == nowMonth && day == nowDay) {
        obj.isToDay = true
      }

      // 格式化日期为 yyyy-MM-dd
      let fm = (v) => v < 10 ? '0' + v : v
      let c_date = `${year}-${fm(month)}-${fm(day)}`

      // 所有日期都可点击（不禁用）
      obj.isDisabled = false

      // 范围选择标记
      let rangeStart = this.data._rangeStart
      let rangeEnd = this.data._rangeEnd

      if (rangeStart) {
        // 统一转换为时间戳比较，避免格式不一致问题（"2026-7-1" vs "2026-07-01"）
        let startTs = new Date(rangeStart.replace(/-/g, '/')).getTime()
        let endTs = rangeEnd ? new Date(rangeEnd.replace(/-/g, '/')).getTime() : null
        let curTs = new Date(c_date.replace(/-/g, '/')).getTime()

        if (endTs) {
          // 有完整的范围
          if (curTs >= startTs && curTs <= endTs) {
            // 在范围内
            if (startTs === endTs) {
              // 起始和结束是同一天 -> 单个选中
              obj.isRangeSingle = true
            } else if (curTs === startTs) {
              obj.isRangeStart = true
              // 如果开始日期在行尾（周六），需要左右都有圆角
              if (obj.isRowLast) {
                obj.isRangeStartAtRowLast = true
              }
            } else if (curTs === endTs) {
              obj.isRangeEnd = true
              // 如果结束日期在行首（周日），需要左右都有圆角
              if (obj.isRowFirst) {
                obj.isRangeEndAtRowFirst = true
              }
            } else {
              obj.isRangeCenter = true
            }
          }
        } else {
          // 只有开始日期
          if (curTs === startTs) {
            obj.isRangeSingle = true // 显示为单个选中
          }
        }
      }

      return obj
    },

    _tapMask() {
      this.triggerEvent('cancel')
    },

    _removeAllSelect() {
      this.setData({
        _rangeStart: '',
        _rangeEnd: '',
      })
      this.triggerEvent('select', {
        startDate: '',
        endDate: '',
      })
    },

    showCalendar(startDate, endDate) {
      // 合并设置：一次性更新 _rangeStart/_rangeEnd 和日历数据，避免两次 setData 导致闪烁
      if (startDate || endDate) {
        this.setData({
          _rangeStart: startDate || '',
          _rangeEnd: endDate || '',
        })
      }
      this._initCalendar()
    },

    _tapDay(e) {
      let disabled = e.currentTarget.dataset.disabled,
        date = e.currentTarget.dataset.date

      if (disabled) return

      let rangeStart = this.data._rangeStart
      let rangeEnd = this.data._rangeEnd

      // 如果还没有开始日期，或者已经有一个完整范围，则重新开始
      if (!rangeStart || (rangeStart && rangeEnd)) {
        // 新选开始日期
        this.setData({
          _rangeStart: date,
          _rangeEnd: '',
        })
        // 重新渲染日历以显示开始日期的标记
        this._initCalendar()
        return
      }

      // 已有开始日期，选择结束日期
      if (rangeStart && !rangeEnd) {
        let startTs = new Date(rangeStart.replace(/-/g, '/')).getTime()
        let curTs = new Date(date.replace(/-/g, '/')).getTime()

        if (curTs < startTs) {
          // 选择的日期在开始之前，交换：新日期为开始，原开始为结束
          this.setData({
            _rangeStart: date,
            _rangeEnd: rangeStart,
          })
        } else {
          this.setData({
            _rangeEnd: date,
          })
        }

        // 重新渲染日历
        this._initCalendar()

        // 延迟关闭并触发事件
        let that = this
        setTimeout(() => {
          that.setData({
            _hiddenCanlender: false,
          })
          that.triggerEvent('select', {
            startDate: that.data._rangeStart,
            endDate: that.data._rangeEnd,
          })
        }, 300)
      }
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
      let date = this.data.calendar.months[this.data._currentIdx]
      this._initData(date)
    },

    _addYear() {
      let year = this.data.calendar.year + 1,
        month = this.data.calendar.month,
        day = this.data.calendar.day
      this._initData(`${year}-${month}-${day}`)
    },

    _addMonth() {
      this._switchSwiperIdx('right')
      let date = this.data.calendar.months[this.data._currentIdx]
      this._initData(date)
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