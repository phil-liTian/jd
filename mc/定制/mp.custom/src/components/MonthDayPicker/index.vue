<template>
  <el-date-picker ref="picker" v-model="innerDates" type="dates" :clearable="false" :editable="false" format="MM-dd"
    value-format="yyyy-MM-dd" :default-value="anchor" :picker-options="pickerOpts" popper-class="month-day-only"
    @visible-change="handleOpen" @change="emitChange">
  </el-date-picker>
</template>

<script>
const FAKE_YEAR = 2000

export default {
  name: 'MonthDayPicker',
  props: {
    value: {                // 外部：字符串数组
      type: Array,
      default: () => []
    }
  },
  data() {
    return {
      innerDates: [],       // 内部：Date 数组
      pickerOpts: {
        disabledDate: time => time.getFullYear() !== FAKE_YEAR
      },
      styleId: 'mdmp-style-' + this._uid
    }
  },
  computed: {
    anchor() {
      return new Date(FAKE_YEAR, 0, 1)
    }
  },
  watch: {
    value: {
      immediate: true,
      handler(arr) {
        console.log("====================arr=================")
        console.log(arr)
        //字符串 -> Date (固定 2000 年)
        this.innerDates = (arr || []).map(md => {
          return FAKE_YEAR+'-'+md
        })
      }
    }
  },
  mounted() {

  },
  beforeDestroy() {

  },
  methods: {
    /* 面板每次打开时强制刷新到 2000 年，防止切错年 */
    handleOpen(show) {
      console.log("==================handleOpen==============")
      if (!show) return
      this.$nextTick(() => {
        const picker = this.$refs.picker
        if (picker?.picker) {
          picker.picker.date = new Date(FAKE_YEAR, 0, 1)
          picker.picker.currentView = 'date'
          picker.picker.updatePopper()
        }
      })
    },
    /* 把 Date 数组转回字符串抛出去 */
    emitChange(dates) {
      const mdArr = (dates || []).map(date => {
        return  date.replace(FAKE_YEAR+'-', '')
      })
      this.$emit('input', mdArr)
    },
  }
}
</script>