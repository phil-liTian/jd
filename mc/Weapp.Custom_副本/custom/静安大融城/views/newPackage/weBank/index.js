const master = require('../../../utils/app/master.js');
const common = require('../../../utils/common.js');
const siteCommon = require('../../../utils/config/site.js')
const app = getApp(), { domain, statusBarHeight, windowHeight } = app.globalData;


Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    statusBarHeight: "",
    isLogin: false,
    code:null,
    configLoading:true
  },
  onLoad(options) {
    // this.setData({
    //   isLogin: common.isLogin(),
    //   configLoading:true
    // })
  },
  onShow(){
    this.getPhoneCode();
    this.setData({
      isLogin: common.isLogin(),
      configLoading:true
    })
  },

  /**
   * 获取wx.login的code
   */
  getPhoneCode: function () {
    var self = this;
    common.getcode(function (code) {
      self.setData({
        code: code
      })
    })
  },
  /**
   * 获取用户的手机号
   * @param {object} e 
   */
  getPhoneNumber:function(e){
    let self =this;
    if(!self.data.configLoading)
    {
      return;
    }
    self.setData({
      configLoading:false
    })
    let pnEvent = e.detail;
    if (pnEvent.errMsg.indexOf('ok') > 0) {
      let paramD = {
        MallID: getApp().globalData.mallId,
        Code: self.data.code,
        AppID: getApp().globalData.appId,
        EncryptedData: pnEvent.encryptedData,
        Iv: pnEvent.iv
      }
      common.getLigthUID(() => {
        common.invokeAPI(domain + 'a/liteapp/api/identitys/LoginByMobile', paramD, {
          successCallback: (res) => {
            if (res && res.m == 1) {
              common.setCookie(siteCommon.Cookie_TokenName, res.d.Token + ',' + res.d.ProjectType)
              common.setCookie(siteCommon.Cookie_UidName, res.d.UID);
              common.setCookie(siteCommon.Cookie_Mobile, res.d.Mobile || '');
              self.setData({
                isLogin:true
              })
              self.weBankUser();
            }
          },
          errorCallback(err) {
          }
        })
      })
    }else{
      self.setData({
        configLoading:true
      })
    }
  },
  /**
   * 跳转至微众银行按钮
   */
  goWeBank:function(){
    let self = this;
    if(!self.data.configLoading)
    {
      return;
    }
    self.setData({
      configLoading:false
    })
    self.weBankUser();
  },
  // /**
  //  * 用手机号生成用户
  //  * @param {string} mobile 
  //  */
  // register: function (mobile) {
  //   let _param={
  //     MallID: getApp().globalData.mallId,
  //     Mobile: mobile,
  //   }
  //   common.invokeAPI(domain + 'api/user/user/Register', _param, {
  //     successCallback: (res) => {
  //       if (res && res.m == 1) {
  //         self.weBankUser();
  //       }
  //     },
  //     errorCallback(err) {
  //     }
  //   })
  // },
  /**
   * 同步台账 返回微众配置地址
   */
  weBankUser:function(){
    let self = this;
    common.invokeAPI(domain + 'api/custom/webank/WeBankUserSync', {MallID:getApp().globalData.mallId}, {
      successCallback: (res) => {
        if (res && res.m == 1) {
//getApp().globalData.domain+'a/liteapp/'+getApp().globalData.mallId+'/navigateToMiniProgram?appId=wxcb823d713276a10d&amp;path=page%2flanding%2flanding%3fjumpPage%3dmerchant-introv2%26jumpType%3d2&amp;params=%7B%22webankAppId%22%3A%22W9881642%22%2C%22memberId%22%3A%22%7Bmid%7D_view_%7Buid%7D%22%2C%22secondId%22%3A%22mall_%7Bmid%7D%22%2C%22thirdId%22%3A%20%22%22%7D'
          let goUrl = res.d;
          common.goRoutePage(goUrl);
          self.setData({
            configLoading:true
          })
        }
      },
      errorCallback(err) {
      }
    })
  },
}));