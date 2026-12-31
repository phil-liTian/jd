Component({
  properties: {
    value: {
      type: String,
      value: '',
      observer: 'onValue',
    },
    isShow: {
      type: Boolean,
      value: false,
      observer: 'onShow',
    },
  },

  data: {
    years: [],
    months: [],
    days: [],
    tempYearPos: [0],
    tempMonthPos: [0],
    tempDayPos: [0],
    showPicker: false,
    curYear: 0, // 当前年，用于限制不可选未来日期
    curMonth: 0, // 当前月
    curDay: 0, // 当前日
  },

  attached: function() {
    /**
     * 初始化年月日（仅年月日，不可选未来日期）
     */
    var date = new Date()
    var curYear = date.getFullYear()
    var curMonth = date.getMonth() + 1
    var curDay = date.getDate()

    var years = []
    for (let i = 1900; i <= curYear; i++) {
      years.push(i)
    }

    this.setData({
      years,
      curYear,
      curMonth,
      curDay,
    })

    this.setData({
      months: this.getMonths(curYear),
      days: this.getDays(curYear, curMonth),
    })
  },

  methods: {
    onTouchmask: function(event) {},
    onCacnelClick(e) {
      this.triggerEvent('cancelclick', {})
    },
    onSureClick(e) {
      var curYear = this.data.years[this.data.tempYearPos]
      var curMonth = this.data.months[this.data.tempMonthPos]
      var curDay = this.data.days[this.data.tempDayPos]
      var value = [curYear, curMonth, curDay]
      var time = `${curYear}-${curMonth}-${curDay}`

      this.triggerEvent('sureclick', {
        value: value,
        time,
      })
    },
    // 根据年份计算可选月份（当年最多到当前月，防止未来日期）
    getMonths(year) {
      var months = []
      var maxMonth = 12
      if (year == this.data.curYear) {
        maxMonth = this.data.curMonth
      }
      for (let i = 1; i <= maxMonth; i++) {
        let month = i < 10 ? '0' + i : i
        months.push(month)
      }
      return months
    },
    year_onChange: function(e) {
      //年改变，月要滑到一月，天要重新计算该年该月多少天
      var curYear = this.data.years[e.detail.value]
      var months = this.getMonths(curYear)
      //月份若因年份变化超出可选范围，则回到最后一项
      var monthPos = this.data.tempMonthPos[0]
      if (monthPos >= months.length) {
        monthPos = months.length - 1
      }
      var curMonth = months[monthPos]
      var days = this.getDays(curYear, curMonth)
      var dayPos = this.data.tempDayPos[0]
      if (dayPos >= days.length) {
        dayPos = days.length - 1
      }
      this.setData({
        months: months,
        days: days,
        tempYearPos: e.detail.value,
        tempMonthPos: [monthPos],
        tempDayPos: [dayPos],
      })
    },
    month_onChange: function(e) {
      var curYear = this.data.years[this.data.tempYearPos]
      var curMonth = this.data.months[e.detail.value]
      var days = this.getDays(curYear, curMonth)
      var dayPos = this.data.tempDayPos[0]
      if (dayPos >= days.length) {
        dayPos = days.length - 1
      }
      this.setData({
        days: days,
        tempMonthPos: e.detail.value,
        tempDayPos: [dayPos],
      })
    },
    day_onChange: function(e) {
      this.setData({
        tempDayPos: e.detail.value,
      })
    },
    onValue() {
      //通过传进来的年月日,计算对应的index
      var data = this.getRefreshData()
      this.setData(data)
    },
    onShow() {
      var data = this.getRefreshData()
      data.showPicker = this.data.isShow
      this.setData(data)
    },
    getDays(year, month) {
      var days = []
      month = parseInt(month, 10)
      var date = new Date(year, month, 0)
      var maxDay = date.getDate()
      //当年当月最多到当前日，防止未来日期
      if (year == this.data.curYear && month == this.data.curMonth) {
        maxDay = this.data.curDay
      }
      for (let i = 1; i <= maxDay; i++) {
        let day = i < 10 ? '0' + i : i
        days.push(day)
      }
      return days
    },
    getRefreshData() {
      //通过传进来的年月日,计算对应的index
      if (this.data.years == null || this.data.years.length == 0) {
        return {}
      }

      //解析外部传入的值，支持数组 [年,月,日] 或字符串 "YYYY-MM-DD ..."
      var valYear, valMonth, valDay
      var v = this.data.value
      if (typeof v === 'string' && v.length >= 10) {
        valYear = v.substring(0, 4)
        valMonth = v.substring(5, 7)
        valDay = v.substring(8, 10)
      } else if (v && v.length >= 3) {
        valYear = v[0]
        valMonth = v[1]
        valDay = v[2]
      }

      var date = new Date()
      var curYear = this.data.curYear || date.getFullYear()
      var curMonth = this.data.curMonth || date.getMonth() + 1
      var curDay = this.data.curDay || date.getDate()

      //默认定位到当天
      var tempYearPos = this.data.years.length - 1
      var tempMonthPos = curMonth - 1
      var tempDayPos = curDay - 1

      //若外部传入合法值，则按传入值定位（未来日期会被自动收拢到当天）
      if (valYear != null) {
        for (var i = 0; i < this.data.years.length; i++) {
          if (this.data.years[i] == valYear) {
            tempYearPos = i
            break
          }
        }
      }

      var months = this.getMonths(this.data.years[tempYearPos])

      if (valMonth != null) {
        for (var i = 0; i < months.length; i++) {
          if (months[i] == valMonth) {
            tempMonthPos = i
            break
          }
        }
      }

      var curYearVal = this.data.years[tempYearPos]
      var curMonthVal = months[tempMonthPos]
      var days = this.getDays(curYearVal, curMonthVal)

      if (valDay != null) {
        for (var i = 0; i < days.length; i++) {
          if (days[i] == valDay) {
            tempDayPos = i
            break
          }
        }
      }

      var data = {
        months: months,
        days: days,
        tempYearPos: [tempYearPos],
        tempMonthPos: [tempMonthPos],
        tempDayPos: [tempDayPos],
      }
      return data
    },
  },
})
