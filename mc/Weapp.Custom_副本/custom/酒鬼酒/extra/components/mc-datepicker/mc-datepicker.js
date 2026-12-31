// components/mc-datetime-picker/mc-datetime-picker.js

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    /**
     * 外部传入的时间
     * 格式：[year,month,day]
     * 例如：['2019','03','15']
     * */
    defaultDateTime: {
      type: Array,
      value: [],
      observer: function(val) {
        this._initPickerData()
        if (val.length) {
          this._initDateTime(val)
        } else {
          this._initDateTime()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    _multiArray: [], //各列值集合
    _multiIndex: [], //初始各列值
    _pickerYears: '', //选择的年份
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //获取日期时间
    bindChange: function(e) {
      this.setData({
        _multiIndex: e.detail.value,
      })

      this._pickerYear(e) // 闰年联动
      this._pickerMonth(e) // 大小月联动

      const [i, j, k] = this.data._multiIndex

      let year = this.data._multiArray[0][i]
      let month = this.data._multiArray[1][j]
      let day = this.data._multiArray[2][k]

      if (year && month && day) {
        this.triggerEvent('change', {
          date: [year, month, day],
        })
      }
    },

    //获取当前年份对应的索引
    _getYearIndex: function(year) {
      return year - 1900
    },

    // 选取年份
    _pickerYear: function(e) {
      let year = parseInt(this.data._multiArray[0][e.detail.value]),
        month = parseInt(this.data._multiIndex[1]) + 1,
        day = parseInt(this.data._multiIndex[2]) + 1

      this.setData({
        _pickerYears: year,
      })

      if (!this._isLeapYear(year) && month == 2 && day == 29) {
        this.setData({
          ['_multiIndex[2]']: 27,
        })
      }

      this._setMonthDay(month)
    },

    // 选取月份
    _pickerMonth: function(e) {
      let year = parseInt(this.data._multiIndex[0]) + 1,
        month = parseInt(this.data._multiArray[1][e.detail.value]),
        day = parseInt(this.data._multiIndex[2]) + 1

      if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) {
        this.setData({
          ['_multiIndex[2]']: 29,
        })
      }

      if ((month == 2 && day == 30) || (month == 2 && day == 31) || (month == 2 && day == 29)) {
        if (this._isLeapYear(year)) {
          this.setData({
            ['_multiIndex[2]']: 28,
          })
        } else {
          this.setData({
            ['_multiIndex[2]']: 27,
          })
        }
      }

      this._setMonthDay(month)
    },

    //设置每个月的天数
    _setMonthDay: function(month) {
      if (month == 1 || month == 3 || month == 5 || month == 7 || month == 8 || month == 10 || month == 12) {
        this.setData({
          ['_multiArray[2]']: this._setDateTimeRange([], 1, 31),
        })
      } else if (month == 4 || month == 6 || month == 9 || month == 11) {
        this.setData({
          ['_multiArray[2]']: this._setDateTimeRange([], 1, 30),
        })
      } else if (month == 2) {
        if (this._isLeapYear(this.data._pickerYears)) {
          this.setData({
            ['_multiArray[2]']: this._setDateTimeRange([], 1, 29),
          })
        } else {
          this.setData({
            ['_multiArray[2]']: this._setDateTimeRange([], 1, 28),
          })
        }
      }
    },

    //判断是闰年还是平年
    _isLeapYear: function(num) {
      if ((num % 400 === 0 || num % 100 !== 0) && num % 4 === 0) {
        return true
      } else {
        return false
      }
    },

    //设置时间区间
    _setDateTimeRange: function(array, min, max) {
      for (var i = min; i <= max; i++) {
        if (i < 10) {
          i = '0' + i
        }
        array.push('' + i)
      }
      return array
    },

    //初始化时间
    _initDateTime: function(arr = []) {
      arr = [].concat(arr)
      if (arr.length !== 0) {
        for (let i = 0, len = arr.length; i < len; i++) {
          if (i === 0) {
            arr[i] = this._getYearIndex(parseInt(arr[i]))
          } else {
            arr[i] = parseInt(arr[i]) - 1
          }
        }
        this.setData({
          _multiIndex: arr,
          _pickerYears: arr[0] + 1,
        })
      } else {
        let today = new Date(),
          y = today.getFullYear(),
          m = today.getMonth() + 1,
          d = today.getDate()

        this.setData({
          _multiIndex: [this._getYearIndex(y), m - 1, d - 1],
          _pickerYears: y,
        })

        this.triggerEvent('change', {
          date: [y, m < 10 ? '0' + m : m, d < 10 ? '0' + d : d],
        })
      }

      this._setMonthDay(parseInt(this.data._multiIndex[1]) + 1)
    },

    // 初始化picker数据
    _initPickerData: function() {
      let currentYear = parseInt(new Date().getFullYear())
      let year = this._setDateTimeRange([], 1900, currentYear),
        months = this._setDateTimeRange([], 1, 12),
        days = this._setDateTimeRange([], 1, 31)

      this.setData({
        _multiArray: [year, months, days],
      })
    },
  },
})
