const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userInfo: '', // 用户信息
      userbgdata: '',
      isShowComfirm: false,
      pointListUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`, // 积分列表
      quanListUrl: `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}/mycoupon/index`, // 券列表
      privilegeUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/TGL/memberPlan`, // 会员计划
      userinfoUrl: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info`, // 账户设置
      serviceUrl: '', // 帮助中心
      isshowCode: true, // 二维码弹框
      linkitems: [], // 新增条入口数据
      isshowpg: false, // 等判断是会员已开卡才显示
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },{
          msgkey: 204,
          template: null,
        },{
          msgkey: 503,
          template: null,
        },
      ],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        jifen: getApp().globalData.jifen,
      })
    },

    goLogin () {
      common.goAuthPage(this.pageUrl)
    },
    
    getOpsData () {
      var data = {
        taskId: 44,
        userId: 40,
        DataSource: 30,
      }
      return JSON.stringify(data)
    },
    // 获取登录人信息
    getUserInfo: function () {
      let self = this
      var url = `${api.ApiRootUrl_User}user/GetUserAndMallCard`
      var data = {
        MallId: getApp().globalData.mallId,
      }
      // if (!common.isLogin()) {
      //   common.goAuthPage(this.pageUrl)
      //   return
      // }

      common.invokeAPI(url, data, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var userInfo = res.d
            userInfo.userAvatar = res.d.Avatar
            userInfo.NickName = res.d.NickName
            userInfo.Bonus = common.numSeparateFormat(res.d.Bonus)
            userInfo.CardNo = res.d.CardNo

            // 如果会员卡号是空则跳到开卡页
            // if (common.isNullOrEmpty(res.d.CardNo)) {
            //   var redirect = self.pageUrl
            //   var obcUrl = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
            //   common.goRoutePage(obcUrl, 'redirectTo')
            // } else {
            //   self.data.isshowpg = true
            //   self.setData({
            //     isshowpg: self.data.isshowpg,
            //   })
            // }

            // 会员卡图片
            let imgUserCard = res.d.CardPhoto
            if (!common.isNullOrEmpty(imgUserCard)) {
              imgUserCard = common.formatImgUrl(imgUserCard, 750, 540, 0, 100, '_raw')
            } else {
              imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 750, 540, 0, 100, '_raw')
            }
            userInfo.CardPhoto = imgUserCard

            self.setData({
              userInfo: userInfo,
            })
          }
        },
      })
    },

    // 展示二维码、条形码
    getMallCard: function (e) {
      var self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/user/MallCard/Get`, postData, {
        successCallback: function (res) {
          let data = res.d
          if (data != null) {
            let userInfo = self.data.userInfo
            let barCode = data.BarCode
            let qrCode = data.QrCode
            let barCodeUrl = data.BarCode
            let qrCodeUrl = data.QrCode
            if (!common.isNullOrEmpty(barCode)) {
              barCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${barCode}&w=710&h=140`
            }
            if (!common.isNullOrEmpty(qrCode)) {
              qrCodeUrl = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
            }
            userInfo.barCodeUrl = barCodeUrl
            userInfo.qrCodeUrl = qrCodeUrl

            // 显示弹框
            self.setData({
              isshowCode: false,
              userInfo: userInfo,
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    // 关闭打开二维码弹窗
    changeCodeStatus (e) {
      this.setData({
        isshowCode: true,
      })
    },

    // 获取用户数据
    loginOut: function () {
      this.setData({
        isShowComfirm: true,
      })
    },

    confirm: function () {
      let self = this
      var requestData = {
        UserID: common.getUid(),
        OpenID: getApp().globalData.appId,
        MiniOpenID: common.getWxOpenId(),
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`, requestData, {
        successCallback: function (res) {
          if (res.m == 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName) // 清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName)
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            common.goRoutePage(`${self.domain}a/home/${getApp().globalData.mallId}`, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          common.showToast(res.e)
        },
      })
    },

    // 帮助中心 获取文章
    GetArticle: function () {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'TGL_MallExtentionConfig',
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          var ConfigValue = JSON.parse(res.d.ConfigValue)
          _this.setData({
            serviceUrl: ConfigValue.ArticleUrl,
          })
        },
        errorCallback: function (res) {},
      })
    },

    // 获取新增入口
    getLinkList () {
      let self = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/TGL/GetCenterConfig`, postData, {
        successCallback: function (res) {
          var result = res.d.CenterConfig
          if (!common.isNullOrEmpty(result)) {
            self.setData({
              linkitems: result,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },

    // 跳转账户设置
    gotoUserInfo: function () {
      let userinfoUrl = this.data.userinfoUrl
      if (common.isLogin()) {
        common.goRoutePage(userinfoUrl)
      } else {
        common.goAuthPage(userinfoUrl)
      }
    },

    // 获取个人中心信息
    getUserLevel: function () {
      let self = this
      var url = `${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`
      var data = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(url, data, {
        successCallback: function (res) {
          if (!common.isNullOrEmpty(res.d)) {
            var userbgdata = res.d
            userbgdata.CardLevel = res.d.CardLevel
            if (userbgdata.CardLevel == 1) {
              userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/7cg5qe0b-4c92-4dc0-ad78-21e727e20c62.png'
              userbgdata.CardTitleEng = 'ELECTRONIC MEMBER'
              // 最低等级是电子会员时 永久有效
              userbgdata.RunTime = '永久有效' 
            } else if (userbgdata.CardLevel == 2) {
              userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/78g0q6c0-7a63-4152-9dd3-c44e6be41a8b.png'
              userbgdata.CardTitleEng = 'SILVER MEMBER'
            } else if (userbgdata.CardLevel == 3) {
              userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/7cgfq50d-bcf9-440e-8096-b3a55d1468d7.png'
              userbgdata.CardTitleEng = 'GOLD MEMBER'
            } else if (userbgdata.CardLevel == 4) {
              userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/72g9qd67-78b1-4c05-b44c-1814d70b949b.png'
              userbgdata.CardTitleEng = 'BLACK MEMBER'
              userbgdata.addClass = 'c_white1'
            } else if (userbgdata.CardLevel == 5) {
              userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/7ag7q8b3-8495-4a97-9f3a-e097c279f0d4.png'
              userbgdata.CardTitleEng = 'DIAMOND MEMBER'
              userbgdata.addClass = 'c_white2'
            } else if (userbgdata.CardLevel == 6) {
              userbgdata.Cardbg = 'https://i1.mallcoo.cn/sp_mall/82ddl0f8-fe33-4cab-8d4c-d27017324288_750x400_null_null.jpg'
              userbgdata.CardTitleEng = 'STAR DIAMOND MEMBER'
              userbgdata.addClass = 'c_white2'
            }

            self.setData({
              userbgdata,
            })
          }
        },
      })
    },

    // 会员有效期 新接口
    Getgradenew: function () {
      var _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      // `${getApp().globalData.domain}api/custom/common/GetMallCardPreDeConditionV3`
      common.invokeAPI(`${api.ApiRootUrl_User}User/GetMallCardUpCondition`, postData, {
        successCallback: function (res) {
          let result = res.d
          let userbgdata = _this.data.userbgdata
          if (!common.isNullOrEmpty(result)) {
            if (userbgdata.CardLevel != 1) {
              userbgdata.RunTime = result?.RunTime ? common.dateFormat(result.RunTime, 'yyyy年MM月dd日') : ''
            }
            _this.setData({
              userbgdata,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var self = this
      self.setData({
        isLogin: common.isLogin(),
      })

      if (this.data.isLogin) {
        self.getUserInfo()
        self.getUserLevel() // 获取用户信息
        self.Getgradenew() // 获取会员有效期
      }
      self.GetArticle() // 获取帮助中心文章内容
      self.getLinkList() // 获取新增入口条
    },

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
  })
)
