//获取集团版本旗下商场的微信openid
const common = require("../common.js");
const api = require("../config/api.js");

var getGroupOpenId = function(callback, errorCallback) {
  common.invokeAPI(api.ApiRootUrl_LiteApp + 'User/GroupOpenIdGet',{MallId: getApp().globalData.mallId}, {
      successCallback: function(res) {
        callback(res);
      },
      errorCallback: errorCallback,
    }
  )
  
}


module.exports = {
  getGroupOpenId
};