const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
import utils from '../../../extra/utils.js'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      title: '周边好礼',
      domain: getApp().globalData.domain,
      giftList: [],
      location: {},
      hasLocationAuth: false,
      isShow: false,
      machineId: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        machineId: options.machineId,
      })
      wx.showLoading()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {
      this.getLocation()
    },
    getLocation () {
      if (this.data.hasLocationAuth) return
      wx.getLocation({
        type: 'wgs84',
        success: (res) => {
          this.data.location = res
          console.log(res)
          this.getList()
          this.setData({
            hasLocationAuth: true,
          })
        },
        fail: (res) => {
          console.log(res)
          this.setData({
            isShow: true,
          })
          wx.hideLoading()
        },
      })
    },
    openSet () {
      wx.openSetting({
        success (res) {
          if (res['scope.userLocation']) {
            console.log('位置打开了')
          }
        },
      })
    },
    onShareAppMessage () {
      let share = this.shareUrl
      return {
        path: share,
        title: '周边好礼',
        imageUrl: '',
      }
    },

    getList () {
      let data = {
        machineId: this.data.machineId,
        lat: this.data.location.latitude,
        lon: this.data.location.longitude,
      }
      common.invokeAPI(`${this.domain}api/smartvend/Activity/vicinityActivity`, data, {
        successCallback: (res) => {
          if (res.m === 1 && res.d && res.d.data) {
            console.log(res)
            this.setData({
              giftList: res.d.data,
              isShow: true,
            })
          } else {
            wx.showToast({
              title: res.d.msg,
              icon: 'error',
            })
            this.setData({
              isShow: true,
            })
          }
          wx.hideLoading()
        },
        errorCallback: (res) => {
          console.log(res)
          wx.hideLoading()
        },
      })
    },


    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */

  })
)
