const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

Page(
  master.build({
    data: {
      dataList: [],
      title: '荟聚服务',
      mallId: getApp().globalData.mallId,
    },

    onLoad: function() {
      this.getMallExtentionConfig()
    },

    onReachBottom: function() {},

    // 获取配置的内容管理分类pid
    getMallExtentionConfig() {
      const postData = {
        MallID: app.globalData.mallId,
        ConfigKey: 'HJ_Service_Cid',
      }
      common.invokeAPI(app.globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: res => {
          if (res.d && res.d.ConfigValue) {
            this.getCustomHJData(res.d.ConfigValue)
          } else {
            wx.showToast({
              title: '访问异常,请重试',
              icon: 'none',
              duration: 2000,
            })
          }
        },
        errorCallback: err => {
          wx.showToast({
            title: typeof err.e === 'undefined' ? '访问异常,请重试' : err.e,
            icon: 'none',
            duration: 2000,
          })
        },
      })
    },

    // 获取荟聚定制数据
    getCustomHJData(cid) {
      wx.showLoading({
        title: '数据加载中',
      })
      common.invokeAPI(
        app.globalData.domain + 'api/content/article/GetList',
        {
          mallid: app.globalData.mallId,
          cid: cid,
          pi: 1,
          ps: 100,
          showart: 1,
        },
        {
          successCallback: res => {
            let dataList = res.d.l
            dataList.forEach(item => {
              item.photo = common.formatImgUrl(item.p, 336, 230, 1)
            })
            this.setData({
              dataList,
            })
            wx.hideLoading()
          },
          errorCallback: err => {
            wx.hideLoading()
            wx.showToast({
              title: typeof err.e === 'undefined' ? '访问异常,请重试' : err.e,
              icon: 'none',
              duration: 2000,
            })
          },
        },
      )
    },
  }),
)
