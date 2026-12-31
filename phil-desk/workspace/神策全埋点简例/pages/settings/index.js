const regions = require('../../utils/regions')
const { entries } = require('../../data/mock')
const analytics = require('../../utils/analytics')

Page({
  data: { regions: [], availableEntries: entries, layouts: ['金刚图网格', '推荐列表'] },
  onLoad() { this.reload() },
  reload() {
    this.setData({ regions: regions.load().map(region => Object.assign({}, region, { key: region.id, choices: entries.map(entry => Object.assign({}, entry, { checked: region.itemIds.indexOf(entry.id) !== -1 })), layoutIndex: region.layout === 'grid' ? 0 : 1 })) })
  },
  editField(event) {
    const { index, field } = event.currentTarget.dataset
    if (['id', 'name'].indexOf(field) === -1) return
    this.setData({ ['regions[' + index + '].' + field]: event.detail.value })
  },
  toggleEnabled(event) {
    this.setData({ ['regions[' + event.currentTarget.dataset.index + '].enabled']: event.detail.value })
  },
  changeLayout(event) {
    const index = event.currentTarget.dataset.index
    const layoutIndex = Number(event.detail.value)
    this.setData({
      ['regions[' + index + '].layoutIndex']: layoutIndex,
      ['regions[' + index + '].layout']: layoutIndex === 0 ? 'grid' : 'cards'
    })
  },
  selectEntries(event) {
    const index = event.currentTarget.dataset.index
    const itemIds = event.detail.value
    this.setData({
      ['regions[' + index + '].itemIds']: itemIds,
      ['regions[' + index + '].choices']: entries.map(entry => Object.assign({}, entry, { checked: itemIds.indexOf(entry.id) !== -1 }))
    })
  },
  addRegion(event) {
    analytics.annotate(event)
    if (this.data.regions.length >= 10) {
      wx.showToast({ title: '最多支持 10 个区域', icon: 'none' })
      return
    }
    const id = 'custom_' + Date.now()
    this.setData({ regions: this.data.regions.concat({
      id, key: id, choices: entries.map(entry => Object.assign({}, entry, { checked: ['recommend', 'new'].indexOf(entry.id) !== -1 })), name: '自定义专区', enabled: true, layout: 'cards', layoutIndex: 1, itemIds: ['recommend', 'new']
    }) })
  },
  removeRegion(event) {
    analytics.annotate(event)
    if (this.data.regions.length <= 1) {
      wx.showToast({ title: '至少保留一个区域', icon: 'none' })
      return
    }
    this.setData({ regions: this.data.regions.filter((region, index) => index !== event.currentTarget.dataset.index) })
  },
  save(event) {
    analytics.annotate(event)
    const cleaned = this.data.regions.map(region => ({
      id: region.id.trim(), name: region.name.trim(), enabled: region.enabled,
      layout: region.layout, itemIds: region.itemIds
    }))
    try {
      regions.save(cleaned)
      wx.showToast({ title: '配置已保存', icon: 'success' })
      wx.navigateBack()
    } catch (error) {
      wx.showModal({ title: '请检查配置', content: error.message, showCancel: false })
    }
  },
  reset(event) {
    analytics.annotate(event)
    wx.showModal({
      title: '恢复默认区域',
      content: '将恢复发现好物金刚图区域。',
      success: result => {
        if (result.confirm) {
          regions.reset()
          this.reload()
          wx.showToast({ title: '已恢复默认', icon: 'success' })
        }
      }
    })
  }
})

