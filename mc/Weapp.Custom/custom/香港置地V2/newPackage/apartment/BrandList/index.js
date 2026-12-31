import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { requestContent } from '../Index/index.api'
import { assets } from './index.config'

Page(master.build({
  data: {
    assets,
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    brands: [],
    loadState: 'loading',
    errorMessage: '',
  },

  onLoad () {
    this._unloaded = false
    return this.loadBrands()
  },

  onUnload () {
    this._unloaded = true
    this._loadVersion = (this._loadVersion || 0) + 1
  },

  async loadBrands () {
    const version = (this._loadVersion || 0) + 1
    this._loadVersion = version
    this.setData({ loadState: 'loading', errorMessage: '' })
    try {
      // C-03：仅 mallId，无分页、无 apartmentId 筛选参数
      const list = await requestContent('apartmentBrand', 'getList')
      if (this._unloaded || version !== this._loadVersion) return
      if (!Array.isArray(list)) throw new Error('品牌列表数据格式异常')
      const brands = list.map(item => ({
        ...item,
        key: item.apartmentBrandId,
        image: item.listImage || item.logo || '',
      })).filter(item => item.name || item.nameEn || item.desc || item.image)
      this.setData({ brands, loadState: brands.length ? 'ready' : 'empty' })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ loadState: 'error', errorMessage: error.message || '品牌列表加载失败' })
    }
  },

  onDetailTap (event) {
    const item = this.data.brands[event.currentTarget.dataset.index]
    if (!item) return
    const { domain, mallId } = getApp().globalData
    const id = item.apartmentBrandId
    if (typeof id !== 'string' || !/^[1-9]\d*$/.test(id)) {
      return common.showToast('品牌 ID 无效')
    }
    const query = `?apartmentBrandId=${encodeURIComponent(id)}`
    common.goRoutePage(`${domain}a/custom/${mallId}/apartment/brandDetail${query}`)
  },

  onShareAppMessage () {
    return {
      title: '子品牌列表',
      path: this.shareUrl,
    }
  },
}))
