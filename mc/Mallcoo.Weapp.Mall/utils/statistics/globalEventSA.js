/**
 * 全局埋点实现原理：
 * 1、注册全局事件接收方法，并且不实际发送数据，只留方法等待
 * 2、待页面数据准备完成之后，将会触发全局事件
 * @author jiangzhiwei
 * @date 2020-02-22
 */

var globalEvent = {
  data: {
    hasInit: false,
    statistics: {},
    appLaunchNeedSend: true,
    appShowNeedSend: false,
    appHideNeedSend: false,
    commonData: {},
    page: {}
  },
  init: function(page, statistics) {
    globalEvent.data.page = page;
    if (globalEvent.data.hasInit) {
      return;
    }
    globalEvent.data.appLaunchNeedSend = true;
    globalEvent.data.hasInit = true;
    globalEvent.data.statistics = statistics;
    globalEvent.initGlobalEvent();
  },
  executeGlobalEvent: function(commonData) {
    globalEvent.data.commonData = commonData;
    globalEvent.appShareEvent(globalEvent.data.page);
    globalEvent.appLaunchEvent();
    globalEvent.appShowEvent();
    if (globalEvent.data.appHideNeedSend) {
      globalEvent.appHideEvent();
    }    
  },

  initGlobalEvent: function() {
    //onAppShow
    wx.onAppShow(function(res) {
      globalEvent.data.appShowNeedSend = true;
    });
    //onHide
    wx.onAppHide(function(res) {
      globalEvent.data.appHideNeedSend = true;
      if (globalEvent.data.commonData) {
        globalEvent.appHideEvent();
        return;
      }
    });
  },
  //这个方法写的不好，硬将onshow方法写成了onload的用途
  appShareEvent: function(page) {
    if (page && page.onShareAppMessage && !page.shareProxyInit) {
      page.shareProxyInit = true;
      var orignalShare = page.onShareAppMessage;
      page.onShareAppMessage = function(e) {
        let sas = globalEvent.data.statistics;
        var shareResult = orignalShare.call(page,e);
        if (Array.isArray(sas)) {
          sas.forEach(function(item) {
            try {
              var saItem = require(item);
              saItem.executeGlobalEvent && (shareResult = saItem.executeGlobalEvent(globalEvent.data.commonData, "onShare", shareResult));
            } catch (e) {
              console.log(e);
            }
          });
        }
        return shareResult;
      }
    }

  },

  appLaunchEvent: function() {
    if (globalEvent.data.appLaunchNeedSend) {
      globalEvent.data.appLaunchNeedSend = false;
      let sas = globalEvent.data.statistics;
      if (Array.isArray(sas)) {
        sas.forEach(function(item) {
          try {
            var saItem = require(item);
            saItem.executeGlobalEvent && saItem.executeGlobalEvent(globalEvent.data.commonData, "onLaunch");
          } catch (e) {
            console.log(e);
          }
        });
      }
      //第一次执行的时候没有onshow
      if (Array.isArray(sas)) {
        sas.forEach(function(item) {
          try {
            var saItem = require(item);
            saItem.executeGlobalEvent && saItem.executeGlobalEvent(globalEvent.data.commonData, "onAppShow");
          } catch (e) {
            console.log(e);
          }
        });
      }

    }
  },
  appShowEvent: function() {
    let sas = globalEvent.data.statistics;
    if (globalEvent.data.appShowNeedSend) {
      globalEvent.data.appShowNeedSend = false;
      if (Array.isArray(sas)) {
        sas.forEach(function(item) {
          try {
            var saItem = require(item);
            saItem.executeGlobalEvent && saItem.executeGlobalEvent(globalEvent.data.commonData, "onAppShow");
          } catch (e) {
            console.log(e);
          }
        });
      }
    }
  },
  appHideEvent: function() {
    let sas = globalEvent.data.statistics;
    if (globalEvent.data.appHideNeedSend) {
      globalEvent.data.appHideNeedSend = false;
      if (Array.isArray(sas)) {
        sas.forEach(function(item) {
          try {
            var saItem = require(item);
            saItem.executeGlobalEvent && saItem.executeGlobalEvent(globalEvent.data.commonData, "onAppHide");
          } catch (e) {
            console.log(e);
          }
        });
      }
    }
  }
};

module.exports = {
  init: globalEvent.init,
  executeGlobalEvent: globalEvent.executeGlobalEvent,
};