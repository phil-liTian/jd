import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { requestContent, normalizeRichContent } from '../Index/index.api'
import { assets, richTagStyle } from './index.config'
import { openApartmentReservation } from '../reservation'

function isContentId (id) {
  return typeof id === 'string' && /^[1-9]\d*$/.test(id) &&
    (id.length < 19 || (id.length === 19 && id <= '9223372036854775807'))
}

function hasValidLocation (source) {
  const { longitude, latitude } = source || {}
  return Number.isFinite(longitude) && Number.isFinite(latitude) && Math.abs(longitude) <= 180 && Math.abs(latitude) <= 90
}

function formatAmount (amount) {
  return amount.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',')
}

export function formatRoomPrice (price) {
  return typeof price === 'number' && Number.isFinite(price) ? formatAmount(price) : ''
}

function getRoomPriceParts (price) {
  const value = formatRoomPrice(price)
  if (!value) return { value: '', integer: '', decimal: '' }
  const [integer, decimal] = value.split('.')
  return { value, integer, decimal: `.${decimal}` }
}

Page(master.build({
  data: {
    assets,
    richTagStyle,
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    room: {},
    brandContact: {},
    priceMin: { value: '', integer: '', decimal: '' },
    priceMax: { value: '', integer: '', decimal: '' },
    showPriceRange: false,
    loadState: 'loading',
    errorMessage: '',
    contactState: 'empty',
    contactError: '',
    bannerIndex: 0,
    bannerItems: [],
    videoPlaying: false,
    layoutExpanded: false,
    layoutExpandable: false,
    headCapsuleConfig: {
      preset: 'light',
    },
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._roomId = options.roomTypeId || options.id || ''
    this._brandId = options.apartmentBrandId || ''
    if (isContentId(this._roomId) && isContentId(this._brandId)) {
      this.loadBrandContact()
    }
    return this.loadRoom()
  },

  onUnload () {
    this._unloaded = true
    this._roomVersion = (this._roomVersion || 0) + 1
    this._contactVersion = (this._contactVersion || 0) + 1
  },

  async loadRoom () {
    const version = (this._roomVersion || 0) + 1
    this._roomVersion = version
    this.setData({ loadState: 'loading', errorMessage: '' })
    try {
      if (!isContentId(this._roomId)) throw new Error('缺少有效的户型 ID，请从品牌详情进入')
      // C-06：业务 ID 保持字符串，不通过 Number 转换
      const detail = await requestContent('roomType', 'getDetail', this._roomId)
      if (this._unloaded || version !== this._roomVersion) return
      if (!detail) throw new Error('户型详情数据缺失')
      if (!detail || Array.isArray(detail) || !isContentId(detail.roomTypeId) || typeof detail.name !== 'string') {
        throw new Error('户型详情数据格式异常')
      }
      this.applyRoom(detail)
    } catch (error) {
      if (this._unloaded || version !== this._roomVersion) return
      this.setData({ loadState: 'error', errorMessage: error.message || '户型详情加载失败' })
    }
  },

  applyRoom (detail) {
    const images = Array.isArray(detail.headerImages) ? detail.headerImages.filter(item => typeof item === 'string' && item) : []
    const tags = Array.isArray(detail.tags) ? detail.tags.filter(item => item && item.tagName) : []
    const bannerItems = [
      ...(detail.hasVideo && detail.videoUrl ? [{ type: 'video', url: detail.videoUrl, key: 'video' }] : []),
      ...images.map((url, index) => ({ type: 'image', url, key: `image-${index}` })),
    ]
    const priceMin = getRoomPriceParts(detail.priceMin)
    const priceMax = getRoomPriceParts(detail.priceMax)
    this.setData({
      room: {
        ...detail,
        headerImages: images,
        tags,
        layoutContent: normalizeRichContent(detail.layoutContent),
        featureContent: normalizeRichContent(detail.featureContent),
        basicBenefitsContent: normalizeRichContent(detail.basicBenefitsContent),
        valueAddedBenefitsContent: normalizeRichContent(detail.valueAddedBenefitsContent),
      },
      priceMin,
      priceMax,
      bannerItems,
      showPriceRange: Boolean(priceMin.value && priceMax.value && detail.priceMin !== detail.priceMax),
      bannerIndex: 0,
      videoPlaying: false,
      layoutExpanded: false,
      layoutExpandable: false,
      loadState: 'ready',
    })
  },

  async loadBrandContact () {
    if (!isContentId(this._brandId) || this._unloaded) return
    const version = (this._contactVersion || 0) + 1
    this._contactVersion = version
    this.setData({ contactState: 'loading', contactError: '' })
    try {
      // C-06 没有电话或地图字段，从来源品牌 C-04 读取，避免硬编码联系方式
      const brand = await requestContent('apartmentBrand', 'getDetail', this._brandId)
      if (this._unloaded || version !== this._contactVersion) return
      if (!brand) throw new Error('品牌联系信息缺失')
      if (!brand || Array.isArray(brand) || !isContentId(brand.apartmentBrandId)) throw new Error('品牌联系信息格式异常')
      this.setData({
        contactState: 'ready',
        brandContact: {
          name: brand.name || '',
          phone: brand.phone || '',
          address: brand.address || '',
          longitude: brand.longitude,
          latitude: brand.latitude,
          hasLocation: hasValidLocation(brand),
        },
      })
    } catch (error) {
      if (this._unloaded || version !== this._contactVersion) return
      this.setData({ contactState: 'error', contactError: error.message || '品牌联系信息加载失败', brandContact: {} })
    }
  },

  onBannerChange (event) {
    const bannerIndex = event.detail.current
    if (bannerIndex !== 0 && this.data.bannerItems[0] && this.data.bannerItems[0].type === 'video') {
      wx.createVideoContext('room-banner-video', this).pause()
    }
    this.setData({ bannerIndex, videoPlaying: false })
  },

  onVideoTap () {
    const videoContext = wx.createVideoContext('room-banner-video', this)
    if (!this.data.videoPlaying) {
      this._lastVideoTapTime = 0
      videoContext.play()
      return
    }
    const now = Date.now()
    if (now - (this._lastVideoTapTime || 0) < 300) {
      this._lastVideoTapTime = 0
      videoContext.pause()
      return
    }
    this._lastVideoTapTime = now
  },

  onVideoPlay () {
    this.setData({ videoPlaying: true })
  },

  onVideoPause () {
    this.setData({ videoPlaying: false })
  },

  onVideoEnded () {
    this.setData({ videoPlaying: false })
  },

  onLayoutReady (event) {
    if (this._unloaded) return
    const { windowWidth } = wx.getSystemInfoSync()
    this.setData({ layoutExpandable: event.detail.height > 144 * windowWidth / 393 + 1 })
  },

  onLayoutToggle () {
    this.setData({ layoutExpanded: !this.data.layoutExpanded })
  },

  onRichLinkTap (event) {
    const { href } = event.detail || {}
    if (!href) return
    common.goRoutePage(href)
  },

  onReserveTap () {
    if (this._unloaded || this.data.loadState !== 'ready') return
    return openApartmentReservation()
  },

  async onLocationTap () {
    if (this.data.contactState === 'error') await this.loadBrandContact()
    if (this._unloaded || this.data.loadState !== 'ready') return
    if (this.data.contactState === 'loading') return common.showToast('位置信息加载中，请稍后重试')
    if (this.data.contactState === 'error') return common.showToast(this.data.contactError)
    const { longitude, latitude, name, address } = this.data.brandContact
    if (!Number.isFinite(longitude) || !Number.isFinite(latitude)) return
    wx.openLocation({ longitude, latitude, name, address, fail: () => common.showToast('无法打开地图，请稍后重试') })
  },

  onShareAppMessage () {
    return { title: this.data.room.name || '户型详情', path: this.shareUrl }
  },
}))
