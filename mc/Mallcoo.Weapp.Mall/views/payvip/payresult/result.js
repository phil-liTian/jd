const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
		pageTitle:'',
		orderNo:'',
		payOrderID:'',//订单id
    resultData:null,//支付结果数据
    giftAPIDomain: getApp().globalData.domain + "api/vip/API", //api域名
		giftWebDomain: getApp().globalData.domain + "a/vip/", //web域名
    payOrder:null,
    isShow:false
  },
  getdata: function () {
    wx.showLoading({
      title: '加载中',
      mask: true
    })
    let _this = this;
    var postData = {
      MallID: getApp().globalData.mallId,
			OrderNo: _this.data.orderNo
    };
		var url = _this.domain + 'a/vip/API/order/getpayresult' ;
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        wx.hideLoading();
				var payOrderID = res.d.PayOrderID;
				var redirectUrl = res.d.RedirectURL;
				var pageTitle = res.d.Title;
        let it=res.d;
				let payOrder = res.d;
				let payStatus = payOrder.PayOrderState
        let resultData={};
				var className = "tipfail";
				var stateDesc = "购买失败";
				var stateInfo = "购买失败，请重试或联系系统管理员";
				var buyCategoryDesc = "购买";
				var btntext = '';
				var title = it.Title;
				if (it.BuyCategory == 2) {
					buyCategoryDesc = "续费";
				}
				if (it.BuyCategory == 3) {
					buyCategoryDesc = "兑换";
				}
				if (it.PayOrderState == 1) {
					className = "tipwarn";
					stateDesc = "待支付";
					stateInfo = "您还未支付该订单，请去支付";
					btntext ="去支付"
				}
				else if (it.PayOrderState == 2) {
					className = "tipProcessing";
					stateDesc = "支付中";
					stateInfo = "订单支付中，请您稍等片刻";
					btntext = "支付中请稍等"

				}
				else if (it.PayOrderState == 3) {
					className = "tipsuc";
					stateDesc = it.BuyCategory == 3 ? "兑换成功" : "购买成功";
					stateInfo = "您成功" + buyCategoryDesc + "了" + title + "，快去享受特权吧！";
					btntext = '查看' + title + '权益'
				}
				else {
					className = "tipfail";
					stateDesc = "购买失败";
					stateInfo = "订单支付异常，请重试或联系系统管理员";
					btntext = '重新' + buyCategoryDesc
				}
       
        resultData = {
					statusText: stateDesc,
					describeText: stateInfo,
					defaultBtnText: btntext,
          binddefaultevent:"returnIndex",
          iconType:"success",
          iconColor:"#45bb44",
					btnCount:1
          }
        
        _this.setData({
          resultData: resultData,
          payOrder: payOrder
        })
      },
      errorCallback: function (res) {
        wx.hideLoading();
        if (res.m == 320) {
          let pageUrl = this.pageUrl;
          common.goAuthPage(pageUrl);}
        else {
          common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
        }
      }
    },1);
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
			orderNo: options.orderNo,
    });
  },
  /**
   *会员权益
   */
	returnIndex:function(){
		if (this.data.payOrder.PayOrderState ==3){//支付成功
			common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId,'reLaunch');
		}
		if (this.data.payOrder.PayOrderState != 3 && this.data.payOrder.PayOrderState != 2) {//支付成功else{
			this.rePay();
		}
		
  },
  // /**
  //  * 返回积分商城首页
  //  * 
  //  */
  // returnIndex:function(){
	// 	common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId);//,'reLaunch'
  // },
  /**
   * 重新支付
   */
  rePay:function(){
    if (this.data.payOrder){
			this.popPay.accquireOrderInfo(this.data.payOrder.PayOrderID);
      this.setData({
        isShow: true
      })
    }else{
      common.showToast("重新支付失败");
    }
  },
  //关闭
  closepal: function () {
    this.setData({
      isShow: false,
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