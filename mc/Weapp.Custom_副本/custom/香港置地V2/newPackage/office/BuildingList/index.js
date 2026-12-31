import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { getBuildingList } from '../index/index.api'
import { isContentId } from '../index/index.util'
import { normalizeBuildings } from './index.util'
import { assets } from './index.config'

Page(master.build({
  data: {
    assets,
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    buildings: [],
    loadState: 'loading',
    errorMessage: '',
    imageErrors: {},
  },

  onLoad () {
    this._unloaded = false
    return this.loadBuildings()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadBuildings () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    this.setData({ loadState: 'loading', errorMessage: '', imageErrors: {} })
    try {
      const list = await getBuildingList()
      if (this._unloaded || version !== this._loadVersion) return
      const buildings = normalizeBuildings(list, version)
      this.setData({ buildings, loadState: buildings.length ? 'ready' : 'empty' })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ buildings: [], loadState: 'error', errorMessage: error.message || '写字楼栋加载失败，请重试' })
    }
  },

  onImageError (event) {
    const { key } = event.currentTarget.dataset
    if (this._unloaded || !key || this.data.imageErrors[key]) return
    this.setData({ imageErrors: { ...this.data.imageErrors, [key]: true } })
  },

  onBuildingTap (event) {
    const item = this.data.buildings[event.currentTarget.dataset.index]
    if (this.data.loadState !== 'ready' || !item) return
    const id = item.officeBuildingId
    if (!isContentId(id)) return common.showToast('写字楼栋 ID 无效')
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/office/officeBuildingDetail?officeBuildingId=${encodeURIComponent(id)}`)
  },

  onShareAppMessage () {
    return { title: '写字楼栋', path: this.shareUrl }
  },
}))
