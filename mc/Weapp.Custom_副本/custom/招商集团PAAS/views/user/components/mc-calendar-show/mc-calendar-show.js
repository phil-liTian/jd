Component({
  /**
   * 组件的属性列表
   */
  properties: {
    //可点击的日期
    activeDays: {
      type: Array,
      value: [],
      observer: function (val) {
        this.setData({
          _selectedDate: '',
          _activeDays: val.sort(this._sortUpDate),
        })
      },
    },
    isSignin: {
      type: Boolean,
      value: false,
      observer: function (val) {
        this.setData({
          _isSignin: val,
        })
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isSignin: false, //今天是否签到
    _hiddenCanlender: true,
    _activeDays: [],
    _continuousDays: [],
    _currentIdx: 0,
    _selectedDate: '',
    calendar: {
      year: '',
      month: '',
      monthName: '',
      weeks: ['周日', '周一', '周二', '周三', '周四', '周五', '周六'],
      day: '',
      days: [],
      months: [],
    },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    _removeAllSelect () {
      this.setData({
        _hiddenCanlender: true,
      })
      if (this.data._selectedDate === '') return
      this.setData({
        _selectedDate: '',
      })
      this.triggerEvent('select', { date: '' })
    },
    _sortUpDate (a, b) {
      return Date.parse(a) - Date.parse(b)
    },
    _filterContinuousDate (arr) {
      if (arr.length == 0) return []
      if (arr.length == 1) return [[arr[0]]]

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
    // 格式化日期为 YYYY-MM-DD（补零），用于统一比较
    // 注意：入参可能是数字(5)、也可能是已补零字符串('05')，必须先转数字再判断，
    // 否则 '05' < 10 时会再次拼接成 '005' 导致比较失败
    _padDate (year, month, day) {
      let y = parseInt(year, 10)
      let mNum = parseInt(month, 10)
      let dNum = parseInt(day, 10)
      let m = mNum < 10 ? `0${mNum}` : `${mNum}`
      let d = dNum < 10 ? `0${dNum}` : `${dNum}`
      return `${y}-${m}-${d}`
    },
    // 获取标准化的 activeDays（补零格式）
    _getNormalizedActiveDays () {
      let result = []
      for (let item of this.data._activeDays) {
        let arr = item.split('-')
        let y = parseInt(arr[0])
        let m = parseInt(arr[1])
        let d = parseInt(arr[2])
        result.push(this._padDate(y, m, d))
      }
      return result
    },
    // 计算到今天为止的连续签到日期集合
    _getContinuousToTodayDays () {
      let signedDays = this._getNormalizedActiveDays()
      if (signedDays.length === 0) return []

      let today = new Date()
      let todayStr = this._padDate(
        today.getFullYear(),
        today.getMonth() + 1,
        today.getDate()
      )

      // 今天必须已签到，才存在"到今天为止的连续签到"
      if (signedDays.indexOf(todayStr) === -1) return []

      // 从今天往前回溯，每天必须已签到
      let continuous = [todayStr]
      let cursor = new Date(
        today.getFullYear(),
        today.getMonth(),
        today.getDate()
      )
      while (true) {
        cursor.setDate(cursor.getDate() - 1)
        let prevStr = this._padDate(
          cursor.getFullYear(),
          cursor.getMonth() + 1,
          cursor.getDate()
        )
        if (signedDays.indexOf(prevStr) !== -1) {
          continuous.unshift(prevStr)
        } else {
          break
        }
      }
      return continuous
    },
    _stopPageScroll () {
      return
    },
    _initCalendar () {
      this.setData({
        _continuousDays: this._getContinuousToTodayDays(),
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
    _initData (date) {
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

      // 取当前显示月份(三个 swiper-item 中处于 _currentIdx 的那个)的行数
      // 每行高度 = day(80rpx) + margin-bottom(34rpx) = 114rpx
      // 额外加 12rpx 缓冲，避免最后一行底部贴边
      let currentRows = (days[this.data._currentIdx] || []).length || 5
      let monthsHeight = currentRows * 114 + 12

      // 今天对应的星期索引(0=周日, 1=周一, ..., 6=周六)，用于顶部周名行高亮
      let todayWeekIdx = new Date().getDay()

      this.setData({
        'calendar.year': year,
        'calendar.month': month,
        'calendar.day': day,
        'calendar.monthName': this.getMonthName(month - 1),
        'calendar.days': days,
        'calendar.monthsHeight': monthsHeight,
        'calendar.todayWeekIdx': todayWeekIdx,
      })
    },
    _setCalendarData (obj) {
      let dayWeekStart = new Date(obj.year, obj.month - 1, 1).getDay()
      let lastMonthDays = []
      for (let i = dayWeekStart - 1; i >= 0; i--) {
        const day = new Date(obj.year, obj.month - 1, -i).getDate()
        let month = obj.month - 1
        lastMonthDays.push({
          year: obj.year,
          month: month < 10 ? `0${month}` : month,
          day: +day < 10 ? `0${day}` : day,
          isPrevDay: true,
        })
      }

      let currentMonthDays = []
      let totalDays = new Date(obj.year, obj.month, 0).getDate()

      for (let i = 1; i <= totalDays; i++) {
        let month = obj.month
        currentMonthDays.push({
          year: obj.year,
          month: month < 10 ? `0${month}` : month,
          day: i < 10 ? `0${i}` : i,
        })
      }

      // 根据上月填充 + 本月天数，动态计算需要多少行(4/5/6)
      // 总格子数向上取整为 7 的倍数，避免写死 6 行造成下月多余一整行空白
      let usedCells = lastMonthDays.length + currentMonthDays.length
      let totalRows = Math.ceil(usedCells / 7)
      let nextDisplayDay = totalRows * 7 - usedCells

      let nextMonthDays = []
      for (let i = 1; i <= nextDisplayDay; i++) {
        let month = obj.month + 1
        nextMonthDays.push({
          year: obj.year,
          month: month < 10 ? `0${month}` : month,
          day: i < 10 ? `0${i}` : i,
          isNextDay: true,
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
    _formatDateObj (obj) {
      let year = obj.year,
        month = obj.month,
        day = obj.day

      let d = new Date(),
        nowYear = d.getFullYear(),
        nowMonth = d.getMonth() + 1,
        nowDay = d.getDate()

      // 重置所有状态
      obj.isWeekend = false
      obj.isToday = false
      obj.isPast = false
      obj.isFuture = false
      obj.isSigned = false
      obj.isContinuous = false
      // obj.isStart = false
      // obj.isCenter = false
      // obj.isEnd = false
      // 兼容旧字段
      // obj.isDisabled = true
      // obj.isToDay = false
      // obj.isSelected = false

      let curWeek = new Date(year, month - 1, day).getDay()
      if (curWeek == 0 || curWeek == 6) {
        obj.isWeekend = true
      }

      // 计算 past/today/future
      let cellTime = new Date(year, month - 1, day).getTime()
      let todayTime = new Date(nowYear, nowMonth - 1, nowDay).getTime()

      if (cellTime < todayTime) {
        obj.isPast = true
      } else if (cellTime === todayTime) {
        obj.isToday = true
      } else {
        obj.isFuture = true
      }

      // 当前格子日期(补零)
      let cDate = this._padDate(year, month, day)

      // 是否已签到
      let signedDays = this._getNormalizedActiveDays()
      if (signedDays.indexOf(cDate) !== -1) {
        obj.isSigned = true
        // obj.isDisabled = false
      }

      // 是否属于截止今天的连续签到
      let continuousArr = this.data._continuousDays || []
      if (continuousArr.indexOf(cDate) !== -1) {
        obj.isContinuous = true
        // let i = continuousArr.indexOf(cDate)
        // let len = continuousArr.length
        // if (len > 1) {
        //   if (i === 0) {
        //     obj.isStart = true
        //   } else if (i === len - 1) {
        //     obj.isEnd = true
        //   } else {
        //     obj.isCenter = true
        //   }
        // }
      }

      // 选中态
      // if (`${year}-${month}-${day}` === this.data._selectedDate) {
      //   obj.isSelected = true
      // }

      return obj
    },
    _tapMask () {
      this.setData({
        _hiddenCanlender: true,
      })
      this.triggerEvent('cancel')
    },
    showCalendar () {
      // this.setData({
      //   _hiddenCanlender: false,
      // })
      this._initCalendar()
    },
    _tapDay (e) {
      return
      let disabled = e.currentTarget.dataset.disabled,
        date = e.currentTarget.dataset.date

      // if (disabled) return

      this.markSelectedDay(date)
      this.setData({
        _hiddenCanlender: true,
      })
      this.triggerEvent('select', { date: date })
    },
    _reduceYear () {
      if (this.data.calendar.year == 0) return
      let year = this.data.calendar.year - 1,
        month = this.data.calendar.month,
        day = this.data.calendar.day

      this._switchSwiperIdx('left')
      this._initData(`${year}-${month}-${day}`)
    },
    _reduceMonth () {
      let year = this.data.calendar.year,
        month = this.data.calendar.month,
        day = this.data.calendar.day,
        prev = this.getSiblingsMonth('prev', `${year}-${month}-${day}`)

      this._switchSwiperIdx('left')
      this._initData(prev)
    },
    _addYear () {
      let year = this.data.calendar.year + 1,
        month = this.data.calendar.month,
        day = this.data.calendar.day

      this._switchSwiperIdx('right')
      this._initData(`${year}-${month}-${day}`)
    },
    _addMonth () {
      let year = this.data.calendar.year,
        month = this.data.calendar.month,
        day = this.data.calendar.day,
        next = this.getSiblingsMonth('next', `${year}-${month}-${day}`)

      this._switchSwiperIdx('right')
      this._initData(next)
    },
    _calendarSwiperChange (e) {
      this.setData({
        _currentIdx: e.detail.current,
      })
      let date = this.data.calendar.months[this.data._currentIdx]
      this._initData(date)
    },
    _switchSwiperIdx (direction) {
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
    markSelectedDay (day) {
      if (day == '') return
      let isFound = false

      let arr = this.data.calendar.days[this.data._currentIdx]
      for (let item of arr) {
        for (let item2 of item) {
          if (`${item2.year}-${item2.month}-${item2.day}` == day) {
            item2.isSelected = true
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
    getSiblingsMonth (type, date) {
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
    getMonthName (month) {
      let monthName = [
        '一月',
        '二月',
        '三月',
        '四月',
        '五月',
        '六月',
        '七月',
        '八月',
        '九月',
        '十月',
        '十一月',
        '十二月',
      ]
      return monthName[month]
    },
  },
})
