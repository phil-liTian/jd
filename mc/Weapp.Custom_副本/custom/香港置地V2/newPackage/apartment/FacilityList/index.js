import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { requestContent, normalizeRichContent } from '../Index/index.api'
import { assets } from './index.config'

function isContentId (id) {
  return typeof id === 'string' && /^[1-9]\d*$/.test(id) &&
    (id.length < 19 || (id.length === 19 && id <= '9223372036854775807'))
}

function asText (value) {
  return typeof value === 'string' ? value.trim() : ''
}

function toFacility (item, index) {
  const facility = {
    key: `facility-${index}`,
    name: asText(item.name),
    subtitle: asText(item.subtitle),
    desc: asText(item.desc),
    listImage: asText(item.listImage),
    content: normalizeRichContent(item.content),
  }
  facility.hasDetail = Boolean(facility.listImage || facility.subtitle || facility.desc || facility.content)
  return facility
}

Page(master.build({
  data: {
    assets,
    statusBarHeight: getApp().globalData.statusBarHeight || 0,
    facilities: [],
    loadState: 'loading',
    errorMessage: '',
  },

  onLoad (options = {}) {
    this._unloaded = false
    this._brandId = options.apartmentBrandId || ''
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
      if (!isContentId(this._brandId)) throw new Error('缺少有效的品牌 ID，请从公寓品牌详情进入')
      // 品牌公开详情中的配置设施使用 C-04；认证住户“我的可用设施”使用 C-23
      const brand = await requestContent('apartmentBrand', 'getDetail', this._brandId)
      if (this._unloaded || version !== this._loadVersion) return
      if (!brand || typeof brand !== 'object' || Array.isArray(brand) || brand.apartmentBrandId !== this._brandId) {
        throw new Error('品牌详情数据格式异常')
      }
      const list = brand.facilities === null || brand.facilities === undefined ? [] : brand.facilities
      if (!Array.isArray(list) || list.some(item => !item || typeof item !== 'object' || Array.isArray(item))) {
        throw new Error('可用设施列表数据格式异常')
      }
      const facilities = list.map(toFacility).filter(item => item.name || item.hasDetail)
      this.setData({ facilities, loadState: facilities.length ? 'ready' : 'empty' })
    } catch (error) {
      if (this._unloaded || version !== this._loadVersion) return
      this.setData({ facilities: [], loadState: 'error', errorMessage: error.message || '可用设施加载失败' })
    }
  },

  onDetailTap (event) {
    // 服务与空间：设施详情改为独立页面承载，不再使用弹窗
    if (this.data.loadState !== 'ready' || !isContentId(this._brandId)) return
    const { index } = event.currentTarget.dataset
    const { domain, mallId } = getApp().globalData
    common.goRoutePage(`${domain}a/custom/${mallId}/apartment/facilityDetail?apartmentBrandId=${encodeURIComponent(this._brandId)}&index=${index}`)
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
    return {
      title: '可用设施',
      path: this.shareUrl,
    }
  },
}))