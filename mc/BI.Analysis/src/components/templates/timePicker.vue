<template>
  <div class="timePicker">
    <div class="role">
      <label v-text="setting.timedateName ? setting.timedateName + '：' : ''"></label>
      <div class="role-con" v-if="setting">
        <singleDatetime
          v-if="setting.timeStyle && setting.timeStyle === 'single'"
          :propDate="chartTime[0]"
          @timechange="
            item => {
              timechange(0, item)
            }
          "
        />
        <extDatetime
          v-else
          :key="JSON.stringify(chartTime)"
          :proptimeidx="0"
          :propDate="chartTime"
          :maxInterval="maxInterval"
          :dateLimit="dateLimit"
          @timechange="
            item => {
              timechange(0, item)
            }
          "
        />
      </div>
    </div>
  </div>
</template>

<script>
export default {
  props: ['tempitem'],
  data() {
    let vm = this
    return {
      chartTime: null,
      datatimekey: 0,
      setting: null,
      dateLimit: '',
      get maxInterval() {
        return vm.setting ? vm.setting.interval || '-1' : '-1'
      },
    }
  },
  created() {
    this.setting = this.tempitem.settings
    this.dateLimit = this.setting.dateLimit || ''
    if (this.tempitem.tempparam.timeRange) {
      this.chartTime = [this.tempitem.tempparam.timeRange]
    } else {
      this.chartTime = [
        {
          mode: 'Absolute',
          start: this.moment()
            .subtract(this.setting.defaultDate, 'days')
            .format('YYYY-MM-DD'),
          end: this.moment().format('YYYY-MM-DD'),
        },
      ]
    }
    if (this.setting.timeStyle == 'single') {
      this.chartTime[0].end = this.chartTime[0].start
    }
    this.setting.timeRanges = this.chartTime[0]
  },
  mounted() {},
  methods: {
    timechange(idx, item) {
      this.chartTime[idx] = item
      this.setting.timeRanges = this.chartTime[0]
    },
    exportParam() {
      let timePicker = {}
      timePicker.timeRange = this.setting.timeRanges
      return timePicker
    },
  },
}
</script>

<style lang="scss" scoped>
.timePicker {
  padding-bottom: 10px;
}
</style>
