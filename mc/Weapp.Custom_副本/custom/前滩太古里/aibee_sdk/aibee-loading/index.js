const master = require('../utils/app/master.js')
var common = require("../utils/common.js");
var siteCommon = require("../utils/config/site.js");
Page(
  master.build({
    data: {},
    onLoad: function (options) {
      var  url="";
      debugger
      //切换商场：研发配置project_id,暂时不做；
      if (options.type) {
        switch (options.type) {
          case "2":
            //获取车牌号
            common.invokeAPI(getApp().globalData.domain + 'api/customv3/JNHQG/GetPlateNoByDecrypt', {
              MallID: getApp().globalData.mallId,
            }, {
              successCallback: function (res) {
                if(res?.d?.data){
                  url=`/aibee-vr/pages/mini-car-plate/index?car_num=`+res?.d?.data??"";//2:反向寻
                }else{
                  url=`/aibee-vr/pages/mini-car-plate/index`;//2:反向寻车
                }
                wx.redirectTo({url})
              }, errorCallback: function (res) {
                url=`/aibee-vr/pages/mini-car-plate/index`;//2:反向寻车
                wx.redirectTo({url})
              },tokenInvalid:function(){
                url=`/aibee-vr/pages/mini-car-plate/index`;//2:反向寻车
                wx.redirectTo({url})
              }
            })
            //获取车牌号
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