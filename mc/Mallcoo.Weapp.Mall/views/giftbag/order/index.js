// views/integral/index/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    backgroundValue: 'rgba(255, 255, 255, 0)',
    APIDomain: getApp().globalData.domain + 'api/giftbag/', //api域名
    WebDomain: getApp().globalData.domain + 'a/giftbag/', //web域名
    pageIndex: 1,
    PageSize: 6,
    loading: false,
    loadText: "",
    over: false,
    orderList: [],
    isShowCancleComfirm: false,
    checkedOrderId: "",
    refundOrderId:'',
    isPayShow:false,
    isShowRefundPop:false, //退款弹框
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getOrderList(true)
    let that = this;
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight
        })
      },
    })
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent("#popPay");
   },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.setData({
      pageIndex: 1,
      PageSize: 6,
      loading: false,
      loadText: "",
      over: false,
      orderList: []
    })
    this.getOrderList(true);
  },
  
  getOrderList: function (first) {
    let _this = this;
    if (_this.data.loading) { //加载中
      return;
    }
    if (_this.data.over) { //加载完成
      return;
    }
    _this.setData({
      loading: true,
      loadText: '正在加载中...'
    })
    if (!first) {
      wx.showLoading({
        title: '加载中',
        mask: true
      })
    }
    let pageIndex = _this.data.pageIndex;
    let pageSize = _this.data.PageSize;
    let postData = {
      PageIndex: pageIndex,
      PageSize: pageSize,
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/giftbag/CouponPackage/GetOrderList', postData, {
      successCallback: function (res) {
        wx.hideLoading();
        if (res.d) {
          let resData = res.d;
          if (resData == null || resData.length == 0) {
            if (first) {
              _this.setData({
                loading: false,
                loadText: "暂无数据"
              })
            } else {
              _this.setData({
                loading: false,
                loadText: "以上为全部"
              })
            }
            _this.data.over = true;
          } else {
            for (var i in resData) {
              resData[i].Photo = common.formatImgUrl(resData[i].Photo, 120, 120, 1, 80, 'jpg');
              if(resData[i].PayOrderStatus ==4){
                resData[i].statusClass = 'hight-color'
              }else if(resData[i].PayOrderStatus ==3){
                resData[i].statusClass = 'f-blue'
              }else{
                resData[i].statusClass = ''
              }
            }
            if (first) {
              if (res.c > pageSize) {
                _this.setData({
                  orderList: resData,
                  loading: false,
                  loadText: "上拉加载"
                })
              } else {
                _this.setData({
                  orderList: resData,
                  loading: false,
                  loadText: "以上为全部"
                })
              }
            } else {
              let orderList = _this.data.orderList.concat(resData);
              _this.setData({
                orderList,
                loading: false,
                loadText: ""
              })
            }

          }
        }
      },
      errorCallback: function (res) {
        wx.hideLoading();
        _this.setData({
          loading: false,
          loadText: ""
        })
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    let pageIndex = this.data.pageIndex + 1;
    this.setData({
      pageIndex
    })
    this.getOrderList(false);
  },

  //显示取消订单弹框
  cancelOrderConfirm(e) {
    let checkedOrderId = e.currentTarget.dataset.id;
    this.setData({
      isShowCancleComfirm: true,
      checkedOrderId
    })
  },

  //取消订单
  cancelOrder(auto,id) {
    let _this = this;
    let postData = {
      ID: id?id:_this.data.checkedOrderId,
    };
    common.invokeAPI(getApp().globalData.domain + 'api/giftbag/CouponPackage/CancelOrder', postData, {
      successCallback: function (res) {
        if (res.m) {
          if (!auto) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: "取消成功",
            })
          }
        }
        setTimeout(() => {
          _this.setData({
            pageIndex: 1,
            PageSize: 6,
            loading: false,
            loadText: "",
            over: false,
            orderList: []
          })
          _this.getOrderList(true);
        }, 500)

      },
      errorCallback: function (res) {
        if (!auto) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }else{
          setTimeout(() => {
            _this.setData({
              pageIndex: 1,
              PageSize: 6,
              loading: false,
              loadText: "",
              over: false,
              orderList: []
            })
            _this.getOrderList(true);
          }, 500)
        }
      },
    })
  },
  //查看订单详情
  gotoOrderDetail: function (e) {
    let id = e.currentTarget.dataset.id;
    common.goRoutePage(this.data.WebDomain + getApp().globalData.mallId + '/giftbag/detail?id=' + id);
  },

  //查看券包
  gotolist: function () {
    var url = getApp().globalData.domain + "a/coupon/" + getApp().globalData.mallId + "/MyCoupon/index";
    common.goRoutePage(url);
  },

  //确认取消订单
  hideDiscountMcConModel() {
    this.cancelOrder();
  },

  //支付倒计时结束
  handleCountDownEnd(e) {
    let checkedOrderId = e.currentTarget.dataset.id;
    this.cancelOrder(true,checkedOrderId);
  },

  //去支付
  gotoPay:function(e){
     let PayOrderID = e.currentTarget.dataset.id;
      this.setData({
            isPayShow: true,
          })
     this.popPay.accquireOrderInfo(PayOrderID);
  },
  //关闭支付弹框
  closepay:function(){
    this.setData({
         isPayShow: false,
    })
  },

  //申请退款弹框
  applyRefund(e){
    let refundOrderId = e.currentTarget.dataset.id;
    this.setData({
      isShowRefundPop:true,
      refundOrderId,
    })
  },

  //确定退款
  refundConfirm(){
    let postData = {
      ID: this.data.refundOrderId,
      Mallid: getApp().globalData.mallId,
    };
    common.invokeAPI(getApp().globalData.domain + 'api/giftbag/CouponPackage/RefundOrder', postData, {
      successCallback: function (res) {
        if (res.m) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: "退款成功",
          })
        }
        this.getOrderList(false);
      },
      errorCallback: function (res) {
        common.showToast(res.e);
      },
    })
  },
}))