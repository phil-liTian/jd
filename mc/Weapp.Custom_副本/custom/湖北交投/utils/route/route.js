// 从页面转成小程序，并转行相关参数
var routeConfig = []
var homeUrl = ''
var homePageRoute = ''
var authPageRoute = ''
const needLoginParams = '_needLogin'
const qyUtil = require('./qy.js')

var routeConfigs = require('./routeConfig.js')
var vrouteConfigs = require('./vrouteConfig.js')
var privacyConfigs = require('../app/privacyAgreement.js')


// 是否内部H5
const isLocalDomain = function (url){
  const domain = getApp().globalData.domain.split('//')[1]
  return url.includes(domain)
}



for (var business in routeConfigs) {
  try {
    for (var item in routeConfigs[business]) {
      routeConfig = routeConfig.concat(routeConfigs[business][item ])
    }
  } catch (e) {
    console.error(e)
  }
}
function findRouter (k) {
  let obj = routeConfig.find((item) => {
    return item.path.slice(1) === k
  })
  return obj
}

// 获取注册开卡业务来源参数
// 主要根据routeConfig中的规则、另外针对外部H5做特殊处理
function addParametsForLoginAndOpencard (currentpages, redirectUrl = '', nowOptionsData = {}) {
  const checkpageUtil = require('../util/checkpage.js')
  return checkpageUtil.addParametsForLoginAndOpencard(currentpages, redirectUrl, nowOptionsData, routeConfig)
}

// 动态引用所有的页面的js
const init = (homePage, authPage) => {
  homeUrl = homePage
  authPageRoute = authPage
  if (!authPage) {
    authPageRoute = '/pages/identity/identity'
  }
  if (routeConfig.length > 0) {
    return
  }
}

// url -> page和参数
const goRoutePage = async (url, routeType, useH5, needAuth) => {
  if (getCurrentPages().length > 9) {
    routeType = 'reLaunch'
  }
  if (!homePageRoute) {
    if (getApp().globalData.homePageRoute) {
      homePageRoute = getApp().globalData.homePageRoute
    } else {
      homePageRoute = '/views/home/index/index'
    }
  }

  if (!url) { // 如果绑定的url是空值，则不执行跳转
    return false
  }
  var common = require('../common.js')
  // 兼容页面的跳转使用到了相对地址
  if ((url.indexOf('http') != 0 && url.indexOf('https') != 0) && url.indexOf('mallcoo.cn/') < 0 && url.indexOf('plugin') < 0) {
    // 添加小程序的域名
    url = getApp().globalData.domain + url
  }

  // 处理各种特殊情况下可能传入过来的url
  if (url.toLowerCase() == 'undefined' || url.toLowerCase() == 'null') {
    url = getApp().globalData.homePageUrl
  }

   // 兼容/a/code通用码
    if (url.includes('/a/code/')) {
      if (url.includes('a/code/v2/')) {
        // V2后面的 3 为后台生成的 id
        //普通二维码https://m-t.mallcoo.cn/a/code/v2/3/v%2Fhome%2Fuser%2Findex%3Fmid%3D10008
        const pattern = /\/\d+\/(.*)/
        const match = url.match(pattern)
        if (match) {
          try {
            url = common.hanlderPostURL(match[1])
          } catch (error) {
            console.error('Failed to decode URL:', error)
          }
        }
      } else {
        url = url.replace(/\/code\/\d+/, '')
      }
    }
  
    // v地址转化为a地址
    url = vrouteConfigs.conversionVToAUrl(url)

  // 如果查询到当前页面含有特殊的的参数，就直接跳转登录流程
  if (common.getQueryString(url, needLoginParams) == 1 && !common.isLogin()) {
    // 配置TOSP=1 可返回到当前点击页
    if ( url.includes('TOSP=1') ) {
      var pages = getCurrentPages()
      var fromUrl = pages != null && pages.length > 0 ? pages[pages.length - 1].pageUrl : ''
      common.goAuthPage(fromUrl || getApp().globalData.homePageUrl)
      return
    }

    common.goAuthPage(url)
    return
  }

  // 检验是否属于跳转第三方小程序
  if (checkRedirectMini(url)) {
    return
  }


  // 检查是否属于直接调用插件功能
  if (checkPlugins(url)) {
    return
  }

  if (checkCustomPlugins(url)) {
    return
  }

  // 匹配企微客服链接
  if (qyUtil.checkCustomServiceUrl(url)) {
    return
  }

  // 检测隐私协议授权
  await privacyConfigs.checkPrivacyAuth(url)

  
  if (!useH5) {
    // matchUrl是用来做路由正则匹配的地址，url才是真实的地址
    let matchUrl = url.replace(/\/\?/, '?') // 无论如何url中的'/?'都是没有必要的，直接先变成'?'
    matchUrl = matchUrl.replace(/(\/|\?)$/, '') // 接着如果url以'/'或者'?'结尾的话则直接去掉结尾的'/'或者'?'使之变成简单干净的地址
    for (var i = 0; i < routeConfig.length; i++) {
      if (!isLocalDomain(url)) {
        break
      }
      let catchRule = matchUrl && new RegExp(routeConfig[i].rule, 'i').exec(matchUrl)
      let catchShortRule = matchUrl && routeConfig[i].shortRule && new RegExp(routeConfig[i].shortRule, 'i').exec(matchUrl)
      
      if (catchRule || catchShortRule) {
        if (routeConfig[i].auth && !common.isLogin() && url != authPageRoute) {
          common.goAuthPage(url)
          return
        }

        var collect = analysisUrl(url)
        var mallid = collect[0]
        var params = collect[1]
        var pageUrl = encodeURIComponent(url)
        // 这边没有附加相关的参数

      console.log('a=======>',routeType, routeConfig[i].path)

        if (routeType) {
          wx[routeType]({
            url: `${routeConfig[i].path}?mallId=${mallid}&${params}&pageUrl=${pageUrl}`,
          })
        } else {
          wx.navigateTo({
            url: `${routeConfig[i].path}?mallId=${mallid}&${params}&pageUrl=${pageUrl}`,
          })
        }
        return
      }
    }
  }

  if (url.startsWith('//')) {
    url = `https:${url}`
  }

  if (url.startsWith('http://')) {
    url = `https://${url.substring(7)}`
  }
  // 加入点击home回到小程序页面
  const URLSearchParams = require('@ungap/url-search-params')
  let temp_url = url
  if (url.indexOf('#') > -1) {
    temp_url = temp_url.split('#')[0]
  }
  // 修改取参数的方法
  const search = temp_url.split('?')[1] || ''
  if (url.indexOf('?') > -1) {
    temp_url = temp_url.split('?')[0]
  }
  const hash = url.split('#')[1]
  let params1 = new URLSearchParams(search)
  // 判断是否是mallcoo的地址，如果不是，就不添加相关参数
  if (temp_url.indexOf('mallcoo') > -1) {
    if (params1.get('__mnp_homeUrl') !== null) {
      params1.set('__mnp_homeUrl', homePageRoute)
      params1.set('__mnp_version', '1.0')
    } else {
      params1.append('__mnp_homeUrl', homePageRoute)
      params1.append('__mnp_version', '1.0')
    }
    url = `${temp_url}?${params1.toString()}`
    url = hash ? `${url}#${hash}` : url
  }
  gotoH5(url, routeType)
}

// 跳转H5
const gotoH5 = function (url, routeType, tokenSync) {
  var common = require('../common.js')
  // 限制打开H5的方式不能为reLaunch，避免出现当webview为唯一页面栈时顶部导航无‘home键/返回键’的问题
  if (routeType === 'reLaunch') {
    routeType = 'redirectTo'
  }
  if (routeType) {
    wx[routeType]({
      url: `/pages/index/index?url=${encodeURIComponent(url)}&__direct=true`,
    })
  } else {
    if ( url.includes('/a/hbci/') ) {
      url = url + `${url.includes('?') ? '&' : '?'}uid=${common.getUid()}`
    }
    wx.navigateTo({
      url: `/pages/index/index?url=${encodeURIComponent(url)}&__direct=true`,
    })
  }
}

// 解析mallid和相关参数
const analysisUrl = function (url) {
  var mallid = getApp().globalData.mallId
  var params = ''
  var collection = []
  if (url.indexOf('?') > -1) {
    var index = url.indexOf('?')
    var path = url.substring(0, index)
    params = url.substring(index + 1)
    var matches = path.match(/(\d{5})/)
    if (matches && matches.length > 0) {
      mallid = matches[0]
    }
  } else {
    var matches = url.match(/(\d{5})/)
    if (matches && matches.length > 0) {
      mallid = matches[0]
    }
  }
  collection.push(mallid)
  collection.push(params)
  return collection
}

// 跳转第三方小程序
const checkRedirectMini = function (url) {
  var common = require('../common.js')

    const regexRedirectMini = ['\\/a\\/redirect\\/\\d*\\/navigateToMiniProgram', '\\/a\\/liteapp\\/\\d*\\/navigateToMiniProgram']


  for (var i = 0; i < regexRedirectMini.length; i++) {
    if (url && url.match(regexRedirectMini[i])) {
      var appId = common.getQueryString(url, 'appId')
      var path = decodeURIComponent(common.getQueryString(url, 'path'))
      var params = decodeURIComponent(common.getQueryString(url, 'params'))

      // 赋值占位符，例如：{mid}{token}
      path = common.matchUrl(path)
      params = common.matchUrl(params)

      if (common.getQueryString(path, needLoginParams) == 1 && !common.isLogin()) {
        // 如果需要登录，防止在注册或者登录环节跳转第三方小程序，这边规定url未来源url
        var pages = getCurrentPages()
        var fromUrl = pages != null && pages.length > 0 ? pages[pages.length - 1].pageUrl : ''
        common.goAuthPage(fromUrl || getApp().globalData.homePageUrl)
        return true
      }

      // 招商
      if (common.getQueryString(path, '_needTicket') == 1 && common.isLogin()) {
        getTicket()
          .then(t => {
            ToMini(`${path}&ticket=${t}`)
          })
          .catch(() => {
            ToMini()
            // err
          })
      } else {
        ToMini()
      }
      function ToMini (newPath) {
        // extraData是一个对象，这边转换string过来
        var jsonParams = {}
        try {
          jsonParams = JSON.parse(params)
        } catch (e) { }
        const env = common.getQueryString(path, 'env')
        console.log('newPath || path ', newPath || path )
        
        // 跳转第三方小程序
        wx.openEmbeddedMiniProgram({
          appId: appId,
          path: newPath || path || '',
          extraData: jsonParams,
          envVersion: env || 'release',
          fail: function (res) {
            console.log('跳转小程序失败！')
            console.log(res)
            // if ( res.errMsg === 'navigateToMiniProgram:fail invalid appid' ) {
            //   wx.showModal({
            //     title: '温馨提示',
            //     content: '无效appid,请联系管理员！',
            //     showCancel: false,
            //     complete: () => {
            //       wx.navigateBack()
            //     },
            //   })
            //   return
            // } else
            if ( getCurrentPages()[getCurrentPages().length - 1].route === 'newPackage/routerPlan/scenicspots-detail/index' ) {
              return
            }
            
            if (res.errMsg != 'navigateToMiniProgram:fail cancel') {
              var collect = analysisUrl(url)
              var mallid = collect[0]
              var params = collect[1]
              var pageUrl = encodeURIComponent(url)
              wx.navigateTo({
                url: `/pages/redirect/redirect?mallId=${mallid}&${params}&pageUrl=${pageUrl}`,
              })
            }
            if ( ['pages/index/index', 'views/web/index'].includes(getCurrentPages()[getCurrentPages().length - 1].route)) {
              wx.navigateBack()
            } 
          },
          success: function () {
            if (getCurrentPages()[getCurrentPages().length - 1].route == 'pages/index/index') {
              wx.navigateBack()
            }
            console.log('跳转小程序成功！')
          },
        })
      }

      return true
    }
  }
}

// 获取ticket
function getTicket () {
  var common = require('../common.js')
  return new Promise((resolve, reject) => {
    common.invokeAPI(
      `${getApp().globalData.domain}api/passport/authorize/exchange/token`,
      { mallId: getApp().globalData.mallId },
      {
        successCallback: function (res) {
          if (res.m === 1) {
            return resolve(res.d.accessToken)
          }
          reject()
        },
        errorCallback: function () {
          reject()
        },
      }
    )
  })
}
const checkPlugins = function (url) {
  var common = require('../common.js')
  const regexRedirectMini = '\\/a\\/liteapp\\/\\d*\\/live'
  if (url && url.match(regexRedirectMini)) {
    var roomId = common.getQueryString(url, 'roomId')
    wx.navigateTo({
      url: `plugin-private://wx2b03c6e691cd7370/pages/live-player-plugin?room_id=${roomId}`,
    })
    return true
  }
}

const checkCustomPlugins = function (url) {
  const regexRedirectMini = 'plugin-private'
  // if(url && url.match(regexRedirectMini)){ 
  if (url && url.indexOf('plugin') == 0) {
    wx.redirectTo({
      url: url,
    })
    return true
  }
}

// 跳转首页
const goHomePage = (routeType) => {
  goRoutePage(homeUrl, routeType)
}

var _isLoadingGoAuth = false
const goAuthPage = (redirectUrl, ops_id, ops_data, routeType = 'navigateTo') => {
  if (getCurrentPages().length > 9) {
    routeType = 'reLaunch'
  }
  if (redirectUrl) {
    redirectUrl = redirectUrl
  } else {
    redirectUrl = getApp().globalData.homePageUrl
  }
  var currentPage = getCurrentPages()
  if (getApp().globalData.authPageRoute.indexOf(currentPage[currentPage.length - 1].route) < 0) {
    if (!_isLoadingGoAuth) {
      _isLoadingGoAuth = true
      let url = `${authPageRoute}?redirectUrl=${encodeURIComponent(redirectUrl)}`
      if (!!ops_id) {
        url = `${url}&_ops_id=${ops_id}`
      }
      if (!!ops_data) {
        url = `${url}&_ops_data=${ops_data}`
      }
      wx[routeType]({
        url: url,
        complete: function () {
          _isLoadingGoAuth = false
        },
      })
    }
  }
}
const goAuthPageParamter = (paramter, redirectUrl) => {
  if (redirectUrl) {
    redirectUrl = redirectUrl
  } else {
    redirectUrl = getApp().globalData.homePageUrl
  }
  var currentPage = getCurrentPages()
  if (getApp().globalData.authPageRoute.indexOf(currentPage[currentPage.length - 1].route) < 0) {
    if (!_isLoadingGoAuth) {
      _isLoadingGoAuth = true
      wx.navigateTo({
        url: `${authPageRoute}?${paramter}&redirectUrl=${encodeURIComponent(redirectUrl)}`,
        complete: function () {
          _isLoadingGoAuth = false
        },
      })
    }
  }
}

module.exports = {
  init: init,
  getTicket,
  findRouter,
  goRoutePage: goRoutePage,
  goHomePage: goHomePage,
  goAuthPage: goAuthPage,
  goAuthPageParamter: goAuthPageParamter,
  addParametsForLoginAndOpencard: addParametsForLoginAndOpencard,
}