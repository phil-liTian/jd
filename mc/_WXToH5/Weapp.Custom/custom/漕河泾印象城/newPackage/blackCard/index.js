const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      receiveStatus: 0,
      receiveTextMap: {
        0: '领取黑卡',
        1: '该黑卡已被领取',
        2: '您已领取过黑卡',
        3: '您已领取过黑卡'
      }
    },

    onLoad: function (options) {
      this.setData({
        QRData: options.QRData
      }, () => {
        this.getConfigData()
      })
    },

    getConfigData () {
      wx.showLoading({
        title: '数据加载中',
      })
      common.invokeAPI(app.globalData.domain + 'api/custom/yxc/GetBlackCardActivityConfig', {
        MallID: app.globalData.mallId,
        QRData: this.data.QRData,
        UID: common.getUid()
      }, {
        successCallback: (res) => {
          if (res.d) {
            const bgImage = common.formatImgUrl(res.d.BGImage, 750, 0, 3),
                  activityStatus = res.d.ActivityCode,
                  receiveStatus = res.d.ReceiveStatus

            this.setData({
              bgImage,
              activityStatus,
              receiveStatus
            })
          }
          wx.hideLoading()
        },
        errorCallback: (err) => {
          wx.hideLoading()
          wx.showToast({
            title: err && err.e || '访问异常,请重试',
            icon: 'none',
            duration: 2000
          })
        }
      })
    },

    receiveCard () {
      if (this.data.isOprate) {
        return false
      }

      wx.showLoading({
        title: '领取中',
      })
      this.data.isOprate= true
      common.invokeAPI(app.globalData.domain + 'api/custom/yxc/ReceiveBlackCard', {
        MallID: app.globalData.mallId,
        QRData: this.data.QRData,
        UID: common.getUid()
      }, {
        successCallback: (res) => {
          wx.hideLoading()
          this.data.isOprate= false
          wx.showToast({
            title: '领取黑卡成功',
            icon: 'success'
          })
          this.getConfigData()
        },
        errorCallback: (err) => {
          wx.hideLoading()
          this.data.isOprate= false
          wx.showToast({
            title: err && err.e || '访问异常,请重试',
            icon: 'none',
            duration: 2000
          })
        }
      })
    },

    imgDone (e) {
      this.setData({
        imgHeight: e.detail.height
      })
    }
  })
)