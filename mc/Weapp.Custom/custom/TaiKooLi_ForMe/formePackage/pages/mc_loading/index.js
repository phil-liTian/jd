const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const siteCommon = require('../../../utils/config/site.js')
const app = getApp()

Page(
  master.build({
    data: {},
    //
    onLoad: function(options) {
      const scene = options.scene ? decodeURIComponent(options.scene) : ''
      var fromLink=options.fromlink
      var id=options.id
      if (scene) {
        fromLink=this.getQueryString(scene, "fromlink")
        id=this.getQueryString(scene, "id")
      }
      this.getLink(fromLink, id)
    },
    getQueryString:function (val, name) {
      if (!val) {
        return null;
      }
      name = name || "";
      name = name.toLowerCase();
      var array = val.split("&");
      for (var i = 0; i < array.length; i++) {
        var temp = array[i].split("=");
        if (temp[0].toLowerCase() === name) {
          return temp.length > 1 ? temp[1] : null;
        }
      }
      return null;
    },
    //显示
    onShow: function() {},
    //获取用户信息
    getLink: function(fromlink, id) {
      let _this = this
      var postData = {
        MallId: getApp().globalData.mallId,
        Fromlink: fromlink,
      }
      if (id != null) {
        postData.Id = id
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/TaiKooli/GetPolyLink', postData, {
        successCallback: function(res) {
          if (res && res.d) {
            wx.redirectTo({
              url: `/${res.d}`,
            })
          }
        },
        errorCallback: function(res) {
          common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
        },
      })
    },
  }),
)
