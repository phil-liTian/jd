// views/payment/refund/detail.js
const common = require('../../../utils/common.js');
const $SiteDomain_API = 'api/pay/';
const $SiteDomain = 'a/pay/';
const master = require("../../../utils/app/master.js");
const PUtil = require("../utils/PUtil.js");
const $mid = getApp().globalData.mallId;

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    paylist: [],
    mallTel:"",
    refundAmount:0,
    refundList:[],
    _oid:""

  },
  getdata: function () {
    let self = this;
    var postData = {
      OrderNo: this.data._oid,
      MallId: getApp().globalData.mallId
    };

    common.invokeAPI(self.domain + $SiteDomain_API + 'pay/GetOrderLog', postData, {
      successCallback: function (res) {
        if (res == null || res.d == null) return;
        var d = res.d;
        self.setData({ mallTel: d.MallTel });
        //填充退款单信息
        var list = [{
          name: '退款单号',
          con: PUtil.processOrderNo(d.RefundId)
        },
          {
            name: '退款原因',
            con: d.RefundReson
          },
          {
            name: '退款途径',
            con: d.Channel
          }       
        ];

        self.setData({ paylist: list, refundAmount: +d.Amount});
        //填充进度信息
        var infoList=[];
        for (var i = 0; i < d.Logs.length; i++) {
          var c = {
            name: d.Logs[i].Remark,
            time: d.Logs[i].EventTime,
            first:false
          };
          infoList.push(c);
        }
        if (infoList[0]) {
          infoList[0].first = true;
          self.setData({
            refundList: infoList
          });
        }
      },
      errorCallback: function (res) {
        console.log("errorCallback= " + JSON.stringify(res));
      }
    });
  },

  //打电话
  callPhone: function (e) {
    wx.makePhoneCall({
      phoneNumber: (e.currentTarget.dataset.tel),
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      _oid: options.id
    })
    this.getdata();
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