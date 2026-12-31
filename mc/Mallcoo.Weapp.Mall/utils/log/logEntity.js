var session = require("../util/session.js")

/**
 * 获取单次请求通用数据
 */
function getCommonData() {
  var common = require("../../utils/common")
  const siteCommon = require('../../utils/config/site.js')
  var result = {
    sessionId: session.getSessionId(),
    appId: getApp().globalData.appId,
    miniVersion: getApp().globalData.currentVersion,
    cookie: "",
    model: "",
    system: "",
    systemVersion: "",
    deviceId: common.getDeviceId(),
    miniOpenId: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
    logSource: 1,//1、微信小程序
    cv: "1.0",//客户端日志组件的版本
  };
  var systemInfo = wx.getSystemInfoSync();
  result.model = systemInfo.model;
  result.system = systemInfo.system;
  result.systemVersion = systemInfo.version
  return result;
}
/**
 * 单条数据请求实体
 * @param {页面} page 
 * @param {记录的信息} msg 
 */
function getLogDto(page, msg,mid) {
  var common = require("../../utils/common")
  return {
    mallId: getApp()?getApp().globalData.mallId:mid,//mallId
    logLevel: 1,//日志级别，正常记录1（info）、警告 warn 2、异常 error 3、严重 fatal 4
    logType: 1,//系统异常类型,1:页面访问(visit)，2、接口调用(invoke) ，3、系统记录(appRecord)
    date: new Date(),//记录时间
    page: page?page.route:'',//原生页面地址
    pageUrl:page? page.pageUrl:'',//页面url
    message: msg,//记录内容
    tracingId: "",//接口请求tracingId
    status: 200,//接口请求状态
    date: common.getServerTime()
  };
}

module.exports = {
  getCommonData: getCommonData,
  getLogDto: getLogDto
};