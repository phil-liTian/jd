const common = require('../../../utils/common.js')
const baseBehavior = require('../../../utils/behavior/baseBehavior.js')

Component({
  behaviors: [baseBehavior],
  properties: {
    config: { type: Object, value: {} },
  },
  data: {
    subscribeMessageConfig: [
      { msgkey: 203, template: null },
    ],
    loggedIn: false,
    defaultAvatarStyle: `background-image:url(${getApp().globalData.defaultImgUrl})`,
    nickname: '-',
    bonus: '-',
    couponCount: '-',
  },
  observers: {
    'config.isLogin, config.UserInfo': function () {
      this.syncUserInfo()
    },
  },
  lifetimes: {
    attached () {
      this.syncUserInfo()
    },
    detached () {
      this._disposed = true
    },
  },
  pageLifetimes: {
    show () {
      this._couponLoaded = false
      this.syncUserInfo()
    },
  },
  methods: {
    syncUserInfo () {
      const loggedIn = common.isLogin()
      const info = (this.data.config && this.data.config.UserInfo) || {}
      this.setData({
        loggedIn,
        nickname: loggedIn ? (info.NickName || '-') : '-',
        bonus: loggedIn ? ((info.Bonus === null || info.Bonus === undefined) ? 0 : info.Bonus) : '-',
      })
      if (!loggedIn) {
        this._couponLoaded = false
        this._couponRequest = null
        this.setData({ couponCount: '-' })
        return
      }
      this.getCouponCount()
    },
    getCouponCount () {
      if (this._couponLoaded || this._couponRequest || !common.isLogin()) return
      const request = {}
      this._couponRequest = request
      common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, {
        MallId: getApp().globalData.mallId,
        SearchType: 1,
      }, {
        successCallback: res => {
          if (this._disposed || this._couponRequest !== request || !common.isLogin()) return
          this._couponRequest = null
          this._couponLoaded = true
          this.setData({ couponCount: (res.d === null || res.d === undefined) ? 0 : res.d })
        },
        errorCallback: res => {
          if (this._disposed || this._couponRequest !== request || !common.isLogin()) return
          this._couponRequest = null
          wx.showToast({ icon: 'none', duration: 2000, title: res.e || res.errMsg })
        },
      })
    },
    gotoUserInfo () {
      this.triggerEvent('userinfo')
    },
    pointList () {
      this.triggerEvent(this.data.loggedIn ? 'points' : 'login')
    },
    gotoCoupons () {
      if (!this.data.loggedIn) {
        this.triggerEvent('login')
        return
      }
      common.goRoutePage(`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`)
    },
  },
})
