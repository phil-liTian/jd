const common = require("../../../utils/common.js");

//获取对外接口数据
var getPageSource = function(callback, errorCallback) {
  var domain = getApp().globalData.domain;
  const api = require('../../../utils/config/api.js');
  var data = {
    MallID: getApp().globalData.mallId,
    Platform:11,
    AppId: getApp().globalData.appId
  };
  common.invokeAPI(
    api.ApiRootUrl_LiteApp + 'lapp/gethomepage',
    data, {
      successCallback: function(res) {
        callback(res);
      },
      errorCallback: errorCallback,
      retryCount:2
    }
  )
}

var getHomePageData = function(templateMaping, callback, errorCallback) {
  getPageSource(function(res) {
    var globalSetting = JSON.parse(res.d).Page.GlobalSetting;

    var json = JSON.parse(res.d).ExItemList;
    json.push(JSON.parse(res.d).Page.BottomMenu);
    //console.log(JSON.stringify(json));
    for (var item in json) {
      var seek = false;
      for (var item2 in templateMaping) {
        if (json[item] && templateMaping[item2].key == json[item].PageAsse) {
          json[item] = templateMaping[item2].convert(json[item]);
          json[item].template = templateMaping[item2].value + "CCode";
          seek = true;
          continue;
        } else if (json[item] && templateMaping[item2].key == json[item].Name) {
          json[item] = templateMaping[item2].convert(json[item]);
          json[item].template = templateMaping[item2].value + "CCode";
          seek = true;
          continue;
        }
      }
      if (!seek) {
        //没有进入基本配置中
        json[item] = null;
      }
    }
    callback(json, globalSetting);
  }, errorCallback);

};

module.exports = {
  getHomePageData: getHomePageData

};