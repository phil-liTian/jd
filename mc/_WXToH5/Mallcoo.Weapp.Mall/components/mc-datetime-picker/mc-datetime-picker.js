// components/mc-datetime-picker/mc-datetime-picker.js


Component({
  /**
   * 组件的属性列表
   */
  properties: {
    /**
     * 外部传入的时间
     * 格式：[year,month,day,hour,minute,seconds]
     * 例如：[2019,3,15,16,59,0]
     * */
    defaultDateTime: {
      type: Array,
      value: [],
      observer: function(val) {
        if (this._check(val)) {
          console.log(val)
          this.setData({
            _defaultDateTime: val
          });
        }
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _multiArray: [], //各列值集合
    _multiIndex: [], //初始各列值
    _defaultDateTime: [], //默认的时间
    _pickerYears: '' //选择的年份
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //打开MultiPicker
    bindMultiPickerOpen: function() {
      if (this.data._defaultDateTime.length > 0) {
        this._initDateTime(this.data._defaultDateTime);
      } else {
        this._initDateTime();
      }
    },

    //获取日期时间
    bindMultiPickerChange: function(e) {
      let index = this.data._multiIndex,
        year = this.data._multiArray[0][index[0]],
        month = this.data._multiArray[1][index[1]],
        day = this.data._multiArray[2][index[2]],
        hour = this.data._multiArray[3][index[3]],
        minute = this.data._multiArray[4][index[4]],
        seconds = this.data._multiArray[5][index[5]];

      const result = year + '-' + month + '-' + day + ' ' + hour + ':' + minute + ':' + seconds;

      this.setData({
        _multiIndex: e.detail.value,
        _defaultDateTime: [year, month, day, hour, minute, seconds]
      });

      this.triggerEvent('setdatetime', {
        time: result
      });
    },

    //监听picker的滚动事件
    bindMultiPickerColumnChange: function(e) {
      if (e.detail.column == 0) {
        this._pickerYear(e);
      }

      if (e.detail.column == 1) {
        this._pickerMonth(e);
      }

      var data = {
        _multiArray: this.data._multiArray,
        _multiIndex: this.data._multiIndex
      };

      data._multiIndex[e.detail.column] = e.detail.value;

      this.setData(data);
    },

    //获取当前年份对应的索引
    _getYearIndex: function (year) {
      return year - (new Date().getFullYear() + 2 - 63) - 1;
    },

    // 选取年份
    _pickerYear: function(e) {
      let year = parseInt(this.data._multiArray[e.detail.column][e.detail.value]),
        month = parseInt(this.data._multiIndex[1]) + 1,
        day = parseInt(this.data._multiIndex[2]) + 1;

      this.setData({
        _pickerYears: year
      });

      if (!this._isLeapYear(year) && month == 2 && day == 29) {
        this.setData({
          ['_multiIndex[2]']: 27
        });
      }

      this._setMonthDay(month);
    },

    // 选取月份
    _pickerMonth: function(e) {
      let year = parseInt(this.data._multiIndex[0]) + 1,
        month = parseInt(this.data._multiArray[e.detail.column][e.detail.value]),
        day = parseInt(this.data._multiIndex[2]) + 1;

      if ((month == 4 || month == 6 || month == 9 || month == 11) && day == 31) {
        this.setData({
          ['_multiIndex[2]']: 29
        });
      }

      if (((month == 2) && day == 30) || ((month == 2) && day == 31) || ((month == 2) && day == 29)) {
        if (this._isLeapYear(year)) {
          this.setData({
            ['_multiIndex[2]']: 28
          });
        } else {
          this.setData({
            ['_multiIndex[2]']: 27
          });
        }
      }

      this._setMonthDay(month);
    },

    //设置每个月的天数
    _setMonthDay: function(month) {
      if (month == 1 || month == 3 || month == 5 || month == 7 || month == 8 || month == 10 || month == 12) {
        this.setData({
          ['_multiArray[2]']: this._setDateTimeRange([], 1, 31)
        });
      } else if (month == 4 || month == 6 || month == 9 || month == 11) {
        this.setData({
          ['_multiArray[2]']: this._setDateTimeRange([], 1, 30)
        });
      } else if (month == 2) {
        if (this._isLeapYear(this.data._pickerYears)) {
          this.setData({
            ['_multiArray[2]']: this._setDateTimeRange([], 1, 29)
          });
        } else {
          this.setData({
            ['_multiArray[2]']: this._setDateTimeRange([], 1, 28)
          });
        }
      }
    },

    //判断是闰年还是平年
    _isLeapYear: function(num) {
      if (((num % 400 == 0) || (num % 100 != 0)) && (num % 4 == 0)) {
        return true;
      } else {
        return false;
      }
    },

    //设置时间区间
    _setDateTimeRange: function(array, min, max) {
      for (var i = min; i <= max; i++) {
        if (i < 10) {
          i = '0' + i;
        }
        array.push('' + i);
      }
      return array;
    },

    //初始化时间
    _initDateTime: function(arr = []) {
      arr = [].concat(arr);
      if (arr.length != 0) {
        for (let i = 0, len = arr.length; i < len; i++) {
          if (i < 3) {
            if( i == 0){
              arr[i] = this._getYearIndex(parseInt(arr[i]));
            }else{
              arr[i] = parseInt(arr[i]) - 1;
            }
          } else {
            arr[i] = parseInt(arr[i]);
          }
        }
        this.setData({
          _multiIndex: arr,
          _pickerYears: arr[0] + 1
        });
      } else {
        let today = new Date(),
          y = today.getFullYear(),
          m = today.getMonth() + 1,
          d = today.getDate(),
          h = today.getHours(),
          e = today.getMinutes(),
          s = today.getSeconds();
        this.setData({
          _multiIndex: [this._getYearIndex(y), m - 1, d - 1, h, e, s],
          _pickerYears: y
        });
      }

      this._setMonthDay(parseInt(this.data._multiIndex[1]) + 1);
    },

    // 初始化picker数据
    _initPickerData: function() {
      let currentYear = parseInt(new Date().getFullYear());
      let year = this._setDateTimeRange([], currentYear - 60, currentYear + 2), //默认62年
        months = this._setDateTimeRange([], 1, 12),
        days = this._setDateTimeRange([], 1, 31),
        hours = this._setDateTimeRange([], 0, 23),
        minutes = this._setDateTimeRange([], 0, 59),
        seconds = this._setDateTimeRange([], 0, 59);

      this.setData({
        _multiArray: [year, months, days, hours, minutes, seconds]
      });
    },

    //检测传入值
    _check: function(arr) {
      if (!Array.isArray(arr)) return false;
      if (arr.length != 6) return false;
      for (let i = 0, len = arr.length; i < len; i++) {
        var num = parseInt(arr[i])
        if (isNaN(num)) {
          return false;
        }
        if (i == 0) {
          if (num >= 1 && num <= 10000) {
            continue;
          } else {
            return false;
          }
        }
        if (i == 1) {
          if (num >= 1 && num <= 12) {
            continue;
          } else {
            return false;
          }
        }
        if (i == 2) {
          if (num >= 1 && num <= 31) {
            continue;
          } else {
            return false;
          }
        }
        if (i == 3) {
          if (num >= 0 && num <= 23) {
            continue;
          } else {
            return false;
          }
        }
        if (i == 4) {
          if (num >= 0 && num <= 59) {
            continue;
          } else {
            return false;
          }
        }
        if (i == 5) {
          if (num >= 0 && num <= 59) {
            continue;
          } else {
            return false;
          }
        }
      }
      return true;
    }
  },

  ready: function() {
    this._initPickerData();
  }
})