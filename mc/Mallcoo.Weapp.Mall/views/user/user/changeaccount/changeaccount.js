const master = require("../../../../utils/app/master.js");
const common = require('../../../../utils/common.js');
const siteCommon = require('../../../../utils/config/site.js');
const api = require('../../../../utils/config/api.js');

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    new_mobile: null,//切换的账号
    sto_getNewMobile: null, //2秒钟后，跳至获取手机号页面
    new_mobileVcode:null,//切换账号的手机验证码
    new_InternationalMobileCode:null,//切换账号的国际手机号号码段
    _isShow: false,
    isShowDiscountMcComfirm: false,// mc-confirm 弹框组件
    customdata: null,
    confirmType: 1,
    confirmTextData:null,
    isShowBottomConfirm: false,//固底弹框组件
    isShowGetMobile: true,//授权/获取手机号——是否展示page
    isHiddenGetMobile: true,//授权/获取手机号——隐藏/显示模块
    getMobilePhone: null,//授权/获取手机号——输入的手机号
    getMobileGraphicVcode: null,//授权/获取手机号——图形验证码
    getMobileVcode: null,//授权/获取手机号——短信验证码
    redirectUrl:null,
    code:null,
    //disabledLogin:false
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    var self = this;
    var redirectUrl = options.redirectUrl || getApp().globalData.homePageUrl
    redirectUrl = decodeURIComponent(redirectUrl);
    self.setData({
      redirectUrl: redirectUrl
    });
    self.checkCurMobile();
    self.getNewMobile();
  },

  /**
   * 切换账号的提交按钮
   */
  submit: function (param = {}){
    var self = this;
    var paramD = {
      MallID:getApp().globalData.mallId,
      CurMobile: common.getCookie(siteCommon.Cookie_Mobile),
      Mobile: self.data.new_mobile,
      WeChatMiniProgramOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '', 
      WeChatOpenID: common.getWxOpenId(), 
      SMSType:8,
      VCode: self.data.new_mobileVcode,
      AppID: param.AppID || '',
      Code: self.data.code || param.Code,
      InternationalMobileCode: self.data.new_InternationalMobileCode,
      EncryptedData: param.EncryptedData || '',
      Iv: param.Iv || '',
    };
    common.invokeAPI(api.LiteAppChangeAccount, paramD, {
        successCallback: function (res) {
          console.log(res)
          //将用户登录信息保存在token中
          common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
          common.setCookie(siteCommon.Cookie_UidName, res.d.UID);
          common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || ''); 
          //同时解除其他的openid关联 add by jiangzhiwei 20190830
          var wxopenId = common.getWxOpenId();
          //这边跳转的时候，清空当前环境中的wxopenid
          common.removeCookie(siteCommon.Cookie_WxOpenIDName);//清除所有的wxopenid
          common.setWxOpenId(wxopenId);
          
          var redirectUrl = self.data.redirectUrl;
          common.goRoutePage(redirectUrl, 'reLaunch')
        },errorCallback:function(res){
          // self.setData({
          //   disabledLogin:false
          // })
          self.getPhoneCode();
          if(res.m == 314){
            self.setData({
              isShowDiscountMcComfirm: true,
              customdata: '此手机号是当前账号使用的手机号',
              confirmTextData: '切换至其他账号',
              confirmType:2
            });
            return false;
          }
          if(res.m==327){
            self.setData({
              isShowDiscountMcComfirm: true,
              customdata: '该手机号尚未注册账号',
              confirmTextData:'确定'
              //confirmTextData: '切换其他账号'
            });
            return;
          }
          common.showToast(res.e)
        }
      })
  },

  getPhoneCode:function(){
    var self = this;
    common.getcode(function (code) {
      self.setData({
        code: code
      })
    })
  },

  /**
   * 0、判断新手机号是否存在：不存在重新获取
   * 1、验证新手机号是否与老手机号一致：一致提示（end），不一致绑定
   * 2、判断新手机号是否存在用户：存在绑定，不存在提示（end）
   */
  checkNewMobile: function() {
    var self = this;
    var cur_mobile = common.getCookie(siteCommon.Cookie_Mobile);
    //var new_mobile = common.getCookie(siteCommon.Cookie_New_Mobile);
    var new_mobile = self.selectComponent('#mc_getMobile_component').data.internationalMobile;
    var new_mobileVcode = self.selectComponent('#mc_getMobile_component').data.mobileVcode;
    var new_InternationalMobileCode = self.selectComponent('#mc_getMobile_component').data.selAreaCode;
    self.setData({
      new_mobile:new_mobile,
      new_mobileVcode: new_mobileVcode,
      new_InternationalMobileCode: new_InternationalMobileCode,
    });
    if (!!cur_mobile && !!new_mobile) {
      if (cur_mobile == new_mobile) {
        self.setData({
          isShowDiscountMcComfirm: true,
          customdata: '此手机号是当前账号使用的手机号',
          confirmTextData: '切换至其他账号',
          confirmType: 2
        });
        return false;
      }
    } else if (!new_mobile) {
      //self.data.sto_getNewMobile = setTimeout(self.getNewMobile(), 2000);
      common.showToast('请输入正确的手机号');
      return false;
    }
    self.submit();
  },

  /**
   * 小程序自动获取手机号
   */
  getPhoneNumber: function () {
    console.log('小程序自动获取手机号')
    var self = this;
    self.setData({
      disabled: 'disabled'
    })
    var paramD = self.selectComponent('#mc_getMobile_component').data.getPhoneNumberParamD;
    if (!!paramD){
      var strParamD = JSON.stringify(paramD);
      if (strParamD.length > 2) {
        self.submit(paramD);
      }else{
        self.setData({
          disabled: false
        })
      }
    }
  },

  /**
   * 不更换手机号，返回上一个页面
   */
  mcCancelChangeMobile:function(){
    wx.navigateBack();
  },

  /**
   * 更换手机号，返回至授权页
   */
  mcChangeMobile:function(){
    this.setData({
      isHiddenGetMobile:false
    })
  },

  /**
   * 获取 新 手机号
   */
  getNewMobile: function() {
  },

  /**
   * 判断当前用户是否有手机号：如果没有手机号，则跳至绑定手机号
   */
  checkCurMobile: function() {
    var self = this;
    var mobile = common.getCookie(siteCommon.Cookie_Mobile);
    if (!mobile) {
      self.setData({
        isShowGetMobile:true,
        isShowDiscountMcComfirm: false,
        isShowBottomConfirm:true
      });
      //common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + '/bindmobile?redirectUrl=' + encodeURIComponent(self.pageUrl));
    }else{
      self.setData({
        isShowGetMobile: false,
      })
    }
  },

  bottomConfirmOK:function(){
    wx.redirectTo({
      url: '/views/user/user/bindmobile/bindmobile?redirectUrl=' + encodeURIComponent(this.pageUrl),
    }) 
  },

  bottomConfirmClose:function(){
    var self = this;
    self.setData({
      isShowBottomConfirm: false
    })
    wx.navigateBack();
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function() {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function() {
    var self = this;
    clearTimeout(self.data.sto_getNewMobile);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {
    var self = this;
    clearTimeout(self.data.sto_getNewMobile);
  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },
}))