import commonBehavior from '../../../extra/components/commonBehavior'
function setUrl () {
  const { domain, mallId } = getApp().globalData
  return {
    goodsDetailUrl: `${domain}a/shopping/${mallId}/product/detail?id=`,

  }
}
Component({
  behaviors: [commonBehavior],
  properties: {
    getDataProcess: {
      type: Boolean,
    },
    list: {
      type: Array,
    },
    activityDetail: {
      type: Object,
      observer (value) {
        if(!value?.ActivityTime) {
          return
        }
        const {ActivityTime, TimeType} = value || {}
        const date = new Date(ActivityTime.replace(/-/g, '/'))

        this.setData({
          TimeType: TimeType,
        })
        if(TimeType === 1 || TimeType=== 2) {
          this.showCountdown(date)
        }

      },
    },
  },
  data: {
    ...setUrl(),
    timer: null,
  },
  methods: {
    showCountdown (date) {
      clearInterval(this.data.timer)
      let remainingTime = (date.getTime() - Date.now()) / 1000
      const daySeconds = 60 * 60 * 24
      const hourSeconds = 60 * 60
      // 更新倒计时显示
      const setTimer = () => {
        let currentRemainingTime = remainingTime
        const days = Math.floor(remainingTime / (60 * 60 * 24))
        currentRemainingTime = currentRemainingTime - days * daySeconds
        const hours = Math.floor(currentRemainingTime / hourSeconds)
        currentRemainingTime = currentRemainingTime - hours * hourSeconds
        const minutes = Math.floor(currentRemainingTime / 60)
        const seconds = Math.floor(currentRemainingTime % 60)
        this.setData({
          days,
          hours: String(hours).padStart(2, '0'),
          minutes: String(minutes).padStart(2, '0'),
          seconds: String(seconds).padStart(2, '0'),
        })
        // 当倒计时为0时，停止定时器并清除 DOM 元素
        if (remainingTime <= 0) {
          clearInterval(this.data.timer)
        } else {
          remainingTime--
        }
      }
      setTimer()
      this.data.timer = setInterval(setTimer, 1000)
    },
  },
})
