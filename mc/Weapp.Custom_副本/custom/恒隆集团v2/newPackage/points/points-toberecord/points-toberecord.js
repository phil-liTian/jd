const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var $mid = getApp().globalData.mallId
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight:  getApp().globalData.statusBarHeight + 44,
      obj: {},
      url: getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/hl/pointshop?t=1',
      status: 0,
      PageIndex: 0,
      arr: [],
      isShow: false
    },
    getList() {
      let that = this
      let data = {
        MallID: getApp().globalData.mallId,
        BeginDate: '',
        EndDate: '',
        OrderField: "PointDate",
        OrderType: "DESC",
        PageIndex: ++this.data.PageIndex,
        PageSize: 12,
        QueryScope: 0,
        Status: 100000001,
        UID: common.getCookie('_uid'),
      }
      wx.showLoading({
        title: '加载中',
      })
      common.invokeAPI(getApp().globalData.domain + 'api/custom/hl/GetTransactionHistory', data, {
        successCallback(res)   {
          wx.hideLoading()
          if(res.d){
           that.setData({
             arr: that.data.arr.concat(res.d.TransactionRecords),
             isShow: true,
           })
          }
        },
        errorCallback(err) {
          wx.hideLoading()
        }
      })
    },
    onReachBottom() {
      this.getList()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.getList()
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
