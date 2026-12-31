const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showPage: true,
      homeUrl: getApp().globalData.homePageUrl,
      cardPhoto: '',
      cardTitle: '',
      upgradeSuccess: '',
    },
    onLoad: function(options) {
      // this._getUserInfo()
      this._getCardInfo()
    },
    _getCardInfo() {
      const postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/ZZW/CheckAndUpdateMallCard`, postData, {
        successCallback: res => {
          console.log('校验卡等级', res)
          if (res.m === 1001 || res.m === 1003) {
            const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
            common.goRoutePage(url, 'reLaunch')
            return
          }
          if (res.d.data) {
            const cardPhoto = common.formatImgUrl(res.d.data.cardPhoto)
            const cardTitle = res.d.data.cardTitle
            const upgradeSuccess = res.d.data.upgradeSuccess
            this.setData({
              showPage: false,
              cardPhoto,
              cardTitle,
              upgradeSuccess,
            })
          } else {
            if (res.d.bizCode === 403) {
              var obcurl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(`${this.pageUrl}`)}`
              common.goRoutePage(obcurl)
              return
            }

            common.showToast(res.d.msg)
          }
        },
        errorCallback: error => {
          if (error.m === 1001 || error.m === 1003) {
            const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
            common.goRoutePage(url, 'reLaunch')
            return
          }
          common.showToast(error.e)
        },
      })
    },
    goCenter() {
      const url = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
      common.goRoutePage(url, 'reLaunch')
    },
    goHome() {
      common.goRoutePage(this.data.homeUrl, 'reLaunch')
    },
    _getUserInfo() {
      const pastData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetUserAndMallCard`, pastData, {
        successCallback: res => {
          console.log('res', res)
          if (res.d) {
            this.setData({
              lastBonus: res.d.Bonus,
            })
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
