const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      showPage: false, // 页面展示开关
      routerMap: {}, // 跳转配置
      musicList: [],
      musicWaitCount: 0
    },

    onLoad: function () {
      this.getMallExtentionConfig()
      this.getMusicWaitCount()
      this.getMusicList()
    },

    onPullDownRefresh: function () {
      this.getMusicWaitCount()
      this.getMusicList()
    },

    // 获取配置的跳转链接
    getMallExtentionConfig () {
      const postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'CDGHTD_Music_Routes',
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: (res) => {
          if (res.d && res.d.ConfigValue) {
            const obj = JSON.parse(res.d.ConfigValue)
            this.setData({
              routerMap: obj
            })
          }
        },
        errorCallback: (err) => {}
      })
    },


    // 获取歌曲列表
    getMusicList (id) {
      wx.showLoading({
        title: '数据加载中',
      })

      const postData = {
        mallID: app.globalData.mallId
      }
      const url = `${app.globalData.domain}api/custom/CDGHTD/GetMySongs`

      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          if (res.d) {
            this.setData({
              musicList: res.d.SongOrders,
              musicConfig: res.d.Config,
              showPage: true
            })
          }

          wx.hideLoading()
          wx.stopPullDownRefresh()
        },

        errorCallback: (err) => {
          wx.stopPullDownRefresh()
          wx.hideLoading()
          common.showToast(err.e ? err.e : '网络异常,请重试')
        }
      })
    },

    // 获取等待歌曲数量
    getMusicWaitCount (id) {
      const postData = {
        mallID: app.globalData.mallId
      }
      const url = `${app.globalData.domain}api/custom/CDGHTD/QueryOrder`

      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          this.setData({
            musicWaitCount: res.d
          })
        },

        errorCallback: (err) => {}
      })
    },

    // 兑换
    exchangeMusic (e) {
      if (!this.data.musicConfig.IsEnable) {
        return
      }

      const item = e.currentTarget.dataset.item
      const postData = {
        mallID: app.globalData.mallId,
        ID: item.ID,
        CouponRuleNo: item.CouponRuleNo,
        CouponID: item.CouponID,
        VCode: item.VCode,
        CouponName: item.CouponName,
        SongID: item.SongID,
        SongTitle: item.SongTitle
      }
      const url = `${app.globalData.domain}api/custom/CDGHTD/Order`

      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          if (res.m == 1) {
            wx.showToast({
              icon: 'success',
              title: '点播成功',
            })

            this.getMusicList()
            this.getMusicWaitCount()
          }
        },

        errorCallback: (err) => {
          common.showToast(err.e ? err.e : '网络异常,请重试')
        }
      })
    }
  })
)