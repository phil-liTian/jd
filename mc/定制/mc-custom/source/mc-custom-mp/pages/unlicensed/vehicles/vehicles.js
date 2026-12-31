// pages/unlicensed/vehicles/vehicles.js
const app = getApp()
const api = require('../../../utils/api')

Page({
  data: {
    loading: false,
    vehicles: [],
    searchKeyword: ''
  },

  onLoad: function(options) {
    this.loadVehicles()
  },

  onShow: function() {
    // 每次显示页面时刷新列表
    this.loadVehicles()
  },

  onPullDownRefresh: function() {
    this.loadVehicles().then(() => {
      wx.stopPullDownRefresh()
    })
  },

  // 加载车辆列表
  loadVehicles: function() {
    this.setData({ loading: true })

    return api.get('/api/v1/unlicensed/vehicles', {
      mallID: app.globalData.mallId,
      userId: app.globalData.userId
    }).then(res => {
      const vehicles = (res.data || []).map(item => ({
        ...item,
        entryTime: this.formatTime(item.entryTime),
        duration: this.calculateDuration(item.entryTime),
        estimatedFee: (item.estimatedFee / 100).toFixed(2)
      }))

      this.setData({
        loading: false,
        vehicles: vehicles
      })
    }).catch(err => {
      this.setData({ loading: false })
      wx.showToast({
        title: err.message || '加载失败',
        icon: 'none'
      })
    })
  },

  // 搜索输入
  onSearchInput: function(e) {
    const keyword = e.detail.value
    this.setData({ searchKeyword: keyword })
    
    // 简单的前端过滤
    if (keyword) {
      const filtered = this.data.vehicles.filter(v => 
        v.parkingLotName.includes(keyword) || 
        v.plateNumber.includes(keyword)
      )
      this.setData({ vehicles: filtered })
    } else {
      this.loadVehicles()
    }
  },

  // 刷新列表
  refreshList: function() {
    this.loadVehicles()
  },

  // 去缴费
  goToPayment: function(e) {
    const item = e.currentTarget.dataset.item
    wx.navigateTo({
      url: `/pages/unlicensed/payment/payment?plateNumber=${item.plateNumber}&parkingLotName=${encodeURIComponent(item.parkingLotName)}`
    })
  },

  // 去入场
  goToEntry: function() {
    wx.navigateTo({
      url: '/pages/unlicensed/entry/entry'
    })
  },

  // 联系客服
  contactService: function() {
    wx.makePhoneCall({
      phoneNumber: app.globalData.servicePhone
    })
  },

  // 格式化时间
  formatTime: function(time) {
    if (!time) return ''
    const date = new Date(time)
    const month = (date.getMonth() + 1).toString().padStart(2, '0')
    const day = date.getDate().toString().padStart(2, '0')
    const hour = date.getHours().toString().padStart(2, '0')
    const minute = date.getMinutes().toString().padStart(2, '0')
    return `${month}-${day} ${hour}:${minute}`
  },

  // 计算停车时长
  calculateDuration: function(entryTime) {
    if (!entryTime) return '0分钟'
    
    const now = new Date()
    const entry = new Date(entryTime)
    const diff = now - entry
    
    const hours = Math.floor(diff / (1000 * 60 * 60))
    const minutes = Math.floor((diff % (1000 * 60 * 60)) / (1000 * 60))
    
    if (hours > 0) {
      return `${hours}小时${minutes}分钟`
    }
    return `${minutes}分钟`
  }
})