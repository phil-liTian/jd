/**
 * 解决推文链接mallid带错的问题
 * @author liuxiaoqing
 * @datetime 2020-12-05
 */
var common = require("../utils/common.js");
var check = {
};
check.execute = function(page) {
   var pageUrl=page.pageUrl
  //获取当前mallid
   var mallid= getApp().globalData.mallId 
   console.log("当前小程序mallid和pageurl")
   console.log(mallid,pageUrl)
   console.log("当前小程序mallid和pageurl")
   if(mallid==11612){
      pageUrl=pageUrl||"https://m.mallcoo.cn/a/home/11612"
      pageUrl=pageUrl.replace("/11612","/10780")
      console.log("跳转链接:",pageUrl)
      wx.navigateTo({
        url: '/pages/index/index?q=' + encodeURIComponent(pageUrl),
      })
   }
}

module.exports = check;