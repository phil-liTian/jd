// views/user/obc/password/password.js
const master = require('../../../../utils/app/master.js')
const api = require('../../../../utils/config/api.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const statistics = require("../../../../utils/statistics/statistics.js");
const trustdecision = require('../../../../utils/util/trustdecision.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      pwd: '',
      disabled: false,
      redirectUrl: '',
      params: {
        isGoSuccessPage: 1,
        businessSourceID: 0, //业务来源ID
        businessSourceData: null, //业务来源自定义数据
      },
      // 微信会员卡
      wxCard: 0,
      mobile: '',
      settings: '',
      refID: ''
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      var redirectUrl = options.redirectUrl
      redirectUrl = decodeURIComponent(redirectUrl)
      redirectUrl = !common.isNullOrEmpty(redirectUrl) && redirectUrl != 'undefined' ? redirectUrl : getApp().globalData.homePageUrl
      var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl, options)
      // 微信会员卡
      if (options.wxCard === '1') {
        this.setData({ wxCard: 1 })
      }
      this.setData({
        mobile: common.getCookie(siteCommon.Cookie_Mobile),
        settings: common.getCookie(siteCommon.Cookie_User_OBC_Settings) || '{}',
        refID: common.getCookie(siteCommon.Cookie_User_OBC_RefID) || '',
        redirectUrl: redirectUrl,
        params: {
          businessSourceID: opsdata.ops_id || 0,
          businessSourceData: opsdata.ops_data || '',
          isGoSuccessPage: options.isGoSuccessPage == 0 ? 0 : 1,
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    bindPwd: function (e) {
      var self = this
      let pwd = e.detail.value

      self.setData({
        pwd: pwd,
      })
    },

    //submit
    submit: function () {
      if (this.data.wxCard === 0) {
        this.classic_submit()
      }
    },

    // 经典开卡
    classic_submit: async function () {
      var self = this
      self.setData({
        disabled: 'disabled',
      })
      var pwd = self.data.pwd
      if (!common.isPwd(pwd)) {
        self.setData({
          disabled: false,
        })
        common.showToast('请输入 6-20 位数字与字母组合的密码。')
        return false
      }
      var paramD = {
        MallID: getApp().globalData.mallId,
        Mobile: this.data.mobile,
        OauthID: '',
        mcSetting: this.data.settings,
        IsHavePwd: true,
        Pwd: pwd,
        SNSType: 3,
        RefID: this.data.refID,
        DataSource: 11,
        InvitedUID: common.getCookie(siteCommon.Cookie_User_OBC_RefID) ? '' : common.getCookie(siteCommon.Cookie_InviterID),
        UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
        BusinessSourceID: self.data.params.businessSourceID,
        BusinessSourceData: self.data.params.businessSourceData,
        MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
      }
      const blackBox = await trustdecision(this)
      var url = `${api.ApiRootUrl_User}TD/User/OpenOrBindCard`
      common.invokeAPI(url, paramD, {
        header: {
          'TD-Requested-BlackBox': blackBox,
        },
        successCallback: function (res) {
          common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
          common.setCookie(siteCommon.Cookie_UidName, res.d.UID)
          // 动作埋点-开卡成功-携带外部渠道
          const ss = wx.getLaunchOptionsSync().query?.ss;
          if(ss){
            statistics.trackOpts.utm.sceneSource = ss
            statistics.trackOpts.user.uid = common.getUid()
            common.saAddEventArg({
              eventarg: '49de4b'
            });
          }
          self.setData({
            disabled: false,
          })
          // 跳过成功页，直接返回
          if (self.data.params.isGoSuccessPage == 0) {
            var backUrl = decodeURIComponent(common.getCookie(siteCommon.Cookie_User_Login_BackUrl));
            common.goRoutePage(backUrl, 'reLaunch')
            return
          }
          common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/success", 'reLaunch')
        },
        errorCallback: function (res) {
          self.setData({
            disabled: false,
          })
          if (res.m == 307) {
            common.showToast('已是本商场会员')
            common.goRoutePage(self.data.redirectUrl, 'reLaunch')
            return false
          } else if (res.m == 407) {
            common.showToast(res.e)
            common.goRoutePage(self.data.redirectUrl, 'reLaunch')
            return false
          }
          common.showToast(res.e)
        },
      })
    },
  })
)
