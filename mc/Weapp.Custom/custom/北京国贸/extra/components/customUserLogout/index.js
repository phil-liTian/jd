const siteCommon = require('../../../utils/config/site.js')
const api = require('../../../utils/config/api.js')
import commonBehavior from '../commonBehavior'
import common from '../../../utils/common'
import { getPageUrl} from '../../extraUtils/extraUtils'
Component({
  behaviors: [commonBehavior],
  properties: {
    isLogin: {
      type: Boolean,
    },
  },
  observers: {

  },
  data: {
    ...getPageUrl([
      {
        pre: 'user',
        next: 'center',
        name: 'center',
      }]),
  },
  methods: {

    logout () {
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
            common.removeCookie(siteCommon.Cookie_WxOpenIDName) // 清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            // common.removeCookie(siteCommon.Cookie_MiniProgramOpenIDName);
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', this.data.centerUrl)
            common.goRoutePage(this.data.centerUrl, 'redirectTo')
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
          common.showToast(res.e)
        },
      })
    },
  },
})
