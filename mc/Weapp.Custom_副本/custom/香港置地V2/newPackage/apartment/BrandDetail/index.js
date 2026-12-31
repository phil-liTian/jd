import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { requestContent, formatTags, getNearbyList } from '../Index/index.api'
import { assets, nearbyMoreUrl } from './index.config'
import { openApartmentReservation } from '../reservation'

function isContentId (id) {
  return typeof id === 'string' && /^[1-9]\d*$/.test(id) &&
    (id.length < 19 || (id.length === 19 && id <= '9223372036854775807'))
}

function asList (value) {
  return Array.isArray(value) ? value.filter(item => item && typeof item === 'object') : []
}

function asTags (value) {
  return asList(value).filter(item => typeof item.tagName === 'string' && item.tagName.trim())
}

function hasValidLocation (source) {
  const { longitude, latitude } = source || {}
  return Number.isFinite(longitude) && Number.isFinite(latitude) && Math.abs(longitude) <= 180 && Math.abs(latitude) <= 90
}

function hasCardContent (item) {
  return Boolean(item && (item.name || item.subtitle || item.desc || item.listImage || item.content))
}

Page(master.build({
  data: {
    assets,
    nearbyMoreUrl,
    nearbyList: [],
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    brand: {},
    rooms: [],
    facilities: [],
    appliances: [],
    loadState: 'loading',
    errorMessage: '',
    bannerIndex: 0,
    videoPlaying: false,
    showPanel: false,
    panelMode: '',
    panelKind: '',
    panelTitle: '',
    panelItems: [],
    panelDetail: {},
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._brandId = options.apartmentBrandId || options.id || ''
    this.loadNearby()
    return this.loadBrand()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadBrand () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    this.setData({ loadState: 'loading', errorMessage: '' })
    try {
      if (!isContentId(this._brandId)) throw new Error('缺少有效的品牌 ID，请从子品牌列表进入')
      // C-04：列表中的 apartmentBrandId 作为字符串 id，不转换成 Number
      const detail = await requestContent('apartmentBrand', 'getDetail', this._brandId)
      if (this._unloaded || version !== this._loadVersion) return
      if (!detail) throw new Error('品牌详情数据缺失')
      if (!detail || Array.isArray(detail) || !isContentId(detail.apartmentBrandId) || typeof detail.name !== 'string') {
        throw new Error('品牌详情数据格式异常')
      }
      this.applyBrand(detail)
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ loadState: 'error', errorMessage: error.message || '品牌详情加载失败' })
    }
  },

  async loadNearby () {
    try {
      const nearbyList = await getNearbyList()
      if (!this._unloaded) this.setData({ nearbyList })
    } catch {
      // 忽略此处异常，继续后续流程
    }
  },

  applyBrand (detail) {
    const images = Array.isArray(detail.headerImages) ? detail.headerImages.filter(item => typeof item === 'string' && item) : []
    const bannerItems = [
      ...(detail.hasVideo && detail.videoUrl ? [{ type: 'video', url: detail.videoUrl }] : []),
      ...images.map(url => ({ type: 'image', url })),
    ]
    const rooms = asList(detail.roomTypeList).map((item, index) => ({
      ...item,
      key: item.roomTypeId || `room-${index}`,
      tagText: formatTags(item),
      listImage: item.listImage || '',
    })).filter(item => item.name || item.tagText || item.listImage)
    const facilities = asList(detail.facilities).filter(hasCardContent).map((item, index) => ({
      ...item,
      key: `facility-${index}`,
      listImage: item.listImage || '',
    }))
    const appliances = asList(detail.applianceList).filter(hasCardContent).map((item, index) => ({ ...item, key: item.applianceId || `appliance-${index}` }))
    this.setData({
      brand: {
        ...detail,
        logo: detail.logo || '',
        headerImages: images,
        bannerItems,
        tags: asTags(detail.tags),
        hasLocation: hasValidLocation(detail),
      },
      rooms,
      facilities,
      appliances,
      bannerIndex: 0,
      loadState: 'ready',
      headCapsuleConfig: {
        preset: 'light',
      },
    })
  },

  onBannerChange (event) {
    const bannerIndex = event.detail.current
    if (bannerIndex !== 0 && this.data.brand.bannerItems[0] && this.data.brand.bannerItems[0].type === 'video') {
      wx.createVideoContext('brand-banner-video', this).pause()
    }
    this.setData({ bannerIndex, videoPlaying: bannerIndex === 0 && this.data.videoPlaying })
  },

  onVideoTap () {
    const videoContext = wx.createVideoContext('brand-banner-video', this)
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

  onReserveTap () {
    if (this.data.loadState !== 'ready') return common.showToast('请先加载公寓信息')
    return openApartmentReservation()
  },

  onPhoneTap () {
    const { phone } = this.data.brand
    if (this.data.loadState !== 'ready' || !phone) return
    wx.makePhoneCall({
      phoneNumber: phone,
      fail: error => {
        if (!/cancel/.test(error.errMsg || '')) common.showToast('无法拨打电话，请稍后重试')
      },
    })
  },

  onLocationTap () {
    const { longitude, latitude, name, address } = this.data.brand
    if (this.data.loadState !== 'ready' || !Number.isFinite(longitude) || !Number.isFinite(latitude)) {
      return
    }
    wx.openLocation({ longitude, latitude, name, address, fail: () => common.showToast('无法打开地图，请稍后重试') })
  },

  onAllTap (event) {
    const { kind } = event.currentTarget.dataset
    if (kind === 'nearby') {
      if (this.data.nearbyMoreUrl) common.goRoutePage(this.data.nearbyMoreUrl)
      return
    }
    if (kind === 'facilities') {
      const brandId = this._brandId || this.data.brand.apartmentBrandId
      if (!isContentId(brandId)) return common.showToast('品牌 ID 无效')
      const { domain, mallId } = getApp().globalData
      return common.goRoutePage(`${domain}a/custom/${mallId}/apartment/facilityList?apartmentBrandId=${encodeURIComponent(brandId)}`)
    }
    const items = this.getItems(kind)
    if (!items.length) return
    this.setData({
      showPanel: true,
      panelMode: 'list',
      panelKind: kind,
      panelTitle: kind === 'facilities' ? '可用设施' : '周边介绍',
      panelItems: items,
    })
  },

  getItems (kind) {
    return ({ facilities: this.data.facilities, appliances: this.data.appliances, nearby: this.data.nearbyList })[kind] || []
  },

  onRoomTap (event) {
    const item = this.data.rooms[event.currentTarget.dataset.index]
    if (!item) return
    const { domain, mallId } = getApp().globalData
    const brandId = this._brandId || this.data.brand.apartmentBrandId
    if (!isContentId(item.roomTypeId) || !isContentId(brandId)) return common.showToast('户型或品牌 ID 无效')
    common.goRoutePage(`${domain}a/custom/${mallId}/apartment/roomDetail?roomTypeId=${encodeURIComponent(item.roomTypeId)}&apartmentBrandId=${encodeURIComponent(brandId)}`)
  },

  onCardTap (event) {
    const { kind, index } = event.currentTarget.dataset
    const item = this.getItems(kind)[index]
    if (!item) return
    if (kind === 'nearby') {
      if (item.url) common.goRoutePage(item.url)
      return
    }
    if (kind === 'facilities') {
      // 服务与空间：设施详情改为独立页面承载，不再使用弹窗
      const brandId = this._brandId || this.data.brand.apartmentBrandId
      if (!isContentId(brandId)) return common.showToast('品牌 ID 无效')
      const { domain, mallId } = getApp().globalData
      return common.goRoutePage(`${domain}a/custom/${mallId}/apartment/facilityDetail?apartmentBrandId=${encodeURIComponent(brandId)}&index=${index}`)
    }
    this.setData({
      showPanel: true,
      panelMode: 'detail',
      panelKind: kind,
      panelTitle: item.name,
      panelDetail: { ...item, image: item.listImage },
    })
  },

  closePanel () {
    this.setData({ showPanel: false })
  },

  stopPropagation () {
    return false
  },

  onShareAppMessage () {
    return { title: this.data.brand.name || '品牌详情', path: this.shareUrl }
  },
}))
