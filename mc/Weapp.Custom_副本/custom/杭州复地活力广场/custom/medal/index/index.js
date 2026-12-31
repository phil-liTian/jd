const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
let custom_api = app.globalData.domain + 'api/custom/'

Page(
  master.build({
    data: {
      h: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      detail: {},
      id: 0,
    },
    onLoad(options) {
      this.setData({
        id: options.id ? options.id : 0,
      })
      this.getMedal()
    },
    getMedal: function() {
      var that = this
      let postData = {
        MallID: app.globalData.mallId,
        ID: this.data.id,
      }
      common.invokeAPI(custom_api + 'FYZHLS/GetMedalByID', postData, {
        successCallback(res) {
          if (res.d) {
            res.d.ImageUrl = common.formatImgUrl(res.d.ImageUrl, 160, 160, 1, 100, '_raw')
            that.setData({
              detail: res.d,
            })
          }
        },
        errorCallback(res) {
          common.showToast(res.e)
        },
      })
    },
  })
)
