import { getUserAndMallCard, getUnreadMsgCount } from '../../../extra/apis/user'
import { getCurrentOfficeIdentity, getCurrentApartmentIdentity } from '../../../extra/apis/officeIdentity'
import { GREETINGS, MEMBER_TIER_BACKGROUNDS, ROUTES, USERINFO_ICONS } from '../../../extra/config/homeConstants'
import { SERVICE_HOME_IMAGES } from './index.config'

const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const { getServiceHomeConfig } = require('../../../extra/apis/config')

// 配置里非卡片列表的保留 key，Tab 不允许绑定到它
const RESERVED_KEYS = ['tabs']
const COMMON_LIST_KEY = 'commonList'
const APARTMENT_LIST_KEY = 'apartmentList'
const OFFICE_LIST_KEY = 'officeList'

/**
 * 配置中心的链接字段是对象（{ Url, SysId, ResDesc, CmsType }），
 * 也兼容历史的纯字符串配置，统一取出可跳转的 Url
 */
const pickLink = link => {
  if (!link) return ''
  if (typeof link === 'string') return link
  return link.Url || ''
}

const asList = value => Array.isArray(value)
  ? value.filter(item => item && item.image && item.is_show === true).map(item => ({ ...item, link: pickLink(item.link) }))
  : []

Page(master.build({
  data: {
    isLogin: false,
    greeting: '',
    nickName: '',
    avatar: '',
    guestAvatar: SERVICE_HOME_IMAGES.guestAvatar,
    cardLevel: 0,
    heroImage: '',
    heroColor: 'transparent',
    tabs: [],
    activeTab: 0,
    currentList: [],
    brandImage: SERVICE_HOME_IMAGES.brand,
    tabbarPageUrl: ROUTES.service,
    bellIcon: SERVICE_HOME_IMAGES.bell,
    unreadCount: 0,
    // 会员码 icon 与个人中心 wbc-home-userinfo 用同一张 71×55rpx 成图，尺寸保持一致
    memberCodeIcon: USERINFO_ICONS.qrcode,
    cardActionImage: SERVICE_HOME_IMAGES.cardAction,
  },

  onLoad () {
    this._config = {}
    this._cardLevel = null
    this._identity = { apartment: false, office: false }
    this.pageUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/service`
    this.setData({ greeting: this.pickGreeting() })
    this.loadConfig()
  },

  onShow () {
    this.loadUser()
    this.loadTabIdentity()
    this.loadUnreadCount()
  },

  onUnload () {
    this._disposed = true
    this._requestId = (this._requestId || 0) + 1
    this._identityRequestId = (this._identityRequestId || 0) + 1
  },

  async loadConfig () {
    const requestId = this._requestId = (this._requestId || 0) + 1
    try {
      const config = await getServiceHomeConfig(getApp().globalData.mallId)
      if (this._disposed || requestId !== this._requestId) return

      this._config = config || {}

      this.applyVisibleTabs({ ...this.getTierStyle(this._cardLevel) })
    } catch {
      // 忽略此处异常，继续后续流程
    }
  },

  async loadTabIdentity () {
    const requestId = this._identityRequestId = (this._identityRequestId || 0) + 1
    if (!common.isLogin()) {
      this._identity = { apartment: false, office: false }
      this.applyVisibleTabs()
      return
    }
    const results = await Promise.all([
      getCurrentOfficeIdentity().then(data => ({ data })).catch(error => ({ error })),
      getCurrentApartmentIdentity().then(data => ({ data })).catch(error => ({ error })),
    ])
    if (this._disposed || requestId !== this._identityRequestId || !common.isLogin()) return
    const officeResult = results[0]
    const apartmentResult = results[1]
    this._identity = {
      office: !!(officeResult.data && officeResult.data.authenticated),
      apartment: !!(apartmentResult.data && apartmentResult.data.verified),
    }
    this.applyVisibleTabs()
  },

  applyVisibleTabs (extraData = {}) {
    const previousTab = this.data.tabs[this.data.activeTab]
    const tabs = Array.isArray(this._config.tabs)
      ? this._config.tabs.filter(item => item && item.label && this.isListKey(item.listKey) && this.canShowTab(item.listKey))
      : []
    const previousIndex = previousTab ? tabs.findIndex(item => item.listKey === previousTab.listKey) : -1
    const activeTab = previousIndex > -1 ? previousIndex : 0
    this.setData({
      tabs,
      activeTab,
      currentList: this.getTabList(tabs[activeTab]),
      ...extraData,
    })
  },

  canShowTab (listKey) {
    if (listKey === COMMON_LIST_KEY) return true
    if (listKey === APARTMENT_LIST_KEY) return !!this._identity.apartment
    if (listKey === OFFICE_LIST_KEY) return !!this._identity.office
    return false
  },

  loadUser () {
    const isLogin = common.isLogin()
    if (!isLogin) {
      this._cardLevel = null
      this.setData({
        isLogin: false,
        nickName: '',
        avatar: '',
        ...this.getTierStyle(null),
      })
      return
    }

    this.setData({ isLogin: true })
    getUserAndMallCard()
      .then(res => {
        if (this._disposed || !common.isLogin()) return
        const user = res && res.d
        if (!user) return
        this._cardLevel = user.CardLevel
        this.setData({
          nickName: user.NickName || '',
          avatar: user.Avatar || '',
          cardLevel: Number(user.CardLevel) || 0,
          ...this.getTierStyle(this._cardLevel),
        })
      })
      .catch(() => {})
  },

  /**
   * 未登录：使用前端固定的 guest 背景；
   * 已登录：按 CardLevel（1-7：尚/臻/臻+/誉/瑞/缙/隽）匹配前端固定背景。
   */
  getTierStyle (level) {
    if (level === null || level === undefined || level === '') {
      return {
        heroImage: SERVICE_HOME_IMAGES.guestHero,
        heroColor: 'transparent',
      }
    }
    const tier = MEMBER_TIER_BACKGROUNDS[Number(level)] || MEMBER_TIER_BACKGROUNDS[1]
    return {
      heroImage: tier.image,
      heroColor: tier.color,
    }
  },

  /**
   * Tab 绑定的列表 key 完全由配置决定，只校验该 key 在配置里确实是卡片数组
   */
  isListKey (key) {
    if (!key || RESERVED_KEYS.indexOf(key) > -1) return false
    return Array.isArray((this._config || {})[key])
  },

  getTabList (tab) {
    return asList((this._config || {})[tab && tab.listKey])
  },

  pickGreeting () {
    const hour = new Date().getHours()
    const matched = GREETINGS.find(item => hour >= item.from && hour <= item.to)
    return matched ? matched.text : GREETINGS[GREETINGS.length - 1].text
  },

  onLoginTap () {
    common.goAuthPage(this.pageUrl)
  },

  /** 已登录点头像跳用户详情页（a/user/{mallId}/info），未登录头像走 onLoginTap */
  onAvatarTap () {
    if (!this.data.isLogin) return
    common.goRoutePage(ROUTES.userInfo, 'navigateTo')
  },

  /** 问候语 + 昵称 + 会员码 icon 为同一点击区域：已登录弹出会员码弹窗，未登录去登录 */
  onUserTap () {
    if (!this.data.isLogin) {
      common.goAuthPage(this.pageUrl)
      return
    }
    const memberQrcode = this.selectComponent('#memberQrcode')
    if (memberQrcode) memberQrcode.open()
  },

  onBellTap () {
    if (!this.data.isLogin) return
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/user/${mallId}/Notice/List`, 'navigateTo')
  },

  /* 消息中心2.0未读数：铃铛角标数据源（与首页 wbc-home-header 同口径） */
  loadUnreadCount () {
    if (!common.isLogin()) {
      this.setData({ unreadCount: 0 })
      return
    }
    getUnreadMsgCount()
      .then(res => {
        const d = res && res.d
        const count = Number(d && d.count) || 0
        this.setData({ unreadCount: count })
      })
      .catch(() => {})
  },

  onTabTap (event) {
    const index = Number(event.currentTarget.dataset.index)
    if (!Number.isInteger(index) || !this.data.tabs[index]) return
    this.setData({
      activeTab: index,
      currentList: this.getTabList(this.data.tabs[index]),
    })
  },

  onCardTap (event) {
    const { link, isAuth } = event.currentTarget.dataset
    const url = pickLink(link)
    if (!url) {
      wx.showToast({ title: '功能即将上线', icon: 'none' })
      return
    }
    // 未登录且卡片要求登录：先去登录，登录后回跳该卡片页面
    if (!common.isLogin() && isAuth === true) {
      common.goAuthPage(url)
      return
    }
    common.goRoutePage(url, 'navigateTo', false, false)
  },
}))
