const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var siteCommon = require('../../../utils/config/site.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      text: '',
    },
    getList() {
      let postData = {
        MallID: getApp().globalData.mallId
      }
      let that = this
      common.invokeAPI(getApp().globalData.domain + 'api/user/mallcardsetting/GetForOpenCard', postData, {
        successCallback: function(res) {
          if(res.d){
            var text = res.d.UserAgreementContent
            that.setData({
              text: text
            })
          }
        },
        errorCallback: function(err) {
          common.showToast(err.e)
        },
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.getList()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},
  })
)
