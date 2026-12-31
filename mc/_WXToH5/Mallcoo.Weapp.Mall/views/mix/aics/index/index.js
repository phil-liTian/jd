import secretConfig from '../../../../lib/jsencrypt/secretConfig.js';
const master = require('../../../../utils/app/master.js');
const common = require('../../../../utils/common.js');
const siteCommon = require('../../../../utils/config/site.js');
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    url:''

  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (!common.isLogin()) {
      common.goAuthPage(decodeURIComponent(options.pageUrl))
    } else {
      this.handleIcsURL();
    }
  },
  handleIcsURL() {
    let self = this;
    var apiurl = getApp().globalData.domain + 'api/ics/plugin/isGranted'
    let appid = apiurl.indexOf('//m-t.') > -1 ? "37fc719af55a4fda826080974483cdcc" : "8fe656b95cf54177acb67d0866136b96"
    common.invokeAPI(apiurl, { mallId: getApp().globalData.mallId, appId: appid }, {
      successCallback: function (res) {
        if (res?.d) {
          //商场已经购买
          self.getICSData();//获取机器人状态
        } else {
          //提示商场未开通

          common.showToast('此商场暂未开通客服机器人功能')
          setTimeout(() => {
            wx.navigateBack({
              delta: 1,
            })
          }, 2000)

        }
      }
    })

  },
  //获取智能客服机器人状态
  getICSData() {
    let self = this;
    var apiurl = getApp().globalData.domain + 'api/ics/account/getIcsAccount'
    common.invokeAPI(apiurl, { mallId: getApp().globalData.mallId, appType: '1' }, {
      successCallback: function (res) {
        //apptype == 1 表示小程序  ==2 表示猫管家
        if (res?.d && res.d.status == 1 && res.d.appType == 1 && !common.isNullOrEmpty(res.d.robotUrl)) {
          //商场已经购买
          //获取用户信息
          self.getUserInfoData(res.d.robotUrl)

        } else {
          //提示商场未开通
          common.showToast('此商场暂未开通客服机器人功能')
          setTimeout(() => {
            wx.navigateBack({
              delta: 1,
            })
          }, 2000)
        }
      },
      errorCallback: function (err) {
        //提示商场未开通
        common.showToast('此商场暂未开通客服机器人功能')
        setTimeout(() => {
          wx.navigateBack({
            delta: 1,
          })
        }, 2000)

      }
    })

  },
  getUserInfoData(url) {
    let self = this;
    var apiurl = api.ApiRootUrl_User + 'user/GetUserAndMallCard';
    wx.showLoading();
    common.invokeAPI(apiurl, { MallId: getApp().globalData.mallId }, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res?.d) {
          let tokenData = {
            userId: common.getCookie(siteCommon.Cookie_UidName),
          };
          if (!common.isNullOrEmpty(res?.d?.NickName)) {
            tokenData.nickName = res.d.NickName
          }
          var publicKey = secretConfig.JD_CS_TOKEN_RSA_KEY;

          if (!!url && url.indexOf('?')) {
            url += `&token=${self.RsaEntry(JSON.stringify(tokenData), publicKey)}`
          } else {
            url += `?token=${self.RsaEntry(JSON.stringify(tokenData), publicKey)}`
          }
          self.setData({
            url: url
          })

        } else {
          self.setData({
            url: url
          })
        }
      },
      errorCallback(res) {
        wx.hideLoading();
        self.setData({
          url: url
        })
      }
    })
  },
  //jd智能客服地址RSA加密
 RsaEntry(v_str, publicKey) {
  var Encrypt = require('../rsa/jsentry.js');
  var base64 = require('../rsa/base64.js');
  var cryptFirst = new Encrypt.JSEncrypt();
  cryptFirst.setPublicKey(publicKey);
  v_str = cryptFirst.encrypt(v_str);
  return base64.CusBASE64.encoder(v_str);
  },
  loadError: function (e) {
    var error = (e && e.detail) || "网页运行出错";
    common.logError(error, 1);
  },
  bindload: function (e) {
    this.pageUrl = e && e.detail && e.detail.src;
    var sa = require("../../../../utils/statistics/wxSA.js");
    sa.webView(this.pageUrl)
  },
  //网页向小程序 postMessage时
  bindmessage: function (options) {
    if (options && options.detail && options.detail.data) {
      if (options.detail.data.length > 0) {
        this.data.postData = options.detail.data[options.detail.data.length - 1];
      }
    }
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  }
}))