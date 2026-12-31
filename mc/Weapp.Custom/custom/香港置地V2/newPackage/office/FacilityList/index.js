import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getBuildingDetail } from '../index/index.api'
import { isContentId, normalizeOffice } from '../index/index.util'
import { assets } from './index.config'

Page(master.build({
  data: {
    assets,
    facilities: [],
    loadState: 'loading',
    errorMessage: '',
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._buildingId = options.officeBuildingId || options.id || ''
    return this.loadFacilities()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadFacilities () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    this.setData({ loadState: 'loading', errorMessage: '' })
    try {
      if (!isContentId(this._buildingId)) throw new Error('缺少有效的楼栋 ID，请从楼栋详情进入')
      const detail = await getBuildingDetail(this._buildingId)
      if (this._unloaded || version !== this._loadVersion) return
      const building = normalizeOffice(detail, this._buildingId, 'building')
      const facilities = building.facilities || []
      this.setData({ facilities, loadState: facilities.length ? 'ready' : 'empty' })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ facilities: [], loadState: 'error', errorMessage: error.message || '可用设施加载失败' })
    }
  },

  onDetailTap (event) {
    // 服务与空间：设施详情改为独立页面承载，不再使用弹窗
    if (this.data.loadState !== 'ready' || !isContentId(this._buildingId)) return
    const { index } = event.currentTarget.dataset
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/office/facilityDetail?officeBuildingId=${encodeURIComponent(this._buildingId)}&index=${index}`)
  },

  onImageError (event) {
    const { key } = event.currentTarget.dataset
    const index = this.data.facilities.findIndex(item => item.key === key)
    if (this._unloaded || index < 0) return
    const item = this.data.facilities[index]
    if (item.imageFailed) return
    this.setData({ [`facilities[${index}]`]: { ...item, imageFailed: true } })
  },

  onShareAppMessage () {
    return { title: '可用设施', path: this.shareUrl }
  },
}))