// pages/unlicensed/entry/entry.js
const app = getApp()
const api = require('../../../utils/api')

Page({
  data: {
    loading: false,
    showQRCode: false,
    showResult: false,
    showError: false,
    qrCodeUrl: '',
    expireTime: '',
    plateNumber: '',
    parkingLotName: '',
    entryTime: '',
    syncStatus: '',
    errorTitle: '',
    errorMsg: '',
    qrCodeId: '',
    scanSource: 'wechat'
  },

  onLoad: function(options) {
    // 判断是生成二维码还是扫码入场
    if (options.qrCodeId) {
      // 扫码入场
      this.scanEntry(options.qrCodeId)
    } else if (options.parkingLotId) {
      // 生成入场二维码
      this.generateQRCode(options.parkingLotId, options.parkingLotName, options.channel)
    } else {
      this.showError('参数错误', '缺少必要的参数')
    }
  },

  // 生成入场二维码
  generateQRCode: function(parkingLotId, parkingLotName, channel) {
    this.setData({ loading: true })

    api.post('/api/v1/unlicensed/qrcode/entry', {
      mallID: app.globalData.mallId,
      parkingLotId: parkingLotId,
      parkingLotName: parkingLotName,
      channel: channel || 'wechat'
    }).then(res => {
      this.setData({ loading: false })
      
      if (res.data) {
        this.setData({
          showQRCode: true,
          qrCodeUrl: res.data.qrCodeUrl,
          qrCodeId: res.data.qrCodeId,
          expireTime: this.formatTime(res.data.expireTime)
        })
      }
    }).catch(err => {
      this.setData({ loading: false })
      this.showError('生成二维码失败', err.message || '请稍后重试')
    })
  },

  // 扫码入场
  scanEntry: function(qrCodeId) {
    this.setData({ loading: true })

    api.post('/api/v1/unlicensed/entry/scan', {
      mallID: app.globalData.mallId,
      qrCodeId: qrCodeId,
      userId: app.globalData.userId,
      scanSource: this.data.scanSource
    }).then(res => {
      this.setData({ loading: false })
      
      if (res.data) {
        this.setData({
          showResult: true,
          plateNumber: res.data.plateNumber,
          parkingLotName: res.data.parkingLotName,
          entryTime: this.formatTime(res.data.entryTime),
          syncStatus: res.data.syncStatus
        })

        // 如果同步状态为pending，轮询查询结果
        if (res.data.syncStatus === 'pending') {
          this.pollEntryResult(res.data.recordId)
        }
      }
    }).catch(err => {
      this.setData({ loading: false })
      this.showError('入场失败', err.message || '请稍后重试')
    })
  },

  // 轮询查询入场结果
  pollEntryResult: function(recordId) {
    let pollCount = 0
    const maxPoll = 10
    const pollInterval = setInterval(() => {
      pollCount++
      
      api.get(`/api/v1/unlicensed/entry/result/${recordId}`).then(res => {
        if (res.data && res.data.syncStatus !== 'pending') {
          clearInterval(pollInterval)
          this.setData({
            syncStatus: res.data.syncStatus
          })
        }
      }).catch(() => {
        // 忽略错误，继续轮询
      })

      if (pollCount >= maxPoll) {
        clearInterval(pollInterval)
      }
    }, 2000)
  },

  // 跳转到车辆列表
  goToVehicleList: function() {
    wx.redirectTo({
      url: '/pages/unlicensed/vehicles/vehicles'
    })
  },

  // 显示错误
  showError: function(title, msg) {
    this.setData({
      showError: true,
      showQRCode: false,
      showResult: false,
      errorTitle: title,
      errorMsg: msg
    })
  },

  // 重试
  retry: function() {
    this.setData({ showError: false })
    this.onLoad({})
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
    const year = date.getFullYear()
    const month = (date.getMonth() + 1).toString().padStart(2, '0')
    const day = date.getDate().toString().padStart(2, '0')
    const hour = date.getHours().toString().padStart(2, '0')
    const minute = date.getMinutes().toString().padStart(2, '0')
    return `${year}-${month}-${day} ${hour}:${minute}`
  }
})