const common = require("../../../utils/common.js");

//获取对外接口数据
var getPageSource = function (callback, errorCallback) {
  var domain = getApp().globalData.domain;
  var data = {
    MallID: getApp().globalData.mallId,
    PageType: 2,
    AppId: getApp().globalData.appId
  };
  common.invokeAPI(
    domain + 'a/liteapp/api/lapp/gethomepage',
    data, {
      successCallback: function (res) {
        callback(res);
      },
      errorCallback: errorCallback
    }
  )
}

var getCenterPageData = function (page,templateMaping, callback, errorCallback) {
  getPageSource(function (res) {
    let globalSetting = JSON.parse(res.d).Page.GlobalSetting;
    //console.log(JSON.stringify(globalSetting));
    if (!common.isNullOrEmpty(globalSetting.BgPhoto)){
      globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto);
    }
    page.setData({
      globalSetting: globalSetting
    })
    var json = JSON.parse(res.d).ExItemList;
    for(let item=0;item<json.length;item ++){
      var seek = false;
      for (let item2 = 0; item2 < templateMaping.length; item2 ++) {
        if (json[item] && templateMaping[item2].key == json[item].PageAsse) {
          json[item] = templateMaping[item2].convert(json[item]);
          json[item].template = templateMaping[item2].value + "CCode";
          seek = true;
          continue;
        }else if(json[item] && templateMaping[item2].key == json[item].Name){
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
    callback(json);
  }, errorCallback);

};

module.exports = {
  getCenterPageData: getCenterPageData

};