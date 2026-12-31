//支持集团版本在切换商场的时候，主动获取微信的openid
var syncWxOpenId = function (cb, url) {
  const common = require('../common.js')
  const app_gd = getApp().globalData
  const currentUrl = url || this.pageUrl || app_gd.homePageUrl //当前页面地址
  /** 判断当前url与cookie中的mid是否匹配，如果不匹配则清除当前所有cookie end */
  const callbackUrl = `${app_gd.authPageRoute}?redirectUrl=${encodeURIComponent(currentUrl)}`
  const wxMNPOpenID = common.getCookie('_mnp_openid')
  let getOpenIDUrl = `${getApp().globalData.domain}v/view/getopenid?mid=${getApp().globalData.mallId}&`
  getOpenIDUrl += `callbackUrl=${encodeURIComponent(callbackUrl)}`
  getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(app_gd.goRoutePage)}` //"/views/home/index/index"
  if (app_gd.isGroup && common.isLogin()) {
    common.invokeAPI(`${app_gd.domain}api/passport/wx/mp/getSnsInfo`, { MallId: app_gd.mallId, mpAppId: app_gd.appId, mpOpenId: wxMNPOpenID }, {
      successCallback: function (res) {
        if (!res.d.authorized) {
          common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
          return
        }
        typeof cb === 'function' && cb()
      },
      errorCallback: function () {
        common.goRoutePage(getOpenIDUrl, 'redirectTo', true)
      },
    })
  } else {
    typeof cb === 'function' && cb()
  }
}

/*
 * 此方法可以主动调用，但是注意使用page对象调用 page.call(switchMall)
 */
var switchMall = function (cb, url, noClearForm = true) {
  if(!noClearForm) {
    getApp().globalData._switchMallFrom = null
  }

  return syncWxOpenId.call(this, cb, url)

}

module.exports = {
  switchMall: switchMall,
}