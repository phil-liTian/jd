const master = require("../../utils/app/master.js");

Page(master.build({
  onLoad: function(options) {
        var url = this.matchUrl(decodeURIComponent(options.openUrl));
        wx.navigateTo({
          url:`plugin-private://${url}` ,
        })
  },
  onShow: function() {
  },
  matchUrl: function (url) {
    var common = require('../../utils/common.js')
    var siteCommon = require('../../utils/config/site.js');
    var dicData = {
      '{mid}': getApp().globalData.mallId||0,
      '{token}': encodeURIComponent(common.getCookie(siteCommon.Cookie_TokenName)),
      '{mobile}': common.getCookie(siteCommon.Cookie_Mobile)||"",
      '{uid}': common.getUid()||"",
    }
    function matchUrl(val) {
      return url.replace(/\{[^{^}]*\}/g, function (index) {
        return dicData[index]
      })
    }
  
    return matchUrl(url);
  }
}));