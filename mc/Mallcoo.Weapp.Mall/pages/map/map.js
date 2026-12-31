// pages/map/map.js
const common = require('../../utils/common.js')
Page({
  /**
   * 页面的初始数据
   */
  data: {},

  onHide: function() {
    wx.navigateBack({
      delta: 1,
    })
  },

  onLoad: function(option) {
    console.log(option)
    if (option == null) {
      return false
    }

    let name = decodeURIComponent(option.name)
    let latitude = parseFloat(option.latitude)
    let longitude = parseFloat(option.longitude)

    common.getLocationPoint({
      type: 'gcj02',
      success: function(res) {
        wx.openLocation({
          name: name,
          latitude: latitude,
          longitude: longitude,
          scale: 28,
        })
      },
    })
  },
})
