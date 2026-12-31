var common = require("../../utils/common.js");
var siteCommon = require('../../utils/config/site.js');
const app = getApp();
let token = common.getAuthToken();
module.exports = {
  //下面的对象最终会覆盖到上面目录中所有的页面js中
  layoutConfig: {
    data: {
      wxopenid: common.getWxOpenId(),
      openid: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || "",
      mDomain: getApp().globalData.domain + "a/parking",
      apiDomain: getApp().globalData.domain + "api/park",
      minHeight: getApp().globalData.windowHeight || '',
      isIphoneX: getApp().globalData.isIphoneX || false,
      IsLogin: !(token == undefined || token == null || String.prototype.trim.call(token) === ""),
      siteDomain_invoiceCenter: getApp().globalData.domain + 'a/invoicecenter',
      park_content_api_url: getApp().globalData.domain + "api/content",
      siteDomain_pay_url: getApp().globalData.domain + "a/pay",
      siteDaomain_map_url: getApp().globalData.domain + "a/map/",
      pidD: -1,//车场默认-1
      topPx: (getApp().globalData.statusBarHeight + 44),
      dProvice: "京",
      stprefix: "wsk_park/",//埋点前缀
      _st_data: {
        _cp: "",
        _signid: 0,
        _tit: ""
      },//埋点数据
      mFwsName: "MCOpendID",//服务商相关配置数据
      mFwsExp: 90,
      mFWS: "/Oauth/FWSIdentity?formurl=",
      weixinPathDefault: '/pages/route/index',
      wxUnAuthDefault: '/pages/index/index',
      env: true,//true的时候进行授权服务商
      wx_park_appid: "wxbcad394b3d99dac9",//微信车主平台appid
    },
    invoke: function () {

    }, //阻止滚动的空函数
    preventTouchMove() { },
    gotoBack(e) {
      wx.navigateBack({
        delta: 1
      })
      return;
    },
    gotoLogin(e) {
      const app = getApp();
      let urlFirst = this.pageUrl || (`${getApp().globalData.domain}a/parking/${getApp().globalData.mallId}`), hash = urlFirst.split('#')[1], url = urlFirst.split('#')[0], suffix = `_ops_id=5&_ops_data=${encodeURIComponent(e.currentTarget.dataset._ops_data || '')}`, gotourl = (!common.isNullOrEmpty(url.match(/\?.*/)) ? `${url}&${suffix}` : `${url}?${suffix}`);
      gotourl = hash ? `${gotourl}#${hash}` : gotourl;
      console.log('gotourl', gotourl);
      common.goAuthPage(gotourl);
      return;
    }
  }
};