const store = require('../../utils/event-store')
const analytics = require('../../utils/analytics')
const filters = ['全部', '点击', '页面', '应用', '分享 / 收藏', '曝光']

Page({
  data: { events: [], selected: 0, filters, total: 0 },
  onShow() {
    this.refresh()
    this.unsubscribe = store.subscribe(() => this.refresh())
  },
  onHide() { this.stopListening() },
  onUnload() { this.stopListening() },
  stopListening() {
    if (this.unsubscribe) this.unsubscribe()
    this.unsubscribe = null
  },
  refresh() {
    const selected = this.data.selected
    const all = store.list()
    const events = all.filter(item => {
      if (selected === 1) return item.event === '$MPClick'
      if (selected === 2) return ['$MPViewScreen', '$MPPageLeave'].indexOf(item.event) !== -1
      if (selected === 3) return ['$MPLaunch', '$MPShow', '$MPHide'].indexOf(item.event) !== -1
      if (selected === 4) return ['$MPShare', '$MPAddFavorites'].indexOf(item.event) !== -1
      if (selected === 5) return item.event === '$MPExposure'
      return true
    }).map(item => Object.assign({}, item, { json: JSON.stringify(item.payload, null, 2), open: item.id === this.openId }))
    this.setData({ events, total: all.length })
  },
  chooseFilter(event) {
    this.setData({ selected: event.currentTarget.dataset.index })
    this.refresh()
  },
  toggleDetail(event) {
    const id = event.currentTarget.dataset.id
    this.openId = this.openId === id ? null : id
    this.refresh()
  },
  copyEvent(event) {
    analytics.annotate(event)
    const item = store.list().find(item => item.id === event.currentTarget.dataset.id)
    if (item) wx.setClipboardData({ data: JSON.stringify(item.payload, null, 2) })
  },
  clear() { store.clear() }
})

