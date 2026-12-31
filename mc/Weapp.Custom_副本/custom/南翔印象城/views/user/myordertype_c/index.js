const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderData: [],
    },
    //获取会员订单
    getMyGiftOrder: function() {
      let self = this
      var postData = {
        mid: app.globalData.mallId,
        m: common.getUid(),
        pi: 1,
        ps: 10000,
      }
      common.invokeAPI(self.domain + 'api/gift/giftmanager/GetGiftOrderList', postData, {
        successCallback: function(res) {
          var gurl = self.domain + 'a/gift/' + app.globalData.mallId + '/record'
          self.setData({
            'orderData[1]': { url: gurl, name: '礼品', num: res.c },
          })
        },
        errorCallback: function(err) {},
      })
    },
    getMyActivityOrder: function() {
      let self = this
      var postData = {
        MallID: app.globalData.mallId,
        PageIndex: 1,
        PageSize: 10000,
        SearchType: 0,
      }
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Activity/GetSignList', postData, {
        successCallback: function(res) {
          let data = res.d
          if (data != null) {
            var gurl = self.domain + 'a/hui/' + app.globalData.mallId + '/activity/SignUpRecord'
            self.setData({
              'orderData[0]': { url: gurl, name: '活动', num: data.length },
            })
          }
        },
        errorCallback: function(err) {},
      })
    },

    getMyTuanOrder: function() {
      let self = this
      var postData = {
        Count: 5,
        CutId: '',
        MallId: app.globalData.mallId,
        OrderStatus: '',
      }
      common.invokeAPI(getApp().globalData.ApiRootUrl_Tuan + 'Order/ListById2', postData, {
        successCallback: function(res) {
          let data = res.d
          if (data != null) {
            var gurl = self.domain + 'a/tuan/' + app.globalData.mallId + '/order/index'
            self.setData({
              'orderData[2]': { url: gurl, name: '秒杀', num: data.Orders.length },
            })
          }
        },
        errorCallback: function(err) {},
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      this.setData({
        orderData: [
          {
            url: getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/SignUpRecord',
            name: '活动',
            num: '0',
          },
          {
            url: getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/record',
            name: '礼品',
            num: '0',
          },
          {
            url: getApp().globalData.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/index',
            name: '秒杀',
            num: '0',
          },
          {
            url: getApp().globalData.domain + 'a/shopping/' + getApp().globalData.mallId + '/order/list',
            name: '商城订单(MEGA福卡)',
            num: '0',
          },
        ],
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
      var that = this
      // that.getMyGiftOrder()
      // that.getMyActivityOrder()
      // that.getMyTuanOrder()
    },
  })
)
