// views/tuan/refund/index.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    id: '',
    detailData: {},
    buyCount: 0,
    isDisabled: true, //按钮是否可用   true表示不可用
    cantApply: false,// 防止重复点击确认申请按钮
    buyCount: 1,
    jifen: "积分",
    payBonus: 0,
    payBonusOrg: 0
  },
  //取消按钮  
  cancel: function () {
    this.setData({
      hiddenmodalput: true
    });
  },
  //确认  
  confirm: function () {
    this.setData({
      hiddenmodalput: true
    })
  },
  //弹框
  poparch() {
    this.setData({
      hiddenmodalput: false
    });
  },
  /**
   * 数量加减的回调
   */
  callbackA(e) {
    if (JSON.stringify(this.data.detailData) === "{}") {
      return;
    }
    // 判断值是否改变，执行
    if (e.detail.count !== this.data.buyCount) {
      this.calculate(e.detail.count);
    }
  },
  //加减控件
  calculate: function (v) {
    if (!v) {
      v = 1;
    }
    let newpayBonus = (v * this.data.detailData.Points).toFixed(2).replace(/\.?0+$/, ""); //积分
    if (parseInt(this.data.detailData.UserBonus) < parseInt(newpayBonus)) {
      this.setData({
        payBonus: common.numSeparateFormat(newpayBonus),
        payBonusOrg: newpayBonus,
        isDisabled: true, //按钮是否可用
        buyCount: parseInt(v),

      })
    } else {
      this.setData({
        payBonus: common.numSeparateFormat(newpayBonus),
        payBonusOrg: newpayBonus,
        isDisabled: false, //按钮是否可用
        buyCount: parseInt(v),
      })
    }
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id: common.isNullOrEmpty(this.options.id) ? '' : options.id,
      jifen: getApp().globalData.jifen,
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
    this.getData();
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

  /**
   * 获取礼品详情
   */
  getData: function () {
    let _this = this;
    var postData = {
      Mallid: getApp().globalData.mallId,
      OnTrialProductId: _this.data.id
    };
    common.invokeAPI(`${api.ApiRootUrl_Custom}THGC/GetOnTrialProductApply`, postData, {
      successCallback: function (res) {
        if (res?.d) {
          res.d.Img = common.formatImgUrl(res.d.Img, 750, 340, 0, 100, 'jpg', 1);
          res.d.PointsShow = common.numSeparateFormat(res.d.Points);
          _this.setData({
            detailData: res.d
          })
          _this.calculate();
        }
      },
      errorCallback: function (res) {
        if (res.m == 320) {
          let pageUrl = _this.pageUrl;
          common.goAuthPage(pageUrl);
        }
        common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
      }
    });
  },


  /**
   * 确认兑换
   */
  click: function () {
    var _this = this;
    if (!common.getAuthToken()) { //判断是否登录
      let pageUrl = _this.pageUrl;
      common.goAuthPage(pageUrl);
      return;
    }
    if (_this.data.isDisabled) { //判断按钮是否是disabled
      return;
    }
    if (parseInt(_this.data.payBonus) > parseInt(_this.data.detailData.UserBonus)) { //判断积分是否够
      common.showToast("积分不足，无法兑换");
      return;
    }

    // _this.setData({
    //   isDisabled: true
    // }) 
    //兑换中的时候设置为true，防止多次提交
    var postData = {
      Mallid: getApp().globalData.mallId,
      OnTrialProductId: _this.options.id,
      count: _this.data.buyCount

    };

    wx.showLoading();
    common.invokeAPI(`${api.ApiRootUrl_Custom}THGC/CreateOrder`, postData, {
      successCallback: function (res) {
        wx.showLoading();
        let result = res;
        // _this.setData({
        //   isDisabled: false
        // })
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/probation/order/list`)
      },
      errorCallback: function (res) {
        wx.showLoading();
        // _this.setData({
        //   isDisabled: false
        // })
        common.showToast(common.isNullOrEmpty(res.e) ? "网络异常,请重试" : res.e);
      }
    }, 1);
  },


}))