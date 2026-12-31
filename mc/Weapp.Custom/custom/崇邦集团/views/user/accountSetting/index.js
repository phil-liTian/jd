import master from '../../../utils/app/master'
import common from '../../../utils/common'
import siteCommon from '../../../utils/config/site'
import api from '../../../utils/config/api'
import {getPageUrl, goBack} from '../../../extra/extraUtils/extraUtils'
import {getUserAndMallCard2} from '../../../extra/apis/common'

Page(master.build({
  data: {
    ...(function () {
      const {jifen} = getApp().globalData
      return {
        jifen,
      }
    }()),
    ...getPageUrl([{
      pre: 'user',
      next: 'center',
      name: 'center',
    }]),
    isShowDeregisterConfirm: false,

    list: [{
      icon: 'https://i1.mallcoo.cn/sp_mall/75qc4cc2-cb60-4299-90a1-748e857f4ea1.png',
      name: '退出登录',
      handler: 'logout',
    },{
      icon: 'https://i1.mallcoo.cn/sp_mall/78q84702-854f-4320-9c1f-8df5023973ce.png',
      name: '注销账号',
      handler: 'deregister',
    }],
  },
  handlerTrigger ({currentTarget:{dataset: {handler}}}){
    this[handler]?.()
  },
  autologinCallback () {
    if(common.isLogin()) {
      getUserAndMallCard2().then(res => {
        if(res.d){
          this.setData({
            userInfo: res.d,
          })
        }
      })
    }
  },
  closeConfirm () {
    this.setData({
      isShowLogoutConfirm: false,
      isShowDeregisterConfirm: false,
    })
  },
  logout () {
    if(!common.isLogin()) {
      goBack(this.data.centerUrl)
      return
    }
    this.setData({
      isShowLogoutConfirm: true,
    })
  },
  confirmLogout () {
    var requestData = {
      UserID: common.getUid(),
      OpenID: common.getWxOpenId() || '',
      MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOut`, requestData, {
      successCallback:  (res) => {
        if (res.m === 1) {
          common.removeCookie(siteCommon.Cookie_TokenName)
          common.removeCookie(siteCommon.Cookie_UidName)
          common.removeCookie(siteCommon.Cookie_WxOpenIDName)
          common.removeCookie(siteCommon.Cookie_Mobile)
          common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
          common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
          common.goRoutePage(this.data.centerUrl, 'redirectTo')
        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
        common.showToast(res.e)
      },
    })
  },
  deregister () {
    if(!common.isLogin()) {
      goBack(this.data.centerUrl)
      return
    }
    this.setData({
      isShowDeregisterConfirm: true,
    })
  },
  confirmDeregister () {
    const {appId,mallId,domain} = getApp().globalData
    var requestData = {
      UserID: common.getUid(),
      OpenID: appId,
      MiniOpenID: common.getWxOpenId(),
      MallID: mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOff`, requestData, {
      successCallback:  (res) => {
        if (res.m === 1) {
          common.removeCookie(siteCommon.Cookie_TokenName)
          common.removeCookie(siteCommon.Cookie_UidName)
          common.removeCookie(siteCommon.Cookie_WxOpenIDName) // 清除所有的wxopenid
          common.removeCookie(siteCommon.Cookie_Mobile)
          common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
          // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);
          common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
          common.goRoutePage(`${domain}a/user/${mallId}/center`, 'reLaunch')
        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
        common.showToast(res.e)
      },
    })
  },
}))
