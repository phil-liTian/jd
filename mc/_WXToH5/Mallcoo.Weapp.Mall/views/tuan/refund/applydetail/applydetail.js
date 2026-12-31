const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    _oid: '',
    __refundOrderId: '',
    orderData: {},
    refundOrder: {},
  },
  getdata: function () {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      OrderId: self.data._oid,
      RefundOrderId: self.data._refundOrderId
    };
    common.invokeAPI(api.ApiRootUrl_Tuan + 'Refund/ApplyDetail', postData, {
      successCallback: function (res) {
        if (!res) return;
        var redirect = false;
        var redirectTo = '';
        if (res.d == null || res.d.RefundOrder == null) {
          redirect = true;//未申请退款跳转申请页
          redirectTo = "/Refund/Apply?oid=" + self.data._oid;
        } else {
          var refundOrder = res.d.RefundOrder;
          redirect = refundOrder.RefundStatus != 10 && refundOrder.RefundStatus != 30 && refundOrder.RefundStatus != 40 && refundOrder.RefundStatus != 90;
          if (redirect)
            switch (refundOrder.RefundStatus) {
              case 0://未申请
              case 20://取消退款
                redirectTo = "/Refund/Apply?oid=" + self.data._oid;
                break;
              default://其他状态跳转订单详情页
                redirectTo = "/Order/Detail?oid=" + self.data._oid;
                break;
            }
        }
        if (redirect) {
          common.goRoutePage(self.domain + 'a/tuan/' + getApp().globalData.mallId + redirectTo);
          return;
        }
        var data = res.d;
        var imgSrc = '';//Logo
        if (!common.isNullOrEmpty(data.TuanSmallImage))
          imgSrc = common.formatImgUrl(data.TuanSmallImage, 80, 80, 1, 80, 'jpg');
        else
          imgSrc = common.formatImgUrl(data.TuanBigImage, 80, 80, 1, 80, 'jpg');
        data.imgSrc = imgSrc;
        data.TuanPrice = data.TuanPrice.toFixed(2);
        data.subtotal = (data.TuanPrice * data.OrderItemCount).toFixed(2);
        var refundOrder = res.d.RefundOrder;
        refundOrder.Cash = refundOrder.Cash.toFixed(2);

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

        if (refundOrder.RefundStatus == 10 || refundOrder.RefundStatus == 90) {
          refundOrder.buttonClass = "disabled"
          refundOrder.button = true;
        } else if (refundOrder.RefundStatus == 30) {
          refundOrder.buttonClass = ""
          refundOrder.button = true;
          //退款审核失败提示
        } else {
          refundOrder.buttonClass = ""
          refundOrder.button = false;
        }
        if (refundOrder.Cash > 0) {
          refundOrder.allPrice = "¥" + refundOrder.Cash;
          if (refundOrder.Score > 0) {
            refundOrder.allPrice += "+" + refundOrder.Score + getApp().globalData.jifen
          }
        } else {
          refundOrder.allPrice = refundOrder.Score + getApp().globalData.jifen
        }
        self.setData({
          orderData: data,
          refundOrder: refundOrder,
        })

      }
    })
  },

  reApply: function () {
    let refundOrder = this.data.refundOrder;
    if (refundOrder.RefundStatus != 30) {
      return
    }
    let self = this
    var postData = {
      MallId: getApp().globalData.mallId,
      OrderId: self.data._oid,
      RefundOrderId: self.data._refundOrderId
    };
    common.invokeAPI(api.ApiRootUrl_Tuan + "Refund/ResetApply", postData, {
      successCallback: function (res) {
        common.goRoutePage(self.domain + 'a/tuan/' + getApp().globalData.mallId + "/Refund/Apply?oid=" + self.data._oid);

      }
    });
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      _oid: options.oid,
      _refundOrderId: options.refundOrderId,
      jifen: getApp().globalData.jifen
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.getdata();
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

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