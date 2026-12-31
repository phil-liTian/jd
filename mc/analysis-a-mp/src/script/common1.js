let commJs1 = {
  //获取相对时间 显示时间
  getshowdata(_this, time, isContrast) {
    let relative = time.relative
    let defines = (time.relative && time.relative.defines) || []
    let date = []
    if (time.relative && time.relative.unit == 'All') {
      date[0] = _this.moment(_this.basicInfo.project.onlineDate).format('YYYY-MM-DD')
      date[1] = _this.moment().format('YYYY-MM-DD')
    } else {
      //相对时间 非过去自定义
      if (defines.length == 1) {
        let unitValue = -Number(defines[0].unitValue)
        if (time.relative.unit == 'Day') {
          if (unitValue != '0') {
            date[0] = _this
              .moment()
              .subtract(unitValue, 'days')
              .format('YYYY-MM-DD')
            date[1] = _this
              .moment()
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          } else {
            date[0] = _this.moment().format('YYYY-MM-DD')
            date[1] = _this.moment().format('YYYY-MM-DD')
          }
        }
        if (time.relative.unit == 'Week') {
          if (unitValue != '0') {
            date[0] = _this
              .moment()
              .add(-unitValue, 'week')
              .startOf('week')
              .format('YYYY-MM-DD')
            date[1] = _this
              .moment()
              .weekday(-1)
              .format('YYYY-MM-DD')
          } else {
            date[0] = _this
              .moment()
              .weekday(0)
              .format('YYYY-MM-DD')
            date[1] = _this.moment().format('YYYY-MM-DD')
          }
        }
        if (time.relative.unit == 'Month') {
          if (unitValue != '0') {
            date[0] =
              _this
                .moment()
                .subtract(unitValue, 'months')
                .format('YYYY-MM') + '-01'
            date[1] = _this
              .moment(_this.moment().format('YYYY-MM') + '-01')
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          } else {
            date[0] = _this.moment().format('YYYY-MM') + '-01'
            date[1] = _this.moment().format('YYYY-MM-DD')
          }
        }
        if (time.relative.unit == 'Year') {
          if (unitValue != '0') {
            date[0] =
              _this
                .moment()
                .subtract(unitValue, 'years')
                .format('YYYY') + '-01-01'
            date[1] = _this
              .moment(_this.moment().format('YYYY') + '-01-01')
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          } else {
            date[0] = _this.moment().format('YYYY') + '-01-01'
            date[1] = _this.moment().format('YYYY-MM-DD')
          }
        }
      }
      //相对时间 过去自定义
      if (defines.length == 2) {
        if (relative.mode && relative.mode === 'FromPastDayToLast') {
          const unitValue = -Number(defines[1].unitValue)
          date[0] = defines[0].value
          if (relative.unit == 'Day') {
            date[1] = _this
              .moment()
              .subtract(unitValue, 'days')
              .format('YYYY-MM-DD')
          }
          if (relative.unit == 'Week') {
            date[1] = _this
              .moment()
              .weekday(-1)
              .format('YYYY-MM-DD')
          }
          if (relative.unit == 'Month') {
            date[1] = _this
              .moment(_this.moment().format('YYYY-MM') + '-01')
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          }
          if (relative.unit == 'Year') {
            date[1] = _this
              .moment(_this.moment().format('YYYY') + '-01-01')
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          }
        } else if (relative.mode && relative.mode === 'FromPastToPast') {
          const unitValue0 = -Number(defines[0].unitValue)
          const unitValue1 = -Number(defines[1].unitValue)
          if (relative.unit == 'Day') {
            date[0] = _this
              .moment()
              .subtract(unitValue0, 'days')
              .format('YYYY-MM-DD')
            date[1] = _this
              .moment()
              .subtract(unitValue1, 'days')
              .format('YYYY-MM-DD')
          }
          if (relative.unit == 'Week') {
            date[0] = _this
              .moment()
              .add(-unitValue0, 'week')
              .startOf('week')
              .format('YYYY-MM-DD')
            date[1] = _this
              .moment()
              .add(-unitValue1, 'week')
              .endOf('week')
              .format('YYYY-MM-DD')
          }
          if (relative.unit == 'Month') {
            date[0] =
              _this
                .moment()
                .subtract(unitValue0, 'months')
                .format('YYYY-MM') + '-01'
            date[1] = _this
              .moment(
                _this
                  .moment()
                  .subtract(unitValue1 - 1, 'months')
                  .format('YYYY-MM') + '-01'
              )
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          }
          if (relative.unit == 'Year') {
            date[0] =
              _this
                .moment()
                .subtract(unitValue0, 'years')
                .format('YYYY') + '-01-01'
            date[1] = _this
              .moment(
                _this
                  .moment()
                  .subtract(unitValue1 - 1, 'years')
                  .format('YYYY') + '-01-01'
              )
              .subtract(1, 'days')
              .format('YYYY-MM-DD')
          }
        } else {
          const defines0_value = defines[0].value
          const defines1_value = defines[1].value
          if (time.relative.unit == 'Week') {
            date[0] = _this
              .moment()
              .weekday(-8 + Number(defines0_value))
              .format('YYYY-MM-DD')
            date[1] = _this
              .moment()
              .weekday(defines1_value - 1)
              .format('YYYY-MM-DD')
          }
          if (time.relative.unit == 'Month') {
            const lastMonthDays = _this
              .moment()
              .subtract(1, 'months')
              .daysInMonth()
            const curMonthDays = _this.moment().daysInMonth()

            let day0 =
              Number(defines0_value) > 9 ? defines0_value : Number(defines0_value) > 0 ? '0' + defines0_value : lastMonthDays + Number(defines0_value) + 1
            let day1 =
              Number(defines1_value) > 9 ? defines1_value : Number(defines1_value) > 0 ? '0' + defines1_value : curMonthDays + Number(defines1_value) + 1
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
              defines0_value
            date[1] = _this.moment().format('YYYY') + '-' + defines1_value
          }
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
}

export default commJs1
