// views/lottery/components/lottery-countdown.js

Component({
  /**
   * 组件的属性列表
   */
  properties: {
    startDate: {
      type: String,
      value: '', //格式 2019-10-01 10:00:00
      observer(v) {
        // console.log('startDate:', v)
      }
    },
    endDate: {
      type: String,
      value: '', //格式 2019-10-01 10:00:00
      observer(v) {
        // console.log('endDate:', v)
      }
    },
    type: {
      type: Number,
      value: 1
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    CountDownText: "",
    CountTime: 0,
    StartTime: 0,
    timer: null,
    interval: 1000,
    localStartTime: 0,
    count: 0,
    timeObj: {
      d: 0, h: 0, m: 0, s: 0
    },
    isEnd: false
  },

  /**
   * 组件的方法列表
   */
  methods: {
    destoryCountDown() {
      if (this.data.timer) {
        clearInterval(this.data.timer)
        this.setData({
          timer: null
        })
      }
    },
    startCountDown() {
      let t1 = new Date(this.data.startDate.replace(/-/g, '/')).getTime()
      let t2 = new Date(this.data.endDate.replace(/-/g, '/')).getTime()
      let t = t2 - t1
      this.setData({
        CountTime: t,
        localStartTime: new Date().getTime(),
        count: 0
      }, () => {
        if (t > 0) {
          this.setData({
            timer: setTimeout(() => {
              this.calcTime()
            }, this.data.interval)
          })
        } else {
          this.triggerEvent('end')
          this.setData({
            isEnd: true
          })
        }
      })
    },
    calcTime() {
      let offset, nextTime
      let count = this.data.count + 1
      offset = new Date().getTime() - (this.data.localStartTime + count * this.data.interval)
      nextTime = this.data.interval - offset
      if (nextTime < 0) { nextTime = 0 }

      if(nextTime > 1500) { nextTime = 1000 }

      let t = this.data.CountTime - this.data.interval

      let d = Math.floor(t / (24 * 60 * 60 * 1000))
      let h = Math.floor((t - d * 24 * 60 * 60 * 1000) / (60 * 60 * 1000))
      let m = Math.floor((t - d * 24 * 60 * 60 * 1000 - h * 60 * 60 * 1000) / (60 * 1000))
      let s = Math.floor((t - d * 24 * 60 * 60 * 1000 - h * 60 * 60 * 1000 - m * 60 * 1000) / 1000)

      let str = (d ? d + '天' : '0' + '天') +
        (h ? (h < 10 ? '0' + h : h) + '时' : '00' + '时') +
        (m ? (m < 10 ? '0' + m : m) + '分' : '00' + '分') +
        (s ? (s < 10 ? '0' + s : s) : '00') + '秒'

      let timeObj = { d, h: this.addZero(h), m: this.addZero(m), s: this.addZero(s) }

      if (t < 0) {
        clearTimeout(this.data.timer)
        this.setData({
          isEnd: true
        })
        this.triggerEvent('end')
      } else {
        clearTimeout(this.data.timer)
        this.setData({
          count: count,
          CountDownText: str,
          CountTime: t,
          timeObj,
          timer: setTimeout(() => {
            this.calcTime()
          }, nextTime)
        })
      }
    },
    addZero(num) {
      return num < 10 ? '0' + num : num
    },
  },
  pageLifetimes: {
    show: function () {
      console.log('page show-------------------')
      this.startCountDown()
    },
    hide: function () {
      // console.log('page hide')
      this.destoryCountDown()
    },
    resize: function () {

    },
  },
  ready() {
    console.log('ready')
    this.startCountDown()
  },
  detached() {
    this.destoryCountDown()
  }
})
