const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common')
const api = require('../../../utils/config/api')
const siteCommon = require('../../../utils/config/site')

Page(master.build({
  data: {
    ...(function () {
      const {domain, mallId} = getApp().globalData
      return {
        authSettingManageUrl: `${domain}a/custom/${mallId}/HL/authSettingManageUrl`,
      }
    }()),
    isdialogShow: false, // 删除弹框显示隐藏
  },
  deletap () {
    this.setData({
      isdialogShow: true,
      isShowSecond: true,
      second: 10,
    })
    this.data.setTimeInterval = setInterval( () => {
      this.countDown()
    }, 1000)

  },

  countDown () {
    let {second} = this.data
    if (second > 0) {
      second--
      this.setData({
        second: second,
      })
    } else {
      this.setData({
        isShowSecond: false,
      })
      clearInterval(this.data.setTimeInterval)
    }
  },
  confirmcancel: function () {
    this.setData({
      isdialogShow: false,
    })
    clearInterval(this.data.setTimeInterval)
  },

  confirmdele () {
    let isShowSecond = this.data.isShowSecond
    const {domain, mallId, appId} = getApp().globalData
    if (!isShowSecond) {
      const requestData = {
        UserID: common.getUid(),
        OpenID: appId,
        MiniOpenID: common.getWxOpenId(),
        MallID: mallId,
      }
      common.invokeAPI(`${api.ApiRootUrl_LiteApp}User/WxMinLoginOff`, requestData, {
        successCallback: (res) => {
          if (res.m === 1) {
            common.removeCookie(siteCommon.Cookie_TokenName)
            common.removeCookie(siteCommon.Cookie_UidName)
            common.removeCookie(siteCommon.Cookie_WxOpenIDName)// 清除所有的wxopenid
            common.removeCookie(siteCommon.Cookie_Mobile)
            common.removeCookie(siteCommon.Cookie_MiniProgramUnionIDName)
            common.setCookie(siteCommon.Cookie_User_Checkin_Group, '0')
            common.goRoutePage(`${domain}a/user/${mallId}/center`, 'reLaunch')
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e)
        },
      })
    }
  },
}))
