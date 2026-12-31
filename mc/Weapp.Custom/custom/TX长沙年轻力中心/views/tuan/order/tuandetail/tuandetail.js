const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    _oid: '',//团购订单编号
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    listdata:{},//团购单列表数据
    couponfilterstatus:0,
    showCodeToast: false,//券码展示
    toastCodeData: {},//券码展示内容
    bottomBtnStatus:'',//控制底部按钮能否点击
    currentTab: 0,
    items: [
      {
        id: 0,
        name: '全部',
        isSelected: true
      },
      {
        id: 1,
        name: '未使用',
        isSelected: false
      },
      {
        id: 2,
        name: '已使用',
        isSelected: false
      },
      {
        id: 3,
        name: '退款',
        isSelected: false
      }
    ],
    quanData: {},
    quanListScroll: true
  },

  getdata: function () {
    let self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      OrderId: this.data._oid,
      CouponFilterStatus: self.data.couponfilterstatus
    };
  common.invokeAPI(api.ApiRootUrl_Tuan  + 'Order/TuanDetail', postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          self.handel_item(res.d);
        }
      }
    })
  },
  handel_item:function(data){
      let self = this;
      var order = data.Order;
      var orders = data.Orders;
      for (var i in orders) {
        var data = orders[i];
        if (!data.IsRefund) {
          for (var j in data.Coupons) {
            var coupon = data.Coupons[j];
            var couponStatuesClass;
            if (coupon.CouponStatus == "未使用") {
              couponStatuesClass = "cor-blue ";
            } else if (coupon.CouponStatus == "已使用") {
              couponStatuesClass = "cor-green ";
            } else if (coupon.CouponStatus == "已过期") {
              couponStatuesClass = "f_color666 ";
            } else {
              couponStatuesClass = "f_color666 ";
            }
            coupon.couponStatuesClass = couponStatuesClass;
            coupon.ImgUrl = self.domain + 'a/home/' + coupon.ImgUrl;
            data.Coupons[j] = coupon;
            orders[i] = data;
          }
        }else{
          var refundStatusText = '';
          var refundStatusClass = '';
          var arrowClass = ''
          var refundStatusTips = ''
          var refunddatahref = '';
          var refundUrl = '';//退款按钮跳转地址
          var refundText = '';//退款按钮文案
          var displayTicket = false;//显示券按钮
          var applyUrl = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/Refund/Apply?oid=' + order.Id + '&id=' + data.Id;
          var applyDetailUrl = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/Refund/ApplyDetail?oid=' + order.Id + '&id=' + data.Id;
          var indexUrl = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/Refund/Index?oid=' + order.Id + '&id=' + data.Id;
          var payCenterRefundDetailUrl = self.domain + 'a/pay/' + getApp().globalData.mallId + '/pay/refunddetail?id=' + data.RefundOrderId;
          switch (data.RefundStatus) {      
            case 0://申请退款
              refundText = '申请退款';
              refundStatusClass = "cor-blue";
              arrowClass = 'blue'
              refundStatusText = "退款中";
              refundUrl = applyUrl;
              displayTicket = true;
              break;
            case 10://待审核
              refundText = '待审核';
              refundStatusClass = "cor-blue";
              arrowClass = 'blue'
              refundStatusText = "退款中";
              if (order.PayOrderCreated)
                refundUrl = applyDetailUrl;
              else
                refundUrl = indexUrl;
              break;
            case 20://手动取消
              refundText = '退款失败';
              refundUrl = indexUrl;
              displayTicket = true;
              break;
            case 30://审核失败
              refundText = '审核失败';
              if (order.PayOrderCreated)
                refundUrl = applyUrl;
              else
                refundUrl = indexUrl;
              displayTicket = true;
              break;
            case 40://审核成功
            case 50://等待退款
            case 80://手动退款
              refundStatusClass = "cor-blue";
              arrowClass = 'blue'
              refundStatusText = "退款中";
              if (order.ScoreReturnStatus > 0){
                if (order.ScoreReturnStatus == 110 && data.SequenceCodeScore > 0){
                  refundStatusTips = " (已退" + getApp().globalData.jifen + ":" + data.SequenceCodeScore + ")";
                }
                if (order.ScoreReturnStatus == 120){
                  refundStatusTips = " (" + getApp().globalData.jifen + "退还失败)";
                }
              }
              refundText = '退款中';
              if (order.PayOrderCreated)
                refundUrl = payCenterRefundDetailUrl;
              else
                refundUrl = indexUrl;
              break;
            case 60://退款成功
              refundStatusClass = "cor-green";
              arrowClass = 'green'
              refundStatusText = "退款成功";
              if (data.SequenceCodeScore > 0){
                refundStatusTips = " (已退" + getApp().globalData.jifen + ":" + data.SequenceCodeScore + ")";
              }
              refundText = '退款成功';
              if (order.PayOrderCreated)
                refundUrl = payCenterRefundDetailUrl;
              else
                refundUrl = indexUrl;
              break;
            case 70://退款失败
              displayTicket = true;
              refundText = '退款失败';
              if (order.PayOrderCreated)
                refundUrl = payCenterRefundDetailUrl;
              else
                refundUrl = indexUrl;
              break;
          }
          var str = '';
          refunddatahref = refundUrl;
          refunddatahref = refunddatahref + "&refundOrderId=" + data.RefundOrderId;
          data.refundStatusClass = refundStatusClass;
          data.arrowClass = arrowClass
          data.refundStatusText = refundStatusText
          data.refundStatusTips = refundStatusTips
          data.refunddatahref = refunddatahref
          orders[i] = data;
        }
        
      }
    if (order.IsCanRefund) {
      var applyUrl = self.domain + 'a/tuan/' + getApp().globalData.mallId+ '/Refund/Apply?oid=' + order.Id;
      order.bottonUrl = applyUrl;
    }
      self.setData({
        listdata:{"Order":order,"Orders":orders} //
      })

  },
  //券码展示
  codeBtnClicked: function (e) {
    let BusinessIDList = [];
    BusinessIDList.push(e.currentTarget.dataset.id)
    this.setData({
      isShowCoupoonCode: true,
      quanData: {
        BusinessIDList,
        showCustomCode: true,
        pageRef: this,
        pageUrl: this.pageUrl,
      }
    });
  },
  confirm: function () {
    let self = this;
    self.setData({
      showCodeToast: false,
      toastCodeData: ''
    });
    self.getdata();//确定后刷新界面
  },
  quanModalClose: function() {
    this.setData({
      quanListScroll: true
    })
  },
  quanModalOpen: function() {
    this.setData({
      quanListScroll: false
    })
  },
  
  //tab切换
  selectedtab: function (e) {
    if (this.data.currentTab != e.currentTarget.dataset.index) {
      var status = this.data.items[e.currentTarget.dataset.index].id;
      this.setData({
        currentTab: e.currentTarget.dataset.index,
        couponfilterstatus: status,
        listdata: {} //清空列表
        
      })
      
      this.getdata();
    }
  },
  gotoDetail: function(e){
    let cash = e.currentTarget.dataset.cash;
    if(this.data.listdata.Order.PayCash > 0 && cash > 0){
      let url =  e.currentTarget.dataset.url;
      common.goRoutePage(url);
    }
  },
  
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      _oid: options.oid
    })
    let self = this;
    wx.getSystemInfo({
      success: function (res) {
        self.setData({
          windowHeight: res.windowHeight - self.data.navigationBarHeight
        })
      }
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

  }
}))