// views/tuan/refund/index.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    recordInfo: {},//订单数据
    refundPrice: '',//总价
    buyerMsg: '',
    amountRatios: 1,
  },
  getAmountRatios() {
    let that = this;
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/customv3/YiDiGang/getUserGreenValue', postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          that.setData({
            amountRatios: res.d.data.amountRatios,
          })
        }
        that.getdata()
      },
      errorCallback: function (res) {
        that.getdata()
      }
    })
  },
  //获取数据
  getdata: function () {
    let _this = this;
    var postData = {
      mid: getApp().globalData.mallId,
      id: _this.options.id,
      m: common.getUid()
    };
    common.invokeAPI(api.ApiRootUrl_Gift + "giftmanager/GiftOrderDetail", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          //if (res.d && res.d.PayOrderCreated)
          //self.data._refundIndex = '/Refund/ApplyDetail';//退款申请详情页，仅限支付中心退款单使用
          var recordInfo = res.d
          if (!common.isNullOrEmpty(recordInfo.Thumbnail))
            recordInfo.Thumbnail = common.formatImgUrl(recordInfo.Thumbnail, 160, 160)
          else
            recordInfo.Photo = common.formatImgUrl(recordInfo.Photo, 160, 160, 1)
          let refundPrice = ''
          if (recordInfo.GiftPayType == 0 || recordInfo.RealFee > 0) {
            refundPrice = recordInfo.RealFee + getApp().globalData.jifen
          }
          if (recordInfo.GiftPayType == 1) {
            refundPrice += recordInfo.RealFee > 0 ? ' + ' : ''
            refundPrice += _this.data.amountRatios * (recordInfo.AllMoney * 1000) / 1000 + "绿意值"
          }
          if (recordInfo.DiscountMoney > 0) {
            refundPrice = recordInfo.RealFee + getApp().globalData.jifen
            refundPrice += recordInfo.PayMoney ? ' + ' + _this.data.amountRatios * (recordInfo.PayMoney * 1000) / 1000 + "绿意值" : ''
          }

          _this.setData({
            recordInfo,
            refundPrice
          })
        }
      }
    })
  },
  //输入框内容获取
  textarea: function (e) {
    let self = this;
    var msg = e.detail.value;
    self.setData({
      buyerMsg: msg
    });

  },
  poparch: common.throttle(function () {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      OrderId: self.data.recordInfo.ID,
      Count: self.data.recordInfo.RealCount,
      Reason: self.data.buyerMsg,
      DataSource: 11
    }
    wx.showLoading({
      title: '加载中',
      mask: true
    })
    common.invokeAPI(api.ApiRootUrl_Gift + 'GiftManager/RefundOrder', postData, {
      successCallback: function (res) {
        wx.hideLoading()
        common.goRoutePage(getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/ydg/gift/refund/detail?id=' + res.d.ID)////跳转退款详情页
      },
      errorCallback: function (res) {
        common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e)
        wx.hideLoading()
      },
    })

  }),
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      jifen: getApp().globalData.jifen
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getAmountRatios()
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    //this.getdata();
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

}))