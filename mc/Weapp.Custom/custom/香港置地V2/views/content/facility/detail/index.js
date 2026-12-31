const master = require('../../../../utils/app/master.js')

// Quill 用 iframe 保存视频；mp-html 会过滤 iframe，直链视频需改为 video。
function normalizeFacilityRichContent (content) {
  if (typeof content !== 'string') return ''
  return content.replace(/<iframe\b((?:[^>"']|"[^"]*"|'[^']*')*)>\s*<\/iframe\s*>/gi, (iframe, attributes) => {
    let src = ''
    const attributePattern = /([^\s=]+)(?:\s*=\s*(?:"([^"]*)"|'([^']*)'|([^\s>]+)))?/g
    let attribute
    while ((attribute = attributePattern.exec(attributes))) {
      if (attribute[1].toLowerCase() === 'src') {
        src = (attribute[2] || attribute[3] || attribute[4] || '').trim()
        break
      }
    }
    // 普通网页 iframe 不作为视频处理，也不改写格式或视频地址。
    if (!/^(?:https?:)?\/\/[^\s<>"']+\.(?:mp4|webm|ogv|ogg|mov|m4v|3gp|m3u8)(?:[?#][^\s<>"']*)?$/i.test(src)) return iframe
    const escapedSrc = src.replace(/"/g, '&quot;')
    return `<video src="${escapedSrc}" controls style="width:100%;height:420rpx;"></video>`
  })
}

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    facility: null,
    facilityType: 'apartment',
    message: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options = {}) {
    this._disposed = false
    this._receivedFacility = false
    this.setData({ facilityType: options.type === 'office' ? 'office' : 'apartment' })
    const channel = this.getOpenerEventChannel && this.getOpenerEventChannel()
    if (channel && channel.on) {
      this._facilityChannel = channel
      this._receiveFacility = item => {
        if (this._disposed) return
        if (!item || typeof item.name !== 'string') {
          this.setData({ message: '设施信息无效，请返回列表重新选择' })
          return
        }
        this._receivedFacility = true
        this.setData({ facility: { ...item, content: normalizeFacilityRichContent(item.content) }, message: '' })
      }
      channel.on('facilityData', this._receiveFacility)
    }
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    if (!this._receivedFacility) {
      this.setData({ message: '请从可用设施列表选择设施' })
    }
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this._disposed = true
    if (this._facilityChannel && this._facilityChannel.off) {
      this._facilityChannel.off('facilityData', this._receiveFacility)
    }
  },

  backToFacilities () {
    wx.redirectTo({
      url: '/views/content/facility/list/index?type=' + this.data.facilityType,
    })
  },

}))
