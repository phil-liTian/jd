const master = require('../../../utils/app/master.js')
const app = getApp()
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userAvatarUrl: getApp().globalData.defaultImgUrl, //用户头像
      userNickName: '', //用户昵称
      urlParam: '',
      routeType: '', //小程序：miniProgram；H5：''
      isRegisterOpenCard: false, //是否是注册即开卡
      code: '',
    },
    //获取用户信息
    onGetUserInfo: function(e) {
      var _this = this
      var detail = e.detail
      if (detail.errMsg.indexOf('ok') != -1) {
        _this.wxLogin()
        _this.getWxUserInfo(detail)
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    getWxUserInfo: function(detail) {
      let _this = this
      console.log(getApp().globalData)
      var paramData = {
        MallId: getApp().globalData.mallId,
        AppID: getApp().globalData.appId,
        Code: _this.data.code,
        EncryptedData: detail.encryptedData,
        Iv: detail.iv,
      }
      common.invokeAPI(getApp().globalData.domain + 'a/liteapp/api/user/GetWxMinUserInfo', paramData, {
        successCallback: function(res) {
          let userInfo = res.d
          _this.setData({
            userAvatarUrl: userInfo.AvatarUrl, //用户头像
            userNickName: userInfo.NickName,
          })
          common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, userInfo.UnionId)
          wx.redirectTo({
            url: '/views/user/obc/index/index' + _this.data.urlParam,
          })
        },
        errorCallback: function(res) {
          console.log(res)
        },
      })
    },
    wxLogin: function() {
      var _this = this
      wx.login({
        success(res) {
          console.log(res)
          if (res.code) {
            _this.setData({ code: res.code })
          } else {
            console.log(res)
          }
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      console.log(options, '8435uy3utiherkt')
      var pageUrl = decodeURIComponent(options.pageUrl)
      var params = !common.isNullOrEmpty(pageUrl.match(/\?.*/)) ? pageUrl.match(/\?.*/)[0] : ''
      if (params.length > 0 && params.startsWith('?')) {
        params = params.substring(1)
      }
      this.setData({
        urlParam: '?mallId=' + getApp().globalData.mallId + '&' + params + '&pageUrl=' + encodeURIComponent(pageUrl),
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      let _this = this
      var UnionId = common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName)
      console.log(!common.isNullOrEmpty(UnionId) && UnionId != 'null', UnionId)
      if (!common.isNullOrEmpty(UnionId) && UnionId != 'null') {
        wx.redirectTo({
          url: '/views/user/obc/index/index' + _this.data.urlParam,
        })
        return
      }
      // 查看是否授权
      wx.getSetting({
        success(res) {
          if (res.authSetting['scope.userInfo']) {
            // 已经授权，可以直接调用 getUserInfo 获取头像昵称
            wx.getUserInfo({
              success: function(res) {
                _this.getWxUserInfo(res)
              },
            })
          }
        },
      })
      this.wxLogin()
    },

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
  })
)
