// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    backgroundValue: 'rgba(244, 244, 244, 1)',
    APIDomain: getApp().globalData.domain + 'api/giftbag/', //api域名
    WebDomain: getApp().globalData.domain + 'a/giftbag/', //web域名
    orderData:{},
    customQuanData: "", //券组件数据
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    // const oid = options.oid

    this.getOrderDetail();
  },

  //处理券组件数据
	handleQuanData:function(BussinessID) {
    let _this = this;
    let BusinessIDList = [];
    BusinessIDList.push(BussinessID);
		this.setData({
      customQuanData: {
        BusinessIDList,
        showCustomCode: true,
        pageRef: _this,
        pageUrl: _this.pageUrl,
        maxDisplay: 10,
      }
		})
	},

  //查看券包
  gotolist:function(){
    var url = getApp().globalData.domain + "a/coupon/" + getApp().globalData.mallId + "/MyCoupon/index";
    common.goRoutePage(url);
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {},

  //展示订单详情
  getOrderDetail:function(){
    let _this = this;
    let postData = {
      ID: _this.options.id,
      Mallid: getApp().globalData.mallId,
    };
    common.invokeAPI(getApp().globalData.domain + 'api/giftbag/CouponPackage/OrderDetail', postData, {
      successCallback: function (res) {
        if (res.d) {
          let orderData = res.d
          orderData.PayOrderID = res.d.PayOrderID
          orderData.paydetailUrl= getApp().globalData.domain + 'a/pay/' + getApp().globalData.mallId + "/Pay/PayOrder?id=" + orderData.PayOrderID;
          _this.setData({
            orderData: res.d
          })
          let BussinessID = res.d.BussinessID
          _this.handleQuanData(BussinessID);
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  }
  
}))