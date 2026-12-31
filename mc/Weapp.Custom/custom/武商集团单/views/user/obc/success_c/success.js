// views/user/obc/success/success.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const app = getApp()
var t_SuccessPage
var t_UserGiftPackage
// var n_SuccessPage = 5;

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      coutdown: '3',
      gotoUrl: '',
      n_SuccessPage: 3,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let dopenorbindcard = `https://m.mallcoo.cn/a/user/${getApp().globalData.mallId}/center#p=openorbindcard`
      this.setData({
        gotoUrl:
          `${getApp().globalData.domain 
          }a/user/${ 
          getApp().globalData.mallId 
          }/changecard?type=choosecard&redirectUrl=${ 
          encodeURIComponent(dopenorbindcard)}`,
      })
      this.getUserAndMallcard()
      this.timedCount()
    },
    // 页面5s倒计时
    timedCount: function () {
      var self = this

      t_SuccessPage = setInterval(function () {
        var n_SuccessPage = self.data.n_SuccessPage
        if (n_SuccessPage == 0) {
          clearInterval(t_SuccessPage)
          common.goRoutePage(self.data.backUrl, 'reLaunch')
          return false
        }
        if (n_SuccessPage == 2) {
          self.getUserAndMallcard()
        }
        self.setData({
          coutdown: n_SuccessPage--,
          n_SuccessPage: n_SuccessPage,
        })
      }, 1000)
    },
    getUserAndMallcard: function () {
      let postData = {
        MallID: getApp().globalData.mallId,
        ISRealBonus: true,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`, postData, {
        successCallback: function (res) {},
        errorCallback: function (res) {},
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var backUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
      backUrl = decodeURIComponent(backUrl)
      if (!backUrl || backUrl == 'undefined' || backUrl == 'null') {
        backUrl = getApp().globalData.homePageUrl
      }
      this.setData({
        backUrl: backUrl,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      clearInterval(t_SuccessPage)
      clearInterval(t_UserGiftPackage)
    },
    onUnload: function () {
      clearInterval(t_SuccessPage)
      clearInterval(t_UserGiftPackage)
    },
  })
)
