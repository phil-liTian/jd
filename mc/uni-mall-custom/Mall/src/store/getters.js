const getters = {
  // headSiderBar
  mainClass: (state) => state.headSideBar.mainClass,
  bottomHeight: (state) => state.headSideBar.bottomHeight,
  disabledScrollPage: (state) => state.headSideBar.disabledScrollPage,
  isReachBottom: (state) => state.headSideBar.isReachBottom,
  setMallStatus: (state) => state.headSideBar.setMallStatus,
  scene: (state) => state.headSideBar.scene,
  mallInfoList: (state) => state.headSideBar.mallInfoList,
  isAutoBackIcon: (state) => state.headSideBar.isAutoBackIcon,
  payVipCardSwiper: (state) => state.headSideBar.payVipCardSwiper,
  payvipShareData: (state) => state.headSideBar.payvipShareData,
  // user
  uid: (state) => state.user.uid,
  uuid: (state) => state.user.uuid,
  token: (state) => state.user.token,
  miniOpenId: (state) => state.user.miniOpenId,
  lightUid: (state) => state.user.lightUid,
  signId: (state) => state.user.signId,
  wxOpenId: (state) => state.user.wxOpenId,
  mobile: (state) => state.user.mobile,
  // base
  mid: (state) => state.base.mid,
  appId: (state) => state.base.ext.appId,
  ext: (state) => state.base.ext,
  skin: (state) => state.base.skin,
  platform: (state) => state.base.platform,
  systemInfo: (state) => state.base.systemInfo,
  isInsideWallet: () => {
    // 是否在云闪付环境中
    let isInsideWallet = false
    // 非H5环境没有window、navigator对象，否则会报错
    // #ifdef H5
    isInsideWallet = window.isInsideWallet
    // #endif
    return isInsideWallet
  },
  isInsideWechat: () => {
    let isInsideWechat = false // 是否在微信环境中
    // #ifdef H5
    isInsideWechat = window.isInsideWechat
    // #endif
    return isInsideWechat
  },
  isInsideAlipay: () => {
    let isInsideAlipay = false // 是否在支付宝环境中
    // #ifdef H5
    isInsideAlipay = window.isInsideAlipay
    // #endif
    return isInsideAlipay
  },
  isWxMPH5: () => {
    // 是否微信小程序H5
    let flag = false
    // #ifdef H5
    flag = !!(navigator.userAgent.match(/MicroMessenger/i) && navigator.userAgent.match(/miniprogram/i)) || window.__wxjs_environment === 'miniprogram'
    // #endif
    return flag
  },
  isAliMPH5: () => {
    // 是否支付宝小程序H5
    // #ifdef H5
    if (window.my) {
      window.my.getEnv((res) => {
        return res.miniprogram
      })
    } else {
      return false
    }
    // #endif

    // #ifndef H5
    return false
    // #endif
  },
  isInsideMcApp_Android: () => {
    // 是否在猫酷APP android中
    let flag = false
    // #ifdef H5
    const params = new URL(window.location.href).searchParams
    const _type = params.get('_type')
    if (_type === '1' && window.MallcooJavaScriptInterface) {
      flag = true
    }
    // #endif
    return flag
  },
  isInsideMcApp_IOS: () => {
    // 是否在猫酷APP IOS中
    let flag = false
    // #ifdef H5
    const params = new URL(window.location.href).searchParams
    const _type = params.get('_type')
    if (_type === '2' && window.MallcooJavaScriptInterface) {
      flag = true
    }
    // #endif
    return flag
  },
  isInsideMcApp: () => {
    // 是否在猫酷APP
    let flag = false
    // #ifdef H5
    const params = new URL(window.location.href).searchParams
    const _type = params.get('_type')
    if ((_type === '1' || _type === '2') && window.MallcooJavaScriptInterface) {
      flag = true
    }
    // #endif
    return flag
  },
  isInsideWxwork: () => {
    let flag = false
    // #ifdef H5
    flag = new RegExp('wxwork', 'i').test(navigator.userAgent)
    // #endif
    return flag
  },
  pageSetting: (state) => state.base.pageSetting,
  domain: (state) => state.base.envConfig.domain,
  isvAppId: (state) => state.base.envConfig.isvAppId,
  componentAppid: (state) => state.base.envConfig.componentAppid,
  homePageUrl: (state) => state.base.homePageUrl,
  cancelToken: (state) => state.base.cancelToken,
  tuanDataSource: (state) => state.base.tuanDataSource,
  payDataSource: (state) => state.base.payDataSource,
  hasConfirmAgreement: (state) => state.base.hasConfirmAgreement,
  redirectPageUrl: (state) => state.base.redirectPageUrl,
  // userCard
  userInfo: (state) => state.userCard.userInfo,
  noticeInfo: (state) => state.userCard.noticeInfo,
  quanNum: (state) => state.userCard.quanNum,
  SeniorMember: (state) => state.userCard.SeniorMember,
  MemberPlusInfo: (state) => state.userCard.MemberPlusInfo,
  codeJson: (state) => state.userCard.codeJson,
  urlJson: (state) => state.userCard.urlJson,
  cardInterval: (state) => state.userCard.cardInterval,
  giftList: (state) => state.userCard.giftList,
  giftMemerberList: (state) => state.userCard.giftMemerberList,
  distributionData: (state) => state.userCard.distributionData,
  watchToken: (state) => state.userCard.watchToken,
}
export default getters
