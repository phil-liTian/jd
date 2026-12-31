import api from '../../utils/config/api.js'
import common from '../../utils/common.js'
import siteCommon from '../../utils/config/site.js'

const defaultTip = '会员卡预计15分钟内开通完成'

Component({
  data: {
    visible: false,
    wxCard: 0,
    cardstate: 1,
    coutdown: '完成 (5)',
    waitTimeLoading: 5,
    waitTimeSuccess: 3,
    disableAuto: false,
    showPopGift: false,
    isCustomCloseFun: true,
    popGiftTitle: '恭喜您获得一个新人大礼包！',
    backUrl: '',
    giftUrl: '',
    tip: defaultTip,
  },
  lifetimes: {
    attached () {
      this._timers = {}
      this._session = 0
    },
    detached () {
      this._pause()
    },
  },
  pageLifetimes: {
    hide () {
      this._pause()
    },
    show () {
      if (this.data.visible && !this._active) this._resume()
    },
  },
  methods: {
    show (options = {}) {
      this._pause()
      let backUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      try {
        backUrl = decodeURIComponent(backUrl || '')
      } catch (e) {
        backUrl = ''
      }
      if (!backUrl || backUrl === 'undefined' || backUrl === 'null') {
        backUrl = getApp().globalData.homePageUrl
      }
      this._giftFinished = false
      this._normalRemaining = 5
      this.setData({
        visible: true,
        wxCard: Number(options.wxCard) === 1 ? 1 : 0,
        cardstate: 1,
        coutdown: '完成 (5)',
        waitTimeLoading: 5,
        waitTimeSuccess: 3,
        disableAuto: false,
        showPopGift: false,
        backUrl,
        giftUrl: '',
        tip: defaultTip,
      })
      this._resume()
    },
    _clearTimer (name) {
      clearTimeout((this._timers || {})[name])
      if (this._timers) delete this._timers[name]
    },
    _pause () {
      this._active = false
      this._session = (this._session || 0) + 1
      Object.keys(this._timers || {}).forEach(name => this._clearTimer(name))
    },
    _isCurrent (session) {
      return this._active && this.data.visible && this._session === session
    },
    _schedule (name, callback, delay) {
      this._clearTimer(name)
      const session = this._session
      this._timers[name] = setTimeout(() => {
        delete this._timers[name]
        if (this._isCurrent(session)) callback()
      }, delay)
    },
    _resume () {
      this._active = true
      this._session += 1
      this.getForOpenCard()
      const { wxCard, cardstate, showPopGift } = this.data
      if (!this._giftFinished && !showPopGift) {
        this._schedule('gift', () => this.getUserGiftPackage(), 2000)
      }
      if (wxCard === 0 && !showPopGift) this.timedCount(false)
      if (wxCard === 1 && cardstate === 1) {
        this.aliStatusCountTime()
        this.getIsMember()
      }
      if (wxCard === 1 && cardstate === 2 && !showPopGift) this.sucCountTime(false)
    },
    getForOpenCard () {
      const session = this._session
      const { domain, mallId } = getApp().globalData
      common.invokeAPI(`${domain}api/user/mallcardsetting/GetForOpenCard`, { MallID: mallId }, {
        successCallback: res => {
          if (!this._isCurrent(session)) return
          const setting = (res && res.d) || {}
          const tip = setting.IsRegisterOpenCard ? setting.OpenSuccsessTip : setting.RegisterSuccessTip
          this.setData({ tip: tip || defaultTip })
        },
        errorCallback: () => {
          if (this._isCurrent(session)) this.setData({ tip: defaultTip })
        },
      })
    },
    getUserGiftPackage () {
      const session = this._session
      common.invokeAPI(api.UserGetUserGiftPackage, {
        MallID: getApp().globalData.mallId,
        GiftPackageType: 1,
      }, {
        successCallback: res => {
          if (!this._isCurrent(session)) return
          const list = res && Array.isArray(res.d) ? res.d : []
          if (!list.length) {
            this._giftFinished = true
            return
          }
          const gifts = list.filter(item => !item.IsGet)
          const gift = gifts[gifts.length - 1]
          if (!gift) {
            this._schedule('gift', () => this.getUserGiftPackage(), 2000)
            return
          }
          this._giftFinished = true
          this._clearTimer('normal')
          this._clearTimer('success')
          const { domain, mallId } = getApp().globalData
          const id = gift.GiftPackageRefID
          this.setData({
            showPopGift: true,
            giftUrl: `${domain}a/hui/${mallId}/promotion/detail?id=${id}&giftPackageID=${id}`,
          })
        },
        errorCallback: () => {
          if (this._isCurrent(session)) this._schedule('gift', () => this.getUserGiftPackage(), 2000)
        },
        showLoadingFun () {},
      })
    },
    timedCount (reset = true) {
      if (reset) this._normalRemaining = 5
      this.setData({ coutdown: `完成 (${this._normalRemaining})` })
      if (this.data.showPopGift || this.data.disableAuto) return
      this._schedule('normal', () => {
        if (this._normalRemaining <= 0) {
          this.onCompleted()
          return
        }
        this._normalRemaining -= 1
        this.timedCount(false)
      }, 1000)
    },
    getOpenCardStatus () {
      const { domain, mallId } = getApp().globalData
      return new Promise(resolve => {
        common.invokeAPI(`${domain}api/user/WeixinMember/GetOpenCardStatus`, {
          MallId: mallId,
          OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
          UID: common.getUid(),
        }, {
          successCallback: resolve,
          errorCallback: resolve,
          showLoadingFun () {},
        })
      })
    },
    async getIsMember () {
      const session = this._session
      const res = await this.getOpenCardStatus()
      if (!this._isCurrent(session)) return
      const status = (res && res.d) || {}
      if (status.IsMember) {
        this._clearTimer('loading')
        this.setData({ cardstate: 2 })
        this.sucCountTime()
        return
      }
      const isProcessing = status.SyncState === 0 || status.SyncState === 1
      if (isProcessing && this.data.waitTimeLoading > 0) {
        this._schedule('status', () => this.getIsMember(), 1000)
        return
      }
      this._clearTimer('loading')
      this.setData({ cardstate: 3 })
    },
    aliStatusCountTime () {
      if (this.data.waitTimeLoading <= 0) return
      this._schedule('loading', () => {
        this.setData({ waitTimeLoading: this.data.waitTimeLoading - 1 })
        this.aliStatusCountTime()
      }, 1000)
    },
    sucCountTime (reset = true) {
      if (reset) this.setData({ waitTimeSuccess: 3 })
      const { showPopGift, disableAuto, cardstate, waitTimeSuccess } = this.data
      if (showPopGift || disableAuto || cardstate !== 2) return
      this._schedule('success', () => {
        if (waitTimeSuccess <= 0) {
          this.onCompleted()
          return
        }
        this.setData({ waitTimeSuccess: waitTimeSuccess - 1 })
        this.sucCountTime(false)
      }, 1000)
    },
    btnCustomClose () {
      this.setData({ showPopGift: false })
      if (this.data.wxCard === 0) this.timedCount()
      if (this.data.wxCard === 1 && this.data.cardstate === 2) this.sucCountTime()
    },
    _navigate (url) {
      if (this.data.disableAuto) return
      this._pause()
      this.setData({ disableAuto: true, visible: false, showPopGift: false })
      common.goRoutePage(url, 'reLaunch')
    },
    getGift () {
      this._navigate(this.data.giftUrl)
    },
    goBack () {
      this.gotoUser()
    },
    goBack1 () {
      this.onCompleted()
    },
    onCompleted () {
      this._navigate(this.data.backUrl)
    },
    gotoUser () {
      const { domain, mallId } = getApp().globalData
      this._navigate(`${domain}a/user/${mallId}/center`)
    },
    stopPageScroll () {},
  },
})