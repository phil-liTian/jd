/**
 * 标准小程序launch的事件
 */
var log = require("../log/log.js");
var route = require('../route/route.js');
const common = require('../common.js') //git
const siteCommon = require('../config/site.js')
const logPool = require("../log/logPool.js");
var launchUtil = {
  data: {
    app: {}
  },
  /**
   * app对象是
   */
  execute: function (app) {
    launchUtil.data.app = app;
    launchUtil.setCommonValue(app);
    launchUtil.registeMemoryWarning();
    launchUtil.registeError();
    launchUtil.expandApp(app);
    launchUtil.initWithExtJson(app);
    launchUtil.initBaseRoute(app);
    launchUtil.startLogPool();
  },

  /**
   * 扩展App中的方法
   */
  expandApp: function (app) {
    if (app) {
      //将这个方法中的setMallId的指针指向app中的setMallId
      app.setMallId = this._setMallId;
    }
  },
  /**
   * 设置mallid，注意这边的this，指向的是getapp()这个变量
   */
  _setMallId: function (_mallid, domain) {
    if (!domain) {
      //如果纯粹是设置mallid的时候，执行这个步骤
      domain = this.globalData.domain;
    }
    this.globalData.mallId = parseInt(_mallid);
    if (_mallid != common.getCookie(siteCommon.Cookie_MallID)) {
      wx.removeStorageSync('_maskADS')
      wx.removeStorageSync('_mc_fullSite')
      wx.removeStorageSync('_floatADS')
    }
    if (
      _mallid != common.getCookie(siteCommon.Cookie_MallID) && !this.globalData.isGroup) {
      common.removeCookie("_token");
      common.removeCookie("_uid");
    }
    common.setCookie(siteCommon.Cookie_MallID, _mallid)
    this.globalData.callbackurl1 = domain + 'a/home/' + _mallid //默认成功跳转地址
    this.globalData.homePageUrl = domain + 'a/home/' + _mallid
    this.globalData.defaultUrl = domain + 'a/user/' + _mallid + '/identity/verifytoken?'
    this.globalData.ticketGet = domain + 'a/custom/' + _mallid + '/miniprogram/openusermallcard'
  },
  setCommonValue: function (app) {
    try {
      const res = wx.getSystemInfoSync()
      if (res.model.indexOf('vivo X5Max+') != -1) {
        //处理vivo X5Max+手机头部问题
        res.statusBarHeight = 0
      }
      app.globalData.statusBarHeight = res.statusBarHeight
      app.globalData.windowHeight = res.windowHeight
      app.globalData.windowWidth = res.windowWidth
      app.globalData.isIphoneX = res.model.includes('iPhone X')
      app.globalData.isIos = res.system.includes('iOS')
      
      // 获取小程序运行环境
      const accountInfo = wx.getAccountInfoSync()
      app.globalData.envVersion = accountInfo?.miniProgram?.envVersion
    } catch (e) {
      // Do something when catch error
    }
  },

  /**
   * 初始化基础路由
   * 注意这个方法请在extjson初始化完成之后调用，否则数据不对
   */
  initBaseRoute: function (app) {
    //初始化路由方法
    route.init(app.globalData.homePageUrl, app.globalData.authPageRoute);
  },
  /**
   * 初始化extjson
   */
  initWithExtJson: function (app) {
    let extjson = wx.getExtConfigSync ? wx.getExtConfigSync() : {};
    if (app.globalData.mallId == 0) {
      //从extjson中获取数据，写入到globalData中
      common.extend(app.globalData, extjson)
      //如果初始化过就不再初始化
      app.setMallId(common.getCookie(siteCommon.Cookie_MallID) || extjson.mallId, extjson.domain)
    }
  },

  /**
   * 内存预警
   */
  registeMemoryWarning: function () {
    wx.onMemoryWarning(function () {
      log.logWarn("内存不足");
    });
  },
  /**
   * 记录异常数据
   */
  registeError: function () {
    wx.onError(function (error) {
      var pages = getCurrentPages();
      var pageUrl = getApp().globalData.homePageUrl;
      if (pages != null && pages.length > 0) {
        pageUrl = pages[pages.length - 1]?.pageUrl
      }
      log.logError(error, 3);
    });
  },
  /**
   * 开启日志记录
   */
  startLogPool: function () {
    // logPool.startPool();
  }

};
module.exports = {
  execute: launchUtil.execute
};