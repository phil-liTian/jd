import storGlobal from '@/stores/global'
const globalStore = storGlobal()
import { ElMessage, ElMessageBox } from 'element-plus'
import { getFestival } from '@/api/common'
import datejson from './datejson'

const datejs = {
  //获取节假日
  getDescription({ dayjs, currenttime, allFestivalName }) {
    let time = []
    if (currenttime.mode == 'Relative') {
      const gettime = datejs.getshowdata({ dayjs, currenttime, nofrom: 'nofrom' })
      time = (gettime && gettime.split('~')) || []
    } else {
      time = [currenttime.start, currenttime.end]
    }
    // 开始结束时间比较 是否相同或在之前
    if (time.length === 2 && dayjs(time[0]).isSameOrBefore(dayjs(time[1]))) {
      let p = {
        start: time[0],
        end: time[1],
      }
      if (getFestival) {
        getFestival(p).then((v) => {
          allFestivalName =
            (v.data &&
              v.data.map((x) => {
                x.label = x.type == 'Statutory' ? '法定节假日' : ' 自定义节假日'
                return x
              })) ||
            []
        })
      }
    }
  },
  getCurrentidx({ passVal, passCustom, timeunit, timeRange }) {
    let curidx = ''
    let time = timeRange.relative
    if (time.unit == 'All') {
      curidx = 10
    } else {
      if (time.defines.length == 1 && time.defines[0].unitValue) {
        let unitValue = time.defines[0].unitValue
        unitValue = unitValue < 0 ? -unitValue : unitValue
        let unit = time.unit + '_' + unitValue
        passCustom = time.unit
        if (unitValue <= 1) {
          let cur = datejson.absoluteListData.find((x) => {
            return x.unit == unit
          })
          curidx = cur.value
        } else {
          curidx = 9
          passVal = unitValue
          timeunit = time.unit
        }
      }
      if (time.defines.length == 2) {
        curidx = 11
      }
    }

    return { curidx, passVal, timeunit }
  },
  //获取展示时间
  getshowdata({ dayjs, currenttime, nofrom }) {
    if (currenttime.mode == 'Relative' && currenttime.relative) {
      const timeform = datejs.gettimeForm(currenttime)
      const time = datejs.getRelativeData(dayjs, currenttime)
      const timearr = time.split('~')
      // 开始结束时间比较 是否相同或在之前
      if (dayjs(timearr[0]).isSameOrBefore(dayjs(timearr[1]))) {
        return timeform && !nofrom ? timeform + '(' + time + ')' : time
      } else {
        return
      }
    } else {
      return currenttime.start + ' ~ ' + currenttime.end
    }
  },
  //获取相对时间
  getRelativeData(dayjs, time, isContrast) {
    let relative = time.relative
    let defines = (time.relative && time.relative.defines) || []
    let date = []
    if (time.relative && time.relative.unit == 'All') {
      date[0] = dayjs(globalStore.basicInfo.project.onlineDate).format('YYYY-MM-DD')
      date[1] = dayjs().format('YYYY-MM-DD')
    } else {
      //相对时间 非过去自定义
      if (defines.length == 1) {
        let unitValue = -Number(defines[0].unitValue)
        if (time.relative.unit == 'Day') {
          if (unitValue != '0') {
            date[0] = dayjs().subtract(unitValue, 'days').format('YYYY-MM-DD')
            date[1] = dayjs().subtract(1, 'days').format('YYYY-MM-DD')
          } else {
            date[0] = dayjs().format('YYYY-MM-DD')
            date[1] = dayjs().format('YYYY-MM-DD')
          }
        }
        if (time.relative.unit == 'Week') {
          if (unitValue != '0') {
            date[0] = dayjs().add(-unitValue, 'week').startOf('week').format('YYYY-MM-DD')
            date[1] = dayjs().weekday(-1).format('YYYY-MM-DD')
          } else {
            date[0] = dayjs().startOf('week').format('YYYY-MM-DD')
            date[1] = dayjs().format('YYYY-MM-DD')
          }
        }
        if (time.relative.unit == 'Month') {
          if (unitValue != '0') {
            date[0] = dayjs().subtract(unitValue, 'months').format('YYYY-MM') + '-01'
            date[1] = dayjs(dayjs().format('YYYY-MM') + '-01')
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          } else {
            date[0] = dayjs().format('YYYY-MM') + '-01'
            date[1] = dayjs().format('YYYY-MM-DD')
          }
        }
        if (time.relative.unit == 'Year') {
          if (unitValue != '0') {
            date[0] = dayjs().subtract(unitValue, 'years').format('YYYY') + '-01-01'
            date[1] = dayjs(dayjs().format('YYYY') + '-01-01')
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          } else {
            date[0] = dayjs().format('YYYY') + '-01-01'
            date[1] = dayjs().format('YYYY-MM-DD')
          }
        }
      }
      //相对时间 过去自定义
      if (relative.mode && relative.mode === 'FromPastDayToLast') {
        const unitValue = -Number(defines[1].unitValue)
        date[0] = defines[0].value
        if (relative.unit == 'Day') {
          date[1] = dayjs().subtract(unitValue, 'days').format('YYYY-MM-DD')
        }
        if (relative.unit == 'Week') {
          date[1] = dayjs().weekday(-1).format('YYYY-MM-DD')
        }
        if (relative.unit == 'Month') {
          date[1] = dayjs(dayjs().format('YYYY-MM') + '-01')
            .subtract(1, 'days')
            .format('YYYY-MM-DD')
        }
        if (relative.unit == 'Year') {
          date[1] = dayjs(dayjs().format('YYYY') + '-01-01')
            .subtract(1, 'days')
            .format('YYYY-MM-DD')
        }
      }
      if (relative.mode && relative.mode === 'FromPastToPast') {
        const unitValue0 = -Number(defines[0].unitValue)
        const unitValue1 = -Number(defines[1].unitValue)
        if (relative.unit == 'Day') {
          date[0] = dayjs().subtract(unitValue0, 'days').format('YYYY-MM-DD')
          date[1] = dayjs().subtract(unitValue1, 'days').format('YYYY-MM-DD')
        }
        if (relative.unit == 'Week') {
          date[0] = dayjs().add(-unitValue0, 'week').startOf('week').format('YYYY-MM-DD')
          date[1] = dayjs().add(-unitValue1, 'week').endOf('week').format('YYYY-MM-DD')
        }
        if (relative.unit == 'Month') {
          date[0] = dayjs().subtract(unitValue0, 'months').format('YYYY-MM') + '-01'
          date[1] = dayjs(
            dayjs()
              .subtract(unitValue1 - 1, 'months')
              .format('YYYY-MM') + '-01',
          )
            .subtract(1, 'days')
            .format('YYYY-MM-DD')
        }
        if (relative.unit == 'Year') {
          date[0] = dayjs().subtract(unitValue0, 'years').format('YYYY') + '-01-01'
          date[1] = dayjs(
            dayjs()
              .subtract(unitValue1 - 1, 'years')
              .format('YYYY') + '-01-01',
          )
            .subtract(1, 'days')
            .format('YYYY-MM-DD')
        }
      }
      if ((!relative.mode && defines.length == 2) || (relative.mode && relative.mode === 'FromLastToThis')) {
        const defines0_value = defines[0].value
        const defines1_value = defines[1].value
        if (time.relative.unit == 'Week') {
          date[0] = dayjs()
            .weekday(-8 + Number(defines0_value))
            .format('YYYY-MM-DD')
          date[1] = dayjs()
            .weekday(Number(defines1_value) - 1)
            .format('YYYY-MM-DD')
        }
        if (time.relative.unit == 'Month') {
          const lastMonthDays = dayjs().subtract(1, 'months').daysInMonth()
          const curMonthDays = dayjs().daysInMonth()

          let day0 =
            Number(defines0_value) > 9 ? defines0_value : Number(defines0_value) > 0 ? '0' + defines0_value : lastMonthDays + Number(defines0_value) + 1
          let day1 = Number(defines1_value) > 9 ? defines1_value : Number(defines1_value) > 0 ? '0' + defines1_value : curMonthDays + Number(defines1_value) + 1
          date[0] = dayjs().subtract(1, 'months').format('YYYY-MM') + '-' + day0
          date[1] = dayjs().format('YYYY-MM') + '-' + day1
        }
        if (time.relative.unit == 'Year') {
          date[0] = dayjs().subtract(1, 'years').format('YYYY') + '-' + defines0_value
          date[1] = dayjs().format('YYYY') + '-' + defines1_value
        }
      }
    }
    if (isContrast) {
      return {
        start: date[0],
        end: date[1],
        mode: 'Absolute',
      }
    } else {
      return date[0] + '~' + date[1]
    }
  },
  gettimeForm(date) {
    let timeform = ''
    if (date.mode == 'Relative' || date.model == 'Relative') {
      let unit = date.relative && date.relative.unit
      let defines = (date.relative && date.relative.defines) || []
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

  checkList({ emit, refs, dayjs, currenttime, customtime, datatimevisible, showdata, timeunit, passVal, item }) {
    let date = []
    // 区分点击时间段
    if (item.unit == 'selected') {
      datejs.getPassData({ dayjs, timeunit, passVal, currenttime })
      return false
    } else if (item.unit == 'pastcustom') {
      if (currenttime.mode == 'Relative') {
        setTimeout(() => {
          refs['FromPastDayToLast'].exportcurrenttime()
        }, 10)
      }
      return false
    } else if (item.unit == 'All') {
      date[0] = dayjs(globalStore.basicInfo.project.onlineDate).format('YYYY-MM-DD')
      date[1] = dayjs().format('YYYY-MM-DD')

      currenttime.unit = 'Year'
      datatimevisible = false
    } else {
      if (item.unit == 'Day_1') {
        date[0] = dayjs().subtract(1, 'days').format('YYYY-MM-DD')
        date[1] = dayjs().subtract(1, 'days').format('YYYY-MM-DD')
      } else if (item.unit == 'Day_0') {
        date[0] = dayjs().format('YYYY-MM-DD')
        date[1] = dayjs().format('YYYY-MM-DD')
      } else if (item.unit == 'Week_1') {
        date[0] = dayjs().weekday(-7).format('YYYY-MM-DD')
        date[1] = dayjs().weekday(-1).format('YYYY-MM-DD')
      } else if (item.unit == 'Week_0') {
        date[0] = dayjs().weekday(0).format('YYYY-MM-DD')
        date[1] = dayjs().format('YYYY-MM-DD')
      } else if (item.unit == 'Month_1') {
        date[0] = dayjs().subtract(1, 'months').format('YYYY-MM') + '-01'
        date[1] = dayjs(dayjs().format('YYYY-MM') + '-01')
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      } else if (item.unit == 'Month_0') {
        date[0] = dayjs().format('YYYY-MM') + '-01'
        date[1] = dayjs().format('YYYY-MM-DD')
      } else if (item.unit == 'Year_1') {
        date[0] = dayjs().subtract(1, 'years').format('YYYY') + '-01-01'
        date[1] = dayjs(dayjs().format('YYYY') + '-01-01')
          .subtract(1, 'days')
          .format('YYYY-MM-DD')
      } else if (item.unit == 'Year_0') {
        date[0] = dayjs().format('YYYY') + '-01-01'
        date[1] = dayjs().format('YYYY-MM-DD')
      }
    }
    let units = item.unit.split('_')
    let curunit = units[0]

    customtime = date
    let timeform = ''
    if (currenttime.mode == 'Relative') {
      timeform = item.label
    }
    let time = date[0] + ' ~ ' + date[1]
    showdata = timeform ? timeform + '(' + time + ')' : time
    currenttime.start = date[0]
    currenttime.end = date[1]
    currenttime['relative'] = {
      unit: curunit,
      defines: [
        {
          unitValue: units[1] > 0 ? '-' + units[1] : units[1],
        },
      ],
    }
    datejs.formattime(emit, currenttime)
    datatimevisible = false
  },
  //计算过去时间
  getPassData({ dayjs, timeunit, passVal, currenttime }) {
    let start = ''
    let end = ''
    if (timeunit == 'Day') {
      start = dayjs().subtract(passVal, 'days').format('YYYY-MM-DD')
      end = dayjs().subtract(1, 'days').format('YYYY-MM-DD')
    } else if (timeunit == 'Week') {
      start = dayjs()
        .add(-1 * passVal, 'week')
        .startOf('week')
        .format('YYYY-MM-DD')
      end = dayjs().weekday(-1).format('YYYY-MM-DD')
    } else if (timeunit == 'Month') {
      start = dayjs().subtract(passVal, 'months').date(1).format('YYYY-MM-DD')
      end = dayjs(dayjs().format('YYYY-MM') + '-01')
        .subtract(1, 'days')
        .format('YYYY-MM-DD')
    } else if (timeunit == 'Year') {
      start = dayjs().subtract(passVal, 'years').format('YYYY') + '-01-01'
      end = dayjs(dayjs().format('YYYY') + '-01-01')
        .subtract(1, 'days')
        .format('YYYY-MM-DD')
    }

    currenttime.start = start
    currenttime.end = end

    currenttime['relative'] = {
      unit: timeunit,
      defines: [
        {
          unitValue: passVal > 0 ? '-' + passVal : passVal,
        },
      ],
    }
  },

  getMonDays({ dayjs, passCustom, mon }) {
    let dayLen = dayjs(mon, 'YYYY-MM').daysInMonth()
    let days = Array.apply(null, Array(dayLen)).map(function (item, i) {
      return {
        value: i + 1 + '',
        label: i + 1 + '日',
      }
    })
    if (passCustom == 'Month') {
      let backDays = [
        {
          value: '-1',
          label: '倒数第1天',
        },
        {
          value: '-2',
          label: '倒数第2天',
        },
        {
          value: '-3',
          label: '倒数第3天',
        },
      ]
      days = days.concat(backDays)
    }
    return days
  },
  formattime(emit, time) {
    let t = {}
    if (time.mode === 'Absolute') {
      t['start'] = time['start']
      t['end'] = time['end']
      t['mode'] = time['mode']
    } else if (time.mode === 'Relative') {
      t['mode'] = time['mode']
      t['relative'] = time['relative']
    } else {
      t['start'] = time['start']
      t['end'] = time['end']
      t['mode'] = time.mode
    }
    emit('timechange', t)
  },
  checkInterval({ dayjs, maxInterval, dates }) {
    if (maxInterval == '12m') {
      let drr = Math.abs(dayjs(dates[1]) - dayjs(dates[0]))
      let day = parseInt(drr / (24 * 60 * 60 * 1000))
      if (day >= 366) {
        ElMessage({
          message: '查询时间跨度不能超过12个月！',
          type: 'warning',
        })
        return false
      }
    }
    if (maxInterval == '31d') {
      let drr = Math.abs(dayjs(dates[1]) - dayjs(dates[0]))
      let day = parseInt(drr / (24 * 60 * 60 * 1000))
      if (day > 31) {
        ElMessage({
          message: '查询时间跨度不能超过31天！',
          type: 'warning',
        })
        return false
      }
    }
    return true
  },
}
export default datejs
