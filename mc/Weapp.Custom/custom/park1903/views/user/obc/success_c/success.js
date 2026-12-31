// views/user/obc/success/success.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const app = getApp()
var t_SuccessPage
var t_UserGiftPackage
var t_createCard
// var n_SuccessPage = 5;

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    backgroundValue: 'rgba(255, 255, 255, 0)',
    coutdown: '返回 (5)',
    showPopGift: false,
    isCustomCloseFun: true,
    popGiftTitle: '恭喜您获得一个新人大礼包！',
    backUrl: '',
    gotoUrl: '',
    giftUrl: '',
    n_SuccessPage: 5,
    iconType: 'warn',// 成功success，失败warn(延续标准版)
    iconSize: '64',
    iconColor: '#45bb44',// icon颜色, 成功：#45bb44, 失败：#FE6161
    statusText: '会员开卡成功',
    statusTextDeposit: '',
    openDepositSuccess: false,
    describeText: '',
    n_createNum: 0,
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

  },

  getUserGiftPackage: function () {
    var self = this
    var postData = {
      MallID: app.globalData.mallId,
      GiftPackageType: 1,
    }
    common.invokeAPI(api.UserGetUserGiftPackage, postData, {
      successCallback: function (res) {
        if (res.d.length > 0) {
          for (var i = 0; i < res.d.length; i++) {
            if (!res.d[i].IsGet) {
              clearInterval(t_SuccessPage) // 页面5s倒计时
              clearInterval(t_UserGiftPackage) // 新人礼包2s钟调用一次
              var name = res.d[i].GiftPackageName
              var url = `${app.globalData.domain}a/hui/${app.globalData.mallId}/promotion/detail?id=${res.d[i].GiftPackageRefID}&giftPackageID=${res.d[i].GiftPackageRefID}`
              self.setData({
                showPopGift: true,
                // popGiftTitle:name,
                giftUrl: url,
              })
            }
          }
        } else {
          clearInterval(t_UserGiftPackage) // 新人礼包2s钟调用一次
        }
      },
      showLoadingFun: function () { },
    })
  },
  // 页面5s倒计时
  timedCount: function () {
    var self = this
    var gotoUrl = self.data.gotoUrl

    t_SuccessPage = setInterval(function () {
      var n_SuccessPage = self.data.n_SuccessPage
      if (n_SuccessPage == 0) {
        clearInterval(t_SuccessPage)
        common.goRoutePage(gotoUrl, 'reLaunch')
        return false
      }
      self.setData({
        coutdown: `返回 (${n_SuccessPage--})`,
        n_SuccessPage: n_SuccessPage,
      })

    }, 1000)
  },
  // 延迟请求
  reCreateDepositMember: function () {
    var self = this
    t_createCard = setInterval(function () {
      var n_createNum = self.data.n_createNum
      if (n_createNum <= 1) {
        n_createNum++
        self.setData({
          n_createNum: n_createNum,
        })
        self.createDepositMember()
      } else {
        clearInterval(t_createCard)
      }
    }, 3000)
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

    var self = this
    var backUrl = common.getCookie(siteCommon.Cookie_User_Login_BackUrl)
    backUrl = decodeURIComponent(backUrl)
    var gotoUrl = backUrl

    if (!backUrl || backUrl == 'undefined') {
      backUrl = app.globalData.homePageUrl
      gotoUrl = app.globalData.homePageUrl
    }
    this.setData({
      backUrl: backUrl,
      gotoUrl: gotoUrl,
    })

    // 新人礼包2s钟调用一次
    // t_UserGiftPackage = setInterval(function() {
    //   self.getUserGiftPackage();
    // }, 2000);
    wx.showLoading({
      title: '开卡中...',
      mask: true,
    })
    self.reCreateDepositMember()
    // self.timedCount();
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    clearInterval(t_SuccessPage)
    clearInterval(t_UserGiftPackage)
    clearInterval(t_createCard)
  },
  onUnload: function () {
    clearInterval(t_SuccessPage)
    clearInterval(t_UserGiftPackage)
    clearInterval(t_createCard)
  },
  getGift: function () {
    console.log('我是领取礼品回调')
    this.setData({
      showPopGift: false,
    })
    var url = this.data.giftUrl
    common.goRoutePage(url, 'reLaunch')
  },
  goBack: function () {
    common.goRoutePage(`${app.globalData.domain}a/user/${app.globalData.mallId}/center`, 'reLaunch')
  },
  goBack1: function () {
    var self = this
    var backUrl = self.data.backUrl
    if (!backUrl || backUrl.toLowerCase() == 'undefined') {
      backUrl = app.globalData.homePageUrl // app.globalData.domain + 'a/home/' + app.globalData.mallId;
    }
    // backUrl = decodeURIComponent(backUrl);
    common.goRoutePage(backUrl, 'reLaunch')
  },
  btnCustomClose: function () {
    var self = this
    self.setData({
      showPopGift: false,
    })
    // 页面5s倒计时
    var gotoUrl = self.data.gotoUrl

    t_SuccessPage = setInterval(function () {
      var n_SuccessPage = self.data.n_SuccessPage
      if (n_SuccessPage == 0) {
        if (!gotoUrl || gotoUrl.toLowerCase() == 'undefined') {
          gotoUrl = app.globalData.homePageUrl // app.globalData.domain + 'a/home/' + app.globalData.mallId;
        }
        common.goRoutePage(gotoUrl, 'reLaunch')
        return false
      }
      self.setData({
        coutdown: `返回 (${n_SuccessPage--})`,
        n_SuccessPage: n_SuccessPage,
      })

    }, 1000)
  },
  createDepositMember: function () {

    var that = this;
    let url = `${getApp().globalData.domain}api/custom/Deposit/CreateDepositMember`
    let CardInfo = common.getCookie('Cookie_Custom_OBC_BindCard_Settings')

    if (common.isNullOrEmpty(CardInfo)) {

      let postUserData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/user/user/getUserInfo', postUserData, {
        successCallback: function (res) {
          if (res.m == 1 && res.d != null) {
            var ds = res.d;
            let example = {
              "MallID": getApp().globalData.mallId,
              "Name": ds.UserName ? ds.UserName : "",
              "Gender": ds.Gender ? ds.Gender : 0,
              "Birthday": ds.Birthday ? ds.Birthday : "",
              "Mobile": ds.Mobile ? ds.Mobile : "",
              "CertificateType": "",
              "IdentificationNumber": "",
              "City": "",//"北京 北京市 东城区",
              "CityCodes": "",
              "Address": "",
              "HadChild": "0",
              "RecommenderNo": "",
              "checkBox": "on",
              "Children": ""
            }
            CardInfo = JSON.stringify(example);


            let postData = {
              BusinessSourceData: '定制存储卡',
              BusinessSourceID: 20000,
              CardInfo,
              MallID: app.globalData.mallId,
            }
            common.invokeAPI(url, postData, {
              successCallback: (res) => {
                if (res.m == 1) {
                  wx.hideLoading()
                  clearInterval(t_createCard)
                  that.setData({
                    iconType: 'success',// 成功success，失败warn(延续标准版)
                    iconColor: '#45bb44',// icon颜色, 成功：#45bb44, 失败：#FE6161            
                    statusTextDeposit: '会员开卡成功',
                    openDepositSuccess: true,
                    describeText: '您的支付密码为空，不能进行支付，请尽快修改支付密码',
                  })
                } else {
                  if (res.m == 0 && res.e == '会员卡开卡进行中') {
                    var n_createNum = that.data.n_createNum
                    if (n_createNum < 2) {
                      return false
                    }
                  }
                  if (!that.data.openDepositSuccess) {
                    clearInterval(t_createCard)
                    wx.hideLoading()
                    that.setData({
                      iconType: 'warn',// 成功success，失败warn(延续标准版)
                      iconColor: '#FE6161',// icon颜色, 成功：#45bb44, 失败：#FE6161    
                      statusTextDeposit: '会员开卡失败',
                      openDepositSuccess: false,
                      describeText: '请到客服台联系工作人员进行处理',
                    })
                  }
                }
              },
              errorCallback: (res) => {
                if (res.m == 0 && res.e == '会员卡开卡进行中') {
                  var n_createNum = that.data.n_createNum
                  if (n_createNum < 2) {
                    return false
                  }
                }
                if (!that.data.openDepositSuccess) {
                  clearInterval(t_createCard)
                  wx.hideLoading()
                  common.showToast(res.e)
                  that.setData({
                    iconType: 'warn',// 成功success，失败warn(延续标准版)
                    iconColor: '#FE6161',// icon颜色, 成功：#45bb44, 失败：#FE6161    
                    statusTextDeposit: '会员开卡失败',
                    openDepositSuccess: false,
                    describeText: '请到客服台联系工作人员进行处理',
                  })
                }
              },
            })

          }
        }
      })

    } else {

      let postData = {
        BusinessSourceData: '定制存储卡',
        BusinessSourceID: 20000,
        CardInfo,
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(url, postData, {
        successCallback: (res) => {
          if (res.m == 1) {
            wx.hideLoading()
            clearInterval(t_createCard)
            that.setData({
              iconType: 'success',// 成功success，失败warn(延续标准版)
              iconColor: '#45bb44',// icon颜色, 成功：#45bb44, 失败：#FE6161            
              statusTextDeposit: '会员开卡成功',
              openDepositSuccess: true,
              describeText: '您的支付密码为空，不能进行支付，请尽快修改支付密码',
            })
          } else {
            if (res.m == 0 && res.e == '会员卡开卡进行中') {
              var n_createNum = that.data.n_createNum
              if (n_createNum < 2) {
                return false
              }
            }
            if (!that.data.openDepositSuccess) {
              clearInterval(t_createCard)
              wx.hideLoading()
              that.setData({
                iconType: 'warn',// 成功success，失败warn(延续标准版)
                iconColor: '#FE6161',// icon颜色, 成功：#45bb44, 失败：#FE6161    
                statusTextDeposit: '会员开卡失败',
                openDepositSuccess: false,
                describeText: '请到客服台联系工作人员进行处理',
              })
            }
          }
        },
        errorCallback: (res) => {
          if (res.m == 0 && res.e == '会员卡开卡进行中') {
            var n_createNum = that.data.n_createNum
            if (n_createNum < 2) {
              return false
            }
          }
          if (!that.data.openDepositSuccess) {
            clearInterval(t_createCard)
            wx.hideLoading()
            common.showToast(res.e)
            that.setData({
              iconType: 'warn',// 成功success，失败warn(延续标准版)
              iconColor: '#FE6161',// icon颜色, 成功：#45bb44, 失败：#FE6161    
              statusTextDeposit: '会员开卡失败',
              openDepositSuccess: false,
              describeText: '请到客服台联系工作人员进行处理',
            })
          }
        },
      })
    }

  },
  gotoModifyPwd: function () {
    let url = `${getApp().globalData.domain}/a/custom/${app.globalData.mallId}/Deposit/editpwd`
    common.goRoutePage(url)
  },
}))
