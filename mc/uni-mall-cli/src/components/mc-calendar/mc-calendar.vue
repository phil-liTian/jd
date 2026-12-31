<template>
  <!--components/mc-canlender_xtd/mc-canlender_xtd.wxml-->
  <view @touchmove.stop.prevent="preventTouchMove">
    <!-- 蒙层 -->
    <view class="calendar-mask" :hidden="hiddenCanlender" @tap="_tapMask"></view>
    <!-- 日期 -->
    <view :class="'calendar-modal' + (!hiddenCanlender ? ' in' : '')">
      <view class="calendar-toolbar">
        <!-- <view class="remove-btn" bindtap="_removeAllSelect">清空</view> -->
        <view class="calendar-bar-inner">
          <view class="calendar-bar">
            <view class="calendar-year-picker">
              <view class="link calendar-prev-year" @tap="_reduceYear"><text class="arrow"></text></view>
              <view class="current-year-value">{{ calendar.year }}</view>
              <view class="link calendar-next-year" @tap="_addYear"><text class="arrow"></text></view>
            </view>
          </view>
          <view class="calendar-bar">
            <view class="calendar-month-picker">
              <view class="link calendar-prev-month" @tap="_reduceMonth"><text class="arrow"></text></view>
              <view class="current-month-value">{{ calendar.monthName }}</view>
              <view class="link calendar-next-month" @tap="_addMonth"><text class="arrow"></text></view>
            </view>
          </view>
        </view>
        <!-- <view class="remove-btn"></view> -->
      </view>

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
                        (item1.isToDay ? ' calendar-day-today' : '') +
                        '' +
                        (item1.isWeekend ? ' calendar-day-weekend' : '') +
                        '' +
                        (item1.isDisabled ? ' calendar-day-disabled' : ' calendar-day-normal') +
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
                      <view :class="item1.bgClass"></view>
                      <view :class="(item1.IsSignIn ? 'day-value-select' : 'day-value') + '' + (item1.isToDay ? ' today' : '')">{{ item1.day }}</view>
                      <text class="sign-up" v-if="item1.IsSignIn">已报名</text>
                    </view>
                  </view>
                </view>
              </swiper-item>
            </swiper>
          </view>
        </view>
      </view>
    </view>
  </view>
</template>

<script>
  export default {
    data() {
      return {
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
        getActiveDays: false,
        activityDateList: [],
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
      initActiveDays: {
        type: Boolean,
        default: false,
      },
    },
    watch: {
      activeDays: {
        handler: function (val) {
          this.selectedDate = ''
          //this.activeDaysProps = val.sort(this._sortUpDate)
          this.activeDaysProps = val
        },
        immediate: true,
        deep: true,
      },
      initActiveDays: {
        handler: function (val) {
          this.getActiveDays = val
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

        const list = this.activityDateList

        if (list.length > 0) {
          for (var i in list) {
            for (var n in days) {
              for (var m in days[n]) {
                for (var x in days[n][m]) {
                  const showDate = this.$common.dateFormat(days[n][m][x].showDate, 'yyyy/MM/dd')

                  if (showDate == list[i].date) {
                    days[n][m][x].IsSignIn = list[i].IsSignIn
                    days[n][m][x].bgClass = list[i].bgClass
                  }
                }
              }
            }
          }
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
            showDate: obj.year + '/' + (obj.month - 1) + '/' + new Date(obj.year, obj.month - 1, -i).getDate(),
          })
        }

        const currentMonthDays = []
        const totalDays = new Date(obj.year, obj.month, 0).getDate()

        for (let i = 1; i <= totalDays; i++) {
          currentMonthDays.push({
            year: obj.year,
            month: obj.month,
            day: i,
            showDate: obj.year + '/' + obj.month + '/' + i,
          })
        }

        const nextMonthDays = []
        const nextDisplayDay = 6 * 7 - currentMonthDays.length - lastMonthDays.length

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

      showCalendar(categoryID, subCategoryID) {
        this.hiddenCanlender = false
        this.activityDateList = []
        this._initCalendar()

        if (this.getActiveDays) {
          this.getActivityCalendarSignList(categoryID, subCategoryID)
        }
      },

      async getActivityCalendarSignList(categoryID, subCategoryID) {
        var self = this
        var postData = {
          MallID: this.$store.getters.mid,
          CategoryID: categoryID,
          SubCategoryID: subCategoryID,
        }
        const res = await this.$axios({
          url: `api/hui/activity/GetActivityCalendarSignList`,
          data: postData,
        })
        if (res.m === 1 && !this.$common.isNullOrEmpty(res.d)) {
          const list = res.d

          for (var i = 0; i < list.length; i++) {
            const date = self.$common.dateFormat(list[i].ShowDate, 'yyyy/MM/dd')
            list[i].date = date

            if (list[i].IsShowBG) {
              if (i == 0) {
                if (list[i + 1].IsShowBG) {
                  list[i].bgClass = 'calendar-day-start'
                } else {
                  list[i].bgClass = 'calendar-day-only'
                }
              } else {
                if (list[i - 1].IsShowBG) {
                  list[i].bgClass = 'calendar-day-middle'

                  if (i < list.length - 1) {
                    if (!list[i + 1].IsShowBG) {
                      list[i].bgClass = 'calendar-day-end'
                    }
                  } else {
                    list[i].bgClass = 'calendar-day-end'
                  }
                } else {
                  list[i].bgClass = 'calendar-day-start'

                  if (i < list.length - 1) {
                    if (!list[i + 1].IsShowBG) {
                      list[i].bgClass = 'calendar-day-only'
                    }
                  } else {
                    list[i].bgClass = 'calendar-day-only'
                  }
                }
              }
            } else {
              list[i].bgClass = ''
            }
          }
          self.activityDateList = list
          self.initActiveDay()
        }
      },

      initActiveDay() {
        const calendar = this.calendar
        const list = this.activityDateList

        if (list.length > 0) {
          for (var i in list) {
            for (var n in calendar.days) {
              for (var m in calendar.days[n]) {
                for (var x in calendar.days[n][m]) {
                  const showDate = this.$common.dateFormat(calendar.days[n][m][x].showDate, 'yyyy/MM/dd')

                  if (showDate == list[i].date) {
                    calendar.days[n][m][x].IsSignIn = list[i].IsSignIn
                    calendar.days[n][m][x].bgClass = list[i].bgClass
                  }
                }
              }
            }
          }
          this.calendar = calendar
        }
        this.$forceUpdate()
      },

      _tapDay(e) {
        //const disabled = e.currentTarget.dataset.disabled
        const date = e.currentTarget.dataset.date // if (disabled) return

        this.markSelectedDay(date)
        this.hiddenCanlender = true
        this.$emit('select', {
          detail: {
            date: date,
          },
        })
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
  .calendar-mask {
    position: fixed;
    left: 0;
    top: 0;
    width: 100%;
    height: 100%;
    z-index: 1200;
    background: rgba(51, 51, 51, 0.6);
    opacity: 0;
    animation: in 0.5s forwards;
  }

  @keyframes in {
    0% {
      opacity: 0;
    }
    100% {
      opacity: 1;
    }
  }

  .calendar-modal {
    position: fixed;
    left: 0;
    bottom: -100%;
    width: 100%;
    z-index: 1201;
    background-color: #fff;
    transition: all 0.3s ease-in;
    visibility: hidden;
  }

  .calendar-modal.in {
    visibility: visible;
    bottom: 0;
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
    color: #999;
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

  .calendar-day .day-value-select {
    display: inline-block;
    width: 60rpx;
    height: 60rpx;
    line-height: 60rpx;
    box-sizing: border-box;
    color: $theme-color;
  }

  .calendar-day .today {
    border-radius: 50%;
    border: 2rpx solid $theme-color;
  }

  .calendar-day .sign-up {
    position: absolute;
    font-size: 18rpx;
    top: 62rpx;
    color: #fff;
    background-color: $theme-color;
    border-radius: 45rpx;
    border: 0;
    padding: 4rpx 8rpx 4rpx 8rpx;
    margin-top: 3rpx;
  }

  .calendar-day-start {
    position: absolute;
    width: 100%;
    height: 75%;
    background-color: $theme-opacity-color;
    border-radius: 45rpx 0rpx 0rpx 45rpx;
  }

  .calendar-day-middle {
    position: absolute;
    width: 100%;
    height: 75%;
    background-color: $theme-opacity-color;
    border-radius: 0rpx 0rpx 0rpx 0rpx;
  }
  .calendar-day-end {
    position: absolute;
    width: 100%;
    height: 75%;
    background-color: $theme-opacity-color;
    border-radius: 0rpx 45rpx 45rpx 0rpx;
  }

  .calendar-day-only {
    position: absolute;
    width: 100%;
    height: 75%;
    background-color: $theme-opacity-color;
    border-radius: 45rpx 45rpx 45rpx 45rpx;
  }

  .calendar-day.calendar-day-today .day-value {
    line-height: 56rpx;
    border-radius: 100%;
  }

  .calendar-day.calendar-day-selected .day-value {
    border-radius: 100%;
    background-color: $theme-color;
    border-radius: 100%;
    color: #fff;
    border: 0;
  }

  .calendar-day.calendar-day-selected .day-value-select {
    border-radius: 100%;
    background-color: $theme-color;
    border-radius: 100%;
    color: #fff;
    border: 0;
  }

  /* .calendar-day.calendar-day-disabled .day-value{
          color: #b3b3b3;
        } */

  .calendar-day.calendar-day-next,
  .calendar-day.calendar-day-prev {
    visibility: hidden;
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
</style>
