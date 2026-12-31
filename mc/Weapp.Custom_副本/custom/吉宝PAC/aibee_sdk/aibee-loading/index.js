const master = require('../utils/app/master.js')
var common = require("../utils/common.js");
var siteCommon = require("../utils/config/site.js");
Page(
  master.build({
    data: {},
    onLoad: function (options) {
      var  url="";
      if (options.type) {
        switch (options.type) {
          case "2":
            url=`/aibee-vr/pages/mini-car-plate/index`;//2:反向寻车
            wx.redirectTo({url})
            break;
          default:
            if(options.third_id){
              url=`/aibee-vr/pages/map/index?third_id=${options.third_id}&member_id=${common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)}`;
              wx.redirectTo({url})
            }else{
              url=`/aibee-vr/pages/guide/subview?member_id=${common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName)}`;
              wx.redirectTo({url})
            }
            break;
        }
      }
    },
  }),
)