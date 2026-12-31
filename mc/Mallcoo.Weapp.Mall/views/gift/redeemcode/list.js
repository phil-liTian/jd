const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')
Page(
  master.build({
    data: {
      loadmsg: '',
      over: false,
      loading: false,
      isNoData: false,
      pi: 1,
      ps: 10,
      list: [],
    },

    onReady: function() {},
    onShow: function() {},
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    onShow: function() {},
    onHide: function() {},
    onLoad: function(options) {
        this.getRecords()
    },
    getRecords: function() {
      let over = this.data.over
      if (over) {
        return
      }
      this.setData({ loading: true })
      let self = this
      let loadmsg = this.data.loadmsg
      let pi = this.data.pi
      let ps = this.data.ps
      wx.showLoading({
        title: '',
      })
      common.invokeAPI(
        api.ApiRootUrl_Gift + 'RedeemCode/GetRedeemRecords',
        {
          mid: getApp().globalData.mallId,
          oid: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName) || '',
          pi: pi,
          ps: ps,
        },
        {
          successCallback: function(res) {
            wx.hideLoading()
            let result = res.d
            if (result.length < ps) {
              if (result.length == 0 && pi == 1) {
                self.setData({
                  isNoData: true,
                })
                return
              }
              over = true
              loadmsg = '以上为全部'
              self.setData({
                over: over,
                loadmsg: loadmsg,
                isNoData: false,
              })
            }
            pi++
            result.forEach(element => {
                element.CreateTime = common.dateFormat(element.CreateTime, 'yyyy.MM.dd HH:mm:ss')
            });
            self.setData({
              pi: pi,
              list: result,
              loading: false,
            })
          },
          errorCallback: function(res) {
            wx.hideLoading()
            common.showToast(res.e)
          },
        }
      )
    },
    loadMore: function() {
      if (!this.data.loading) {
        this.getRecords()
      }
    },
    onShareAppMessage: function() {},
  })
)
