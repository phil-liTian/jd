<template>
  <view>
    <!-- 日期 -->
    <view class="calendar-modal">
      <view class="picker-modal-inner">
        <!-- 周 -->
        <view class="calendar-week-days">
          <view v-for="(item, index) in calendar.weeks" :key="index" class="calendar-week-day calendar-day-weekend">{{ item }}</view>
        </view>
        <!-- 日期 -->
        <view class="calendar-months">
          <view class="calendar-months-wrapper">
            <swiper class="calendar-swiper" duration="300" :circular="true" @change="_calendarSwiperChange" :current="currentIdx">
              <swiper-item v-for="(month, monthIdx) in calendar.days" :key="monthIdx">
                <view class="calendar-month">
                  <view v-for="(week, idx1) in month" :key="idx1" class="calendar-row">
                    <view
                      v-for="(item1, idx2) in week"
                      :key="idx2"
                      @tap="_tapDay"
                      :data-year="item1.year"
                      :data-month="item1.month"
                      :data-day="item1.day"
                      :data-selected="item1.isSelected"
                      :data-disabled="item1.isDisabled"
                      :data-date="item1.year + '-' + item1.month + '-' + item1.day"
                      :class="
                        'calendar-day' +
                        (item1.isPrevDay ? ' calendar-day-prev' : '') +
                        '' +
                        (item1.isNextDay ? ' calendar-day-next ' : '') +
                        '' +
                        (item1.isWeekend ? ' calendar-day-weekend' : '') +
                        '' +
                        (item1.isDisabled ? ' calendar-day-disabled' : ' calendar-day-normal') +
                        '' +
                        (item1.isToDay && isSigninProps ? ' calendar-day-today calendar-day-selected' : '') +
                        '' +
                        (item1.isSelected ? ' calendar-day-selected' : '') +
                        '' +
                        (item1.isStart ? ' calendar-group-start' : '') +
                        '' +
                        (item1.isCenter ? ' calendar-group-center' : '') +
                        '' +
                        (item1.isEnd ? ' calendar-group-end' : '')
                      "
                    >
                      <view class="day-value">{{ item1.day }}</view>
                    </view>
                  </view>
                </view>
              </swiper-item>
            </swiper>
          </view>
        </view>
        <view class="disabled-mask"></view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
        isSigninProps: false,
        //今天是否签到
        hiddenCanlender: true,
        activeDaysProps: [],
        continuousDays: [],
        currentIdx: 0,
        selectedDate: '',
        calendar: {
          year: '',
          month: '',
          monthName: '',
          weeks: ['日', '一', '二', '三', '四', '五', '六'],
          day: '',
          days: [],
          months: [],
        },
        idx2: '',
        idx1: '',
        monthIdx: '',
      }
    },

    components: {},
    props: {
      //可点击的日期
      activeDays: {
        type: Array,
        default: () => [],
      },
      isSignin: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      activeDays: {
        handler: function (val) {
          // this.setData({
          //   selectedDate: '',
          //   activeDaysProps: val.sort(this._sortUpDate),
          // })
          this.selectedDate = ''
          this.activeDaysProps = val
        },
        immediate: true,
        deep: true,
      },
      isSignin: {
        handler: function (val) {
          this.isSigninProps = val
        },
        immediate: true,
      },
    },
    methods: {
      _removeAllSelect() {
        this.hiddenCanlender = true
        if (this.selectedDate === '') return
        this.selectedDate = ''
        this.$emit('select', {
          detail: {
            date: '',
          },
        })
      },

      _sortUpDate(a, b) {
        return Date.parse(a) - Date.parse(b)
      },

      _filterContinuousDate(arr) {
        if (arr.length == 0 || arr.length == 1) return []
        const result = []
        let current = [arr[0]]
        let times1 = new Date(arr[0].split('-').join('/'))

        for (let i = 1, len = arr.length; i < len; i++) {
          const times2 = new Date(arr[i].split('-').join('/'))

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
        this.continuousDays = this._filterContinuousDate(this.activeDaysProps)

        if (this.selectedDate) {
          this._initData(this.selectedDate)
        } else {
          const date = new Date()
          const year = date.getFullYear()
          const month = date.getMonth() + 1
          const day = date.getDate()

          this._initData(`${year}-${month}-${day}`)
        }
      },

      _initData(date) {
        const arr = date.split('-')
        const year = parseInt(arr[0])
        const month = parseInt(arr[1])
        const day = parseInt(arr[2])
        const currentMonth = date
        const prevMonth = this.getSiblingsMonth('prev', date)
        const nextMonth = this.getSiblingsMonth('next', date)
        const prev = prevMonth.split('-')
        const next = nextMonth.split('-')

        const prevMonthDays = this._setCalendarData({
          year: parseInt(prev[0]),
          month: parseInt(prev[1]),
        })

        const currentMonthDays = this._setCalendarData({
          year: year,
          month: month,
        })

        const nextMonthDays = this._setCalendarData({
          year: parseInt(next[0]),
          month: parseInt(next[1]),
        })

        let days = []

        if (this.currentIdx == 0) {
          this.calendar.months = [currentMonth, nextMonth, prevMonth]
          days = [currentMonthDays, nextMonthDays, prevMonthDays]
        } else if (this.currentIdx == 1) {
          this.calendar.months = [prevMonth, currentMonth, nextMonth]
          days = [prevMonthDays, currentMonthDays, nextMonthDays]
        } else if (this.currentIdx == 2) {
          this.calendar.months = [nextMonth, prevMonth, currentMonth]
          days = [nextMonthDays, prevMonthDays, currentMonthDays]
        }
        this.calendar.year = year
        this.calendar.month = month
        this.calendar.day = day
        this.calendar.monthName = this.getMonthName(month - 1)
        this.calendar.days = days
      },

      _setCalendarData(obj) {
        const dayWeekStart = new Date(obj.year, obj.month - 1, 1).getDay()
        const lastMonthDays = []

        for (let i = dayWeekStart - 1; i >= 0; i--) {
          lastMonthDays.push({
            year: obj.year,
            month: obj.month - 1,
            day: new Date(obj.year, obj.month - 1, -i).getDate(),
            isPrevDay: true,
          })
        }

        const currentMonthDays = []
        const totalDays = new Date(obj.year, obj.month, 0).getDate()

        for (let i = 1; i <= totalDays; i++) {
          currentMonthDays.push({
            year: obj.year,
            month: obj.month,
            day: i,
          })
        }

        const nextMonthDays = []
        var nextDisplayDay = 6 * 7 - currentMonthDays.length - lastMonthDays.length

        for (let i = 1; i <= nextDisplayDay; i++) {
          nextMonthDays.push({
            year: obj.year,
            month: obj.month + 1,
            day: i,
            isNextDay: true,
          })
        }

        let calendar = []
        calendar = calendar.concat(lastMonthDays, currentMonthDays, nextMonthDays)
        const days = []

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
        const year = obj.year
        const month = obj.month
        const day = obj.day
        const d = new Date()
        const nowYear = d.getFullYear()
        const nowMonth = d.getMonth() + 1
        const nowDay = d.getDate()
        obj.isDisabled = true
        obj.isWeekend = false
        obj.isToDay = false
        obj.isSelected = false
        obj.isStart = false
        obj.isCenter = false
        obj.isEnd = false
        const curWeek = new Date(year, month - 1, day).getDay()

        if (curWeek == 0 || curWeek == 6) {
          obj.isWeekend = true
        }

        if (year == nowYear && month == nowMonth && day == nowDay) {
          obj.isToDay = true
        }

        if (`${year}-${month}-${day}` == this.selectedDate) {
          obj.isSelected = true
        }

        const c_date = `${year}-${month < 10 ? '0' + month : month}-${day < 10 ? '0' + day : day}`

        for (const item of this.activeDaysProps) {
          if (item == c_date) {
            obj.isDisabled = false
          }
        }

        for (const item of this.continuousDays) {
          if (item.includes(c_date)) {
            const i = item.indexOf(c_date)
            const len = item.length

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
        this.hiddenCanlender = true
        this.$emit('cancel')
      },

      showCalendar() {
        // this.setData({
        //   hiddenCanlender: false,
        // })
        this._initCalendar()
      },

      _tapDay(e) {
        return
        // let disabled = e.currentTarget.dataset.disabled,
        //   date = e.currentTarget.dataset.date // if (disabled) return

        // this.markSelectedDay(date)
        // this.setData({
        //   hiddenCanlender: true,
        // })
        // this.$emit('select', {
        //   detail: {
        //     date: date,
        //   },
        // })
      },

      _reduceYear() {
        if (this.calendar.year == 0) return
        const year = this.calendar.year - 1
        const month = this.calendar.month
        const day = this.calendar.day

        this._switchSwiperIdx('left')

        this._initData(`${year}-${month}-${day}`)
      },

      _reduceMonth() {
        const year = this.calendar.year
        const month = this.calendar.month
        const day = this.calendar.day
        const prev = this.getSiblingsMonth('prev', `${year}-${month}-${day}`)

        this._switchSwiperIdx('left')

        this._initData(prev)
      },

      _addYear() {
        const year = this.calendar.year + 1
        const month = this.calendar.month
        const day = this.calendar.day

        this._switchSwiperIdx('right')

        this._initData(`${year}-${month}-${day}`)
      },

      _addMonth() {
        const year = this.calendar.year
        const month = this.calendar.month
        const day = this.calendar.day
        const next = this.getSiblingsMonth('next', `${year}-${month}-${day}`)

        this._switchSwiperIdx('right')

        this._initData(next)
      },

      _calendarSwiperChange(e) {
        this.currentIdx = e.detail.current
        const date = this.calendar.months[this.currentIdx]

        this._initData(date)
      },

      _switchSwiperIdx(direction) {
        const idx = this.currentIdx
        const maxIdx = this.calendar.days.length - 1

        if (direction == 'left') {
          this.currentIdx = idx == 0 ? maxIdx : idx - 1
        } else if (direction == 'right') {
          this.currentIdx = idx == maxIdx ? 0 : idx + 1
        }
      },

      markSelectedDay(day) {
        if (day == '') return
        let isFound = false
        const arr = this.calendar.days[this.currentIdx]

        for (const item of arr) {
          for (const item2 of item) {
            if (`${item2.year}-${item2.month}-${item2.day}` == day) {
              item2.isSelected = true
              isFound = true
            } else {
              item2.isSelected = false
            }
          }
        }

        if (!isFound) return
        this.selectedDate = day
      },

      getSiblingsMonth(type, date) {
        const arr = date.split('-')
        let year = parseInt(arr[0])
        let month = parseInt(arr[1])
        let day = parseInt(arr[2])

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

        const days = new Date(year, month, 0).getDate()
        if (day > days) day = days
        return `${year}-${month}-${day}`
      },

      getMonthName(month) {
        const monthName = ['一月', '二月', '三月', '四月', '五月', '六月', '七月', '八月', '九月', '十月', '十一月', '十二月']
        return monthName[month]
      },
    },
  }
</script>
<style lang="scss" scoped>
  .calendar-modal {
    position: relative;
    z-index: 100;
  }

  .calendar-toolbar {
    background-color: #f8f8f8;
    height: 88rpx;
    line-height: 88rpx;
    display: flex;
    align-items: center;
  }

  .calendar-bar-inner {
    flex: 1;
  }

  .calendar-bar {
    display: inline-block;
    width: 50%;
    text-align: center;
  }

  .calendar-bar .calendar-prev-year,
  .calendar-bar .calendar-prev-month {
    display: inline-block;
    padding: 0 30rpx 0 22rpx;
    height: 100%;
    color: #444;
  }

  .calendar-bar .calendar-next-year,
  .calendar-bar .calendar-next-month {
    display: inline-block;
    padding: 0 22rpx 0 30rpx;
    height: 100%;
    color: #444;
  }

  .calendar-bar .arrow {
    position: relative;
    display: inline-block;
    vertical-align: middle;
    width: 18rpx;
    height: 18rpx;
    border: 2rpx #999 solid;
    border-color: transparent #999 #999 transparent;
    transform: rotate(-45deg);
  }

  .calendar-bar .calendar-prev-year .arrow,
  .calendar-bar .calendar-prev-month .arrow {
    transform: rotate(-225deg);
  }

  .calendar-bar .current-year-value,
  .calendar-bar .current-month-value {
    display: inline-block;
    vertical-align: middle;
    min-width: 110rpx;
    font-size: 32rpx;
    border: 2rpx solid transparent;
  }

  .calendar-swiper {
    height: 100%;
  }

  .picker-modal-inner {
    padding-bottom: var(--safe-bottom);
  }

  .calendar-week-days {
    display: flex;
    font-size: 32rpx;
    color: #333;
    padding: 16rpx 0;
  }

  .calendar-week-day {
    flex: 1;
    line-height: 44rpx;
    text-align: center;
  }

  .calendar-months {
    height: 476rpx;
  }

  .calendar-months-wrapper {
    position: relative;
    width: 100%;
    height: 100%;
    transition: 0.3s;
  }

  .calendar-month {
    display: flex;
    -webkit-box-orient: vertical;
    flex-direction: column;
    width: 100%;
    height: 100%;
    position: absolute;
    left: 0;
    top: 0;
  }

  .calendar-row {
    position: relative;
    display: flex;
    flex-shrink: 1;
    height: 16.66666667%;
  }

  .calendar-day {
    position: relative;
    display: flex;
    align-items: center;
    box-sizing: border-box;
    width: calc(100% / 7);
    font-size: 30rpx;
    text-align: center;
    justify-content: center;
  }

  .calendar-day .day-value {
    display: inline-block;
    width: 60rpx;
    height: 60rpx;
    line-height: 60rpx;
    box-sizing: border-box;
  }

  .calendar-day:not(.calendar-day-disabled) .day-value {
    background-color: #fff7ed;
    border-radius: 100%;
  }

  .calendar-day.calendar-day-today .day-value {
    line-height: 56rpx;
    border-radius: 100%;
  }

  .calendar-day.calendar-day-disabled .day-value {
    color: #b3b3b3;
  }

  .calendar-day.calendar-day-selected .day-value {
    border-radius: 100%;
    background-image:$btn-bg;
    box-shadow: 0 4rpx 4rpx #ccc;
    border: 4rpx #fff solid;
    color: #fff;
    line-height: 52rpx;
  }

  .calendar-day.calendar-day-next,
  .calendar-day.calendar-day-prev {
    /* visibility: hidden; */
  }

  .calendar-group-center .day-value::after,
  .calendar-group-start .day-value::after,
  .calendar-group-center .day-value::before,
  .calendar-group-end .day-value::before {
    content: '';
    position: absolute;
    top: 50%;
    width: 50%;
    height: 60rpx;
    transform: translateY(-50%);
    border-color: transparent;
    background-color: #fff7ed;
    z-index: -1;
  }

  .calendar-group-center .day-value::before,
  .calendar-group-end .day-value::before {
    left: 0;
  }

  .calendar-group-center .day-value::after,
  .calendar-group-start .day-value::after {
    right: 0;
  }

  .remove-btn {
    padding: 0 26rpx;
    font-size: 28rpx;
    width: 110rpx;
    text-align: center;
  }

  .disabled-mask {
    position: absolute;
    top: 0;
    left: 0;
    width: 100%;
    height: 100%;
    z-index: 2;
  }
</style>
