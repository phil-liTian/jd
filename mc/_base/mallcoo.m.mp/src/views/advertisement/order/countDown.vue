<template>
  <div v-if="showtime">
    <div v-if="type==1">剩余汇款时间{{showtime}}</div>
    <div v-else>温馨提示：请您在{{showtime}}内提交汇款确认，预期将取消订单</div>
  </div>
</template>

<script>
export default {
  props: ['order', 'type'], //type：1是列表，type:2是详情
  data() {
    return {
      showtime: '',
    }
  },
  created() {
    // 倒计时初始化时  根据订单时间 得到显示时间
    this.init()
  },
  methods: {
    init() {
      let nowdate = new Date().getTime() //当前时间
      let odate = new Date(this.order.Otime).getTime() //订单时间
      let enddate = odate + 48 * 60 * 60 * 1000 //截止时间
      let diffTime = (enddate - nowdate) / 1000
      if (diffTime > 0) {
        this.countdown(diffTime)
      } else {
        this.State = 3 //倒计时结束，状态变为订单关闭
      }
    },
    countdown(countTime) {
      const that = this
      this.getShowtime(countTime)

      that._interval = setInterval(() => {
        if (countTime <= 0) {
          // 计时结束，清除缓存
          clearInterval(that._interval)
        } else {
          countTime--
          this.getShowtime(countTime)
        }
      }, 1000)
    },
    getShowtime(countTime) {
      let hr = parseInt(countTime / 60 / 60)
      let min = parseInt((countTime / 60) % 60)
      let sec = parseInt(countTime % 60)
      hr = hr > 9 ? hr : '0' + hr
      min = min > 9 ? min : '0' + min
      sec = sec > 9 ? sec : '0' + sec
      this.showtime = `${hr}小时${min}分${sec}秒`
    },
  },
}
</script>