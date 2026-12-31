const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    data: {},
    onLoad() {
      if (!common.isLogin()) {
        this.goBack()
      }
    },
    goBack() {
      if (getCurrentPages().length === 1) {
        //说明当前是第一页
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
    logout() {
      let self = this
      var requestData = {
        UserID: common.getUid(),
        OpenID: common.getWxOpenId() || '',
        MiniOpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_LiteApp + 'User/WxMinLoginOut', requestData, {
        successCallback: function(res) {
          if (res.m == 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName) //清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);

            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            requirePlugin('JMPlugin').logout()
            setTimeout(() => {
              self.goBack()
            }, 200)
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
          common.showToast(res.e)
        },
      })
    },
  }),
)
