const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const app = getApp()
var plugin = requirePlugin("syBillPlugin"); 

Page(
  master.build({
    data: {
    },
    //
    onLoad: function(options) {
      this.getShuYanEncryptionMobile()
    },
    //显示
    onShow: function() {},
    getShuYanEncryptionMobile()
    {
      common.invokeAPI(getApp().globalData.domain + "api/customv3/CBJT/GetShuYanEncryptionMobile", {
        MallID: getApp().globalData.mallId,
        Mobile:common.getCookie(siteCommon.Cookie_Mobile)
      }, {
        successCallback: function (res) {
           if(res.m==1&&res.d.bizCode==1&&res.d.data){
            let env="gag"
            let url = `plugin://syBillPlugin/billList?phoneNumber=${encodeURIComponent(res.d.data)}&env=${env}&openId=${common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)}`; 
            console.log(url)
            wx.redirectTo({url:url});
           }else{
            common.showToast("未获取到手机号")
           }
        },
        errorCallback: function (res) {
          common.showToast(res.e||"网络异常,请重试")
        }
    })}
  
  }
))
