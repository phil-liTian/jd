const regions = require('../../utils/regions')
const { banners, popup, exposureZone } = require('../../data/mock')
const analytics = require('../../utils/analytics')
const store = require('../../utils/event-store')

Page({
  data: {
    regions: [],
    banners,
    bannerIndex: 0,
    bannerExposureCount: 0,
    popup,
    exposureZone,
    popupVisible: false,
    popupClaimed: false,
    exposureReportCount: 0,
    eventCount: 0
  },
  onReady() {
    this.pageReady = true
    this.setupExposureObserver()
    this.setupCarouselObserver()
  },
  onShow() {
    this.setData({ regions: regions.decorate() })
    this.refreshCount()
    this.unsubscribe = store.subscribe(() => this.refreshCount())
    if (this.pageReady) {
      this.setupExposureObserver()
      this.setupCarouselObserver()
    }
  },
  onHide() {
    this.stopExposureObserver()
    this.stopCarouselObserver()
    this.stopListening()
  },
  onUnload() {
    this.stopExposureObserver()
    this.stopCarouselObserver()
    this.stopListening()
  },
  stopListening() {
    if (this.unsubscribe) this.unsubscribe()
    this.unsubscribe = null
  },
  refreshCount() { this.setData({ eventCount: store.list().length }) },
  setupExposureObserver() {
    this.stopExposureObserver()
    if (typeof wx.createIntersectionObserver !== 'function') return
    const observer = wx.createIntersectionObserver(this, { thresholds: [0, 0.5, 1] })
    this.exposureObserver = observer
    observer.relativeToViewport().observe('#exposure-zone', result => {
      if (this.exposureObserver !== observer) return
      const ratio = Number(result.intersectionRatio) || 0
      if (ratio > 0) {
        if (this.exposureZoneVisible) return
        this.exposureZoneVisible = true
        this.reportExposure(result)
      } else {
        this.exposureZoneVisible = false
      }
    })
  },
  stopExposureObserver() {
    if (this.exposureObserver) {
      this.exposureObserver.disconnect()
      this.exposureObserver = null
    }
    this.exposureZoneVisible = false
  },
  reportExposure(result) {
    const rect = result.boundingClientRect || {}
    const ratio = Number(result.intersectionRatio) || 0
    analytics.track('$MPExposure', {
      $element_id: exposureZone.id,
      $element_type: 'view',
      $element_content: exposureZone.name,
      $element_name: exposureZone.id,
      $element_eventname: exposureZone.name,
      page_ref_id: exposureZone.id,
      page_ref_name: exposureZone.name,
      item_position: 1,
      business_type: 'exposure',
      $element_visible_ratio: Math.round(ratio * 100) / 100,
      $element_top: Math.round(Number(rect.top) || 0),
      $element_left: Math.round(Number(rect.left) || 0),
      $element_width: Math.round(Number(rect.width) || 0),
      $element_height: Math.round(Number(rect.height) || 0)
    })
    this.setData({ exposureReportCount: this.data.exposureReportCount + 1 })
  },
  setupCarouselObserver() {
    this.stopCarouselObserver()
    if (typeof wx.createIntersectionObserver !== 'function') return
    const observer = wx.createIntersectionObserver(this, { thresholds: [0, 0.5, 1] })
    this.carouselObserver = observer
    observer.relativeToViewport().observe('#banner-stage', result => {
      if (this.carouselObserver !== observer) return
      const ratio = Number(result.intersectionRatio) || 0
      if (ratio > 0) {
        this.carouselVisible = true
        this.carouselRatio = ratio
        this.carouselRect = result.boundingClientRect || this.carouselRect
        this.exposeCurrentBanner(this.data.bannerIndex, 'viewport')
      } else {
        this.carouselVisible = false
        this.carouselRatio = 0
        this.carouselRect = null
        this.exposedBannerIndex = null
      }
    })
  },
  stopCarouselObserver() {
    if (this.carouselObserver) {
      this.carouselObserver.disconnect()
      this.carouselObserver = null
    }
    this.carouselVisible = false
    this.carouselRatio = 0
    this.carouselRect = null
    this.exposedBannerIndex = null
  },
  exposeCurrentBanner(index, source) {
    if (!this.carouselVisible || this.exposedBannerIndex === index) return
    const banner = banners[index]
    if (!banner) return
    this.exposedBannerIndex = index
    this.reportBannerExposure(banner, index, source)
  },
  reportBannerExposure(banner, index, source) {
    const rect = this.carouselRect || {}
    const ratio = this.carouselRatio > 0 ? this.carouselRatio : 1
    analytics.track('$MPExposure', {
      $element_id: banner.id,
      $element_type: 'view',
      $element_content: banner.title,
      $element_name: banner.id,
      $element_eventname: banner.title,
      page_ref_id: banner.id,
      page_ref_name: banner.title,
      item_position: index + 1,
      business_type: 'banner',
      banner_id: banner.id,
      banner_name: banner.title,
      change_source: source,
      $element_visible_ratio: Math.round(ratio * 100) / 100,
      $element_top: Math.round(Number(rect.top) || 0),
      $element_left: Math.round(Number(rect.left) || 0),
      $element_width: Math.round(Number(rect.width) || 0),
      $element_height: Math.round(Number(rect.height) || 0)
    })
    this.setData({ bannerExposureCount: this.data.bannerExposureCount + 1 })
  },
  normalizeChangeSource(source) {
    if (source === 'touch' || source === 'autoplay') return source
    return 'programmatic'
  },
  onBannerChange(event) {
    const index = Number(event.detail.current) || 0
    const banner = banners[index]
    if (!banner) return
    const source = this.normalizeChangeSource(event.detail.source)
    this.setData({ bannerIndex: index })
    this.exposeCurrentBanner(index, source)
  },
  chooseBanner(event) {
    const index = Number(event.currentTarget.dataset.index)
    const banner = banners[index]
    if (!banner) return
    analytics.annotate(event, { action_result: 'choose', banner_id: banner.id })
    this.setData({ bannerIndex: index })
  },
  openBanner(event) {
    const { itemId } = event.currentTarget.dataset
    const banner = banners.find(item => item.id === itemId)
    if (!banner) return
    analytics.annotate(event, { action_result: 'open', banner_id: banner.id })
    wx.navigateTo({
      url: '/pages/business/index?itemId=' + encodeURIComponent(banner.targetId) + '&regionId=carousel'
    })
  },
  openEntry(event) {
    analytics.annotate(event)
    const { regionId, itemId } = event.currentTarget.dataset
    wx.navigateTo({
      url: '/pages/business/index?itemId=' + encodeURIComponent(itemId) + '&regionId=' + encodeURIComponent(regionId)
    })
  },
  openPopup(event) {
    analytics.annotate(event, { action_result: 'open', popup_id: popup.id })
    this.setData({ popupVisible: true })
  },
  closePopup(event) {
    analytics.annotate(event, { action_result: 'close', popup_id: popup.id })
    this.setData({ popupVisible: false })
  },
  claimCoupon(event) {
    if (this.data.popupClaimed) return
    analytics.annotate(event, { action_result: 'claim', popup_id: popup.id })
    this.setData({ popupClaimed: true })
    wx.showToast({ title: '领取成功', icon: 'success' })
  },
  openEvents(event) {
    analytics.annotate(event)
    wx.navigateTo({ url: '/pages/events/index' })
  },
  onShareAppMessage() {
    return { title: '街区生活 · 发现身边的小美好', path: '/pages/home/index' }
  },
  onAddToFavorites() {
    return { title: '街区生活' }
  }
})
