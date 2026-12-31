const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    data: {
      loading: true,
      items: [],
      date: '',
      time: '',
      imgUrl: '',
      // 轮询定时器
      pollingTimer: null,
      // 最大轮询次数（60秒）
      maxPollingCount: 60,
      // 当前轮询次数
      pollingCount: 0,
    },

    onLoad:function (options) {
      const orderId = options && options.orderId
      const mallId = options && options.mallId && getApp().globalData.mallId
      // 有orderId时调用接口获取票据图片
      this.orderId = orderId
      this.mallId = mallId || ''
      this.fetchTicketImage(orderId, mallId)
     
    },

    onUnload () {
      // 页面卸载时清除定时器
      this.clearPollingTimer()
    },

    // 清除轮询定时器
    clearPollingTimer () {
      if (this.pollingTimer) {
        clearTimeout(this.pollingTimer)
        this.pollingTimer = null
      }
    },

    // 调用A接口：申请票据
    fetchTicketImage (orderId, mallId) {
      const url = `${api.ApiRootUrl_Shopping}order/ApplyTicket?mallId=${mallId || ''}&orderId=${orderId || ''}`

      common.invokeAPI(url, {}, {
        successCallback: res => {
          if (res.m === 1) {
            // A接口返回成功，开始调用B接口轮询
            this.startPollingTicketStatus(orderId, mallId)
          } else {
            // m !== 1，显示错误提示
            this.showError(res.e || '申请失败，请联系客服人员')
          }
        },
        errorCallback: res => {
          // A接口调用失败
          this.showError(res?.e || '申请失败，请联系客服人员')
        },
      })
    },

    // 开始轮询B接口：获取票据状态
    startPollingTicketStatus (orderId, mallId) {
      this.pollingCount = 0
      this.pollTicketStatus(orderId, mallId)
    },

    // 轮询获取票据状态
    pollTicketStatus (orderId, mallId) {
      const url = `${api.ApiRootUrl_Shopping}order/GetTicketStatus?mallId=${mallId || ''}&orderId=${orderId || ''}`

      common.invokeAPI(url, {}, {
        successCallback: res => {
          if (res.m === 1 && res.d) {
            // B接口返回成功且有图片地址，停止loading，显示图片
            this.clearPollingTimer()
            this.setData({
              loading: false,
              imgUrl: res.d,
            })
          } else {
            // 继续轮询
            this.continuePolling(orderId, mallId)
          }
        },
        errorCallback: () => {
          // B接口调用失败，继续轮询
          this.continuePolling(orderId, mallId)
        },
      })
    },

    // 继续轮询
    continuePolling (orderId, mallId) {
      this.pollingCount++
      if (this.pollingCount >= this.maxPollingCount) {
        // 超过最大轮询次数，停止轮询并提示
        this.clearPollingTimer()
        this.showError('获取票据超时，请稍后重试')
        return
      }
      // 每秒轮询一次
      this.pollingTimer = setTimeout(() => {
        this.pollTicketStatus(orderId, mallId)
      }, 1000)
    },

    // 显示错误提示
    showError (msg) {
      this.setData({ loading: false })
      wx.showModal({
        title: '提示',
        content: msg,
        showCancel: false,
        success: () => {
          // 点击确认后返回上一页
          wx.navigateBack()
        },
      })
    },
    onSaveTap () {
      if (this.data.loading) return
      const filePath = this.data.imgUrl
      if (!filePath) {
        wx.showToast({ title: '图片未生成', icon: 'none' })
        return
      }
      const proceed = () => {
        wx.showLoading({ title: '保存中...' })
        // 判断是否为网络图片，需要先下载到本地
        if (filePath.startsWith('http')) {
          wx.downloadFile({
            url: filePath,
            success: downloadRes => {
              if (downloadRes.statusCode === 200) {
                this.saveImageToAlbum(downloadRes.tempFilePath)
              } else {
                wx.hideLoading()
                wx.showToast({ title: '下载图片失败', icon: 'none' })
              }
            },
            fail: () => {
              wx.hideLoading()
              wx.showToast({ title: '下载图片失败', icon: 'none' })
            },
          })
        } else {
          this.saveImageToAlbum(filePath)
        }
      }
      wx.getSetting({
        success: res => {
          const hasAuth =
            res.authSetting && res.authSetting['scope.writePhotosAlbum']
          if (hasAuth) {
            proceed()
          } else {
            wx.authorize({
              scope: 'scope.writePhotosAlbum',
              success: proceed,
              fail: () => {
                wx.showModal({
                  title: '提示',
                  content: '需要相册写入权限，是否前往设置开启？',
                  confirmText: '去设置',
                  cancelText: '取消',
                  success: mres => {
                    if (mres.confirm) {
                      wx.openSetting({})
                    }
                  },
                })
              },
            })
          }
        },
        fail: () => {
          wx.authorize({
            scope: 'scope.writePhotosAlbum',
            success: proceed,
            fail: () => {
              wx.showModal({
                title: '提示',
                content: '需要相册写入权限，是否前往设置开启？',
                confirmText: '去设置',
                cancelText: '取消',
                success: mres => {
                  if (mres.confirm) {
                    wx.openSetting({})
                  }
                },
              })
            },
          })
        },
      })
    },
    // 保存图片到相册
    saveImageToAlbum (filePath) {
      wx.saveImageToPhotosAlbum({
        filePath,
        success: () => {
          wx.hideLoading()
          wx.showToast({ title: '已保存到相册', icon: 'success' })
        },
        fail: err => {
          wx.hideLoading()
          console.error('保存失败', err)
          const msg = (err && err.errMsg) || ''
          if (
            msg.indexOf('auth deny') !== -1 ||
            msg.indexOf('auth denied') !== -1
          ) {
            wx.showModal({
              title: '提示',
              content: '需要相册写入权限，是否前往设置开启？',
              confirmText: '去设置',
              cancelText: '取消',
              success: mres => {
                if (mres.confirm) {
                  wx.openSetting({})
                }
              },
            })
          } else {
            wx.showToast({ title: '保存失败，请重试', icon: 'none' })
          }
        },
      })
    },
  })
)
