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
            cid:val.cid,
            photo:val.photo,
          })
          this.handleInterval()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    list: [],
    dateNow: 0, // 服务器当前时间
    timeDiff: 0, // 服务器当前时间与手机当前时间差
    timer: null,
    url: '',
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
      dateNow += 1000
      this.setData({
        dateNow,
      })
    },
    gotolist (e) {
      let name = e.currentTarget.dataset.name
      let text = encodeURIComponent(name)
      let cid = e.currentTarget.dataset.cid
      let url=`${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index?title=${text}&&cid=${cid}`
      common.goRoutePage(url, 'navigateTo', false, true)
    },
    gotodetail (e){
      let url =e.currentTarget.dataset.url
      common.goRoutePage(url, 'navigateTo', false, true)
    },
  },
})
