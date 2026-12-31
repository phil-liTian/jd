import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    time: {
      type: Number,
      value: -1,
      observer: function() {
        this.setTime()
        this.countDown()
      },
    },
    intervalTime: {
      type: Number,
      value: 1000,
    },
  },
  lifetimes: {
    detached() {
      this.clearIntervalStatus()
    },
  },
  /**
   * 组件的初始数据
   */
  data: {
    timer: null,
    timeStr: '',
    day: 0,
    hour: 0,
    minute: 0,
    second: 0,
    jifen: getApp().globalData.jifen,
  },
  /**
   * 组件的方法列表
   */
  methods: {
    /**
     * @description ms/s格式化
     * @param value 时间
     * @param type 时间类型s/ms
     * @returns string格式化时间
     */
    formatSeconds(value, type = 'ms') {
      let time = {
        day: 0,
        hour: 0,
        minute: 0,
        second: 0,
      }
      if (typeof value === 'string') value = parseInt(value)
      if (value <= 0) return time
      // 天
      if (value > 86400000) {
        time.day = Math.floor(value / 86400000)
        value = value % 86400000
      }
      // 小时
      let theTime = type !== 'ms' ? value : Math.floor(value / 1000) // 需要转换的时间秒
      let middle = 0 //分
      let hour = 0 //小时
      if (theTime > 59) {
        middle = Math.floor(theTime / 60)
        theTime = Math.floor(theTime % 60)
      }
      if (middle > 59) {
        hour = Math.floor(middle / 60)
        middle = Math.floor(middle % 60)
      }
      let theTimeStr, middleStr, hourStr
      theTimeStr = theTime < 10 ? '0' + theTime : theTime
      middleStr = middle < 10 ? '0' + middle : middle
      hourStr = hour < 10 ? '0' + hour : hour

      time.hour = hourStr
      time.minute = middleStr
      time.second = theTimeStr
      return time
      // return hourStr + ':' + middleStr + ':' + theTimeStr
    },
    clearIntervalStatus() {
      if (this.data.timer) {
        clearInterval(this.data.timer)
      }
    },
    countDown() {
      this.clearIntervalStatus()
      this.data.timer = setInterval(() => {
        this.properties.time -= this.data.intervalTime
        if (this.properties.time <= 0) {
          this.properties.time = 0
          this.triggerEvent('end')
          this.clearIntervalStatus()
        }
        this.setTime()
      }, this.data.intervalTime)
    },
    setTime() {
      // this.setData({
      //   timeStr: this.formatSeconds(this.properties.time)
      // })
      const time = this.formatSeconds(this.properties.time)
      this.setData({
        ...time,
      })
    },
  },
})
