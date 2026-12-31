/**
 * 用户身份相关的操作
 * 这边的代码并非最终框架的代码，最终是通过总线解决这个问题
 * 这边禁止使用页面跳转逻辑,只能做一个cookies的处理
 * @author jiangzhiwei
 * @datetime 2019-11-25
 */
var common = require("../common.js");
var auth = {
  params:{
    userPointsCookieName:"_userPoints",
    hasInitExecute:false
  }
};
//获取用户会员基础信息和商场基础信息

/**获取商场相关信息 */
auth.getMallConfig = function() {

}

/**获取用户相关信息 */
auth.getUserMsg = function() {

}

/**第一次进入小程序的时候，进行的一些处理 */
auth.execute = function() {
  if(auth.params.hasInitExecute){
    return false;
  }
  auth.params.hasInitExecute = true;
  var postData = {
    MallId: getApp().globalData.mallId,
  }
  var api = require('../config/api.js');
  common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallCard', postData, {
    successCallback: function(res) {
      // common.setCookie("");//会员卡等级
      // common.setCookie();//会员积分
    },
    tokenInvalid:function(){
      //doNoting

    }
  });
}

module.exports = auth;