const master = require('../utils/app/master.js')
var common = require("../utils/common.js");
var siteCommon = require("../utils/config/site.js");
Page(
  master.build({
    data: {},
    onLoad: function (options) {
      var url = "";
      if (options.type) {
        switch (options.type) {
          case "2":
            url = `/aibee-vr/pages/mini-car-plate/index`;//2:反向寻车
            wx.redirectTo({ url })
            break;
          default:
            if (options.third_id) {
              url = `/aibee-vr/pages/map/index?third_id=${options.third_id}&member_id=${common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)}`;
              wx.redirectTo({ url })
            } else {
              url = `/aibee-vr/pages/guide/subview?member_id=${common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)}`;
              wx.redirectTo({ url })
            }
            break;
        }
      }
      let {
        third_id = '', // 第三方ID
      } = options;
      if (!third_id) {
        //进入地图首页
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/THGC/Guide`, "redirectTo")
        return
      } else {
        // 说明是直接从选择店铺select-shop页面进入
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/THGC/shopMap?third_id=${third_id}`, "redirectTo")
        return
      }
    },
  }),
)