import commonBehavior from '../../../../extra/components/commonBehavior'
Component({
  behaviors: [commonBehavior],
  properties: {
    detail: {
      type: Object,
      observer: 'calcTime',
    },
  },
  ready() {},
  data: {
    jifen: getApp().globalData.jifen,
    countTimeNumber: 0,
  },
  methods: {
    calcTime(value) {
      if (!value) {
        return
      }
      const { drawTime, systemTime } = value
      if (!drawTime) {
        return
      }
      const now = new Date(systemTime?.replace(/-/g, '/')).getTime() + 300
      const end = new Date(drawTime?.replace(/-/g, '/')).getTime()
      this.setData({
        countTimeNumber: end - now,
      })
    },
    countDownEnd() {
      this.triggerEvent('end')
    },
  },
})
