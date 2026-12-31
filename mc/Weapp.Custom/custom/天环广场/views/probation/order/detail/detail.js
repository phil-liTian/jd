const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    ispopshow: false,
    items: [],
    recordInfo: {},
    vCodeUrl: getApp().globalData.domain + "a/home/",
    mutipay: false,//
    isComfirm: false,
    customQuanData: {}, //券组件数据
    rid: 0,
    isShowMcComfirm: false
  },
  /**
   * 获取兑换详情
   */
  giftOrderDetail: function () {
    wx.showLoading()
    let _this = this;
    var postData = {
      Mallid: getApp().globalData.mallId,
      OrderId: _this.options.rid,
    };
    common.invokeAPI(`${api.ApiRootUrl_Custom}THGC/TrialOrderDetail`, postData, {
      successCallback: function (res) {
        wx.hideLoading()
        var recordInfo = res.d;
        recordInfo.Photo = common.formatImgUrl(recordInfo.Sketch, 75, 75, 0, 100)
        recordInfo.PointsShow = common.numSeparateFormat(recordInfo.Points);
        recordInfo.ExchangeTime = common.dateFormat(recordInfo.ExchangeTime, "yyyy-MM-dd HH:mm:ss");
        _this.handleQuanData(recordInfo);
        _this.handleData(recordInfo);//綁定數據

      },
      errorCallback: function (res) {
        wx.hideLoading()
        if (res.Code == 320) {
          let pageUrl = _this.pageUrl;
          common.goAuthPage(pageUrl);
          return false;
        }
        common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
      }
    }, 1);
  },
  //处理券组件数据
  handleQuanData(data) {
    if (data.CouponDetailUseStatuses && data.CouponDetailUseStatuses.length > 0) {
      this.setData({
        customQuanData: {
          BusinessIDList: data.CouponDetailUseStatuses,
          showCustomCode: true,
          pageRef: this,
          pageUrl: this.pageUrl,
          maxDisplay: 2,
        }
      })
    }
  },

  /**
   * 处理数据
   */
  handleData: function (recordInfo) {
    let payMoney = "";
    payMoney = recordInfo.PointsShow + getApp().globalData.jifen;
    let statusName = recordInfo.txtStatus;
    let data = [
      {
        name: '兑换编号',
        con: recordInfo.OrderNo
      },
      {
        name: '兑换时间',
        con: recordInfo.ExchangeTime
      },
      {
        name: '兑换数量',
        con: recordInfo.Number
      },
      {
        name: '总价',
        con: payMoney
      },
      {
        name: '状态',
        con: statusName
      }
    ];
    this.setData({
      items: data,
      recordInfo: recordInfo,
      mutipay: (recordInfo.Status == 1 && recordInfo.GiftPayType == 1 && recordInfo.PayStatus == 2)
    })
  },

  hideRefuseConModal(e) {
    let _this = this;
    _this.setData({
      isShowMcComfirm: false
    })
    if (e.type == "cancelCallBack") {
      return;
    }

    wx.showLoading()

    var postData = {
      Mallid: getApp().globalData.mallId,
      OrderId: _this.options.rid,
    };
    common.invokeAPI(`${api.ApiRootUrl_Custom}THGC/ReturnProduct`, postData, {
      successCallback: function (res) {
        wx.hideLoading()
        common.showToast("申请成功")
        wx.navigateBack({ delta: 1 })

      },
      errorCallback: function (res) {
        wx.hideLoading()
        common.showToast(res?.e ? res.e : "申请失败，请重试")
      }
    })
  },
  //申请退积分
  handleapplyRefund() {
    this.setData({
      isShowMcComfirm: true
    })

  },
  //关闭
  closepal: function () {
    this.setData({
      isShow: false,
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallId: options.mallId,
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
    this.giftOrderDetail();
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