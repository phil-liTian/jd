const master = require("../../../utils/app/master.js")
const common = require("../../../utils/common.js")
const siteCommon = require("../../../utils/config/site.js")
const api = require("../../../utils/config/api.js")
import { enCrypto } from "../utils/util"

const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userToken: "",
      title: "",
      showConfirm: false,
      redirectUrl: "",
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var self = this
      var thirdpartyUrl = "https://wechatplat.cn/sanlitun/index.html"
      if (options && options.url) {
        var decodeUrl = decodeURIComponent(options.url)
        if (!common.isNullOrEmpty(decodeUrl)) {
          thirdpartyUrl = decodeUrl
        }
      }
      var requestData = { MallID: getApp().globalData.mallId }
      let that = this
      let userInfo = this.data.userInfo
      common.invokeAPI(api.ApiRootUrl_User + "user/GetMallCard", requestData, {
        successCallback: function(res) {
            that.gotoUrl(thirdpartyUrl,res.d.CardNo,res.d.UserName==null?"":res.d.UserName)
        },
        errorCallback: function(res) {
          if (res.m == 403) {
            var redirect = that.pageUrl
            var obcUrl = that.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
            common.goRoutePage(obcUrl, 'redirectTo')
          }
        },
      })
    },
    gotoUrl: function(thirdpartyUrl, cardNo,userName) {
      let pageurl =thirdpartyUrl
      if (thirdpartyUrl.indexOf("?") >= 0) {
        pageurl =
          thirdpartyUrl + "&cardNo=" +cardNo + "&userName=" +encodeURIComponent(encodeURIComponent(userName))//跳转h5的地址
      }else{
        pageurl =
          thirdpartyUrl + "?cardNo=" +cardNo + "&userName=" +encodeURIComponent(encodeURIComponent(userName))//跳转h5的地址
      }
      console.log("==============================================")
      console.log(pageurl)
      console.log("==============================================")
      common.goRoutePage(pageurl, "redirectTo", true)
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
    onShareAppMessage: function() {},
  }),
)
