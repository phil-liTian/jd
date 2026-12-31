let info
let currentPage = {}

function getSystemInfo() {
  if (info) return info
  info = uni.getSystemInfoSync()
  return info
}

function isIos() {
  const sys = getSystemInfo()
  return /iphone|ios/i.test(sys.platform)
}
/**
 * 获取当前页面实例
 */

function getCurrentPage() {
  const pages = getCurrentPages()
  const last = pages.length - 1
  return pages[last]
}
/**
 * new Date 区分平台
 * @param {number} year
 * @param {number} month
 * @param {number} day
 */

function newDate(year, month, day) {
  let cur = `${year}-${month}-${day}`

  if (isIos()) {
    cur = `${year}/${month}/${day}`
  }

  return new Date(cur)
}
/**
 *  todo 数组去重
 * @param {array} array todo 数组
 */

function uniqueTodoLabels(array = []) {
  const uniqueObject = {}
  const uniqueArray = []
  array.forEach((item) => {
    uniqueObject[`${item.year}-${item.month}-${item.day}`] = item
  })

  for (const i in uniqueObject) {
    uniqueArray.push(uniqueObject[i])
  }

  return uniqueArray
}
/**
 * 上滑
 * @param {object} e 事件对象
 * @returns {boolean} 布尔值
 */

export function isUpSlide(e) {
  const { startX, startY } = this.gesture

  if (this.slideLock) {
    const t = e.touches[0]
    const deltaX = t.clientX - startX
    const deltaY = t.clientY - startY

    if (deltaY < -60 && deltaX < 20 && deltaX > -20) {
      this.slideLock = false
      return true
    } else {
      return false
    }
  }
}
/**
 * 下滑
 * @param {object} e 事件对象
 * @returns {boolean} 布尔值
 */

export function isDownSlide(e) {
  const { startX, startY } = this.gesture

  if (this.slideLock) {
    const t = e.touches[0]
    const deltaX = t.clientX - startX
    const deltaY = t.clientY - startY

    if (deltaY > 60 && deltaX < 20 && deltaX > -20) {
      this.slideLock = false
      return true
    } else {
      return false
    }
  }
}
/**
 * 左滑
 * @param {object} e 事件对象
 * @returns {boolean} 布尔值
 */

export function isLeftSlide(e) {
  const { startX, startY } = this.gesture

  if (this.slideLock) {
    const t = e.touches[0]
    const deltaX = t.clientX - startX
    const deltaY = t.clientY - startY

    if (deltaX < -60 && deltaY < 20 && deltaY > -20) {
      this.slideLock = false
      return true
    } else {
      return false
    }
  }
}
/**
 * 右滑
 * @param {object} e 事件对象
 * @returns {boolean} 布尔值
 */

export function isRightSlide(e) {
  const { startX, startY } = this.gesture

  if (this.slideLock) {
    const t = e.touches[0]
    const deltaX = t.clientX - startX
    const deltaY = t.clientY - startY

    if (deltaX > 60 && deltaY < 20 && deltaY > -20) {
      this.slideLock = false
      return true
    } else {
      return false
    }
  }
} // function info(msg) {
//   console.log('%cInfo: %c' + msg, 'color:#FF0080;font-weight:bold', 'color: #FF509B');
// }

function warn(msg) {
  console.log('%cWarn: %c' + msg, 'color:#FF6600;font-weight:bold', 'color: #FF9933')
}

function tips(msg) {
  console.log('%cTips: %c' + msg, 'color:#00B200;font-weight:bold', 'color: #00CC33')
}

const conf = {
  /**
   * 计算指定月份共多少天
   * @param {number} year 年份
   * @param {number} month  月份
   */
  getThisMonthDays(year, month) {
    return new Date(year, month, 0).getDate()
  },

  /**
   * 计算指定月份第一天星期几
   * @param {number} year 年份
   * @param {number} month  月份
   */
  getFirstDayOfWeek(year, month) {
    return new Date(Date.UTC(year, month - 1, 1)).getDay()
  },

  /**
   * 计算指定日期星期几
   * @param {number} year 年份
   * @param {number} month  月份
   * @param {number} date 日期
   */
  getDayOfWeek(year, month, date) {
    return new Date(Date.UTC(year, month - 1, date)).getDay()
  },

  /**
   * 渲染日历
   * @param {number} curYear
   * @param {number} curMonth
   * @param {number} curDate
   */
  renderCalendar(curYear, curMonth, curDate) {
    conf.calculateEmptyGrids.call(this, curYear, curMonth)
    conf.calculateDays.call(this, curYear, curMonth, curDate)
    const { todoLabels } = this.calendar || {}
    const { afterCalendarRender } = this.config

    if (todoLabels && todoLabels instanceof Array) {
      conf.setTodoLabels.call(this)
    }

    if (afterCalendarRender && typeof afterCalendarRender === 'function' && !this.firstRender) {
      afterCalendarRender(this)
      this.firstRender = true
    }
  },

  /**
   * 计算当前月份前后两月应占的格子
   * @param {number} year 年份
   * @param {number} month 月份
   */
  calculateEmptyGrids(year, month) {
    conf.calculatePrevMonthGrids.call(this, year, month)
    conf.calculateNextMonthGrids.call(this, year, month)
  },

  /**
   * 计算上月应占的格子
   * @param {number} year 年份
   * @param {number} month 月份
   */
  calculatePrevMonthGrids(year, month) {
    const empytGrids = []
    const prevMonthDays = conf.getThisMonthDays(year, month - 1)
    const firstDayOfWeek = conf.getFirstDayOfWeek(year, month)

    if (firstDayOfWeek > 0) {
      const len = prevMonthDays - firstDayOfWeek

      for (let i = prevMonthDays; i > len; i--) {
        empytGrids.push(i)
      }
      this.calendar.empytGrids = empytGrids.reverse()
    } else {
      this.calendar.empytGrids = null
    }
  },

  /**
   * 计算下月应占的格子
   * @param {number} year 年份
   * @param {number} month  月份
   */
  calculateNextMonthGrids(year, month) {
    const lastEmptyGrids = []
    const thisMonthDays = conf.getThisMonthDays(year, month)
    const lastDayWeek = conf.getDayOfWeek(year, month, thisMonthDays)

    if (+lastDayWeek !== 6) {
      const len = 7 - (lastDayWeek + 1)

      for (let i = 1; i <= len; i++) {
        lastEmptyGrids.push(i)
      }
      this.calendar.lastEmptyGrids = lastEmptyGrids
    } else {
      this.calendar.lastEmptyGrids = null
    }
  },

  /**
   * 设置日历面板数据
   * @param {number} year 年份
   * @param {number} month  月份
   */
  calculateDays(year, month, curDate) {
    const days = []
    const { todayTimestamp, disableDays = [], enableArea = [], enableDays = [], enableAreaTimestamp = [] } = this.calendar
    const thisMonthDays = conf.getThisMonthDays(year, month)
    let expectEnableDaysTimestamp = converEnableDaysToTimestamp(enableDays)

    if (enableArea.length) {
      expectEnableDaysTimestamp = delRepeatedEnableDay(enableDays, enableArea)
    }

    let selectedDay = []

    if (this.config.noDefault) {
      selectedDay = []
      this.config.noDefault = false
    } else {
      selectedDay = curDate
        ? [
            {
              day: curDate,
              choosed: true,
              year,
              month,
            },
          ]
        : this.calendar.selectedDay
    }

    for (let i = 1; i <= thisMonthDays; i++) {
      days.push({
        day: i,
        choosed: false,
        year,
        month,
      })
    }

    const selectedDayCol = selectedDay.map((d) => `${d.year}-${d.month}-${d.day}`)
    const disableDaysCol = disableDays.map((d) => `${d.year}-${d.month}-${d.day}`)
    days.forEach((item) => {
      const cur = `${item.year}-${item.month}-${item.day}`
      if (selectedDayCol.indexOf(cur) !== -1) item.choosed = true
      if (disableDaysCol.indexOf(cur) !== -1) item.disable = true
      const timestamp = newDate(item.year, item.month, item.day).getTime()
      let setDisable = false

      if (enableAreaTimestamp.length) {
        if ((+enableAreaTimestamp[0] > +timestamp || +timestamp > +enableAreaTimestamp[1]) && !expectEnableDaysTimestamp.includes(+timestamp)) {
          setDisable = true
        }
      } else if (expectEnableDaysTimestamp.length && !expectEnableDaysTimestamp.includes(+timestamp)) {
        setDisable = true
      }

      if (setDisable) {
        item.disable = true
        item.choosed = false
      }

      if (this.config.disablePastDay && timestamp - todayTimestamp < 0 && !item.disable) {
        item.disable = true
      }
    })
    // const tmp = {
    //   'calendar.days': days,
    // }
    this.calendar.days = days
    if (curDate) {
      this.calendar.selectedDay = selectedDay
    }
    //this.setData(tmp)
  },

  /**
   * 当改变月份时触发
   * @param {object} param
   */
  whenChangeMonth({ curYear, curMonth, newYear, newMonth }) {
    const { whenChangeMonth } = this.config || {}

    if (typeof whenChangeMonth === 'function') {
      whenChangeMonth(
        {
          year: curYear,
          month: curMonth,
        },
        {
          year: newYear,
          month: newMonth,
        }
      )
    }
  },

  /**
   * 选择上一月
   */
  choosePrevMonth() {
    const { curYear, curMonth } = this.calendar
    let newYear = curYear
    let newMonth = curMonth - 1

    if (newMonth < 1) {
      newYear = curYear - 1
      newMonth = 12
    }

    conf.whenChangeMonth.call(this, {
      curYear,
      curMonth,
      newYear,
      newMonth,
    })
    this.calendar.curYear = newYear
    this.calendar.curMonth = newMonth
    conf.renderCalendar.call(this, newYear, newMonth)
  },

  /**
   * 选择下一月
   */
  chooseNextMonth() {
    const { curYear, curMonth } = this.calendar
    let newYear = curYear
    let newMonth = curMonth + 1

    if (newMonth > 12) {
      newYear = curYear + 1
      newMonth = 1
    }

    conf.whenChangeMonth.call(this, {
      curYear,
      curMonth,
      newYear,
      newMonth,
    })
    this.calendar.curYear = newYear
    this.calendar.curMonth = newMonth
    conf.renderCalendar.call(this, newYear, newMonth)
  },

  /**
   * 日期点击事件
   * @param {!object} e 事件对象
   */
  tapDayItem(e) {
    const { idx, disable } = e.currentTarget.dataset
    if (disable) return
    const currentSelected = {} // 当前选中日期

    const { days, selectedDay: selectedDays } = this.calendar || [] // 所有选中日期

    const config = this.config
    const { multi, onTapDay } = config
    const opts = {
      e,
      idx,
      onTapDay,
      currentSelected,
      selectedDays,
      days: days.slice(),
    }

    if (multi) {
      conf.whenMulitSelect.call(this, opts)
    } else {
      conf.whenSingleSelect.call(this, opts)
    }
  },

  /**
   * 点击日期后触发事件
   * @param {object} currentSelected 当前选择的日期
   * @param {array} selectedDays  多选状态下选中的日期
   */
  afterTapDay(currentSelected, selectedDays) {
    const config = this.config
    const { multi, afterTapDay } = config

    if (afterTapDay && typeof afterTapDay === 'function') {
      if (!multi) {
        config.afterTapDay(currentSelected)
      } else {
        config.afterTapDay(currentSelected, selectedDays)
      }
    }
  },

  /**
   * 多选
   * @param {object} opts
   */
  whenMulitSelect(opts = {}) {
    let { currentSelected, selectedDays } = opts
    const { days, idx, onTapDay, e } = opts
    days[idx].choosed = !days[idx].choosed

    if (!days[idx].choosed) {
      days[idx].cancel = true // 该次点击是否为取消日期操作

      currentSelected = days[idx]
      selectedDays = selectedDays.filter((item) => `${item.year}-${item.month}-${item.day}` !== `${currentSelected.year}-${currentSelected.month}-${currentSelected.day}`)
    } else {
      currentSelected = days[idx]
      selectedDays.push(currentSelected)
    }

    if (onTapDay && typeof onTapDay === 'function') {
      return this.config.onTapDay(currentSelected, e)
    }
    this.calendar.days = days
    this.calendar.selectedDay = selectedDays
    conf.afterTapDay.call(this, currentSelected, selectedDays)
  },

  /**
   * 单选
   * @param {object} opts
   */
  whenSingleSelect(opts = {}) {
    // eslint-disable-next-line prefer-const
    let { currentSelected, selectedDays = [] } = opts
    let shouldMarkerTodoDay = []
    const { days, idx, onTapDay, e } = opts
    const { month: sMonth, year: sYear } = selectedDays[0] || {}
    const { month: dMonth, year: dYear } = days[0] || {}
    const { calendar = {} } = this

    if (sMonth === dMonth && sYear === dYear && !this.weekMode) {
      days[selectedDays[0].day - 1].choosed = false
    }

    if (this.weekMode) {
      days.forEach((item, idx) => {
        if (item.day === selectedDays[0].day) days[idx].choosed = false
      })
    }

    if (calendar.todoLabels) {
      // 过滤所有待办日期中当月有待办事项的日期
      shouldMarkerTodoDay = calendar.todoLabels.filter((item) => +item.year === dYear && +item.month === dMonth)
    }

    shouldMarkerTodoDay.forEach((item) => {
      // hasTodo 是否有待办事项
      if (this.weekMode) {
        days.forEach((_item, idx) => {
          if (+_item.day === +item.day) {
            const day = days[idx]
            day.hasTodo = true
            day.todoText = item.todoText

            if (selectedDays && selectedDays.length && +selectedDays[0].day === +item.day) {
              day.showTodoLabel = true
            }
          }
        })
      } else {
        const day = days[item.day - 1]
        day.hasTodo = true
        day.todoText = item.todoText

        if (selectedDays && selectedDays.length && +selectedDays[0].day === +item.day) {
          // showTodoLabel 是否显示待办标记
          days[selectedDays[0].day - 1].showTodoLabel = true
        }
      }
    })
    const currentDay = days[idx]
    if (currentDay.showTodoLabel) currentDay.showTodoLabel = false
    currentDay.choosed = true
    currentSelected = currentDay

    if (onTapDay && typeof onTapDay === 'function') {
      return this.config.onTapDay(currentSelected, e)
    }

    this.calendar.days = days
    this.calendar.selectedDay = [currentSelected]
    conf.afterTapDay.call(this, currentSelected)
  },

  /**
   * 设置代办事项标志
   * @param {object} options 代办事项配置
   */
  setTodoLabels(options = {}) {
    const { calendar } = this

    if (!calendar || !calendar.days) {
      return warn('请等待日历初始化完成后再调用该方法')
    }

    const days = calendar.days.slice()
    const { curYear, curMonth } = calendar
    const { days: todoDays = [], pos = 'bottom', dotColor = '' } = options
    const { todoLabels = [], todoLabelPos, todoLabelColor } = calendar
    const shouldMarkerTodoDay = todoDays.filter((item) => +item.year === curYear && +item.month === curMonth)
    const currentMonthTodoLabels = todoLabels.filter((item) => +item.year === curYear && +item.month === curMonth)
    shouldMarkerTodoDay.concat(currentMonthTodoLabels).forEach((item) => {
      let target = {}

      if (this.weekMode) {
        target = days.find((d) => +d.day === +item.day)
      } else {
        target = days[item.day - 1]
      }

      if (target) target.showTodoLabel = !target.choosed
      if (target.showTodoLabel && item.todoText) target.todoText = item.todoText
    })
    const o = {
      'calendar.days': days,
      'calendar.todoLabels': uniqueTodoLabels(todoDays.concat(todoLabels)),
    }
    this.calendar.days = days
    this.calendar.todoLabels = uniqueTodoLabels(todoDays.concat(todoLabels))
    if (pos && pos !== todoLabelPos) this.calendar.todoLabelPos = pos

    if (dotColor && dotColor !== todoLabelColor) {
      //o['calendar.todoLabelColor'] = dotColor
      this.calendar.todoLabelColor = dotColor
    }
  },

  /**
   * 筛选待办事项
   * @param {array} todos 需要删除待办标记的日期
   */
  filterTodos(todos) {
    const { todoLabels } = this.calendar
    const deleteTodo = todos.map((item) => `${item.year}-${item.month}-${item.day}`)
    return todoLabels.filter((item) => deleteTodo.indexOf(`${item.year}-${item.month}-${item.day}`) === -1)
  },

  /**
   *  删除指定日期的待办标识
   * @param {array} todos 需要删除待办标记的日期
   */
  deleteTodoLabels(todos) {
    if (!(todos instanceof Array) || !todos.length) return
    const todoLabels = conf.filterTodos.call(this, todos)
    const { days, curYear, curMonth } = this.calendar
    const currentMonthTodoLabels = todoLabels.filter((item) => curYear === +item.year && curMonth === +item.month)
    days.forEach((item) => {
      item.showTodoLabel = false
    })
    currentMonthTodoLabels.forEach((item) => {
      days[item.day - 1].showTodoLabel = !days[item.day - 1].choosed
    })
    this.calendar.days = days
    this.calendar.todoLabels = todoLabels
  },

  /**
   * 清空所有日期的待办标识
   */
  clearTodoLabels() {
    const { days = [] } = this.calendar

    const _days = [].concat(days)

    _days.forEach((item) => {
      item.showTodoLabel = false
    })
    this.calendar.days = days
    this.calendar.todoLabels = []
  },

  /**
   * 跳转至今天
   */
  jumpToToday() {
    const date = new Date()
    const curYear = date.getFullYear()
    const curMonth = date.getMonth() + 1
    const curDate = date.getDate()
    const timestamp = newDate(curYear, curMonth, curDate).getTime()
    this.calendar.curYear = curYear
    this.calendar.curMonth = curMonth
    this.calendar.selectedDay = [
      {
        year: curYear,
        day: curDate,
        month: curMonth,
        choosed: true,
      },
    ]
    this.calendar.todayTimestamp = timestamp
    conf.renderCalendar.call(this, curYear, curMonth, curDate)
  },

  /**
   * 日历滑动开始
   * @param {object} e
   */
  calendarTouchstart(e) {
    const t = e.touches[0]
    const startX = t.clientX
    const startY = t.clientY
    currentPage.slideLock = true // 滑动事件加锁

    currentPage.gesture.startX = startX
    currentPage.gesture.startY = startY
  },

  /**
   * 日历滑动中
   * @param {object} e
   */
  calendarTouchmove(e) {
    const self = currentPage

    if (isLeftSlide.call(self, e)) {
      self.calendar.leftSwipe = 1
      if (self.weekMode) return conf.calculateNextWeekDays.call(self)
      conf.chooseNextMonth.call(self)
    }

    if (isRightSlide.call(self, e)) {
      self.calendar.rightSwipe = 1
      if (self.weekMode) return conf.calculatePrevWeekDays.call(self)
      conf.choosePrevMonth.call(self)
    }
  },

  calendarTouchend(e) {
    const self = currentPage
    self.calendar.leftSwipe = 0
    self.calendar.rightSwipe = 0
  },

  /**
   * 更新当前年月
   */
  updateCurrYearAndMonth(type) {
    // eslint-disable-next-line prefer-const
    let { days, curYear, curMonth } = this.calendar
    const { month: firstMonth } = days[0]
    const { month: lastMonth } = days[days.length - 1]
    const lastDayOfThisMonth = conf.getThisMonthDays(curYear, curMonth)
    const lastDayOfThisWeek = days[days.length - 1]
    const firstDayOfThisWeek = days[0]

    if ((lastDayOfThisWeek.day + 7 > lastDayOfThisMonth || (curMonth === firstMonth && firstMonth !== lastMonth)) && type === 'next') {
      curMonth = curMonth + 1

      if (curMonth > 12) {
        curYear = curYear + 1
        curMonth = 1
      }
    } else if ((+firstDayOfThisWeek.day <= 7 || (curMonth === lastMonth && firstMonth !== lastMonth)) && type === 'prev') {
      curMonth = curMonth - 1

      if (curMonth <= 0) {
        curYear = curYear - 1
        curMonth = 12
      }
    }

    return {
      Uyear: curYear,
      Umonth: curMonth,
    }
  },

  /**
   * 计算周视图下当前这一周和当月的最后一天
   */
  calculateLastDay() {
    const { days, curYear, curMonth } = this.calendar
    const lastDayInThisWeek = days[days.length - 1].day
    const lastDayInThisMonth = conf.getThisMonthDays(curYear, curMonth)
    return {
      lastDayInThisWeek,
      lastDayInThisMonth,
    }
  },

  /**
   * 计算周视图下当前这一周第一天
   */
  calculateFirstDay() {
    const { days } = this.calendar
    const firstDayInThisWeek = days[0].day
    return {
      firstDayInThisWeek,
    }
  },

  /**
   * 当月第一周所有日期范围
   * @param {number} year
   * @param {number} month
   */
  firstWeekInMonth(year, month) {
    const firstDay = conf.getDayOfWeek(year, month, 1)
    const firstWeekDays = [1, 1 + (6 - firstDay)]
    const { days } = this.calendar
    const daysCut = days.slice(firstWeekDays[0] - 1, firstWeekDays[1])
    return daysCut
  },

  /**
   * 当月最后一周所有日期范围
   * @param {number} year
   * @param {number} month
   */
  lastWeekInMonth(year, month) {
    const lastDay = conf.getThisMonthDays(year, month)
    const lastDayWeek = conf.getDayOfWeek(year, month, lastDay)
    const lastWeekDays = [lastDay - lastDayWeek, lastDay]
    const { days } = this.calendar
    const daysCut = days.slice(lastWeekDays[0] - 1, lastWeekDays[1])
    return daysCut
  },

  /**
   * 渲染日期之前初始化已选日期
   * @param {array} days 当前日期数组
   */
  initSelectedDay(days) {
    const daysCopy = days.slice()
    const { selectedDay = [], todoLabels = [] } = this.calendar
    const selectedDayStr = selectedDay.map((item) => `${item.year}+${item.month}+${item.day}`)
    const todoLabelsCol = todoLabels.map((d) => `${d.year}-${d.month}-${d.day}`)
    daysCopy.forEach((item) => {
      if (selectedDayStr.indexOf(`${item.year}+${item.month}+${item.day}`) !== -1) {
        item.choosed = true
      } else {
        item.choosed = false
      }

      const idx = todoLabelsCol.indexOf(`${item.year}-${item.month}-${item.day}`)

      if (idx !== -1) {
        item.showTodoLabel = !item.choosed
        if (item.showTodoLabel && todoLabels[idx].todoText) item.todoText = todoLabels[idx].todoText
      }
    })
    return daysCopy
  },

  /**
   * 周视图下设置可选日期范围
   * @param {object} days 当前展示的日期
   */
  setEnableAreaOnWeekMode(days) {
    const { todayTimestamp, enableAreaTimestamp = [], enableDaysTimestamp = [] } = this.calendar
    days.forEach((item) => {
      const timestamp = newDate(item.year, item.month, item.day).getTime()
      let setDisable = false

      if (enableAreaTimestamp.length) {
        if ((+enableAreaTimestamp[0] > +timestamp || +timestamp > +enableAreaTimestamp[1]) && !enableDaysTimestamp.includes(+timestamp)) {
          setDisable = true
        }
      } else if (enableDaysTimestamp.length && !enableDaysTimestamp.includes(+timestamp)) {
        setDisable = true
      }

      if (setDisable) {
        item.disable = true
        item.choosed = false
      }

      if (this.config.disablePastDay && timestamp - todayTimestamp < 0 && !item.disable) {
        item.disable = true
      }
    })
  },

  /**
   * 计算下一周的日期
   */
  calculateNextWeekDays() {
    const { lastDayInThisWeek, lastDayInThisMonth } = conf.calculateLastDay.call(this)
    let { curYear, curMonth } = this.calendar
    let days = []

    if (lastDayInThisMonth - lastDayInThisWeek >= 7) {
      const { Uyear, Umonth } = conf.updateCurrYearAndMonth.call(this, 'next')
      curYear = Uyear
      curMonth = Umonth

      for (let i = lastDayInThisWeek + 1; i <= lastDayInThisWeek + 7; i++) {
        days.push({
          year: curYear,
          month: curMonth,
          day: i,
        })
      }
    } else {
      for (let i = lastDayInThisWeek + 1; i <= lastDayInThisMonth; i++) {
        days.push({
          year: curYear,
          month: curMonth,
          day: i,
        })
      }

      const { Uyear, Umonth } = conf.updateCurrYearAndMonth.call(this, 'next')
      curYear = Uyear
      curMonth = Umonth

      for (let i = 1; i <= 7 - (lastDayInThisMonth - lastDayInThisWeek); i++) {
        days.push({
          year: curYear,
          month: curMonth,
          day: i,
        })
      }
    }

    days = conf.initSelectedDay.call(this, days)
    conf.setEnableAreaOnWeekMode.call(this, days)
    this.calendar.curYear = curYear
    this.calendar.curMonth = curMonth
    this.calendar.days = days
  },

  /**
   * 计算上一周的日期
   */
  calculatePrevWeekDays() {
    const { firstDayInThisWeek } = conf.calculateFirstDay.call(this)
    let { curYear, curMonth } = this.calendar
    let days = []

    if (firstDayInThisWeek - 7 > 0) {
      const { Uyear, Umonth } = conf.updateCurrYearAndMonth.call(this, 'prev')
      curYear = Uyear
      curMonth = Umonth

      for (let i = firstDayInThisWeek - 7; i < firstDayInThisWeek; i++) {
        days.push({
          year: curYear,
          month: curMonth,
          day: i,
        })
      }
    } else {
      const temp = []

      for (let i = 1; i < firstDayInThisWeek; i++) {
        temp.push({
          year: curYear,
          month: curMonth,
          day: i,
        })
      }

      const { Uyear, Umonth } = conf.updateCurrYearAndMonth.call(this, 'prev')
      curYear = Uyear
      curMonth = Umonth
      const prevMonthDays = conf.getThisMonthDays(curYear, curMonth)

      for (let i = prevMonthDays - Math.abs(firstDayInThisWeek - 7); i <= prevMonthDays; i++) {
        days.push({
          year: curYear,
          month: curMonth,
          day: i,
        })
      }

      days = days.concat(temp)
    }

    days = conf.initSelectedDay.call(this, days)
    conf.setEnableAreaOnWeekMode.call(this, days)
    this.calendar.curYear = curYear
    this.calendar.curMonth = curMonth
    this.calendar.days = days
  },

  /**
   * 计算当前选中日期所在周，并重新渲染日历
   * @param {object} currentDay 当前选择日期
   */
  selectedDayWeekAllDays(currentDay) {
    let { days, curYear, curMonth } = this.calendar
    let { year, month, day } = currentDay
    const lastWeekDays = conf.lastWeekInMonth.call(this, year, month)
    const empytGrids = []
    const lastEmptyGrids = []
    const firstWeekDays = conf.firstWeekInMonth.call(this, year, month) // 判断选中日期的月份是否与当前月份一致

    if (curYear !== year || curMonth !== month) day = 1
    if (curYear !== year) year = curYear
    if (curMonth !== month) month = curMonth

    if (firstWeekDays.find((item) => item.day === day)) {
      // 当前选择的日期为该月第一周
      const temp = []
      const lastDayInThisMonth = conf.getThisMonthDays(year, month - 1)
      const { Uyear, Umonth } = conf.updateCurrYearAndMonth.call(this, 'prev')
      curYear = Uyear
      curMonth = Umonth

      for (let i = lastDayInThisMonth - (7 - firstWeekDays.length) + 1; i <= lastDayInThisMonth; i++) {
        temp.push({
          year: curYear,
          month: curMonth,
          day: i,
        })
      }

      days = temp.concat(firstWeekDays)
    } else if (lastWeekDays.find((item) => item.day === day)) {
      // 当前选择的日期为该月最后一周
      const temp = []

      if (lastWeekDays && lastWeekDays.length < 7) {
        const { Uyear, Umonth } = conf.updateCurrYearAndMonth.call(this, 'next')
        curYear = Uyear
        curMonth = Umonth

        for (let i = 1, len = 7 - lastWeekDays.length; i <= len; i++) {
          temp.push({
            year: curYear,
            month: curMonth,
            day: i,
          })
        }
      }

      days = lastWeekDays.concat(temp)
    } else {
      const week = conf.getDayOfWeek(year, month, day)
      const range = [day - week, day + (6 - week)]
      days = days.slice(range[0] - 1, range[1])
    }

    days = conf.initSelectedDay.call(this, days)
    this.calendar.days = days
    this.calendar.empytGrids = empytGrids
    this.calendar.lastEmptyGrids = lastEmptyGrids
  },

  /**
   * 周、月视图切换
   * @param {string} view  视图 [week, month]
   */
  switchWeek(view) {
    if (this.config.multi) return warn('多选模式不能切换周月视图')
    const { selectedDay = [], curYear, curMonth } = this.calendar
    if (!selectedDay.length) return
    const currentDay = selectedDay[0]

    if (view === 'week') {
      if (this.weekMode) return
      this.weekMode = true
      conf.selectedDayWeekAllDays.call(this, currentDay)
    } else {
      this.weekMode = false
      // eslint-disable-next-line prefer-const
      let { year, month, day } = currentDay
      if (curYear !== year || curMonth !== month) day = 1
      conf.renderCalendar.call(this, curYear, curMonth, day)
    }
  },

  /**
   * 禁用指定日期
   * @param {array} days  禁用
   */
  disableDays(data) {
    const { disableDays = [], days } = this.calendar

    if (Object.prototype.toString.call(data) !== '[object Array]') {
      return warn('disableDays 参数为数组')
    }

    const _disableDays = data.concat(disableDays)

    const disableDaysCol = _disableDays.map((d) => `${d.year}-${d.month}-${d.day}`)

    days.forEach((item) => {
      const cur = `${item.year}-${item.month}-${item.day}`
      if (disableDaysCol.indexOf(cur) !== -1) item.disable = true
    })
    this.calendar.days = days
    this.calendar.disableDays = _disableDays
  },
}
/**
 * 获取已选择的日期
 */

export const getSelectedDay = () => {
  return currentPage && currentPage.calendar.selectedDay
}
/**
 * 跳转至指定日期
 */

export const jump = (year, month, day) => {
  const self = currentPage
  const { selectedDay } = self.calendar

  if (selectedDay && +selectedDay[0].year === +year && +selectedDay[0].month === +month && +selectedDay[0].day === +day) {
    return
  }

  if (year && month) {
    if (typeof +year !== 'number' || typeof +month !== 'number') {
      return warn('jump 函数年月日参数必须为数字')
    }

    const tmp = {
      'calendar.curYear': year,
      'calendar.curMonth': month,
    }
    self.calendar.curYear = year
    self.calendar.curMonth = month
    if (typeof +day === 'number') {
      conf.renderCalendar.call(self, year, month, day)
    } else {
      conf.renderCalendar.call(self, year, month)
    }
    return
  }

  conf.jumpToToday.call(self)
}
/**
 * 设置代办事项日期标记
 * @param {object} todos  待办事项配置
 * @param {string} [todos.pos] 标记显示位置，默认值'bottom' ['bottom', 'top']
 * @param {string} [todos.dotColor] 标记点颜色，backgroundColor 支持的值都行
 * @param {object[]} todos.days 需要标记的所有日期，如：[{year: 2015, month: 5, day: 12}]，其中年月日字段必填
 */

export const setTodoLabels = (todos) => {
  conf.setTodoLabels.call(currentPage, todos)
}
/**
 * 删除指定日期待办标记
 * @param {array} todos 需要删除的待办日期数组
 */

export const deleteTodoLabels = (todos) => {
  conf.deleteTodoLabels.call(currentPage, todos)
}
/**
 * 清空所有待办标记
 */

export const clearTodoLabels = () => {
  conf.clearTodoLabels.call(currentPage)
}
/**
 * 切换周月视图
 * @param {string} view 视图模式[week, month]
 */

export const switchView = (view) => {
  conf.switchWeek.call(currentPage, view)
}
/**
 * 禁用指定日期
 * @param {array} days 日期
 * @param {number} [days.year]
 * @param {number} [days.month]
 * @param {number} [days.day]
 */

export const disableDay = (days = []) => {
  conf.disableDays.call(currentPage, days)
}
/**
 * 指定可选日期及可选日期数组去重
 * @param {array} enableDays 特定可选日期数组
 * @param {array} enableArea 可选日期区域数组
 */

function delRepeatedEnableDay(enableDays = [], enableArea = []) {
  let _startTimestamp

  let _endTimestamp

  if (enableArea.length === 2) {
    const { startTimestamp, endTimestamp } = convertEnableAreaToTimestamp(enableArea)
    _startTimestamp = startTimestamp
    _endTimestamp = endTimestamp
  }

  const enableDaysTimestamp = converEnableDaysToTimestamp(enableDays)
  const tmp = enableDaysTimestamp.filter((item) => item < _startTimestamp || item > _endTimestamp)
  return tmp
}
/**
 *  指定日期区域转时间戳
 * @param {array} timearea 时间区域
 */

function convertEnableAreaToTimestamp(timearea) {
  if (!timearea || !timearea.length) return
  const start = timearea[0].split('-')
  const end = timearea[1].split('-')
  const startTimestamp = newDate(start[0], start[1], start[2]).getTime()
  const endTimestamp = newDate(end[0], end[1], end[2]).getTime()
  return {
    start,
    end,
    startTimestamp,
    endTimestamp,
  }
}
/**
 *  指定特定日期数组转时间戳
 * @param {array} enableDays 指定时间数组
 */

function converEnableDaysToTimestamp(enableDays = []) {
  const enableDaysTimestamp = []
  enableDays.forEach((item) => {
    if (typeof item !== 'string') return warn('enableDays()入参日期格式错误')
    const tmp = item.split('-')
    if (tmp.length !== 3) return warn('enableDays()入参日期格式错误')
    const timestamp = newDate(tmp[0], tmp[1], tmp[2]).getTime()
    enableDaysTimestamp.push(timestamp)
  })
  return enableDaysTimestamp
}
/**
 * 指定可选日期范围
 * @param {array} area 日期访问数组
 */

export const enableArea = (area = []) => {
  const self = currentPage
  const { enableDays = [] } = self.calendar
  let expectEnableDaysTimestamp = []

  if (enableDays.length) {
    expectEnableDaysTimestamp = delRepeatedEnableDay(enableDays, area)
  }

  if (area.length === 2) {
    const { start, end, startTimestamp, endTimestamp } = convertEnableAreaToTimestamp(area)
    const startMonthDays = conf.getThisMonthDays(start[0], start[1])
    const endMonthDays = conf.getThisMonthDays(end[0], end[1])

    if (start[2] > startMonthDays || start[2] < 1) {
      return warn('enableArea() 开始日期错误，指定日期不在当前月份天数范围内')
    }

    if (start[1] > 12 || start[1] < 1) {
      return warn('enableArea() 开始日期错误，月份超出1-12月份')
    }

    if (end[2] > endMonthDays || end[2] < 1) {
      return warn('enableArea() 截止日期错误，指定日期不在当前月份天数范围内')
    }

    if (end[1] > 12 || end[1] < 1) {
      return warn('enableArea() 截止日期错误，月份超出1-12月份')
    }

    if (startTimestamp > endTimestamp) {
      warn('enableArea()参数最小日期大于了最大日期')
    } else {
      // eslint-disable-next-line prefer-const
      let { days = [], selectedDay = [] } = self.calendar
      const daysCopy = days.slice()
      daysCopy.forEach((item) => {
        const timestamp = newDate(item.year, item.month, item.day).getTime()

        if ((+startTimestamp > +timestamp || +timestamp > +endTimestamp) && !expectEnableDaysTimestamp.includes(+timestamp)) {
          item.disable = true

          if (item.choosed) {
            item.choosed = false
            selectedDay = selectedDay.filter((d) => `${item.year}-${item.month}-${item.day}` !== `${d.year}-${d.month}-${d.day}`)
          }
        } else if (item.disable) {
          item.disable = false
        }
      })
      self.calendar.days = daysCopy
      self.calendar.selectedDay = selectedDay
      self.calendar.enableArea = area
      self.calendar.enableAreaTimestamp = [startTimestamp, endTimestamp]
    }
  } else {
    warn('enableArea()参数需为时间范围数组，形如：["2018-8-4" , "2018-8-24"]')
  }
}
/**
 * 指定特定日期可选
 * @param {array} days 指定日期数组
 */

export function enableDays(days = []) {
  const self = currentPage
  const { enableArea = [], enableAreaTimestamp = [] } = self.calendar
  let expectEnableDaysTimestamp = []

  if (enableArea.length) {
    expectEnableDaysTimestamp = delRepeatedEnableDay(days, enableArea)
  } else {
    expectEnableDaysTimestamp = converEnableDaysToTimestamp(days)
  }

  // eslint-disable-next-line prefer-const
  let { days: allDays = [], selectedDay = [] } = self.calendar
  const daysCopy = allDays.slice()
  daysCopy.forEach((item) => {
    const timestamp = newDate(item.year, item.month, item.day).getTime()
    let setDisable = false

    if (enableAreaTimestamp.length) {
      if ((+enableAreaTimestamp[0] > +timestamp || +timestamp > +enableAreaTimestamp[1]) && !expectEnableDaysTimestamp.includes(+timestamp)) {
        setDisable = true
      }
    } else if (!expectEnableDaysTimestamp.includes(+timestamp)) {
      setDisable = true
    }

    if (setDisable) {
      item.disable = true

      if (item.choosed) {
        item.choosed = false
        selectedDay = selectedDay.filter((d) => `${item.year}-${item.month}-${item.day}` !== `${d.year}-${d.month}-${d.day}`)
      }
    } else {
      item.disable = false
    }
  })
  self.calendar.days = daysCopy
  self.calendar.selectedDay = selectedDay
  self.calendar.enableDays = days
  self.calendar.enableDaysTimestamp = expectEnableDaysTimestamp
}
/**
 * 注册日历事件至当前页面实例
 * @param {array} events 需要注册的事件
 */

function bindFunctionToPage(events) {
  if (!events || !events.length) return
  events.forEach((item) => {
    this[item] = conf[item].bind(this)
  })
}

export default (config = {}) => {
  tips()
  const headerdatas = {
    cancel: '取消',
    today: '今天',
    submit: '确定',
  }
  const weeksCh = ['日', '一', '二', '三', '四', '五', '六']
  currentPage = getCurrentPage()
  currentPage.config = config
  currentPage.calendar.weeksCh = weeksCh
  currentPage.calendar.headerdatas = headerdatas
  if (config.defaultDay && typeof config.defaultDay === 'string') {
    const day = config.defaultDay.split('-')

    if (day.length < 3) {
      return warn('配置 jumpTo 格式应为: 2018-4-2 或 2018-04-02')
    }

    jump(+day[0], +day[1], +day[2])
  } else {
    conf.jumpToToday.call(currentPage)
  }

  const events = ['tapDayItem', 'choosePrevMonth', 'chooseNextMonth', 'calendarTouchstart', 'calendarTouchmove', 'calendarTouchend', 'jumpToToday']
  bindFunctionToPage.call(currentPage, events)
}
