const common = require('../../../../../utils/common.js')
import baseBehavior from '../../../../../utils/behavior/baseBehavior'

Component({
  behaviors: [baseBehavior],
  /**
   * 组件的属性列表
   */
  properties: {
    config: {
      type: Object,
      default: {},
      observer (val) {
        if (Object.keys(val).length) {
          this.setData({
            list: val.list,
            dateNow: val.dateNow,
            timeDiff: val.timeDiff,
            hdtit:val.hdtit,
            photo:val.photo,
          })
          this.handleInterval()
        }
      },
    },
  },

  data: {
    jifen: getApp().globalData.jifen,
    list: [],
    dateNow: 0, // 服务器当前时间
    timeDiff: 0, // 服务器当前时间与手机当前时间差
    timer: null,
    url: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/seckill/index`,
  },
  pageLifetimes: {
    show () {
      if (this.data.list.length && !this.data.timer) {
        this.setData({
          dateNow: Date.now() - this.data.timeDiff,
        })
        this.handleInterval()
      }
    },
    hide () {
      if (this.data.timer) {
        clearInterval(this.data.timer)
        this.data.timer = null
      }
    },
  },
  methods: {
    // 处理定时器
    handleInterval () {
      if (this.data.list.length && !this.data.timer) {
        this.data.timer = setInterval(() => {
          this.countDown()
        }, 1000)
      }
    },
    wen (leftTime) {
      // 将剩余时间转换为天、小时、分钟和秒
      const d = Math.floor(leftTime / (1000 * 60 * 60 * 24))
      const h = Math.floor((leftTime % (1000 * 60 * 60 * 24)) / (1000 * 60 * 60))
      const m = Math.floor((leftTime % (1000 * 60 * 60)) / (1000 * 60))
      const s = Math.floor((leftTime % (1000 * 60)) / 1000)

      let dd = d < 10 ? `0${d}` : d
      let hh = h < 10 ? `0${h}` : h
      let mm = m < 10 ? `0${m}` : m
      let ss = s < 10 ? `0${s}` : s

      let time = {
        day: dd,
        hour: hh,
        minute: mm,
        second: ss,
      }

      return time
    },
    countDown () {
      let list = this.data.list
      let dateNow = this.data.dateNow

      if (!list.length) return

      for (let i in list) {
        let tuan = list[i]
        if (dateNow < tuan.start) {
          // 团购未开始
          let leftTime = tuan.start - dateNow
          tuan.time = this.wen(leftTime)
        } else if (dateNow < tuan.end) {
          // 团购进行中
          let endTime = tuan.end - dateNow
          tuan.time = this.wen(endTime)
        }
        list[i] = tuan
      }

      dateNow += 1000

      this.setData({
        list,
        dateNow,
      })
    },
    gotoPage (e) {
      common.goRoutePage(e.currentTarget.dataset.url, 'navigateTo', false, true)
    },
  },
})
