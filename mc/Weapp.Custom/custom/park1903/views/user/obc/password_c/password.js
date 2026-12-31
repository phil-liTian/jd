// views/user/obc/password/password.js
const master = require("../../../../utils/app/master.js");
const api = require('../../../../utils/config/api.js');
const common = require('../../../../utils/common.js');
const siteCommon = require('../../../../utils/config/site.js')
// const user_global=require('../../asset/js/global.js');
const user_global = require('../../../../utils/userInfo/global.js');
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    pwd:'',
    disabled: false,
		businessSourceID: 0,//业务来源ID
		businessSourceData: null,//业务来源自定义数据
    redirectUrl:""
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
		var redirectUrl = options.redirectUrl;
		redirectUrl = decodeURIComponent(redirectUrl);
    redirectUrl = (!common.isNullOrEmpty(redirectUrl) && redirectUrl != "undefined") ? redirectUrl : getApp().globalData.homePageUrl;
		var opsdata = common.addParametsForLoginAndOpencard(getCurrentPages(), redirectUrl,options);
		this.setData({
			businessSourceID: opsdata.ops_id || 0,
			businessSourceData: opsdata.ops_data || '',
      redirectUrl: redirectUrl
		})
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  bindPwd:function(e){
    var self = this;
    let pwd = e.detail.value;
    
    self.setData({
      pwd: pwd
    });
  },

  //submit
  submit:function(){
    var self = this; 
    self.setData({
      disabled: 'disabled'
    })
    var settings = common.getCookie(siteCommon.Cookie_User_OBC_Settings)||'{}';
    var pwd = self.data.pwd;
    if (!common.isPwd(pwd)) {
      self.setData({
        disabled: false
      })
      common.showToast('请输入 6-20 位数字与字母组合的密码。');
      return false;
    }
    var refID = common.getCookie(siteCommon.Cookie_User_OBC_RefID)||'';
    var paramD = {
      MallID: app.globalData.mallId,
      Mobile: common.getCookie(siteCommon.Cookie_Mobile),
      OauthID: common.getWxOpenId(),
      mcSetting: settings,
      IsHavePwd:true,
      Pwd: pwd,
      SNSType: 3,
      RefID: refID,
      DataSource: 11,
      InvitedUID: common.getCookie(siteCommon.Cookie_InviterID),
      UnionID: common.getCookie(siteCommon.Cookie_MiniProgramUnionIDName),
			BusinessSourceID: self.data.businessSourceID,
			BusinessSourceData: self.data.businessSourceData,
      OauthID: common.getWxOpenId(),
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)
    };
    common.invokeAPI(api.UserOpenOrBindCard, paramD, {
      successCallback: function (res) {
        
        common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
        common.setCookie(siteCommon.Cookie_UidName, res.d.UID);
        user_global.setStepList(siteCommon.Cookie_User_OBC_Steps,'password');
        self.setData({
          disabled: false
        })
        wx.navigateTo({
          url: '/views/user/obc/success_c/success',
        })
      }, errorCallback: function (res) {
        self.setData({
          disabled: false
        })
        if (res.m == 307) {
          common.showToast('已是本商场会员');
          common.goRoutePage(self.data.redirectUrl,"reLaunch");
          return false;
        }else if(res.m==407){
          common.showToast(res.e);
          common.goRoutePage(self.data.redirectUrl, "reLaunch");
          return false;
        }
        common.showToast(res.e);
      }
    })
  }
}))