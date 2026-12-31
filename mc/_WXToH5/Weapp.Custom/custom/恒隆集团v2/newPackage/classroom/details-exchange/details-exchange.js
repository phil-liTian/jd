const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const obj = require('../../../extra/utils.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      obj: {},
      isShow: false
    },
    getList() {
      
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      // this.getList()
      var data = JSON.parse(getApp().globalData.rewardDetails)
      data.unitPrice = obj.toThousands(data.DeductedPoints/data.Quantity)
      this.setData({
        obj: data
      })
    },
    // 展示出弹窗
    showPop(e) {
      let isShow = false
      if(e.currentTarget.dataset.status == 1){
        isShow = true
      }
      this.setData({
        isShow: isShow
      })
    },
    //取消兑换
    catchExchange() {
      this.setData({
        isShow: false
      })
      let that = this
      let postData = {
        MallId: getApp().globalData.mallId,
        RedempCode: this.data.obj.RedempCode
      }
      wx.showLoading({
        title: '取消中',
      })
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetVoidRedemption', postData, {
        successCallback(res)   {
          wx.hideLoading()
          if(res.d){
            wx.showToast({
              title: res.d.ReturnMessage,
              icon: 'none',
              duration: 1000
            })
            getApp().globalData.catchObj = JSON.stringify(res.d)
            let urlCatch = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/HL/PointRewardOrderCancel'
            common.goRoutePage(urlCatch)
          }
        },
        errorCallback(err) {
          wx.hideLoading()
          wx.showToast({
            title: err.e,
            icon: 'none',
            duration: 1000
          })
        }
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      
    },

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
