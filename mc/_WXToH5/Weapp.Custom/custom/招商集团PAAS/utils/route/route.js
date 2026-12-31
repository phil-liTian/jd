// 从页面转成小程序，并转行相关参数

var routeConfig = []

var homeUrl = ''
var homePageRoute = ''
var authPageRoute = ''
const needLoginParams = '_needlogin'
const qyUtil = require('./qy.js')

var routeConfigs = require('../route/routeConfig.js')
var vrouteConfigs = require('../route/vrouteConfig.js')
var privacyConfigs = require('../app/privacyAgreement.js')

for (var business in routeConfigs) {
  try {
    for (var item in routeConfigs[business]) {
      routeConfig = routeConfig.concat(routeConfigs[business][item])
    }
  } catch (e) {
    console.error(e)
  }
}
function findRouter (k) {
  let obj = routeConfig.find(item => {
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

  if (!url) {
    // 如果绑定的url是空值，则不执行跳转
    return false
  }
  var common = require('../common.js')
  // 兼容页面的跳转使用到了相对地址
  if (url.indexOf('http') !== 0 && url.indexOf('https') !== 0 && url.indexOf('//') !== 0 && url.indexOf('plugin') !== 0) {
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
      // 普通二维码https://m-t.mallcoo.cn/a/code/v2/3/v%2Fhome%2Fuser%2Findex%3Fmid%3D10008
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
    common.goAuthPage(url)
    return
  }

  // survey 等需登录 H5 在 web-view 里无 _token → SPA 守卫 Ff → wx.miniProgram.redirectTo 回 /pages/index/index?url=<loginUrl?redirectUrl=survey>
  // 此处不要拦截！之前的拦截(getTicket 拼 ?ticket= 注入)是死循环根因：
  //   1) survey H5 产物(grep 确认 198KB bundle 内零 "ticket")根本不读 ?ticket= 参数；
  //   2) 小程序 _token 存在 wx.setStorageSync 沙箱，web-view 浏览器 cookie jar 拿不到，invokeAPI/wx.request 不处理 Set-Cookie；
  //   3) 无服务端 ticket 换 _token cookie 的端点(全部 404)。
  // 正确流程：放行 loginUrl → gotoH5 → web-view 渲染 H5 登录页(/a/user/{mid}/login?redirectUrl=survey)，
  //   用户短信登录一次 → SetAuthCookie 在 web-view cookie jar 写入 _token → app.gotoPage(redirectUrl) → survey 读到 _token → 不再触发 Ff。
  // 首次访问会闪一次(survey→wxGetCode 失败→Ff→登录页)，登录后即止；已登录(有 _token cookie)用户直接进 survey 不闪。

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
      if (!common.isLocalDomain(url)) {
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
  }

  url = `${temp_url}?${params1.toString()}`
  url = hash ? `${url}#${hash}` : url
  gotoH5(url, routeType)
}

// 跳转H5
const gotoH5 = function (url, routeType, tokenSync) {
  // var common = require('../common.js')
  // 限制打开H5的方式不能为reLaunch，避免出现当webview为唯一页面栈时顶部导航无‘home键/返回键’的问题
  if (routeType === 'reLaunch') {
    routeType = 'redirectTo'
  }
  //单独处理游戏分享的问题如果 url 包含 zssk.eqxiu.cn/v 这个需要拼接上 domain/a/custom/mid/h5redirect?url=${url}
  if (url.includes('zssk.eqxiu.cn/v')) {
    // url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/h5redirect?url=${url}`
    wx[routeType]({
      url: `/newPackage/h5redirect/index?url=${encodeURIComponent(url)}`,
    })
    return
  }
  if (routeType) {
    wx[routeType]({
      url: `/pages/index/index?url=${encodeURIComponent(url)}&__direct=true`,
    })
  } else {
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

  const regexRedirectMini = ['cmsk1979.(cn|com)\\/a\\/redirect\\/\\d*\\/navigateToMiniProgram', 'cmsk1979.(cn|com)\\/a\\/liteapp\\/\\d*\\/navigateToMiniProgram']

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
        // 跳转第三方小程序
        wx.navigateToMiniProgram({
          appId: appId,
          path: newPath || path || '',
          extraData: jsonParams,
          envVersion: env || 'release',
          fail: function (res) {
            console.log('跳转小程序失败！')
            console.log(res)
            if (res.errMsg != 'navigateToMiniProgram:fail cancel') {
              var collect = analysisUrl(url)
              var mallid = collect[0]
              var params = collect[1]
              var pageUrl = encodeURIComponent(url)
              wx.navigateTo({
                url: `/pages/redirect/redirect?mallId=${mallid}&${params}&pageUrl=${pageUrl}`,
              })
            }
            if (getCurrentPages()[getCurrentPages().length - 1].route == 'pages/index/index') {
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

const checkPlugins = function (url) {
  var common = require('../common.js')
  const regexRedirectMini = 'cmsk1979.(cn|com)\\/a\\/liteapp\\/\\d*\\/live'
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
const goHomePage = routeType => {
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

// 获取ticket
function getTicket () {
  var common = require('../common.js')
  return new Promise((resolve, reject) => {
    common.invokeAPI(
      `${getApp().globalData.domain}api/zssk/ticket/get`,
      { mallId: getApp().globalData.mallId },
      {
        successCallback: function (res) {
          if (res.m === 1) {
            return resolve(res.d.data)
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

module.exports = {
  init: init,
  findRouter,
  goRoutePage: goRoutePage,
  goHomePage: goHomePage,
  goAuthPage: goAuthPage,
  goAuthPageParamter: goAuthPageParamter,
  addParametsForLoginAndOpencard: addParametsForLoginAndOpencard,
}
