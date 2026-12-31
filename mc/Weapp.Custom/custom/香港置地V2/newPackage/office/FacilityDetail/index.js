import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getBuildingDetail } from '../index/index.api'
import { isContentId, normalizeOffice } from '../index/index.util'

// 服务与空间：以独立页面展示入口点击的单个设施（替代原弹窗详情）
Page(master.build({
  data: {
    title: '',
    facilities: [],
    loadState: 'loading',
    errorMessage: '',
    richTagStyle: {
      img: 'max-width:100%;height:auto;',
      p: 'margin:0 0 16rpx;',
    },
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._buildingId = options.officeBuildingId || options.id || ''
    this._index = Number(options.index)
    return this.loadFacilities()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadFacilities () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    this.setData({ loadState: 'loading', errorMessage: '', title: '' })
    try {
      if (!isContentId(this._buildingId)) throw new Error('缺少有效的楼栋 ID，请从楼栋详情进入')
      const detail = await getBuildingDetail(this._buildingId)
      if (this._unloaded || version !== this._loadVersion) return
      const building = normalizeOffice(detail, this._buildingId, 'building')
      const facilities = building.facilities || []
      // 仅展示入口点击的那一项设施
      const facility = facilities[this._index]
      this.setData({ facilities: facility ? [facility] : [], loadState: facility ? 'ready' : 'empty', title: (facility && facility.name) || '' })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ facilities: [], loadState: 'error', errorMessage: error.message || '设施详情加载失败' })
    }
  },

  onRichLinkTap (event) {
    const { href } = event.detail || {}
    if (href) common.goRoutePage(href)
  },

  onShareAppMessage () {
    return { title: this.data.title, path: this.shareUrl }
  },
}))