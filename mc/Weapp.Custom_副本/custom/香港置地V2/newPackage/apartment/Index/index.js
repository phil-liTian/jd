import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { assets, nearbyMoreUrl } from './index.config'
import { requestContent, formatTags, getNearbyList } from './index.api'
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

Page(master.build({
  data: {
    assets,
    nearbyMoreUrl,
    nearbyList: [],
    project: { headerImages: [], tags: [] },
    brands: [],
    rooms: [],
    loadState: 'loading',
    errorMessage: '',
    bannerIndex: 0,
    videoPlaying: false,
    showPanel: false,
    panelTitle: '',
    panelKind: '',
    panelItems: [],
    panelDetail: {},
    panelLoading: false,
    panelError: '',
    headCapsuleConfig: {
      preset: 'light',
    },
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._projectId = options.apartmentId || options.id || ''
    this.loadNearby()
    return this.loadProject()
  },

  onUnload () {
    this._unloaded = true
    this._requestVersion = (this._requestVersion || 0) + 1
    this._panelVersion = (this._panelVersion || 0) + 1
  },

  async loadProject () {
    const version = (this._requestVersion || 0) + 1
    this._requestVersion = version
    this.setData({ loadState: 'loading', errorMessage: '' })
    try {
      let id = this._projectId
      if (!id) {
        const list = await requestContent('apartment', 'getList')
        if (!Array.isArray(list)) throw new Error('公寓列表数据格式异常')
        if (this._unloaded || version !== this._requestVersion) return
        if (!list.length) {
          this.setData({ loadState: 'empty', brands: [], rooms: [] })
          return
        }
        // 文档约定同商场只配置一个公寓项目，按 C-01 返回顺序取首项
        const item = list[0]
        id = item.apartmentId
      }
      if (!isContentId(id)) throw new Error('公寓项目 ID 无效')
      const detail = await requestContent('apartment', 'getDetail', id)
      if (this._unloaded || version !== this._requestVersion) return
      if (!detail) throw new Error('公寓详情数据缺失')
      if (!detail || Array.isArray(detail) || !isContentId(detail.apartmentId) || typeof detail.name !== 'string') throw new Error('公寓详情数据格式异常')
      this._projectId = id
      const brands = asList(detail.apartmentBrandList).map(item => ({
        ...item,
        key: item.apartmentBrandId,
        tagText: formatTags(item),
        listImage: item.listImage || '',
      })).filter(item => item.name || item.nameEn || item.listImage)
      const rooms = asList(detail.roomTypeList).map(item => ({
        ...item,
        key: item.roomTypeId,
        tagText: formatTags(item),
        listImage: item.listImage || '',
      })).filter(item => item.name || item.tagText || item.listImage)
      const headerImages = Array.isArray(detail.headerImages) ? detail.headerImages.filter(item => typeof item === 'string' && item) : []
      const bannerItems = [
        ...(detail.hasVideo && detail.videoUrl ? [{ type: 'video', src: detail.videoUrl, key: 'video' }] : []),
        ...headerImages.map((src, index) => ({ type: 'image', src, key: `image-${index}` })),
      ]
      this.setData({
        project: {
          ...detail,
          logo: detail.logo || '',
          headerImages,
          bannerItems,
          tags: asTags(detail.tags),
          hasLocation: hasValidLocation(detail),
        },
        brands,
        rooms,
        bannerIndex: 0,
        loadState: 'ready',
      })
    } catch (error) {
      if (this._unloaded || version !== this._requestVersion) return
      this.setData({ loadState: 'error', errorMessage: error.message || '加载失败，请重试' })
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
    const bannerIndex = event.detail.current
    if (bannerIndex !== 0 && this.data.project.hasVideo && this.data.project.videoUrl) {
      wx.createVideoContext('apartment-banner-video', this).pause()
    }
    this.setData({ bannerIndex, videoPlaying: false })
  },

  onVideoTap () {
    const videoContext = wx.createVideoContext('apartment-banner-video', this)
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

  onLocationTap () {
    const { longitude, latitude, name, address } = this.data.project
    if (typeof longitude !== 'number' || typeof latitude !== 'number' || !Number.isFinite(longitude) || !Number.isFinite(latitude)) {
      return
    }
    wx.openLocation({ longitude, latitude, name, address, fail: () => common.showToast('无法打开地图，请稍后重试') })
  },

  onPhoneTap () {
    const { phone } = this.data.project
    if (!phone) return
    wx.makePhoneCall({
      phoneNumber: phone,
      fail: error => {
        if (!/cancel/.test(error.errMsg || '')) common.showToast('无法拨打电话，请稍后重试')
      },
    })
  },

  onReserveTap () {
    if (this.data.loadState !== 'ready') return common.showToast('请先加载公寓信息')
    return openApartmentReservation()
  },

  onAllTap (event) {
    this._panelVersion = (this._panelVersion || 0) + 1
    const { kind } = event.currentTarget.dataset
    if (kind === 'brands') {
      const { domain, mallId } = getApp().globalData
      common.goRoutePage(`${domain}a/custom/${mallId}/apartment/brandList`)
      return
    }
    if (kind === 'nearby' && this.data.nearbyMoreUrl) common.goRoutePage(this.data.nearbyMoreUrl)
  },

  onBrandTap (event) {
    const item = this.data.brands[event.currentTarget.dataset.index]
    if (!item) return
    if (!isContentId(item.apartmentBrandId)) return common.showToast('品牌 ID 无效')
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/apartment/brandDetail?apartmentBrandId=${encodeURIComponent(item.apartmentBrandId)}`)
  },

  onRoomTap (event) {
    const item = this.data.rooms[event.currentTarget.dataset.index]
    if (!item) return
    if (!isContentId(item.roomTypeId)) return common.showToast('户型 ID 无效')
    const { domain, mallId } = getApp().globalData
    const brandId = item.apartmentBrandId || item.brandId
    const brandQuery = isContentId(brandId) ? `&apartmentBrandId=${encodeURIComponent(brandId)}` : ''
    common.goRoutePage(`${domain}a/custom/${mallId}/apartment/roomDetail?roomTypeId=${encodeURIComponent(item.roomTypeId)}${brandQuery}`)
  },

  onCardTap (event) {
    const item = this.data.nearbyList[event.currentTarget.dataset.index]
    if (item && item.url) common.goRoutePage(item.url)
  },

  closePanel () {
    this._panelVersion = (this._panelVersion || 0) + 1
    this.setData({ showPanel: false })
  },

  stopPropagation () {
    return false
  },

  onShareAppMessage () {
    const { project } = this.data
    return {
      title: project.name || '西岸中环汇公寓',
      path: this.shareUrl,
      imageUrl: project.headerImages[0],
    }
  },
}))
