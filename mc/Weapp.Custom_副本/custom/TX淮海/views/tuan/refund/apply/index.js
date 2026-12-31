// views/tuan/refund/index.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    hiddenmodalput: true,
    //可以通过hidden是否掩藏弹出框的属性，来指定那个弹出框 
    //_refundIndex :'/Refund/ApplyDetail',//退款详情页面
    _tid: 0,//团购id
    maxLimit: 99,
    orderData: {},//订单数据
    allPrice: '',//总价
    canrefundCount: '',//可退款数量
    buyerMsg: '',

  },
  //获取数据
  getdata: function () {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      OrderId: self.data._tid
    };
    common.invokeAPI(api.ApiRootUrl_Tuan + 'Refund/Detail', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          //if (res.d && res.d.PayOrderCreated)
          //self.data._refundIndex = '/Refund/ApplyDetail';//退款申请详情页，仅限支付中心退款单使用
          var data = res.d.OrderItemDetail;
          var imgSrc = '';//Logo
          if (!common.isNullOrEmpty(data.TuanSmallImage))
            imgSrc = common.formatImgUrl(data.TuanSmallImage, 80, 80, 1, 80, 'jpg');
          else
            imgSrc = common.formatImgUrl(data.TuanBigImage, 80, 80, 1, 80, 'jpg');
          data.imgSrc = imgSrc;
          var tuantype = data.TuanType == 1 ? '普通团购' : data.TuanType == 3 ? '秒杀' : '多人拼团';
          data.tuantype = tuantype;
          data.datahref = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/Tuan/Snap?tid=' + data.TuanId + '&v=' + data.TuanVersion
          data.TuanPrice = data.TuanPrice.toFixed(2);
          data.subtotal = (data.TuanPrice * data.OrderItemCount).toFixed(2);
          data.OrderTotalPrice = data.OrderTotalPrice.toFixed(2);
          self.data.canrefundCount = data.RefundOrderItemCount;
          data.isVipCard = false
          if (data.PaidMemberDiscountPrice > 0) {
            data.isVipCard = true
            data.disPrice = (data.TuanPrice * data.OrderItemCount - data.PaidMemberDiscountPrice * data.OrderItemCount).toFixed(2);
          }
          if (!data.isVipCard && data.MemberDiscountPrice > 0) {
            data.disPrice = (data.TuanPrice * data.OrderItemCount - data.MemberDiscountPrice * data.OrderItemCount).toFixed(2);
          }
          data.payment = (data.TuanPrice * data.OrderItemCount - data.ScorePrice).toFixed(2);
          if (data.TuanType == 2 && data.GroupId > 0) {
            data.discount = (data.TuanPrice * data.OrderItemCount - data.OrderTotalPrice).toFixed(2);
            data.payment = (data.payment - data.discount).toFixed(2);
          }
          if (data.disPrice > 0) {
            data.payment = (data.payment - data.disPrice).toFixed(2)
          }
          if (data.payment > 0) {
            data.payment = "￥" + data.payment;
            if (data.UsedScore > 0) {
              data.payment += " +" + data.UsedScore + getApp().globalData.jifen
            }
          } else {
            if (data.UsedScore > 0) {
              data.payment = data.UsedScore + getApp().globalData.jifen
            }
          }

          self.setData({
            orderData: data,
            canrefundCount: data.RefundOrderItemCount,
            //_refundIndex: self.data._refundIndex,
          });
          self.calculate(0);
        }
      }
    })
  },
  //加减控件
  callbackA: function (e) {
    let self = this;
    var count = e.detail.count;
    self.calculate(count)
  },
  calculate: function (count) {
    let self = this;
    let orderData = this.data.orderData;
    var price = Object.keys(orderData).length > 0 ? orderData.TuanPrice : "";
    var leftcount = orderData.RefundOrderItemCount - count
    if (orderData.TuanType == 2 && orderData.GroupId > 0) {
      price = orderData.GroupMasterPrice > 0 ? orderData.GroupMasterPrice : orderData.GroupPrice;
    }
    var total = (count * price).toFixed(2);
    if (orderData.UsedScore > 0 && count > 0) {
      let score = 0;
      price = 0;
      let list = orderData.RefundOrderItemList;
      for (var i in list) {
        if (i < count) {
          price += list[i].ItemCash;
          score += list[i].ItemScore;
        }
      }
      if (price > 0) {
        if (score > 0) {
          total = "¥" + price.toFixed(2) + "+" + score + getApp().globalData.jifen;
        } else {
          total = "¥" + price.toFixed(2);
        }
      } else {
        if (score > 0) {
          total = score + getApp().globalData.jifen;
        }
      }

    }

    self.setData({
      allPrice: total,
      canrefundCount: leftcount,
    });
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
    this.setData({
      hiddenmodalput: false
    });
    var refundNum = self.data.orderData.RefundOrderItemCount - self.data.canrefundCount;
    if (refundNum == 0) {
      common.showToast("退款数量不能为0");
      return;
    }

    if (common.isNullOrEmpty(self.data.buyerMsg)) {
      common.showToast("请先填写退款理由");
      return;
    }
    var postData = {
      MallID: getApp().globalData.mallId,
      OrderId: self.data._tid,
      RefundNum: refundNum,
      RefundReason: self.data.buyerMsg
    };
    common.invokeAPI(api.ApiRootUrl_Tuan + 'Refund/Apply', postData, {
      successCallback: function (res) {
        common.goRoutePage(self.domain + 'a/tuan/' + getApp().globalData.mallId + '/Refund/ApplyDetail?oid=' + self.data._tid + "&refundOrderId=" + res.d);////跳转退款详情页
      }
    })

  }),
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      _tid: options.oid,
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
    this.getdata();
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