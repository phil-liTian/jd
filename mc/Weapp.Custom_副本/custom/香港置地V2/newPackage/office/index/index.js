import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getOfficeList, getOfficeDetail, getNearbyList } from './index.api'
import { isContentId, normalizeOffice } from './index.util'
import { assets, certifications, nearbyMoreUrl } from './index.config'

Page(master.build({
  data: {
    assets,
    certifications,
    nearbyMoreUrl,
    nearbyList: [],
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    office: { headerImages: [], tags: [], spaces: [], buildings: [] },
    bannerItems: [],
    loadState: 'loading',
    errorMessage: '',
    imageErrors: {},
    bannerIndex: 0,
    videoPlaying: false,
    showPhone: false,
    showContact: false,
    contactPhone: '',
    contactEmail: '',
    richTagStyle: { img: 'max-width:100%;height:auto;', p: 'margin:0 0 16rpx;' },
    headCapsuleConfig: {
      preset: 'light',
    },
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._officeId = options.officeId === undefined ? (options.id === undefined ? '' : options.id) : options.officeId
    this.loadNearby()
    return this.loadOffice()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadOffice () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    this.setData({ loadState: 'loading', errorMessage: '', videoPlaying: false })
    try {
      let id = this._officeId
      if (id === '') {
        // C-09 为公开全量列表，按返回顺序选首个项目，不写死项目 ID 或名称
        const list = await getOfficeList()
        if (this._unloaded || version !== this._loadVersion) return
        if (!Array.isArray(list)) throw new Error('办公项目列表数据格式异常')
        if (!list.length) {
          this.setData({ loadState: 'empty' })
          return
        }
        id = list[0] && list[0].officeId
      }
      if (!isContentId(id)) throw new Error('办公项目 ID 无效，请使用接口返回的 officeId')
      const detail = await getOfficeDetail(id)
      if (this._unloaded || version !== this._loadVersion) return
      const office = normalizeOffice(detail, id)
      const bannerItems = []
      if (office.hasVideo && office.videoUrl) bannerItems.push({ type: 'video', url: office.videoUrl, key: 'video' })
      office.headerImages.forEach((url, index) => bannerItems.push({ type: 'image', url, key: `image-${index}` }))
      this._officeId = id
      this.setData({ office, bannerItems, loadState: 'ready', bannerIndex: 0, videoPlaying: false, imageErrors: {} })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ loadState: 'error', errorMessage: error.message || '办公项目加载失败，请重试' })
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
    if (this.data.bannerItems[0] && this.data.bannerItems[0].type === 'video' && bannerIndex !== 0) {
      wx.createVideoContext('office-banner-video', this).pause()
    }
    this.setData({ bannerIndex, videoPlaying: false })
  },

  onImageError (event) {
    const { key } = event.currentTarget.dataset
    if (this._unloaded || !key || this.data.imageErrors[key]) return
    this.setData({ imageErrors: { ...this.data.imageErrors, [key]: true } })
    common.showToast('图片加载失败，请检查接口图片地址')
  },

  onVideoTap () {
    const videoContext = wx.createVideoContext('office-banner-video', this)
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
    const { office, loadState } = this.data
    const { longitude, latitude, name, address } = office
    if (loadState !== 'ready' || !Number.isFinite(longitude) || !Number.isFinite(latitude)) return common.showToast('暂未配置地图位置')
    wx.openLocation({ longitude, latitude, name, address, fail: () => common.showToast('无法打开地图，请稍后重试') })
  },

  openContact (phone, email) {
    if (!phone && !email) return common.showToast('暂未配置联系方式')
    this.setData({ showContact: true, contactPhone: phone || '', contactEmail: email || '' })
  },

  closeContact () {
    this.setData({ showContact: false, contactPhone: '', contactEmail: '' })
  },

  onSalesTap () {
    if (this.data.loadState !== 'ready') return common.showToast('办公信息尚未加载完成')
    this.openContact(this.data.office.phone, this.data.office.email)
  },

  onAllTap () {
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/office/officeBuildingList`)
  },

  onBuildingTap (event) {
    const item = this.data.office.buildings[event.currentTarget.dataset.index]
    if (this.data.loadState !== 'ready' || !item) return
    const id = item.officeBuildingId
    if (!isContentId(id)) return common.showToast('写字楼栋 ID 无效')
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/office/officeBuildingDetail?officeBuildingId=${encodeURIComponent(id)}`)
  },

  onNearbyTap (event) {
    const item = this.data.nearbyList[event.currentTarget.dataset.index]
    if (item && item.url) common.goRoutePage(item.url)
  },

  onAllNearbyTap () {
    if (this.data.nearbyMoreUrl) common.goRoutePage(this.data.nearbyMoreUrl)
  },

  onRichLinkTap (event) {
    const { href } = event.detail || {}
    if (href) common.goRoutePage(href)
  },

  onShareAppMessage () {
    return { title: this.data.office.name || '办公楼简介', path: this.shareUrl }
  },
}))
