import commonBehavior from '../../../../../extra/components/commonBehavior'
import common from '../../../../../utils/common'
Component({
  behaviors: [commonBehavior],
  properties: {
    hasGetLoginStatus: {
      type: Boolean,
      observer: 'init',
    },
  },
  data: {
    detail: {},
    ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
        couponListUrl: `${domain}a/coupon/${mallId}`,
      }
    }()),
  },
  ready () {
    const currentDate = new Date()
    currentDate.setDate(0)
    this.setData({
      time: common.dateFormat(currentDate, 'yyyy-MM-dd'),
    })
  },
  methods: {
    init () {
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    getData (e){
      this.setData({
        detail: e.detail,
      })
    },
  },

})
