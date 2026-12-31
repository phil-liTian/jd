<template>
  <div class="kuan-calendar">
    <div class="calendar-toolbar">
      <!-- <i @click="renderPreYear" class="iconfont icon-doubleleft"></i>
      <i @click="renderPreMonth" class="iconfont icon-left"></i>
      <div class="current-date">{{ y }}-{{ m }}</div>
      <i @click="renderNextMonth" class="iconfont icon-right"></i>
      <i @click="renderNextYear" class="iconfont icon-doubleright"></i> -->
      <div class="calendar-bar-inner">
        <div class="calendar-bar">
          <div class="calendar-year-picker">
            <div class="link calendar-prev-year" @click="renderPreYear"><span class="arrow"></span></div>
            <div class="current-year-value">{{ yearAndMonth.syear }}</div>
            <div class="link calendar-next-year" @click="renderNextYear"><span class="arrow"></span></div>
          </div>
        </div>
        <div class="calendar-bar">
          <div class="calendar-month-picker">
            <div class="link calendar-prev-month" @click="renderPreMonth"><span class="arrow"></span></div>
            <div class="current-month-value">{{ yearAndMonth.smonth }}</div>
            <div class="link calendar-next-month" @click="renderNextMonth"><span class="arrow"></span></div>
          </div>
        </div>
      </div>
    </div>

    <div class="weeks">
      <div v-for="week in weeks" :key="week" class="week">{{ week }}</div>
    </div>
    <div class="calendar-item">
      <div
        v-for="item in days"
        :key="`${item.month}${item.day}`"
        :class="{ prev: item.isPre, notCanSelect: !item.canSelect, next: item.isNext, today: item.isNow, active: isActive(item) }"
        class="day-item"
        @click="itemClick(item)"
      >
        <div class="day" v-if="!item.isPre && !item.isNext">{{ item.day }}</div>
        <div class="soldout" v-if="item.IsSoldOut">已售罄</div>
      </div>
    </div>
    <!-- <CalendarItem :mode="mode" :value="valueArr" @click="select" :year="y" :month="m" :activeDays="activeDays"></CalendarItem> -->
  </div>
</template>

<script>
import { toDate, getMonthDays, fixZero } from '@/utils/calendar.js'

export default {
  name: 'calendar',
  components: {},
  props: {
    mode: {
      validator(value) {
        return ['single', 'multiple', 'range'].includes(value)
      },
      default: 'single',
    },
    yearAndMonth: {
      type: Object,
      default: () => {},
    },
    activeDays: {
      type: Array,
      default: () => [],
    },
  },
  data() {
    return {
      value: [],
      weeks: ['日', '一', '二', '三', '四', '五', '六'],
      days: this.isOnActive(),
      selectedDays: [],
      allDays: [
        // { '2021': [{ '5': [{ date: '2021 - 05 - 01' }] }, { '6': [{ date: '2021 - 06 - 01' }] }, { '7': [{ date: '2021 - 07 - 01' }] }] },
        // { '2022': [{ '5': [{ date: '2022 - 05 - 01' }] }, { '6': [{ date: '2022 - 06 - 01' }] }, { '7': [{ date: '2022 - 07 - 01' }] }] },
      ], //[year:month:[days]]//用于处理跨月 跨年选择日期选择
      // year: nowYear,
      // month: nowMonth,
    }
  },
  computed: {
    valueArr() {
      return this.mode === 'single' ? [this.value] : this.value
    },
  },
  watch: {
    activeDays(newVale, oldvalue) {
      this.values = []
      this.days = this.isOnActive(newVale)
    },
  },
  methods: {
    init() {
      this.days = this.isOnActive([])
    },
    isOnActive() {
      let nowMonthDays = getMonthDays({ year: this.yearAndMonth.syear, month: this.yearAndMonth.smonth })
      this.activeDays.forEach(itemOn => {
        nowMonthDays.forEach(item => {
          if (`${item.year}-${fixZero(item.month)}-${fixZero(item.day)}` == itemOn.Date) {
            item.canSelect = true && !itemOn.IsSoldOut
            item.IsSoldOut = itemOn.IsSoldOut
            item.Remain = itemOn.Remain
            item.Price = itemOn.Price
            item.Date = itemOn.Date
          }
        })
      })
      //  this.handleAllDays({ year: this.yearAndMonth.syear, month: this.yearAndMonth.smonth, days: nowMonthDays })
      return nowMonthDays
    },
    handleAllDays(handleObj) {
      let arr = !!this.allDays ? this.allDays : []
      if (arr?.length > 0) {
        arr?.forEach(item => {
          if (!!item[handleObj.year]) {
            //包含某一年的
            if (!!item[handleObj.year][handleObj.month]) {
              //包含某一个月
              item[handleObj.year][handleObj.month] = handleObj.days
            } else {
              item[handleObj.year][handleObj.month].push(handleObj.days)
            }
            // item[handleObj.year][handleObj.month].map(itemMonth => {
            //   if (!!itemMonth[handleObj.month]) {
            //     //包含某一个月

            //   } else {
            //     itemMonth[handleObj.month].push(handleObj.days)
            //   }
            // })
          } else {
            //不包含某一年
            ;[`item[${handleObj.year}]`].push(JSON.parse(`{"${handleObj.month}":${JSON.stringify(handleObj.days)}}`))
          }
        })
      } else {
        arr.push(JSON.parse(`{"${handleObj.year}":{"${handleObj.month}": ${JSON.stringify(handleObj.days)}}}`))
      }
      this.allDays = arr
      console.log(arr)
    },
    itemClick(item) {
      if (item.isPre || item.isNext || !item.canSelect) return
      this.select(item)
    },
    isActive(item) {
      const { value } = this
      if (['single', 'multiple'].includes(this.mode)) {
        return value.includes(`${item.year}-${fixZero(item.month)}-${fixZero(item.day)}`)
      }
      if (this.mode === 'range') {
        if (!value.length) return false
        let [preSelect, nextSelect] = value
        if (!nextSelect) nextSelect = preSelect
        const itemDate = new Date(item.year, item.month - 1, item.day)
        let preDay = toDate(preSelect.Date)
        let nexDay = toDate(nextSelect.Date)
        let isAc = itemDate >= preDay && itemDate <= nexDay
        if (isAc && !this.judgeseArray(item) && value.length > 1) {
          this.selectedDays.push(item)
          let dayLength = (nexDay - preDay) / (1000 * 60 * 60 * 24)
          if (this.selectedDays.length == dayLength + 1) {
            this.$emit('input', this.selectedDays)
          }
        }
        return isAc
      }
    },
    judgeseArray(item) {
      return this.selectedDays.some(items => items.day == item.day)
    },
    select(e) {
      let values = [...this.value]
      switch (this.mode) {
        // case 'single':
        //   this.$emit('input', e)
        //   break
        // case 'multiple':
        //   if (values.includes(e)) {
        //     this.$emit(
        //       'input',
        //       values.filter(item => item !== e),
        //     )
        //   } else {
        //     values.push(e)
        //     this.$emit('input', values)
        //   }
        //   break
        case 'range':
          if (values.length === 1) {
            const select = values[0].Date
            if (toDate(select) > toDate(e.Date)) {
              values.unshift(e)
            } else {
              values.push(e)
            }
          } else {
            values = [e]
          }
          this.selectedDays = []
          this.value = values
          if (values.length == 1) {
            this.$emit('input', this.value)
          }
          break
        default:
          console.error('mode类型错误')
      }
    },
    renderPreYear() {
      this.yearAndMonth.syear -= 1
      this.$emit('HandleYearAndMonth', { syear: this.yearAndMonth.syear, smonth: this.yearAndMonth.smonth })
    },
    renderNextYear() {
      this.yearAndMonth.syear += 1
      this.$emit('HandleYearAndMonth', { syear: this.yearAndMonth.syear, smonth: this.yearAndMonth.smonth })
    },
    renderPreMonth() {
      if (this.yearAndMonth.smonth === 1) {
        this.yearAndMonth.syear = this.yearAndMonth.syear - 1
        this.yearAndMonth.smonth = 12
      } else {
        this.yearAndMonth.smonth -= 1
      }
      this.init()
      this.$emit('HandleYearAndMonth', { syear: this.yearAndMonth.syear, smonth: this.yearAndMonth.smonth })
    },
    renderNextMonth() {
      if (this.yearAndMonth.smonth === 12) {
        this.yearAndMonth.syear = this.yearAndMonth.syear + 1
        this.yearAndMonth.smonth = 1
      } else {
        this.yearAndMonth.smonth += 1
      }
      this.$emit('HandleYearAndMonth', { syear: this.yearAndMonth.syear, smonth: this.yearAndMonth.smonth })
    },
  },
}
</script>

<style lang="scss" scoped>
@import '~@/assets/advertisement/css/_variables';
$main-color: #3f8de2;

.kuan-calendar {
  width: 100%;
  max-width: 100%;
  border-radius: 4px;
  box-shadow: 0 0 5px rgba(0, 0, 0, 0.18);
  background: white;
  margin-top: 15px;
}
.calendar-toolbar {
  background-color: #f8f8f8;
  height: 44px;
  line-height: 44px;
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
  .calendar-prev-year,
  .calendar-prev-month {
    display: inline-block;
    padding: 0 15px 0 11px;
    height: 100%;
    color: #444;
  }
  .calendar-next-year,
  .calendar-next-month {
    display: inline-block;
    padding: 0 11px 0 15px;
    height: 100%;
    color: #444;
  }
  .arrow {
    position: relative;
    display: inline-block;
    vertical-align: middle;
    width: 9px;
    height: 9px;
    border: 1px #999 solid;
    border-color: transparent #999 #999 transparent;
    transform: rotate(-45deg);
  }
  .calendar-prev-year .arrow,
  .calendar-prev-month .arrow {
    transform: rotate(-225deg);
  }
  .current-year-value,
  .current-month-value {
    display: inline-block;
    vertical-align: middle;
    min-width: 55px;
    font-size: 16px;
    border: 1px solid transparent;
  }
}

.weeks {
  display: flex;
  border-bottom: 1px solid #eee;
  font-size: 12px;
  color: #666;
  padding: 5px 0;
  .week {
    flex: 1;
    text-align: center;
  }
}
.calendar-item {
  display: flex;
  flex-wrap: wrap;
  margin: 0 auto;
  padding: 5px;
}
.day {
  width: 22px;
  height: 22px;
  line-height: 22px;
  border-radius: 12px;
  box-sizing: border-box;
  display: flex;
  align-items: center;
  justify-content: center;
}
.day-item {
  width: 14.2857%;
  text-align: center;
  font-size: 14px;
  height: 28px;
  color: #555;
  line-height: 1;
  padding: 2px 0;
  display: flex;
  flex-direction: column;
  margin-top: 5px;
  align-items: center;
  box-sizing: border-box;
  height: 44px;
  cursor: pointer;
  &:hover {
    .day {
      background: #eef4fc;
    }
  }
  .soldout {
    background: #909399;
    border-radius: 14px;
    font-size: 7px;
    color: #fff;
    height: 10px;
    width: 28px;
    display: flex;
    align-items: center;
    justify-content: center;
  }
  &.prev,
  &.notCanSelect,
  &.next {
    color: #ccc;
    font-weight: normal;
    cursor: default;
  }
  &.today {
    .day {
      border: 1px solid $main-color;
      color: $main-color;
    }
  }
  &.active {
    .day {
      color: #fff;
      background: $main-color;
    }
  }
}
</style>
