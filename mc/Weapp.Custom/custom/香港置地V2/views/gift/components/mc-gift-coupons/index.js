const common = require('../../../../utils/common.js')

// Same preview APIs and logo sources as commonPackage/mc-quan; no owned coupon codes.
const couponDomain = () => `${getApp().globalData.domain}a/coupon/API`
const couponTypes = { 1: '代金券', 2: '折扣券', 3: '兑换券', 4: '优惠券', 5: '停车券', 7: '入场券' }

function getLogo(rule) {
  const shops = rule.JoinShopList || []
  const fallback = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${rule.Type == 5 ? 'logo2' : 'logo'}.png`
  if (rule.Type == 5) return fallback
  const useMall = rule.Verification == 2 || (rule.Verification == 3 && shops.length > 1)
  const photo = useMall ? rule.MallLogo : (shops[0] || {}).Logo
  return common.formatImgUrl(photo || fallback, 150, 150, 0, 100, '_raw')
}

function getUseTimes(rule) {
  const weekdays = ['周日', '周一', '周二', '周三', '周四', '周五', '周六']
  return (rule.PartTimeList || []).map(day => {
    const times = (rule.DPTList || []).filter(time => time.Week == day)
      .map(time => `${String(time.TimeBegin).slice(0, 5)}-${String(time.TimeEnd).slice(0, 5)}`)
    return `${weekdays[Number(day) % 7] || day}${times.length ? ' ' + times.join('、') : ''}`
  })
}

function asRichText(value) {
  const text = value == null ? '' : String(value)
  if (/<[a-z][\s\S]*>/i.test(text)) return text
  return text.replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;').replace(/\r\n|\r|\n/g, '<br>')
}

Component({
  properties: {
    dialogOnly: { type: Boolean, value: false },
    customQuanData: {
      type: Object,
      value: {},
      observer(value) {
        this.loadCoupons(value && value.quanList || [])
      },
    },
  },
  data: {
    coupons: [],
    expanded: false,
    loading: false,
    loadFailed: false,
    detail: null,
    scrollHeight: null,
    dialogMaxHeight: 0,
    scrollbarVisible: false,
    scrollbarTrackHeight: 0,
    scrollbarThumbHeight: 0,
    scrollbarOffset: 0,
    // Apply the Figma text styles to the rich-text root and its block tags.
    richTextStyle: 'font-family:PingFang SC,sans-serif;font-size:30.53rpx;font-weight:400;line-height:38.17rpx;color:#000;letter-spacing:-0.29rpx;word-break:normal;overflow-wrap:anywhere;',
    richTextTags: {
      p: 'margin:0;',
      div: 'margin:0;',
      ol: 'margin:0;padding-left:45.80rpx;',
      ul: 'margin:0;padding-left:45.80rpx;',
      li: 'margin:0;padding:0;',
    },
  },
  lifetimes: {
    detached() {
      this._listRequest = (this._listRequest || 0) + 1
      this._detailRequest = (this._detailRequest || 0) + 1
    },
  },
  methods: {
    loadCoupons(quanList) {
      const request = this._listRequest = (this._listRequest || 0) + 1
      this.closeDetail()
      this.setData({ coupons: [], expanded: false, loading: !!quanList.length, loadFailed: false })
      if (!quanList.length) return
      common.invokeAPI(couponDomain() + '/CouponRule/GetRuleByPutIDs', {
        MallID: getApp().globalData.mallId,
        PICMIDList: quanList.map(item => item.ID),
      }, {
        successCallback: res => {
          if (request !== this._listRequest) return
          const rules = res.d || []
          const coupons = quanList.map(item => {
            const rule = rules.find(rule => rule.PICMID == item.ID)
            if (!rule) return null
            return { ...rule, logo: getLogo(rule), quantity: (item.quanText || '').replace(/^X/i, '×') }
          }).filter(Boolean)
          this.setData({ coupons, loading: false, loadFailed: coupons.length !== quanList.length })
        },
        errorCallback: () => {
          if (request === this._listRequest) this.setData({ loading: false, loadFailed: true })
        },
      })
    },
    retry() {
      this.loadCoupons(this.data.customQuanData.quanList || [])
    },
    toggleExpanded() {
      this.setData({ expanded: !this.data.expanded })
    },
    openDetail(e) {
      const coupon = this.data.coupons[e.currentTarget.dataset.index]
      if (!coupon) return
      this.openRuleDetail(coupon)
    },
    // 订单兑换物品复用同一新版弹窗，保留原 RuleID / GroupID 查询口径。
    openRuleDetail(coupon, groupId) {
      if (!coupon || !coupon.CouponRuleID) return
      const request = this._detailRequest = (this._detailRequest || 0) + 1
      const params = { RuleID: coupon.CouponRuleID }
      if (groupId && groupId > 0) params.GroupID = groupId
      else params.MallID = getApp().globalData.mallId
      common.invokeAPI(couponDomain() + '/CouponRule/GetRuleTemplate', params, {
        successCallback: res => {
          if (request !== this._detailRequest) return
          if (!res.d) {
            common.showToast('暂无券详情')
            return
          }
          const rule = res.d
          const remarks = []
          for (let index = 1; index <= 10; index++) {
            const remark = rule[`Remark${index}`]
            if (remark && remark.IsShowOnPage) remarks.push(remark)
          }
          this._detailScrollTop = 0
          this._scrollbarMetrics = null
          this.setData({
            scrollHeight: null,
            scrollbarVisible: false,
            scrollbarOffset: 0,
            detail: {
              ...rule,
              Name: rule.Name || coupon.Name,
              logo: getLogo(rule),
              typeName: couponTypes[rule.Type] || '',
              dailyPartTimeText: typeof rule.DailyPartTimeDesc === 'string' ? rule.DailyPartTimeDesc.trim() : '',
              useTimes: getUseTimes(rule),
              descriptionContent: asRichText(rule.Desc),
              useDescriptionContent: asRichText(rule.UseDesc),
              remarks,
              JoinMallList: rule.JoinMallList || [],
              JoinShopList: rule.JoinShopList || [],
            },
          }, () => this.measureDialog())
          this.triggerEvent('detailvisibility', { open: true })
        },
        errorCallback: res => {
          if (request === this._detailRequest) common.showToast(res.e || '券详情加载失败，请重试')
        },
      })
    },
    closeDetail() {
      this._detailRequest = (this._detailRequest || 0) + 1
      this._detailScrollTop = 0
      this._scrollbarMetrics = null
      if (this.data.detail) {
        this.setData({ detail: null, scrollbarVisible: false, scrollbarOffset: 0 })
        this.triggerEvent('detailvisibility', { open: false })
      }
    },
    measureDialog() {
      if (!this.data.detail) return
      const request = this._detailRequest
      const windowInfo = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
      const scale = windowInfo.windowWidth / 393
      const safeArea = windowInfo.safeArea
      const safeTop = safeArea ? safeArea.top : 0
      const safeBottom = safeArea ? Math.max(0, (windowInfo.screenHeight || windowInfo.windowHeight) - safeArea.bottom) : 0
      const maxHeight = Math.min(650 * scale, windowInfo.windowHeight - 40 * scale - safeTop - safeBottom)
      const query = wx.createSelectorQuery().in(this)
      query.select('.coupon-dialog-header').boundingClientRect()
      query.select('.coupon-dialog-body').boundingClientRect()
      query.select('.coupon-dialog-footer').boundingClientRect()
      query.exec(rects => {
        if (!this.data.detail || request !== this._detailRequest || rects.length !== 3 || rects.some(rect => !rect)) return
        const scrollHeight = Math.max(0, Math.min(rects[1].height, maxHeight - rects[0].height - rects[2].height))
        this.setData({
          dialogMaxHeight: maxHeight,
          scrollHeight,
          ...this.getScrollbarState(scrollHeight, rects[1].height, rects[0].height, scale),
        })
      })
    },
    getScrollbarState(viewportHeight, contentHeight, headerHeight, scale) {
      this._scrollbarMetrics = { viewportHeight, contentHeight, headerHeight, scale }
      // Leave the same 24px inset above and below the track, before the footer.
      const trackHeight = Math.max(0, headerHeight + viewportHeight - 48 * scale)
      const visible = viewportHeight > 0 && contentHeight > viewportHeight && trackHeight > 0
      const thumbHeight = visible ? trackHeight * viewportHeight / contentHeight : 0
      const progress = visible ? Math.max(0, Math.min(1, (this._detailScrollTop || 0) / (contentHeight - viewportHeight))) : 0
      return {
        scrollbarVisible: visible,
        scrollbarTrackHeight: trackHeight,
        scrollbarThumbHeight: thumbHeight,
        scrollbarOffset: progress * (trackHeight - thumbHeight),
      }
    },
    onDetailScroll(e) {
      if (!this.data.detail || !this._scrollbarMetrics) return
      const { viewportHeight, contentHeight, headerHeight, scale } = this._scrollbarMetrics
      this._detailScrollTop = Number(e.detail.scrollTop) || 0
      const actualHeight = Number(e.detail.scrollHeight) || contentHeight
      const state = this.getScrollbarState(viewportHeight, actualHeight, headerHeight, scale)
      if (Object.keys(state).some(key => state[key] !== this.data[key])) this.setData(state)
    },
    stopTouch() {},
    onRichTextLinkTap(e) {
      // Keep the existing mc-richtext link, telephone and tracking behavior.
      const { href, track_action: trackAction } = e.detail
      if (trackAction) {
        try {
          common.saAddEventArg(JSON.parse(trackAction.replace(/'/g, '"')))
        } catch (error) { /* Match the standard renderer's invalid-metadata fallback. */ }
      }
      if (!href) return
      if (href.indexOf('tel:') !== -1) {
        wx.makePhoneCall({ phoneNumber: href.replace(/tel:/g, '') })
      } else {
        common.goRoutePage(href)
      }
    },
    gotoShop(e) {
      const { mallId, id } = e.currentTarget.dataset
      common.goRoutePage(`${getApp().globalData.domain}a/home/${mallId}/shop/detail?id=${id}`)
    },
  },
})
