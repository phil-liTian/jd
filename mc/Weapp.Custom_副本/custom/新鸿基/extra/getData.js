/**
 * 首页、个人中心、自定义页面通用接口
 * @author shenyang
 * @datetime 2020-7-3
 */
const common = require("../utils/common.js");

//获取对外接口数据
var getPageSource = function(callback, postData, errorCallback) {
  var domain = getApp().globalData.domain;
  postData.MallID = getApp().globalData.mallId,
  common.invokeAPI(
    domain + 'a/liteapp/api/lapp/gethomepage',
    postData, {
      successCallback: function (res) {
        callback(res);
      },
      errorCallback: errorCallback,
      retryCount:2
    }
  )
}

var getPageData = function(page, postData, templateMaping, callback, errorCallback) {
  getPageSource(function(res) {
    var globalSetting = JSON.parse(res.d).Page.GlobalSetting;
    var pageTitle = JSON.parse(res.d).Page.PageSettingName;
    if (!common.isNullOrEmpty(globalSetting.BgPhoto)){
      globalSetting.BgPhoto = common.formatImgUrl(globalSetting.BgPhoto);
    }
    page.setData({
      globalSetting: globalSetting,
      pageTitle: pageTitle
    })
    var json = JSON.parse(res.d).ExItemList;
    json.push(JSON.parse(res.d).Page.BottomMenu);
    console.log("111111111json",json)
    console.log(templateMaping)
    for (var item in json) {
      var seek = false;
      for (var item2 in templateMaping) {
        
        if (json[item] && templateMaping[item2].key == json[item].PageAsse) {
          if(json[item].PageAsse == 2){
            console.log("json[item].IndexMenuType == " + json[item].IndexMenuType)
            if(!json[item].hasOwnProperty("IndexMenuType")){ //为了兼容老版数据没有IndexMenuType字段的情况
              if(postData.PageType == 1){
                //首页
                json[item].IndexMenuType = 0
              }else{
                //个人中心
                json[item].IndexMenuType = 1
              }
            }
            console.log("json[item].IndexMenuType == " + json[item].IndexMenuType)
            if(json[item].IndexMenuType == 0){
              json[item].template = templateMaping[item2].value + "CCode";
            }else{
              json[item].template = templateMaping[item2].valueCenter + "CCode";
            }
          }else{
            json[item].template = templateMaping[item2].value + "CCode";
          }
          json[item] = templateMaping[item2].convert(json[item]);
          seek = true;
          continue;
        } else if (json[item] && templateMaping[item2].key == json[item].Name) {

          if(json[item].PageAsse == 2){
            console.log("json[item].IndexMenuType == " + json[item].IndexMenuType)

            if(!json[item].hasOwnProperty("IndexMenuType")){ //为了兼容老版数据没有IndexMenuType字段的情况
              if(postData.PageType == 1){
                //首页
                json[item].IndexMenuType = 0
              }else{
                //个人中心
                json[item].IndexMenuType = 1
              }
            }

            console.log("json[item].IndexMenuType == " + json[item].IndexMenuType)
            if(json[item].IndexMenuType == 0){
              json[item].template = templateMaping[item2].value + "CCode";
            }else{
              json[item].template = templateMaping[item2].valueCenter + "CCode";
            }
          }else{
            json[item].template = templateMaping[item2].value + "CCode";
          }

          //筛选出定制tab的menulist数组
          let oldlist=json.filter(item=>{
              return item && item.PageAsse==2  && item.IndexMenuType==0
          })
          let newlist=oldlist.map(item=>{
              return item.MenuItemList
          })
          var menulist=[]
          newlist.forEach(item=>{
            menulist.push(...item)
          })
          json[item].MenuItemList=menulist

          json[item] = templateMaping[item2].convert(json[item]);
          seek = true;
          continue;
        }
      }
      if (!seek) {
        //没有进入基本配置中
        json[item] = null;
      }
    }
    console.log(json, '处理好的json');
    callback(json, globalSetting);
  }, postData, errorCallback);

};

module.exports = {
  getPageData: getPageData
};