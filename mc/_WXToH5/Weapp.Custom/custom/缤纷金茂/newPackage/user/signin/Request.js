const common = require("../../../utils/common.js");
//获取对外接口数据
var SearchData = function(ActivityId,callback, errorCallback) {
  var domain =getApp().globalData.domain ;
  var data = {
    Mallid: getApp().globalData.mallId,
    ActivityId: ActivityId
  };
  RequestData(domain + '/api/custom/JMJT/ActivityById',data,callback,errorCallback,2)
}
var AllSigned=function(ActivityId,callback, errorCallback){
  var domain =getApp().globalData.domain ;
  var data = {
    Mallid: getApp().globalData.mallId,
    ActivityId: ActivityId
  };
  RequestData(domain + '/api/custom/JMJT/ActivitySuccess',data,callback,errorCallback,2)
}
var UserISSubscribe=function(userid,callback, errorCallback){
  var domain =getApp().globalData.domain ;
  var data = {
    Mallid: getApp().globalData.mallId,
    userid: userid
  };
  RequestData(domain + '/api/custom/JMJT/UserISSubscribe',data,callback,errorCallback,2)
}

var RequestData=function(url,data,successCallback,errorCallback,retryCount){
    wx.showLoading({
      title: '数据加载...',
    });
    common.invokeAPI(url,data,{
      successCallback:function(res){
        wx.hideLoading();
        if(res.m==1){
          successCallback(res.d)
        }else{
          wx.showToast({
          icon: "none",
          title: res.e,
        })
        }
      },
      errorCallback:function(res){
        console.info(res)
        wx.hideLoading();
        // wx.showToast({
        //   icon: "none",
        //   image: "https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png",
        //   title: '加载超时',
        // })
        errorCallback(res)
      },
      retryCount:retryCount
    })
}

module.exports = {
  SearchData: SearchData,
  AllSigned:AllSigned,
  UserISSubscribe:UserISSubscribe
};