/**
 * 执行页面埋点的方法
 * @author jiangzhiwei
 * @date 2020-02-22
 */

var pageView = {
  //真正执行埋点的方法
  excutePage: function(statistics, commonData) {
    //这边读取埋点配置文件，进行循环调用埋点中提供的excute方法,相关方法请放在statistics文件夹下面
    //方法名称的配置，将会在另一个文件中编写
    //预计加入新版的Struts.js完成这个功能
    var sas = statistics;
    if (Array.isArray(sas)) {
      sas.forEach(function(item) {
        try {
          var saItem = require(item);
          saItem.execute(commonData);
        } catch (e) {
          console.log(e);
        }
      });
    }
  },
};

module.exports = {
  excutePageViewEvent: pageView.excutePage
};