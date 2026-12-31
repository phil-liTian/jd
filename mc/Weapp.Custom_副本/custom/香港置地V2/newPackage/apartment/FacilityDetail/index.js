import master from '../../../utils/app/master'
import common from '../../../utils/common'
import { requestContent, normalizeRichContent } from '../Index/index.api'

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
    this._brandId = options.apartmentBrandId || options.id || ''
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
      if (!isContentId(this._brandId)) throw new Error('缺少有效的品牌 ID，请从公寓品牌详情进入')
      // 品牌公开详情中的配置设施使用 C-04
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
    return {
      title: this.data.title,
      path: this.shareUrl,
    }
  },
}))