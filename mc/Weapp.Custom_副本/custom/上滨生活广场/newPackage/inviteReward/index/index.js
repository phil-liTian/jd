// custom/activity/invite.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var $mid = getApp().globalData.mallId
var $Domain_custom_API = getApp().globalData.domain + 'api/custom/'
var $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteData: {},
      isShow: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      console.log(this.data.navigationBarHeight)
      this.getInvitingActivity(), this.getUserAndMallCard(), ($mid = getApp().globalData.mallId)
      $Domain_custom_API = getApp().globalData.domain + 'api/custom/'
      $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function(res) {
      let _this = this
      var inviteData = _this.data.inviteData
      console.log(common.getShareUrl($Domain_custom_WebSite + $mid + '/sbshgc/poster?id=' + inviteData.ID + '&uid=' + common.getUid() + '&from=singlemessage'))
      //console.log(common.formatImgUrl(inviteData.UserShareContent.Poster, 300, 300, 3, 100, '_raw'))
      if (!_this.data.isShow) {
        return
      }
      return {
        title: inviteData.UserShareContent.Title,
        path: common.getShareUrl($Domain_custom_WebSite + $mid + '/sbshgc/poster?id=' + inviteData.ID + '&uid=' + common.getUid() + '&from=singlemessage'),
        imageUrl: common.formatImgUrl(inviteData.UserShareContent.Poster, 300, 300, 3, 100, '_raw'),
      }
    },
    getInvitingActivity: function() {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI($Domain_custom_API + 'xtd/GetInvitingActivity', postData, {
        successCallback: function(res) {
          var data = res.d
          data.TimeShow = common.dateFormat(data.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(data.EndTime, 'yyyy.MM.dd')
          _this.setData({
            inviteData: data,
            isShow: true,
          })
        },
        errorCallback: function(res) {
          wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg })
        },
      })
    },
    getUserAndMallCard: function() {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetUserAndMallCard', postData, {
        successCallback: function(res) {
          var data = res.d
          _this.setData({
            TotalBonus: data.TotalBonus,
          })
        },
        errorCallback: function(res) {
          console.log('GetUserAndMallCard----获取用户信息失败')
        },
      })
    },
    gotoRecordPage: function() {
      common.goRoutePage($Domain_custom_WebSite + $mid + '/SBSHGC/inviterecord')
    },
    gotoRewardPage: function() {
      common.goRoutePage($Domain_custom_WebSite + $mid + '/SBSHGC/rewardlist')
    },
    gotoinvitedPage: function() {
      common.goRoutePage($Domain_custom_WebSite + $mid + '/SBSHGC/rewardscore')
    },
  })
)
