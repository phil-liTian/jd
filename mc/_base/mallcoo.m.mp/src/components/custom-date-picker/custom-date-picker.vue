<template>
  <div v-if="isShow">
    <div @touchmove.stop.prevent="preventTouchMove" class="mask" @click="hide"></div>
    <div @touchmove.stop.prevent="preventTouchMove" class="picker-date-model" :class="{ in: isMove }">
      <div>
        <div class="picker-date-title">选择时间段</div>
        <div class="picker-date-actionbar">
          <div class="picker-time-items">
            <div :class="'picker-time-item' + (pickerIndex === 0 ? ' active' : '')" @click="handleClickDate(0)">
              {{ startDate }}
            </div>
            <div class="picker-time-item-text">至</div>
            <div :class="'picker-time-item' + (pickerIndex === 1 ? ' active' : '')" @click="handleClickDate(1)">
              {{ endDate }}
            </div>
          </div>
          <div class="picker-tab-items">
            <div class="picker-tab-item" v-for="(item, index) in selectList" :key="index" :data-type="item.type" @click="handleSelectType">
              {{ item.name }}
            </div>
          </div>
        </div>
        <div class="picker-date-pickerview">
          <wx-picker-view
            v-if="years.length && months.length && days.length"
            class="wx-picker-view"
            indicator-style="height: 30px;"
            :value="pickerValue"
            @change="datePickerChange"
          >
            <wx-picker-view-column class="picker-view-column"
              ><div v-for="(item, index1) in years" :key="index1" class="picker-view-column-view">{{ item }}年</div></wx-picker-view-column
            >
            <wx-picker-view-column class="picker-view-column"
              ><div v-for="(item, index1) in months" :key="index1" class="picker-view-column-view">{{ item }}月</div></wx-picker-view-column
            >
            <wx-picker-view-column class="picker-view-column"
              ><div v-for="(item, index1) in days" class="picker-view-column-view" :key="index1">{{ item }}日</div></wx-picker-view-column
            >
          </wx-picker-view>
        </div>
      </div>
      <div>
        <div class="bottom-tip bottom-tip--primary font12 text-left">提示：查询跨度最长不超过3个月</div>
        <div class="bill-bottom-btns">
          <button class="bill-bottom-btn font14" @click="handleConfirm">确定</button>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import moment from "moment"
import common_ad from "../../utils/common_ad"
export default {
  data() {
    return {
      isShow: false,
      isMove: false,
      startDate: "",
      endDate: "",
      pickerValue: [0, 0, 0],
      pickerIndex: 0,
      selectList: [
        {
          name: "本周",
          type: 1,
        },
        {
          name: "上周",
          type: 2,
        },
        {
          name: "本月",
          type: 3,
        },
        {
          name: "上月",
          type: 4,
        },
        {
          name: "上三个月",
          type: 5,
        },
      ],
      years: [],
      months: [],
      days: [],
    }
  },
  mounted() {},
  methods: {
    show(option) {
      this.startDate = option.startDate
      this.endDate = option.endDate
      this.initPickerData()
      this.initPickerValue()
      this.isShow = true
      setTimeout(() => {
        this.isMove = true
      }, 0)
    },
    preventTouchMove() {},
    hide() {
      this.isMove = false
      setTimeout(() => {
        this.isShow = false
      }, 300)
    },
    initPickerValue() {
      let currentData = ""
      if (this.pickerIndex === 0) {
        currentData = this.startDate
      } else if (this.pickerIndex === 1) {
        currentData = this.endDate
      }

      const [year, month, day] = moment()
        .format("YYYY-MM-DD")
        .split("-") // 今天
      const [year_c, month_c] = currentData.split("-") // 开始时间

      if (year_c === year) {
        this.setMonths(parseInt(month))
        if (parseInt(month_c) === parseInt(month)) {
          this.setDays(parseInt(day))
        }
      }

      this.pickerValue = this.getPickerValue(currentData)
    },
    handleClickDate(i) {
      this.pickerIndex = i
      this.initPickerValue()
    },
    handleConfirm() {
      const startMillisecond = +new Date(this.startDate)
      const endMillisecond = +new Date(this.endDate)

      if (startMillisecond > endMillisecond) {
        common_ad.showModal({
          title: "提示",
          content: "查询的结束时间不能小于开始时间",
          showCancel: false,
          confirmText: "确认",
        })
        return
      }

      if (endMillisecond - startMillisecond > 91 * 24 * 60 * 60 * 1000) {
        common_ad.showModal({
          title: "提示",
          content: "查询跨度最长不超过3个月", // 92天
          showCancel: false,
          confirmText: "确认",
        })
        return
      }

      this.hide()
      console.log(this.startDate, this.endDate)
      this.$emit("change", {
        startDate: this.startDate,
        endDate: this.endDate,
        textDate: moment(this.startDate).format("MM.DD") + "-" + moment(this.endDate).format("MM.DD"),
      })
    },
    handleCancel() {
      this.hide()
    },
    setDays(day) {
      const days = []
      for (let i = 1; i <= day; i++) {
        days.push(i)
      }
      this.days = days
    },
    setMonths(month) {
      const months = []
      for (let i = 1; i <= month; i++) {
        months.push(i)
      }
      this.months = months
    },
    initPickerData() {
      const date = new Date()
      const years = []
      const months = []
      const days = []

      for (let i = 1990; i <= date.getFullYear(); i++) {
        years.push(i)
      }

      for (let i = 1; i <= 12; i++) {
        months.push(i)
      }

      for (let i = 1; i <= 31; i++) {
        days.push(i)
      }

      this.years = years
      this.months = months
      this.days = days
    },
    datePickerChange(e) {
      const value = e.detail.value
      const setYear = this.years[value[0]]
      const setMonth = this.months[value[1]]
      const setDay = this.days[value[2]]
      const bigMonth = [1, 3, 5, 7, 8, 10, 12]

      const [year, month, day] = moment()
        .format("YYYY-MM-DD")
        .split("-") // 今天

      // 设置months
      if (setYear === parseInt(year)) {
        this.setMonths(parseInt(month))
      } else {
        this.setMonths(12)
      }

      // 设置days
      if (setMonth === 2) {
        if (setYear % 4 === 0 && setYear % 100 != 0) {
          this.setDays(29)
        } else {
          this.setDays(28)
        }
      } else if (bigMonth.includes(setMonth)) {
        this.setDays(31)
      } else {
        this.setDays(30)
      }

      if (setYear === parseInt(year) && setMonth === parseInt(month)) {
        this.setDays(parseInt(day))
      }

      const selectDay = `${setYear}-${setMonth < 10 ? "0" + setMonth : setMonth}-${setDay < 10 ? "0" + setDay : setDay}`

      if (this.pickerIndex === 0) {
        this.startDate = selectDay
      } else if (this.pickerIndex === 1) {
        this.endDate = selectDay
      }
    },
    getPickerValue(date) {
      const [year, month, day] = date.split("-")
      const i = this.years.findIndex(item => item == year)
      const j = this.months.findIndex(item => item == month)
      const k = this.days.findIndex(item => item == day)
      return [i, j, k]
    },
    handleSelectType(e) {
      const type = Number(e.currentTarget.dataset.type)
      let startDate = ""
      let endDate = ""

      switch (type) {
        case 1:
          // 本周
          const weekOfday = moment().format("E") //计算今天是这周第几天
          startDate = moment()
            .subtract(weekOfday - 1, "days")
            .format("YYYY-MM-DD")
          endDate = moment().format("YYYY-MM-DD")
          break
        case 2:
          // 上周
          const weekOfDay = parseInt(moment().format("E")) // 计算今天是这周第几天
          startDate = moment()
            .subtract(weekOfDay + 7 * 1 - 1, "days")
            .format("YYYY-MM-DD")

          endDate = moment()
            .subtract(weekOfDay + 7 * (1 - 1), "days")
            .format("YYYY-MM-DD")
          break
        case 3:
          // 本月
          startDate = moment()
            .startOf("month")
            .format("YYYY-MM-DD")
          endDate = moment().format("YYYY-MM-DD")
          break
        case 4:
          // 上月
          startDate = moment(new Date())
            .subtract(1, "months")
            .startOf("month")
            .format("YYYY-MM-DD")
          endDate = moment(new Date())
            .subtract(1, "months")
            .endOf("month")
            .format("YYYY-MM-DD")
          break
        case 5:
          // 上三个月
          startDate = moment(new Date())
            .subtract(3, "months")
            .startOf("month")
            .format("YYYY-MM-DD")
          endDate = moment(new Date())
            .subtract(1, "months")
            .endOf("month")
            .format("YYYY-MM-DD")
          break
        default:
      }
      this.endDate = endDate
      this.startDate = startDate
      console.log(startDate, endDate)
      this.initPickerValue()
      this.handleConfirm()
    },
  },
}
</script>

<style lang="scss" scoped>
@function px2($args) {
  @return ($args/2);
}
.mask {
  z-index: 20;
}
.bottom-tip {
  font-size: 14px;
  color: #e6a23b;
  background: #ffe8c4;
  padding: 6px 16px;
  &--primary {
    color: #5aace2;
    background: #d1edff;
  }
}
.picker-date-model {
  position: fixed;
  left: 0;
  right: 0;
  bottom: 0;
  width: 100%;
  background: #fff;
  border-radius: px2(22px) px2(22px) 0 0;
  overflow: hidden;
  z-index: 100;
  transform: translate3d(0, 100%, 0);
  transition: transform 0.3s ease-out;
  &.in {
    transform: translate3d(0, 0, 0);
    transition: transform 0.3s ease-in-out;
  }
}
.picker-date-title {
  font-size: px2(32px);
  color: #333333;
  text-align: center;
  font-weight: bolder;
  padding-top: px2(28px);
}
.picker-date-actionbar {
  padding-bottom: px2(24px);
  .picker-time-items {
    margin: px2(24px) 0;
    display: flex;
    justify-content: center;
    align-items: center;
    .picker-time-item {
      width: px2(204px);
      height: px2(60px);
      background: #ebeef5;
      border-radius: px2(30px);
      text-align: center;
      line-height: px2(60px);
      font-size: px2(28px);
      color: #606266;
      &.active {
        background: $bg_blue;
        color: #fff;
      }
    }
    .picker-time-item-text {
      padding: 0 px2(36px);
      font-size: px2(28px);
      color: #333;
      font-weight: border;
    }
  }
  .picker-tab-items {
    text-align: center;
    .picker-tab-item {
      display: inline-block;
      vertical-align: top;
      height: px2(50px);
      line-height: px2(50px);
      background: #ebeef5;
      border-radius: px2(24px);
      padding: 0 px2(24px);
      &:not(:last-child) {
        margin-right: px2(22px);
      }
    }
  }
}
.picker-date-pickerview {
  border-top: px2(2px) solid #f4f4f4;
  padding: px2(38px) 0;
  .wx-picker-view {
    height: px2(400px);
    .picker-view-column {
      &-view {
        line-height: px2(60px);
        text-align: center;
        text-align: center;
        font-size: px2(36px);
        font-weight: bold;
      }
    }
  }
}
</style>
