const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const siteCommon = require('../../utils/config/site.js')
const api = require('../../utils/config/api.js');

Page(
  master.build({
    data: {
      windowHeight:  getApp().globalData.windowHeight -  getApp().globalData.statusBarHeight - 44,
      configKey: ''
    },
    //
    onLoad: function (options) {

    },
    //显示
    onShow: function () {
      this.checkBindInNum()
    },
    //验证是否绑定身份证
    checkBindInNum: function () {
      let _this = this
      var postData = { MallID: getApp().globalData.mallId }
      var invitedUID = common.getCookie(siteCommon.Cookie_InviterID) || "";
      common.invokeAPI(api.ApiRootUrl_Custom + 'WS/WSSelfServiceGetMemInfo',
        postData,
        {
          successCallback: function (res) {
            var data = res.d
            if (data.IsBind) {
              common.goRoutePage(getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/WS/ChangeCard", "redirectTo");
            } else {
              common.goRoutePage(getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/WS/ChangeCard?_inviteuid=" + invitedUID, "redirectTo");
            }
          },
          errorCallback: function (res) {
            common.goRoutePage(getApp().globalData.domain + "a/custom/" + getApp().globalData.mallId + "/WS/ChangeCard?_inviteuid=" + invitedUID, "redirectTo");
          },
        }
      )
    },
  }
  ))
