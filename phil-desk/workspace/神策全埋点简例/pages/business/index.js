const { getEntry, product, demoSources } = require('../../data/mock')
const regions = require('../../utils/regions')
const analytics = require('../../utils/analytics')

Page({
  data: { entry: null, product, regionId: '', sourceName: '', completed: false },
  onLoad(options) {
    const entry = getEntry(options.itemId)
    const region = regions.resolve(options.regionId) || demoSources[options.regionId]
    if (!entry) return
    this.setData({ entry, regionId: region ? region.id : '', sourceName: region ? region.name : '直接进入' })
  },
  onShow() {
    if (!this.data.entry) return
    analytics.trackPageView({
      $url_path: this.route,
      $title: '好物卡片',
      page_ref_id: product.id,
      page_ref_name: product.name
    })
  },
  favorite(event) {
    const completed = !this.data.completed
    analytics.annotate(event, { product_id: product.id, action_result: completed ? 'favorite' : 'unfavorite' })
    this.setData({ completed })
    wx.showToast({ title: completed ? '已收藏' : '已取消收藏', icon: 'success' })
  },
  onShareAppMessage() {
    const entry = this.data.entry
    return {
      title: product.name,
      path: entry ? '/pages/business/index?itemId=' + entry.id + '&regionId=' + this.data.regionId : '/pages/home/index'
    }
  },
  onAddToFavorites() { return { title: product.name } }
})
