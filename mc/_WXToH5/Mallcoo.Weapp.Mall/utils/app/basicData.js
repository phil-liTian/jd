/**
 * 本js为基础数据维护，目前包括
 * 1、小程序openid，注意使用wx.login可能会造成其他的地方自动登录失败，code会被刷新
 */
var common = require("../../utils/common.js");
var siteCommon = require('../../utils/config/site.js');
const iMaster = require("../IMaster.js");
var basicUtil = {};
var isGetBasic = false;
/**
 * 获取小程序openid
 */
basicUtil.getMiniOpenId = function () {
  //先去去小程序的openid，如果openid没有开始去取
  var currentOpenId = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName);
  if (currentOpenId) {
    return;//如果有值就return
  }

  var api = require("../config/api.js");
  const WXMINIOPENIDURL = api.ApiRootUrl_LiteApp + "identitys/GetWxMiniOpenID";
  wx.login({
    success: function (res) {
      var authCode = res.code;
      var postData = {
        AppId: getApp().globalData.appId,
        MallId: getApp().globalData.mallId,
        AuthCode: authCode
      };
      common.invokeAPI(WXMINIOPENIDURL, postData, {
        successCallback: function (res) {
          if (res && res.m == 1) {
            //这边获取到了miniOpenId
            if (res.d && res.d.WxMiniOpenId) {
              common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WxMiniOpenId)
              common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WxMiniUnionId)
            }
          }
        }
      });
    }
  })
}

// 同步
basicUtil.getMiniOpenIdSync = async function (flag) {
  //先去取小程序的openid，如果openid没有开始去取
  return new Promise(async function (resolve, reject) {
    var currentOpenId = common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName);
    if (!!currentOpenId && !flag) {
      resolve(currentOpenId);
      return;
    }
    if (getApp() != undefined) {
      var api = require("../config/api.js");
      const WXMINIOPENIDURL = api.ApiRootUrl_LiteApp + 'identitys/GetWxMiniOpenID';
      let code = await common.getcodeSync();
      var postData = {
        AppId: getApp().globalData.appId,
        MallId: getApp().globalData.mallId,
        AuthCode: code
      };
      common.invokeAPI(WXMINIOPENIDURL, postData, {
        successCallback: function (res) {
          if (res && res.m == 1) {
            //这边获取到了miniOpenId
            if (res.d && res.d.WxMiniOpenId) {
              common.setCookie(siteCommon.Cookie_MiniProgramOpenIDName, res.d.WxMiniOpenId)
              common.setCookie(siteCommon.Cookie_MiniProgramUnionIDName, res.d.WxMiniUnionId)
              resolve(res.d.WxMiniOpenId);
            } else {
              reject('');
            }
          }
        }, errorCallback: function (res) {
          reject('');
        }
      });
    }
  })
}
/**
 * 核心方法，组装需要的基础数据
 */
basicUtil.buildBasicData = function () {
  if (!isGetBasic) {
    isGetBasic = true;
    //补充openid
    basicUtil.getMiniOpenId();
  }
}
// 验证是否冻结
basicUtil.getMallStatus = function () {
  const mid = getApp().globalData.mallId
  const url = `${getApp().globalData.domain}v/view/offline?mid=${mid}`
  return new Promise(resolve => {
    if (getApp().globalData.mallStatus === 'close') {
      return wx.reLaunch({ url: `/pages/index/index?url=${encodeURIComponent(url)}&__direct=true` });
    }
    if (getApp().globalData.mallStatus === 'open') {
      return resolve()
    }
    common.invokeAPI(getApp().globalData.domain + 'api/home/Mall/Get', { ID: mid }, {
      successCallback: function () {
        getApp().globalData.mallStatus = 'open'
        resolve()
      },
      errorCallback: function (res) {
        if (res != null && res.m === 101) {
          getApp().globalData.mallStatus = 'close'
          return wx.reLaunch({ url: `/pages/index/index?url=${encodeURIComponent(url)}&__direct=true` });
        }
        resolve()
      },
    }
    )
  })
}

// 修正高度
let isFixedHeight = false
basicUtil.fixedHeight = function () {
  if (!isFixedHeight) {
    setTimeout(() => {
      isFixedHeight = true
      const res = wx.getSystemInfoSync()
      getApp().globalData.windowHeight = res.windowHeight
    }, 1)
  }
}

var basicData = iMaster.create();
basicData.prototype = {
  initialize: function (page, options) {
    //这边额外需要去做项目执行一次
    basicUtil.fixedHeight();
    basicUtil.buildBasicData();
    basicUtil.getMallStatus();
    // 全局模板数据（暂时在这里只是埋点数据信息面板组件用到了，等后续用到的时候可以考虑将其拎出去单独弄一个文件来维护）
    page.setData({
      globalTplData: {
        trackPanel: {
          visible: false,
          mrk: ''
        }
      }
    })
    // 关闭当前埋点数据信息面板
    page.closeCurrTrackPanel = function () {
      this.setData({
        ['globalTplData.trackPanel.visible']: false
      })
    }
  }
};


module.exports = {
  execute: basicData,
  getMiniOpenIdSync: basicUtil.getMiniOpenIdSync,
};