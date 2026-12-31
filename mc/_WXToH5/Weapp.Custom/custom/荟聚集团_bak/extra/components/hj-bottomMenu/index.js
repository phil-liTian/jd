const common = require('../../../utils/common.js')
const app = getApp()

Component({
  /**
   * 组件的属性列表
   */
  properties: {

  },

  /**
   * 组件的初始数据
   */
  data: {
    list: []
  },

  attached () {
    this.getMallExtentionConfig()
  },

  /**
   * 组件的方法列表
   */
  methods: {
    // 获取配置数据
    getMallExtentionConfig () {
      const postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'HJ_Bottom_Menu',
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: (res) => {

          if (res.d && res.d.ConfigValue) {
            let list = JSON.parse(res.d.ConfigValue)
            console.log('list',list)

            list.forEach(item => {
              item.Url = item.Url.replace(/{{mallid}}/, app.globalData.mallId)
            })
            this.setData({
              list
            })
          }
        },
        // errorCallback: (err) => {}
      })
    },

    gotoPage: function(e) {
      const url = e.currentTarget.dataset.url
      const pages = getCurrentPages()
      const currentPage = pages[pages.length-1]
      if (currentPage.pageUrl != url) {
        common.goRoutePage(url, "redirectTo", false, true)
      }
    }
  }
})