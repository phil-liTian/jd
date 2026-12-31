const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
    },
    onLoad: function(options) {
      this.getFYHRightsConfig()
    },
    onShow: function() {},
    ///获取FYH首页配置
    getFYHRightsConfig: function() {
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'BFC_FYHRights_Resource',
      }
      common.invokeAPI(
        getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig',
        postData,
        {
          isShowLoading: true,
          successCallback: function(res) {
            let configValue = JSON.parse(res.d.ConfigValue)
            _this.setData({
              fyhRightsConfigData: configValue || null,
            })
            console.log(_this.data.fyhRightsConfigData)
          },
          errorCallback: function(res) {
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },
  })
)
