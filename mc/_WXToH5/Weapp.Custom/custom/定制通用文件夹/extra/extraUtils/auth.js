
import common from '../../utils/common'
export function autoAuth () {
  const {wxAppid: appId, authcode: authCode} = this.options
  const {mallId, appId: mpAppId, domain} = getApp().globalData
  common.getcode( (code) => {
    common.invokeAPI(
      `${domain}api/passport/wx/mp/login`,
      {
        mallId,
        mpAppId,
        mpAuthCode: code,
        authCode,
        appId,
      },
      {
        successCallback: (res) => {
          common.setUserCookie(res)
          const redirectUrl = this.data.redirectUrl
          if (!res.d.mobile) {
            wx.redirectTo({
              url: `/views/user/user/bindmobile/bindmobile?_type=identity?redirectUrl=${encodeURIComponent(redirectUrl)}`,
            })
            return
          }
          this.getMallCardForMember(res.d.userId, redirectUrl)
        },
        errorCallback: (res) =>{
          common.setUserCookie(res)
          if (res.m === 330) {
            common.showToast(res.e)
            setTimeout(function () {
              common.goHomePage('reLaunch')
            }, 2000)
          } else {
            // 小程序自动登录，失败->去获取公众号openid
            common.goRoutePage(this.getOpenUrl(), 'redirectTo', true)
          }
        },
      }
    )
  })
}
export function getOpenUrl () {
  const {authPageRoute, domain, mallId, homePageRoute} = getApp().globalData
  let urlnew = `${authPageRoute}?${this._formatParams()}`
  let getOpenIDUrl = `${domain}v/view/getopenid?mid=${mallId}&`
  getOpenIDUrl += `callbackUrl=${encodeURIComponent(urlnew)}`
  getOpenIDUrl += `&mng_homeUrl=${encodeURIComponent(homePageRoute)}`
  return getOpenIDUrl
}