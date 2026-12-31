const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
import {
  enCrypto
} from '../utils/util'

const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userToken: '',
      title: '',
      showConfirm: false,
      redirectUrl: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var self = this
      var thirdpartyUrl = 'https://guestexp.swireproperties.cn/splc-guestexp-crmpoc-vip-h5/pages/index/index?site=TLS'
      if (options && options.url) {
        var decodeUrl = decodeURIComponent(options.url)
        if (!common.isNullOrEmpty(decodeUrl)) {
          thirdpartyUrl = decodeUrl
        }
      }
      var miniopenid = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
      if (miniopenid) {
        this.gotoUrl(thirdpartyUrl, miniopenid)
      } else {
        let _this=this;
        wx.login({
          success: function (res) {
            var authCode = res.code
            var postData = {
              AppId: getApp().globalData.appId,
              MallId: getApp().globalData.mallId,
              AuthCode: authCode,
            }
            common.invokeAPI(api.ApiRootUrl_LiteApp + 'identitys/GetWxMiniOpenID', postData, {
              successCallback: function (res) {
                if (res && res.m == 1) {
                  _this.gotoUrl(thirdpartyUrl, res?.d?.WxMiniOpenId ?? "")
                }
              },
            })
          },
        })
      }
    },
    gotoUrl: function (thirdpartyUrl, miniopenid) {
      let pageurl = thirdpartyUrl + (miniopenid ? '?' + 'openId=' + enCrypto(miniopenid) : '') //跳转h5的地址
      if (thirdpartyUrl.indexOf('?') >= 0) {
        pageurl = thirdpartyUrl + (miniopenid ? '&openId=' + enCrypto(miniopenid) : '') //跳转h5的地址
      }
      console.log('==============================================')
      console.log(pageurl)
      console.log('==============================================')
      common.goRoutePage(pageurl, 'redirectTo', true)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {},
  }),
)