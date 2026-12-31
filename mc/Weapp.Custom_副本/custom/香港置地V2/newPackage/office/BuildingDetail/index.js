import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getBuildingDetail, getNearbyList } from '../index/index.api'
import { isContentId, normalizeOffice } from '../index/index.util'
import { assets, certifications, nearbyMoreUrl } from './index.config'

function getPanelHeight () {
  return Math.round(wx.getSystemInfoSync().windowHeight * 0.65)
}

function hasValidLocation (building) {
  const { longitude, latitude } = building
  return Number.isFinite(longitude) && Number.isFinite(latitude) && Math.abs(longitude) <= 180 && Math.abs(latitude) <= 90
}

Page(master.build({
  data: {
    assets,
    certifications,
    nearbyMoreUrl,
    nearbyList: [],
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    building: { headerImages: [], tags: [], spaces: [], facilities: [] },
    bannerItems: [],
    loadState: 'loading',
    errorMessage: '',
    bannerIndex: 0,
    imageErrors: {},
    videoPlaying: false,
    showPhone: false,
    showContact: false,
    showPanel: false,
    panelTitle: '',
    panelItems: [],
    panelHeight: getPanelHeight(),
    richTagStyle: { img: 'max-width:100%;height:auto;', p: 'margin:0 0 16rpx;' },
    headCapsuleConfig: {
      preset: 'light',
    },
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._buildingId = options.officeBuildingId === undefined ? options.id : options.officeBuildingId
    this.loadNearby()
    return this.loadBuilding()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadBuilding () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    this.setData({ loadState: 'loading', errorMessage: '', videoPlaying: false, showPanel: false, panelItems: [] })
    try {
      const id = this._buildingId
      if (!isContentId(id)) throw new Error('楼栋信息无效，请返回列表重新选择')
      const detail = await getBuildingDetail(id)
      if (this._unloaded || version !== this._loadVersion) return
      const building = normalizeOffice(detail, id, 'building')
      const bannerItems = []
      if (building.hasVideo && building.videoUrl) bannerItems.push({ type: 'video', url: building.videoUrl, key: 'video' })
      building.headerImages.forEach((url, index) => bannerItems.push({ type: 'image', url, key: `image-${index}` }))
      building.hasLocation = hasValidLocation(building)
      this.setData({ building, bannerItems, loadState: 'ready', bannerIndex: 0, videoPlaying: false, imageErrors: {} })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ loadState: 'error', errorMessage: error.message || '楼栋详情加载失败，请重试' })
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

  onBannerChange (event) {
    if (this._unloaded) return
    const bannerIndex = event.detail.current
    if (this.data.bannerItems[0] && this.data.bannerItems[0].type === 'video' && bannerIndex !== 0) {
      wx.createVideoContext('building-banner-video', this).pause()
    }
    this.setData({ bannerIndex, videoPlaying: false })
  },

  onImageError (event) {
    const { key } = event.currentTarget.dataset
    if (this._unloaded || !key || this.data.imageErrors[key]) return
    this.setData({ imageErrors: { ...this.data.imageErrors, [key]: true } })
  },

  onVideoTap () {
    const videoContext = wx.createVideoContext('building-banner-video', this)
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

  onLocationTap () {
    const { building, loadState } = this.data
    if (loadState !== 'ready') return
    const { longitude, latitude, name, address } = building
    if (!building.hasLocation) return common.showToast('暂未配置地图位置')
    wx.openLocation({ longitude, latitude, name, address, fail: () => common.showToast('无法打开地图，请稍后重试') })
  },

  onPhoneTap () {
    const { building, loadState } = this.data
    if (loadState !== 'ready') return
    if (!building.phone && !building.email) return common.showToast('暂未配置联系方式')
    this.setData({ showContact: true })
  },

  closeContact () {
    this.setData({ showContact: false })
  },

  onSalesTap () {
    if (this.data.loadState === 'ready' && this.data.building.contactSalesEnabled) this.onPhoneTap()
  },

  onFacilityTap (event) {
    // 服务与空间：设施详情改为独立页面承载，不再使用弹窗
    if (this.data.loadState !== 'ready' || !isContentId(this._buildingId)) return
    const { index } = event.currentTarget.dataset
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/office/facilityDetail?officeBuildingId=${encodeURIComponent(this._buildingId)}&index=${index}`)
  },

  onAllFacilitiesTap () {
    if (this.data.loadState !== 'ready' || !isContentId(this._buildingId)) return
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/office/facilityList?officeBuildingId=${encodeURIComponent(this._buildingId)}`)
  },

  onNearbyTap (event) {
    const item = this.data.nearbyList[event.currentTarget.dataset.index]
    if (item && item.url) common.goRoutePage(item.url)
  },

  onAllNearbyTap () {
    if (this.data.nearbyMoreUrl) common.goRoutePage(this.data.nearbyMoreUrl)
  },

  closePanel () {
    this.setData({ showPanel: false, panelItems: [] })
  },

  stopPropagation () {
    return false
  },

  onRichLinkTap (event) {
    const { href } = event.detail || {}
    if (href) common.goRoutePage(href)
  },

  onShareAppMessage () {
    return { title: this.data.building.name || '写字楼栋详情', path: this.shareUrl }
  },
}))
