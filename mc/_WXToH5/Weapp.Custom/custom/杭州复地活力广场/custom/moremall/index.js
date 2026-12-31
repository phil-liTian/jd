const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()
let custom_api = app.globalData.domain + 'api/custom/'

Page(
  master.build({
    data: {
      h: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      mallData: [],
      mallName: '',
    },
    onLoad() {
      this.getMallList()
      this.getMallName()
    },
    //获取MallList
    getMallList: function() {
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'FXDC_Home_MallList',
      }
      common.invokeAPI(this.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback(res) {
          if (res.d) {
            var ConfigValue = res.d.ConfigValue
            if (ConfigValue != null) {
              var citys = JSON.parse(ConfigValue)
              that.setData({ mallData: citys })
            }
          }
        },
        errorCallback(err) {},
      })
    },
    //获取MallName
    getMallName: function() {
      var that = this
      let postData = {
        ID: app.globalData.mallId,
      }
      common.invokeAPI(this.domain + 'api/home/Mall/Get', postData, {
        successCallback(res) {
          if (res.d) {
            that.setData({ mallName: res.d.Name })
          }
        },
        errorCallback(err) {},
      })
    },
    changeMall: function(e) {
      let redirectUrl = e.currentTarget.dataset.url
      let mallid = redirectUrl.replace(/[^0-9]/gi, '')
      let seg = new RegExp('([^' + mallid + ']+)$', '')
      let url = redirectUrl.replace(seg, '')
      if (common.isNullOrEmpty(url)) {
        url = redirectUrl;
      }
      getApp().setMallId(mallid)
      //common.switchMall()
      common.setCookie('selectMallId', mallid)
      common.goRoutePage(url, 'reLaunch') //清掉之前的页面
    },
  })
)
