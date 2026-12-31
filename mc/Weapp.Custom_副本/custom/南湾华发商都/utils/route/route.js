//从页面转成小程序，并转行相关参数

var routeConfig = [];

var homeUrl = "";
var homePageRoute = "";
var authPageRoute = "";
var rsyncUserTokenToH5 = false;
const needLoginParams = "_needLogin";
const qyUtil = require('./qy.js');

var routeConfigs = require("../route/routeConfig.js");
var vrouteConfigs = require("../route/vrouteConfig.js");
var privacyConfigs = require('../app/privacyAgreement.js');

for (var business in routeConfigs) {
  try {
    for (var item in routeConfigs[business]) {
      routeConfig = routeConfig.concat(routeConfigs[business][item ]);
    }
  } catch (e) {
    console.error(e);
  }
}
function findRouter(k) {
  let obj = routeConfig.find((item) => {
    return item.path.slice(1) === k
  })
  return obj
}

// 获取注册开卡业务来源参数
// 主要根据routeConfig中的规则、另外针对外部H5做特殊处理
function addParametsForLoginAndOpencard(currentpages, redirectUrl = '', nowOptionsData = {}) {
  const checkpageUtil = require("../util/checkpage.js");
  return checkpageUtil.addParametsForLoginAndOpencard(currentpages, redirectUrl, nowOptionsData, routeConfig)
}

//动态引用所有的页面的js
const init = (homePage, authPage) => {
  homeUrl = homePage;
  authPageRoute = authPage;
  if (!authPage) {
    authPageRoute = "/pages/identity/identity";
  }
  if (routeConfig.length > 0) {
    return;
  }
};

//url -> page和参数
const goRoutePage = async (url, routeType, useH5, needAuth) => {
  if (getCurrentPages().length > 9) {
    routeType = 'reLaunch'
  }
  if (!homePageRoute) {
    if (getApp().globalData.homePageRoute) {
      homePageRoute = getApp().globalData.homePageRoute;
    } else {
      homePageRoute = "/views/home/index/index"
    }
  }

  if (!url) { //如果绑定的url是空值，则不执行跳转
    return false;
  }
  var common = require("../common.js");
  //兼容页面的跳转使用到了相对地址
  if ((url.indexOf("http") != 0 && url.indexOf("https") != 0) && url.indexOf("mallcoo.cn/") < 0 && url.indexOf('plugin') < 0) {
    //添加小程序的域名
    url = getApp().globalData.domain + url;
  }

  //处理各种特殊情况下可能传入过来的url
  if (url.toLowerCase() == "undefined" || url.toLowerCase() == "null") {
    url = getApp().globalData.homePageUrl;
  }

  // v地址转化为a地址
  url = vrouteConfigs.conversionVToAUrl(url)

  // 监听 url 中是否携带 5 位数字的 mid，优先取 query 参数 mid=，其次取路径中紧跟 mallcoo.cn/ 之后的5位数字段
  const _midQuery = common.getQueryString(url, 'mid')
  const _midPathMatch = url.match(/mallcoo\.cn\/[^?#]*?\/(\d{5})(?:\/|$|\?|#)/)
  const midFromUrl = (_midQuery && /^\d{5}$/.test(_midQuery) ? _midQuery : null) || (_midPathMatch && _midPathMatch[1]) || null
  if (common.getQueryString(url, 'switchMall') == '1' && midFromUrl && midFromUrl !== String(getApp().globalData.mallId)) {
    if (!common.isNullOrEmpty(midFromUrl) && getApp().globalData.isGroup) {
      getApp().setMallId(midFromUrl)
      common.setCookie('selectMallId', midFromUrl)
      common.switchMall(function () {
        goRoutePage(url, 'reLaunch', useH5, needAuth)
      }, url)
      return
    }
  }

  //如果查询到当前页面含有特殊的的参数，就直接跳转登录流程
  if (common.getQueryString(url, needLoginParams) == 1 && !common.isLogin()) {
    common.goAuthPage(url);
    return;
  }

  //检验是否属于跳转第三方小程序
  if (checkRedirectMini(url)) {
    return;
  }


  //检查是否属于直接调用插件功能
  if (checkPlugins(url)) {
    return;
  }

  if (checkCustomPlugins(url)) {
    return;
  }

  // 匹配企微客服链接
  if (qyUtil.checkCustomServiceUrl(url)) {
    return;
  }

  // 检测隐私协议授权
  await privacyConfigs.checkPrivacyAuth(url)

  // 兼容/a/code通用码
  if (url.includes('/a/code/')) {
    url = url.replace(/\/code\/\d+/, '')
  }
  // 兼容/a/code2通用码
  if (url.includes('/a/code2/')) {
    if (url.includes('/v/')) {
      url = url.replace(/\/a\/code2\/\d+\/\d+\/\d+\/\d/, '')
    } else {
      url = url.replace(/\/code2\/\d+\/\d+/, '')
      const str = url.match(/\d+\/\d\/a\/[a-z]+/)[0]
      const arr = str.split('/')
      url = url.replace(/\d+\/\d\/a\/[a-z]+/, `${arr[3]}/${arr[0]}`)
    }
  }
  if (!useH5) {
    // matchUrl是用来做路由正则匹配的地址，url才是真实的地址
    let matchUrl = url.replace(/\/\?/, '?') // 无论如何url中的'/?'都是没有必要的，直接先变成'?'
    matchUrl = matchUrl.replace(/(\/|\?)$/, '') // 接着如果url以'/'或者'?'结尾的话则直接去掉结尾的'/'或者'?'使之变成简单干净的地址
    for (var i = 0; i < routeConfig.length; i++) {
      if(!(url.includes('mallcoo.'))){
        break;
      }
      let catchRule = matchUrl && new RegExp(routeConfig[i].rule, "i").exec(matchUrl);
      let catchShortRule = matchUrl && routeConfig[i].shortRule && new RegExp(routeConfig[i].shortRule, "i").exec(matchUrl);
      if (catchRule || catchShortRule) {
        if (routeConfig[i].auth && !common.isLogin() && url != authPageRoute) {
          common.goAuthPage(url);
          return;
        }

        var collect = analysisUrl(url);
        var mallid = collect[0];
        var params = collect[1];
        var pageUrl = encodeURIComponent(url);
        //这边没有附加相关的参数
        if (routeType) {
          wx[routeType]({
            url: routeConfig[i].path + "?mallId=" + mallid + "&" + params + "&pageUrl=" + pageUrl,
          });
        } else {
          wx.navigateTo({
            url: routeConfig[i].path + "?mallId=" + mallid + "&" + params + "&pageUrl=" + pageUrl,
          })
        }
        return;
      }
    }
  }

  if (url.startsWith("//")) {
    url = "https:" + url;
  }

  if (url.startsWith("http://")) {
    url = "https://" + url.substring(7);
  }
  //加入点击home回到小程序页面
  const URLSearchParams = require('@ungap/url-search-params')
  let temp_url = url
  if (url.indexOf('#') > -1) {
    temp_url = temp_url.split('#')[0]
  }
  //修改取参数的方法
  const search = temp_url.split('?')[1] || ''
  if (url.indexOf('?') > -1) {
    temp_url = temp_url.split('?')[0]
  }
  const hash = url.split('#')[1]
  let params1 = new URLSearchParams(search);
  //判断是否是mallcoo的地址，如果不是，就不添加相关参数
  if (temp_url.indexOf("mallcoo") > -1) {
    if (params1.get('__mnp_homeUrl') !== null) {
      params1.set('__mnp_homeUrl', homePageRoute);
      params1.set('__mnp_version', '1.0')
    } else {
      params1.append('__mnp_homeUrl', homePageRoute);
      params1.append('__mnp_version', '1.0')
    }
    url = `${temp_url}?${params1.toString()}`
    url = hash ? `${url}#${hash}` : url;
  }
  gotoH5(url, routeType);
}

//跳转H5
const gotoH5 = function (url, routeType, tokenSync) {
  // 限制打开H5的方式不能为reLaunch，避免出现当webview为唯一页面栈时顶部导航无‘home键/返回键’的问题
  if (routeType === 'reLaunch') {
    routeType = 'redirectTo'
  }
  if (routeType) {
    wx[routeType]({
      url: '/pages/index/index?url=' + encodeURIComponent(url) + "&__direct=true",
    });
  } else {
    wx.navigateTo({
      url: '/pages/index/index?url=' + encodeURIComponent(url) + "&__direct=true",
    })
  }
}

//解析mallid和相关参数
const analysisUrl = function (url) {
  var mallid = getApp().globalData.mallId;
  var params = "";
  var collection = [];
  if (url.indexOf("?") > -1) {
    var index = url.indexOf("?");
    var path = url.substring(0, index);
    params = url.substring(index + 1);
    var matches = path.match(/(\d{5})/);
    if (matches && matches.length > 0) {
      mallid = matches[0];
    }
  } else {
    var matches = url.match(/(\d{5})/);
    if (matches && matches.length > 0) {
      mallid = matches[0];
    }
  }
  collection.push(mallid);
  collection.push(params);
  return collection;
}

// 登录后生成并返回第三方免登票据，失败时由调用方按原路径继续跳转
const getTicket = function () {
  const common = require('../common.js')
  const url = getApp().globalData.domain + 'api/user/MallCard/GenerateTicket'
  const data = { mallId: getApp().globalData.mallId }
  return new Promise((resolve, reject) => {
    common.invokeAPI(url, data, {
      success: function (res) {
        if (res.m === 1 && res.d && res.d.Ticket) {
          resolve(res.d.Ticket)
        } else {
          reject(res)
        }
      },
      fail: function (res) {
        reject(res)
      }
    })
  })
}

const appendTicket = function (path, ticket) {
  let hash = ''
  let pathWithoutHash = path
  const hashIndex = path.indexOf('#')
  if (hashIndex > -1) {
    pathWithoutHash = path.substring(0, hashIndex)
    hash = path.substring(hashIndex)
  }
  pathWithoutHash += (pathWithoutHash.indexOf('?') > -1 ? '&' : '?') + 'ticket=' + encodeURIComponent(ticket)
  return pathWithoutHash + hash
}

//跳转第三方小程序
const checkRedirectMini = function (url) {
  var common = require("../common.js");

  const regexRedirectMini = [
    "mallcoo.(cn|net)\\/a\\/redirect\\/\\d*\\/navigateToMiniProgram", "mallcoo.(cn|net)\\/a\\/liteapp\\/\\d*\\/navigateToMiniProgram"
  ];

  for (var i = 0; i < regexRedirectMini.length; i++) {
    if (url && url.match(regexRedirectMini[i])) {
      const appId = common.getQueryString(url, "appId");
      let path = decodeURIComponent(common.getQueryString(url, "path"));
      let params = decodeURIComponent(common.getQueryString(url, "params"));
      const env = common.getQueryString(path, 'env')

      //赋值占位符，例如：{mid}{token}
      path = common.matchUrl(path);
      params = common.matchUrl(params);
      if (common.getQueryString(path, needLoginParams) == 1 && !common.isLogin()) {
        //如果需要登录，防止在注册或者登录环节跳转第三方小程序，这边规定url未来源url
        var pages = getCurrentPages();
        var fromUrl = pages != null && pages.length > 0 ? pages[pages.length - 1].pageUrl : '';
        common.goAuthPage(fromUrl || getApp().globalData.homePageUrl);
        return true;
      }

      //extraData是一个对象，这边转换string过来
      var jsonParams = {};
      try {
        jsonParams = JSON.parse(params);
      } catch (e) { }

      //跳转第三方小程序
      const ToMini = function (newPath) {
        wx.openEmbeddedMiniProgram({
          appId: appId,
          path: newPath || path || "",
          extraData: jsonParams,
          envVersion: env || 'release',
          fail: function (res) {
            if (res.errMsg != 'navigateToMiniProgram:fail cancel') {
              var collect = analysisUrl(url);
              var mallid = collect[0];
              var params = collect[1];
              var pageUrl = encodeURIComponent(url);
              wx.navigateTo({
                url: "/pages/redirect/redirect?mallId=" + mallid + "&" + params + "&pageUrl=" + pageUrl,
              })
            }
            if (getCurrentPages()[getCurrentPages().length - 1].route == "pages/index/index") {
              wx.navigateBack()
            }
          },
          success: function () {
            if (getCurrentPages()[getCurrentPages().length - 1].route == "pages/index/index") {
              wx.navigateBack()
            }
            console.log("跳转小程序成功！");
          }
        })
      }
      const ticketParams = path.indexOf('#') > -1 ? path.substring(0, path.indexOf('#')) : path
      if (common.getQueryString(ticketParams, '_needTicket') == 1 && common.isLogin()) {
        try {
          getTicket().then(function (ticket) {
            ToMini(appendTicket(path, ticket))
          }).catch(function (e) {
            ToMini()
          })
        } catch (e) {
          ToMini()
        }
      } else {
        ToMini()
      }
      return true;

    }
  }
}

const checkPlugins = function (url) {
  var common = require("../common.js");
  const regexRedirectMini = "mallcoo.(cn|net)\\/a\\/liteapp\\/\\d*\\/live";
  if (url && url.match(regexRedirectMini)) {
    var roomId = common.getQueryString(url, "roomId");
    wx.navigateTo({
      url: 'plugin-private://wx2b03c6e691cd7370/pages/live-player-plugin?room_id=' + roomId,
    })
    return true;
  }
}

const checkCustomPlugins = function (url) {
  const regexRedirectMini = 'plugin-private';
  //if(url && url.match(regexRedirectMini)){ 
  if (url && url.indexOf('plugin') == 0) {
    wx.redirectTo({
      url: url
    })
    return true;
  }
}

//跳转首页
const goHomePage = (routeType) => {
  goRoutePage(homeUrl, routeType);
}

var _isLoadingGoAuth = false;
const goAuthPage = (redirectUrl, ops_id, ops_data, routeType = 'navigateTo') => {
  if (getCurrentPages().length > 9) {
    routeType = 'reLaunch'
  }
  if (redirectUrl) {
    redirectUrl = redirectUrl;
  } else {
    redirectUrl = getApp().globalData.homePageUrl;
  }
  var currentPage = getCurrentPages();
  if (getApp().globalData.authPageRoute.indexOf(currentPage[currentPage.length - 1].route) < 0) {
    if (!_isLoadingGoAuth) {
      _isLoadingGoAuth = true;
      let url = authPageRoute + '?redirectUrl=' + encodeURIComponent(redirectUrl);
      if (!!ops_id) {
        url = url + '&_ops_id=' + ops_id;
      }
      if (!!ops_data) {
        url = url + '&_ops_data=' + ops_data;
      }
      wx[routeType]({
        url: url,
        complete: function () {
          _isLoadingGoAuth = false;
        }
      })
    }
  }
}
const goAuthPageParamter = (paramter, redirectUrl) => {
  if (redirectUrl) {
    redirectUrl = redirectUrl;
  } else {
    redirectUrl = getApp().globalData.homePageUrl;
  }
  var currentPage = getCurrentPages();
  if (getApp().globalData.authPageRoute.indexOf(currentPage[currentPage.length - 1].route) < 0) {
    if (!_isLoadingGoAuth) {
      _isLoadingGoAuth = true;
      wx.navigateTo({
        url: `${authPageRoute}?${paramter}&redirectUrl=${encodeURIComponent(redirectUrl)}`,
        complete: function () {
          _isLoadingGoAuth = false;
        }
      })
    }
  }
}

module.exports = {
  init: init,
  findRouter,
  goRoutePage: goRoutePage,
  goHomePage: goHomePage,
  goAuthPage: goAuthPage,
  goAuthPageParamter: goAuthPageParamter,
  getTicket: getTicket,
  addParametsForLoginAndOpencard: addParametsForLoginAndOpencard
}
