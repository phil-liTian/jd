/**
 * 本文件进行项目的相关配置，未来的所有的基础功能，都通过struts的js进行页面的功能配置
 * 文件尽量简单，方便修改，也方便合并定制的相关功能的代码
 * js引用必须使用相对路径，实际开发的时候请多调试
 * 本js尝试将定制与标准项目之间建立桥梁
 * 目前所有的事件是按照实际的顺序，未来会添加order来表示执行的顺序
 */
 var strutsConfig = {
  /**埋点的地址js，注意传入的要是相对路径，而非绝对路径 */
  statistics: [],
  //此方法如果要给
  firstPageLoad: [],
  app: {
    onLaunch: [],
    onShow: [],
    onHide: [],
  },
  page: {
    preLoad: [],
    afterShow: [],
    afterLoad:[]
  }
};

var strutsUtil = {
  config: {
    mallStrutsJS: "./mallStruts.js",
    customStrutsJS: "../../extra/customStruts.js"
  },
  /**
   * 提供建议的合并配置的关系
   * 这边以后会渐渐修复问题
   * */
  mergeData: function (itemFrom, itemTo) {
    for (var item in itemFrom) {
      if (!itemTo[item]) {
        continue;
      }
      if (itemFrom[item] instanceof Array) {
        itemFrom[item] = itemFrom[item].concat(itemTo[item]);
      } else {
        strutsUtil.mergeData(itemFrom[item], itemTo[item]);
      }
    }
    return itemFrom;
  },
  //加载struts.js的全局功能配合
  init: function (app, master) {
    let mallStruts = strutsUtil.getMallStruts();
    let customStruts = strutsUtil.getCustomStruts();
    strutsConfig = strutsUtil.mergeData(strutsConfig, mallStruts);
    strutsConfig = strutsUtil.mergeData(strutsConfig, customStruts);
    strutsUtil.initialStruts(app, master, strutsConfig);
    strutsUtil.initialOpenEvent(app, master, strutsConfig);
  },
  /**
   * 得到标准项目中的struts.js
   */
  getMallStruts: function () {
    var mallStruts = require(strutsUtil.config.mallStrutsJS);
    return mallStruts.config;
  },
  /**
   * 得到定制项目中的struts.js
   */
  getCustomStruts: function () {
    try {
      var customStruts = require(strutsUtil.config.customStrutsJS);
      return customStruts.config;
    } catch (ex) {
      return [];
    }
  },


  /**
   * 释放小程序开放时间，开放时间都是特殊处理，不通用，后续这些代码会重新抽象出来
   */
  initialOpenEvent: function (app, master, _strutsConfig) {
    //这边方法，暂时没有方法释放出去，这个js会在外面进行引用，并使用
    //目前只提供一个share的方法
  },

  /**
   * 初始化master中的值
   */
  initialStruts: function (app, master, _strutsConfig) {
    //首先初始化app的事件

    //onLaunch
    for (var appLaunch in _strutsConfig.app.onLaunch) {
      try {
        var launchEvent = _strutsConfig.app.onLaunch[appLaunch];
        var event = require(launchEvent.url);
        //这边拒绝传递options，如果需要options，请通过 wx.getLaunchOptionsSync 取
        event[launchEvent.eventName](app);
      } catch (ex) {
        console.log(ex);
      }
    }

    //onShow
    wx.onAppShow(function (res) {
      try {
        for (var appShow in _strutsConfig.app.onShow) {
          var showEvent = _strutsConfig.app.onShow[appShow];
          var event = require(showEvent.url);
          event[showEvent.eventName](app, res);
        }
      } catch (ex) {
        console.log(ex);
      }
    });

    //onHide
    wx.onAppHide(function (res) {
      try {
        for (var appHide in _strutsConfig.app.onHide) {
          var hideEvent = _strutsConfig.app.onHide[appHide];
          var event = require(hideEvent.url);
          event[hideEvent.eventName](app, res);
        }
      } catch (ex) {
        console.log(ex);
      }
    });


    //初始化page的相关事件
    for (var pageEvent in _strutsConfig.page) {
      for (var event in _strutsConfig.page[pageEvent]) {
        try {
          var obj = require(_strutsConfig.page[pageEvent][event].url);
          var mainEvent = obj[_strutsConfig.page[pageEvent][event].eventName]

          // 收集二级事件回调列表
          var subEvents = []
          var callbackEvents = _strutsConfig.page[pageEvent][event].callbackEvents
          if (callbackEvents?.length) {
            for (var events in callbackEvents) {
              var callbackEvent = require(callbackEvents[events].url)
              subEvents.push(callbackEvent[callbackEvents[events].eventName])
            }
          }

          master[pageEvent](mainEvent, subEvents);
        } catch (ex) {
          console.log(ex);
        }
      }
    }
  }
};



module.exports = {
  init: strutsUtil.init,
  strutsConfig: strutsConfig
};