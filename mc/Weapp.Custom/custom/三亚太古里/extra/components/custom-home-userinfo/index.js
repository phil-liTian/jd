const common = require('../../../utils/common.js')
const baseBehavior = require('../../../utils/behavior/baseBehavior.js')

Component({
  behaviors: [baseBehavior],
  properties: {
    config: { type: Object, value: {} },
    urlJson: { type: Object, value: {} },
  },
  data: {
    subscribeMessageConfig: [
      { msgkey: 203, template: null },
    ],
    loggedIn: false,
    defaultAvatarStyle: `background-image:url(${getApp().globalData.defaultImgUrl})`,
    nickname: '注册/登录',
    userInfo: {},
    jifen: getApp().globalData.jifen || '积分',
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
      this._disposed = false
      this.syncUserInfo()
    },
    detached () {
      this._disposed = true
    },
  },
  pageLifetimes: {
    show () {
      this._couponLoaded = false
      this._userLoaded = false
      this.syncUserInfo()
    },
  },
  methods: {
    syncUserInfo () {
      const loggedIn = common.isLogin()
      const info = (this.data.config && this.data.config.UserInfo) || this.data.userInfo || {}
      this.setData({
        loggedIn,
        nickname: loggedIn ? (info.NickName || '-') : '注册/登录',
        userInfo: loggedIn ? info : {},
        bonus: loggedIn ? ((info.Bonus === null || info.Bonus === undefined) ? 0 : info.Bonus) : '-',
      })
      if (!loggedIn) {
        this._userLoaded = false
        this._userRequest = null
        this._couponLoaded = false
        this._couponRequest = null
        this.setData({ couponCount: '-' })
        return
      }
      this.getUserInfo()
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
    // 页面已实现资料跳转、积分开卡判断和会员码展示。
    forwardPageAction (action, event) {
      const pages = getCurrentPages()
      const page = pages[pages.length - 1]
      if (page && typeof page[action] === 'function') page[action](event)
    },
    gotoUserInfo (event) {
      this.forwardPageAction('gotoUserInfo', event)
    },
    pointList (event) {
      this.forwardPageAction(this.data.loggedIn ? 'pointList' : 'gotoLogin', event)
    },
    gotoCard (event) {
      if (!this.data.loggedIn) {
        this.forwardPageAction('gotoLogin', event)
      } else if (this.data.userInfo.CardNo) {
        this.forwardPageAction('getMallCard', event)
      } else {
        common.goRoutePage(this.data.urlJson.obcUrl)
      }
    },
    gotoMessages () {
      common.goRoutePage(this.data.urlJson.noticelistUrl)
    },
    gotoCoupons () {
      if (!this.data.loggedIn) {
        this.forwardPageAction('gotoLogin')
        return
      }
      common.goRoutePage(`${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`)
    },
    getUserInfo () {
      if (this.data.config.UserInfo || this._userLoaded || this._userRequest) return
      const request = {}
      this._userRequest = request
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, {
        MallId: getApp().globalData.mallId,
      }, {
        successCallback: res => {
          if (this._disposed || this._userRequest !== request || !common.isLogin()) return
          this._userRequest = null
          this._userLoaded = true
          const info = res.d || {}
          const pages = getCurrentPages()
          const page = pages[pages.length - 1]
          const avatar = (page && page.data.userAvatarUrl) || info.Avatar
          info.NickName = (page && page.data.userNickName) || info.NickName
          info.mAvatar = avatar
            ? `background-image:url(${common.formatImgUrl(avatar, 130, 130, 1, 100, '_raw')})`
            : this.data.defaultAvatarStyle
          this.setData({ userInfo: info })
          this.syncUserInfo()
        },
        errorCallback: res => {
          if (this._disposed || this._userRequest !== request || !common.isLogin()) return
          this._userRequest = null
          wx.showToast({ icon: 'none', duration: 2000, title: res.e || res.errMsg })
        },
      })
    },
  },
})
