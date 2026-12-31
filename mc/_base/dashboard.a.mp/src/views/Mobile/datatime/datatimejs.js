import { getFestival } from '@/api/common'

let datajs = {
  //获取节假日
  getDescription(_this) {
    let p = {
      start: _this.currenttime.dates[0],
      end: _this.currenttime.dates[1],
    }
    getFestival(p).then(v => {
      _this.allFestivalName = v.data.map(x => {
        x.label = x.type == 'Statutory' ? '法定节假日' : ' 自定义节假日'
        return x
      })
    })
  },
  //点击时间按钮
  checkDataList(_this, item) {
    _this.currentidx = item.value
    let date = []
    // 区分点击时间段
    if (item.unit == 'selected') {
      datajs.getPassData(_this)
      return false
    } else if (item.unit == 'pastcustom') {
      if (_this.currenttime.mode == 'Relative') {
        _this.timeRange[0].value = 0
        _this.emitData = {
          index: _this.propitemidx,
          item: _this.propitem,
          timeRange: datajs.getPassCustomTime(_this, item),
        }
      } else {
        _this.currenttime.dates = _this.customtime
        _this.emitData = {
          index: _this.propitemidx,
          item: _this.propitem,
          timeRange: [_this.currenttime],
        }
      }
      return false
    } else if (item.unit == 'All') {
      date[0] = _this.moment(_this.basicInfo.project.onlineDate).format('YYYY-MM-DD')
      date[1] = _this.moment().format('YYYY-MM-DD')
      _this.currenttime.unit = 'Year'
      _this.currenttime.dates = date
      _this.showdata = '上线至今' + '(' + _this.currenttime.dates[0] + ' ~ ' + _this.currenttime.dates[1] + ')'
      _this.emitData = {
        index: _this.propitemidx,
        item: _this.propitem,
        timeRange: _this.timeRange,
      }
      // 如果2.0修改参数
      if (_this.currenttime.mode == 'Relative') {
        _this.emitData.timeRange = [
          {
            mode: _this.emitData.timeRange[0].mode,
            relative: {
              unit: 'All',
              defines: [{}],
            },
          },
        ]
      }
      if (_this.currenttime.mode == 'Absolute') {
        _this.emitData.timeRange = [
          {
            mode: _this.currenttime.mode,
            start: _this.currenttime.dates[0],
            end: _this.currenttime.dates[1],
          },
        ]
      }
      // let twoDate = {
      //   index: _this.propitemidx,
      //   item: _this.propitem,
      //   v2time: v2timeRange1,
      // }

      // const mbDate = {
      //   time: twoDate,
      //   slotval: this.slotval ? this.slotval : '',
      // }
      // _this.$emit('gettimeRange', mbDate)
      // _this.$emit('getAlltime', twoDate)
      // _this.datatimevisible = false
      // _this.datatimekey++
    } else {
      let units = item.unit.split('_')
      _this.currenttime.unit = units[0]
      _this.currenttime.value = units[1]

      if (item.unit == 'Day_1') {
        date[0] = _this
          .moment()
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
        date[1] = _this
          .moment()
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      } else if (item.unit == 'Day_0') {
        date[0] = _this.moment().format('YYYY-MM-DD')
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (item.unit == 'Week_1') {
        date[0] = _this
          .moment()
          .weekday(-7)
          .format('YYYY-MM-DD')
        date[1] = _this
          .moment()
          .weekday(-1)
          .format('YYYY-MM-DD')
      } else if (item.unit == 'Week_0') {
        date[0] = _this
          .moment()
          .weekday(0)
          .format('YYYY-MM-DD')
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (item.unit == 'Month_1') {
        date[0] =
          _this
            .moment()
            .subtract(1, 'months')
            .format('YYYY-MM') + '-01'
        date[1] = _this
          .moment(_this.moment().format('YYYY-MM') + '-01')
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      } else if (item.unit == 'Month_0') {
        date[0] = _this.moment().format('YYYY-MM') + '-01'
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (item.unit == 'Year_1') {
        date[0] =
          _this
            .moment()
            .subtract(1, 'years')
            .format('YYYY') + '-01-01'
        date[1] = _this
          .moment(_this.moment().format('YYYY') + '-01-01')
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      } else if (item.unit == 'Year_0') {
        date[0] = _this.moment().format('YYYY') + '-01-01'
        date[1] = _this.moment().format('YYYY-MM-DD')
      }
      _this.customtime = date
      _this.currenttime.dates = date
      let timeform = ''
      if (_this.currenttime.mode == 'Relative') {
        timeform = item.label
      }
      let time = date[0] == date[1] ? date[0] : date[0] + ' ~ ' + date[1]
      _this.showdata = timeform ? timeform + '(' + time + ')' : time

      //导出的时间包含V1 和 V2 两种格式
      //如果2.0修改参数
      if (_this.currenttime.mode == 'Relative') {
        _this.timeRange = [
          {
            mode: _this.currenttime.mode,
            relative: {
              unit: _this.currenttime.unit,
              defines: [{ unitValue: _this.currenttime.value > 0 ? '-' + _this.currenttime.value : _this.currenttime.value }],
            },
          },
        ]
      } else {
        _this.timeRange = [
          {
            start: _this.currenttime.dates[0],
            end: _this.currenttime.dates[1],
            mode: _this.currenttime.mode,
          },
        ]
      }
      _this.emitData = {
        index: _this.propitemidx,
        item: _this.propitem,
        timeRange: _this.timeRange,
      }
      // let twoDate2 = {
      //   index: _this.emitData.index,
      //   item: _this.emitData.item,
      //   v2time: v2timeRange2,
      // }
      // const mbDate = {
      //   time: twoDate2,
      //   slotval: this.slotval ? this.slotval : '',
      // }
      // _this.$emit('gettimeRange', mbDate)
      // _this.$emit('getAlltime', twoDate2)
      // _this.datatimevisible = false
      // if (_this.proptimeidx >= 0) {
      //   datajs.getDescription(_this)
      // }
      // _this.datatimekey++
    }
  },

  //相对自定义
  getCustomRelative(_this, ischange) {
    let date = []
    _this.currenttime.unit = _this.passCustom
    _this.currenttime.value = 0
    if (_this.passCustom == 'Year') {
      let months = Array.apply(null, Array(12)).map(function(item, i) {
        return {
          value: i + 1,
          label: i + 1 + '月',
        }
      })
      let lastCurMon =
        _this
          .moment()
          .subtract(1, 'year')
          .format('YYYY') + '-01'
      let curMon = _this.moment().format('YYYY') + '-01'
      let lastCurDays = _this.getMonDays(lastCurMon)
      let curDays = _this.getMonDays(curMon)
      if (_this.customRelative.length == 2) {
        _this.customRelative = [
          {
            passcustomopts: _this.passcustomopts1,
            monthVal: ischange ? 1 : _this.customRelative[0].monthVal,
            months: months,
            dayVal: ischange ? 1 : _this.customRelative[0].dayVal,
            days: lastCurDays,
          },
          {
            passcustomopts: _this.passcustomopts2,
            monthVal: ischange ? 1 : _this.customRelative[1].monthVal,
            months: months,
            dayVal: ischange ? 1 : _this.customRelative[1].dayVal,
            days: curDays,
          },
        ]
      } else {
        _this.customRelative = [
          {
            passcustomopts: _this.passcustomopts1,
            monthVal: 1,
            months: months,
            dayVal: 1,
            days: lastCurDays,
          },
          {
            passcustomopts: _this.passcustomopts2,
            monthVal: 1,
            months: months,
            dayVal: 1,
            days: curDays,
          },
        ]
      }
      date[0] = lastCurMon + '-01'
      date[1] = curMon + '-01'
      _this.currenttime.dates = date
    } else if (_this.passCustom == 'Month') {
      let curMon = _this.moment().format('YYYY-MM')
      let lastCurMon = _this
        .moment()
        .subtract(1, 'months')
        .format('YYYY-MM')
      let curDays = _this.getMonDays(curMon)
      let lastCurDays = _this.getMonDays(lastCurMon)
      if (_this.customRelative.length == 2) {
        _this.customRelative = [
          {
            passcustomopts: _this.passcustomopts1,
            dayVal: ischange ? 1 : _this.customRelative[0].dayVal,
            days: lastCurDays,
          },
          {
            passcustomopts: _this.passcustomopts2,
            dayVal: ischange ? 1 : _this.customRelative[1].dayVal,
            days: curDays,
          },
        ]
      } else {
        _this.customRelative = [
          {
            passcustomopts: _this.passcustomopts1,
            dayVal: 1,
            days: lastCurDays,
          },
          {
            passcustomopts: _this.passcustomopts2,
            dayVal: 1,
            days: curDays,
          },
        ]
      }

      date[0] = lastCurMon + '-01'
      date[1] = curMon + '-01'
      _this.currenttime.dates = date
    } else if (_this.passCustom == 'Week') {
      let nubs = ['一', '二', '三', '四', '五', '六']
      let weeks = Array.apply(null, Array(6)).map(function(item, i) {
        return {
          value: i + 1,
          label: '周' + nubs[i],
        }
      })
      const sunday = { value: 0, label: '周日' }
      weeks.push(sunday)
      if (_this.customRelative.length == 2) {
        _this.customRelative = [
          {
            passcustomopts: _this.passcustomopts1,
            dayVal: ischange ? 1 : _this.customRelative[0].dayVal,
            days: weeks,
          },
          {
            passcustomopts: _this.passcustomopts2,
            dayVal: ischange ? 1 : _this.customRelative[1].dayVal,
            days: weeks,
          },
        ]
      } else {
        _this.customRelative = [
          {
            passcustomopts: _this.passcustomopts1,
            dayVal: 1,
            days: weeks,
          },
          {
            passcustomopts: _this.passcustomopts2,
            dayVal: 1,
            days: weeks,
          },
        ]
      }
      let lastCurDay = _this
        .moment()
        .weekday(-6)
        .format('YYYY-MM-DD')
      let curDay = _this
        .moment()
        .weekday(1)
        .format('YYYY-MM-DD')
      date[0] = lastCurDay
      date[1] = curDay
      _this.currenttime.dates = date
    }
    let timeRange = _this.timeRange
    timeRange[0].relative = {
      unit: _this.currenttime.unit,
      defines: [{ unitValue: _this.currenttime.value > 0 ? '-' + _this.currenttime.value : _this.currenttime.value }],
    }
    _this.emitData = {
      index: _this.propitemidx,
      item: _this.propitem,
      timeRange: timeRange,
    }
  },
  getCustomTime(_this, item) {
    let TimeRange = [
      {
        mode: 'Absolute',
        start: _this.customtime[0],
        end: _this.customtime[1],
      },
    ]
    return TimeRange
  },
  //获取过去自定义时间
  getPassCustomTime(_this, item, submit) {
    //2.0过去自定义
    let units = item ? item.unit.split('_') : ''
    let relative = {
      unit: units[0],
      defines: [
        {
          unitValue: '-' + units[1],
        },
      ],
    }
    if (submit) {
      relative = {
        unit: item.unit,
        defines: item.defines,
      }
    }

    let lastDayVal = _this.customRelative[0].dayVal
    let curDayVal = _this.customRelative[1].dayVal
    if (_this.currentidx == 12) {
      relative = {
        unit: _this.passCustom,
      }
      if (_this.passCustom == 'Year') {
        let curMon = _this.customRelative[0].monthVal
        let lastMon = _this.customRelative[1].monthVal

        lastDayVal = lastDayVal < 10 ? '0' + lastDayVal : lastDayVal
        curDayVal = curDayVal < 10 ? '0' + curDayVal : curDayVal
        curMon = curMon < 10 ? '0' + curMon : curMon
        lastMon = lastMon < 10 ? '0' + lastMon : lastMon
        relative.defines = [
          {
            unitValue: -1,
            value: curMon + '-' + lastDayVal,
          },
          {
            unitValue: 0,
            value: lastMon + '-' + curDayVal,
          },
        ]
      }
      if (_this.passCustom == 'Month') {
        relative.defines = [
          {
            unitValue: -1,
            value: lastDayVal,
          },
          {
            unitValue: 0,
            value: curDayVal,
          },
        ]
      }
      if (_this.passCustom == 'Week') {
        relative.defines = [
          {
            unitValue: -1,
            value: lastDayVal,
          },
          {
            unitValue: 0,
            value: curDayVal,
          },
        ]
      }
    }
    let relaTimeRange = [
      {
        mode: 'Relative',
        relative: relative,
      },
    ]
    return relaTimeRange
  },
  //计算过去时间
  getPassData(_this) {
    let date = []
    if (_this.timeunit == 'Day') {
      _this.currenttime.unit = 'Day'
      date[0] = _this
        .moment()
        .subtract(_this.passVal, 'days')
        .format('YYYY-MM-DD')
      date[1] = _this
        .moment()
        .subtract(1, 'days')
        .format('YYYY-MM-DD')
    } else if (_this.timeunit == 'Week') {
      _this.currenttime.unit = 'Week'
      date[0] = _this
        .moment()
        .add(-_this.passVal, 'week')
        .startOf('week')
        .format('YYYY-MM-DD')
      date[1] = _this
        .moment()
        .weekday(-1)
        .format('YYYY-MM-DD')
    } else if (_this.timeunit == 'Month') {
      _this.currenttime.unit = 'Month'
      date[0] =
        _this
          .moment()
          .subtract(_this.passVal, 'months')
          .format('YYYY-MM') + '-01'
      date[1] = _this
        .moment(_this.moment().format('YYYY-MM') + '-01')
        .subtract(1, 'days')
        .format('YYYY-MM-DD')
    } else if (_this.timeunit == 'Year') {
      _this.currenttime.unit = 'Year'
      date[0] =
        _this
          .moment()
          .subtract(_this.passVal, 'years')
          .format('YYYY') + '-01-01'
      date[1] = _this
        .moment(_this.moment().format('YYYY') + '-01-01')
        .subtract(1, 'days')
        .format('YYYY-MM-DD')
    }

    _this.$set(_this.currenttime, 'value', _this.passVal)
    _this.$set(_this.currenttime, 'dates', date)

    let v2timeRange = _this.timeRange
    if (_this.currenttime.mode == 'Relative') {
      v2timeRange = [
        {
          mode: _this.currenttime.mode,
          relative: {
            unit: _this.currenttime.unit,
            defines: [{ unitValue: _this.currenttime.value > 0 ? '-' + _this.currenttime.value : _this.currenttime.value }],
          },
        },
      ]
    }
    if (_this.currenttime.mode == 'Absolute') {
      v2timeRange = [
        {
          mode: _this.currenttime.mode,
          start: date[0],
          end: date[1],
        },
      ]
    }

    _this.emitData = {
      index: _this.propitemidx,
      item: _this.propitem,
      timeRange: v2timeRange,
    }
  },
  getshowdata(_this, time) {
    let defines = time.relative.defines
    let date = []
    // 是否过去自定义
    if (defines[0] && defines[0].value) {
      if (time.relative.unit == 'Week') {
        date[0] = _this
          .moment()
          .weekday(-8 + defines[0].value)
          .format('YYYY-MM-DD')
        date[1] = _this
          .moment()
          .weekday(defines[1].value - 1)
          .format('YYYY-MM-DD')
      }
      if (time.relative.unit == 'Month') {
        const lastMonthDays = _this
          .moment()
          .subtract(1, 'months')
          .daysInMonth()
        const curMonthDays = _this.moment().daysInMonth()
        let day0 = defines[0].value > 9 ? defines[0].value : defines[0].value > 0 ? '0' + defines[0].value : lastMonthDays + defines[0].value + 1
        let day1 = defines[1].value > 9 ? defines[1].value : defines[1].value > 0 ? '0' + defines[1].value : curMonthDays + defines[1].value + 1
        date[0] =
          _this
            .moment()
            .subtract(1, 'months')
            .format('YYYY-MM') +
          '-' +
          day0
        date[1] = _this.moment().format('YYYY-MM') + '-' + day1
      }
      if (time.relative.unit == 'Year') {
        date[0] =
          _this
            .moment()
            .subtract(1, 'years')
            .format('YYYY') +
          '-' +
          defines[0].value
        date[1] = _this.moment().format('YYYY') + '-' + defines[1].value
      }
    } else {
      let unit = time.relative.unit
      let unitValue = defines[0] && defines[0].unitValue != 0 ? Math.abs(defines[0].unitValue) : 0
      if (unit == 'All') {
        date[0] = _this.moment(_this.basicInfo.project.onlineDate).format('YYYY-MM-DD')
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (unit == 'Day' && unitValue == 0) {
        date[0] = _this
          .moment()
          .subtract(unitValue, 'days')
          .format('YYYY-MM-DD')
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (unit == 'Day' && unitValue != 0) {
        date[0] = _this
          .moment()
          .subtract(unitValue, 'days')
          .format('YYYY-MM-DD')
        date[1] = _this
          .moment()
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      } else if (unit == 'Week' && unitValue == 0) {
        date[0] = _this
          .moment()
          .weekday(0)
          .format('YYYY-MM-DD')
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (unit == 'Week' && unitValue != 0) {
        date[0] = _this
          .moment()
          .add(-unitValue, 'week')
          .startOf('week')
          .format('YYYY-MM-DD')
        date[1] = _this
          .moment()
          .weekday(-1)
          .format('YYYY-MM-DD')
      } else if (unit == 'Month' && unitValue == 0) {
        date[0] = _this.moment().format('YYYY-MM') + '-01'
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (unit == 'Month' && unitValue != 0) {
        date[0] =
          _this
            .moment()
            .subtract(unitValue, 'months')
            .format('YYYY-MM') + '-01'
        date[1] = _this
          .moment(_this.moment().format('YYYY-MM') + '-01')
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      } else if (unit == 'Year' && unitValue == 0) {
        date[0] = _this.moment().format('YYYY') + '-01-01'
        date[1] = _this.moment().format('YYYY-MM-DD')
      } else if (unit == 'Year' && unitValue != 0) {
        date[0] =
          _this
            .moment()
            .subtract(unitValue, 'years')
            .format('YYYY') + '-01-01'
        date[1] = _this
          .moment(_this.moment().format('YYYY') + '-01-01')
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      }
    }
    return [date[0], date[1]]
  },
  gettimeForm(_this, date) {
    let timeform = ''
    if (date.mode == 'Relative') {
      let unit = date.relative.unit
      let defines = date.relative.defines
      if (unit == 'All') {
        timeform = '上线至今'
      } else {
        if (defines.length == 2) {
          timeform = '过去自定义'
        } else {
          if (unit == 'Day') {
            timeform = defines[0].unitValue == '0' ? '今日' : defines[0].unitValue == '-1' ? '昨日' : '过去' + Math.abs(defines[0].unitValue) + '天'
          }
          if (unit == 'Week') {
            timeform = defines[0].unitValue == '0' ? '本周' : defines[0].unitValue == '-1' ? '上周' : '过去' + Math.abs(defines[0].unitValue) + '周'
          }
          if (unit == 'Month') {
            timeform = defines[0].unitValue == '0' ? '本月' : defines[0].unitValue == '-1' ? '上月' : '过去' + Math.abs(defines[0].unitValue) + '月'
          }
          if (unit == 'Year') {
            timeform = defines[0].unitValue == '0' ? '本年' : defines[0].unitValue == '-1' ? '去年' : '过去' + Math.abs(defines[0].unitValue) + '年'
          }
        }
      }
    }

    return timeform
  },
}

export default datajs
