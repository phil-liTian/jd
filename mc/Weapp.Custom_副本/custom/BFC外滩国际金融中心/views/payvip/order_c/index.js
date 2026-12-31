const common = require('../../../utils/common.js');
const master = require("../../../utils/app/master.js");

Page(master.build({
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
		processing:false,
		canBuystatus: false,//是否支持购买，默认为开放可购买
		canBuy:true,
		redeemCode:'',
		pageTitle:'',
		dataNone:false,//暂未开通
		isshow:'',
		toastContent:'',
		confirmdata:{},
		cardIndex:0,
		priceIndex:0,
		pricedata:{},
		vcodedata:{},//验证码消息
		inputRedeemCode:'',
		inputName:'',
		inpuID:'',
		inputVcode:'',
		message:'',
		cashToPay:'',
	  cashDiscount:'',
    paymemberID:'',//积分换礼开通某个卡默认选中某个卡等级
  },
	//获取数据
	getdata: function () {
		var self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
			RedeemCode: self.data.redeemCode
		}
		wx.showLoading({
			title: '',
		})
		common.invokeAPI(self.domain + "a/vip/API/order/confirm", postData, {
			successCallback: function (res) {
				wx.hideLoading();
				if (res == null || res.d == null) {
					//暂不可用
					self.setData({
						pageTitle: "超级会员专享",
						dataNone:true
					})
				}else{
					var it = res.d;
					var pageTitle = res.d.Title;
					
					
					if (!common.isNullOrEmpty(it.PageBuyPhoto)){
						it.PageBuyPhoto = common.formatImgUrl(it.PageBuyPhoto, 750,0, 3, 100, "jpg", 2);
					}else{
            it.PageBuyPhoto = '';
          }
					var redeemCodeurl = self.domain + "a/vip/" + getApp().globalData.mallId + "/RedeemCode";
					var agreementUrl = self.domain + "a/vip/" + getApp().globalData.mallId + "/order/Agreement";
					it.redeemCodeurl = redeemCodeurl; 
					it.agreementUrl = agreementUrl;
          //卡级列表为Null时，显示不可购买
          if (common.isNullOrEmpty(res.d.CardLevelList) ||  res.d.CardLevelList.length == 0) {
            self.setData({
              canBuystatus: true,
              confirmdata: it,
              pageTitle: pageTitle
            })
            return;
          }
					it.RemainMoney = parseFloat(it.RemainMoney).toFixed(2);
					//需要实名验证 需要请求验证码接口
					if (it.IsCheckIdCard){
						//处理图形验证码
						self.getAuthCode();
					}
					//价格规格列表
          var cardIndex = 0;
          if (res.d.CardLevelList.length >1){
            for (var i in res.d.CardLevelList){
              if (res.d.CardLevelList[i].ID == self.data.paymemberID){
                cardIndex = i;
              }
            }
          }
          self.getPriceSpec(res.d.RedeemSkuID, res.d.CardLevelList[cardIndex].ID);
					self.setData({
						confirmdata: it, 
            cardIndex: cardIndex,
						priceIndex:0,
						pageTitle: pageTitle
					})
    

				}
			},
			errorCallback: function (err) {
				wx.hideLoading();
				if (!err) { return false; }
				if (err.m == 403) {
					//去开卡
					var redirect = self.pageUrl;
					var obcUrl = self.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
					common.goRoutePage(obcUrl, "redirectTo");
				}
				if (err.m == 9219 || err.m == 9220) {
					self.setData({
						isshow: true,
						toastContent: "此兑换码不存在或已被兑换"
					})
				} else {
					common.showToast(err.e);
          if (err.m == 9204 ) {
            self.setData({
              canBuystatus: true
            })
          }
          
				}
				return false;
			}
		})
	},
	//处理图形验证码
	getAuthCode:function(){
		var self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
		}
		common.invokeAPI(self.domain + "a/vip/API/VCode/GetVCode", postData, {
			successCallback: function (res) {
				self.setData({
					vcodedata:{keyword:res.d.Keyword,img:res.d.Image}
				})
			}
		})

	},
	inputName:function(e){
		this.setData({
      inputName:e.detail.value
		})
	},
	inputID:function(e){
		this.setData({
			inputID: e.detail.value
		})
	},
	inputVcode:function(e){
		this.setData({
			inputVcode: e.detail.value
		})

	},
	inputRedeemCode: function (e) {
		this.setData({
			inputRedeemCode: e.detail.value
		})

	},
	//切换卡级时，获取价格规格信息
	getPriceSpec: function (_RedeemSkuID, _CardLevelID){
		var self = this;
		var postData = {
			MallID: getApp().globalData.mallId,
			RedeemCode: self.data.redeemCode,
			SpecifiedSkuID: _RedeemSkuID,
			CardLevelID: _CardLevelID
		}
		common.invokeAPI(self.domain + "a/vip/API/order/GetPriceSpecByCardLevel", postData, {
			successCallback: function (res) {
				if (res == null || res.d == null) {
					self.setData({
						canBuystatus: true
					})
				}else{
					if (res.d.PriceSpecList == null || res.d.PriceSpecList.length == 0) {
						self.setData({
							canBuystatus: true
						})
					} else {
						var data = res.d;
						for (var i in data.PriceSpecList){
							var item = data.PriceSpecList[i];
							item.submitEnableTime = item.EnableTime;
							item.submitExpireTime = item.ExpireTime;
							item.EnableTime = common.dateFormat(item.EnableTime, "yyyy-MM-dd");
							item.ExpireTime = common.dateFormat(item.ExpireTime, "yyyy-MM-dd");
							item.CashPrice = parseFloat(item.CashPrice).toFixed(2);
							item.OriginalPrice = parseFloat(item.OriginalPrice).toFixed(2);
						}
						self.setData({
							pricedata:data
						})
						self.verifyBuyValid()
					}
				}
			}
		})
	},
	//提交
	submit:function(){
		let self = this;
		if (self.data.processing) {
			common.showToast("当前正在提交订单，请勿重复操作");
			return false;
		}
		var ConfirmData = self.data.confirmdata;
		var priceSpec = self.data.pricedata.PriceSpecList[self.data.priceIndex];
		var data = {
			MallID: getApp().globalData.mallId,
			Keyword: self.data.vcodedata.keyword,
			SkuID: priceSpec.ID,
			EnableTime: priceSpec.submitEnableTime,
			ExpireTime: priceSpec.submitExpireTime
		}
		//需要实名认证
		if (ConfirmData.IsCheckIdCard) {
			if (common.isNullOrEmpty(self.data.inputName)) {
				common.showToast("请输入真实姓名");
				return false;
			}
      if (common.isNullOrEmpty(self.data.inputID)) {
				common.showToast("请输入真实身份证号");
				return false;
			}
			if (common.isNullOrEmpty(self.data.inputVcode)) {
				common.showToast("请输入图形验证码");
				return false;
			}
			data.RealName = self.data.inputName;
			data.IDNumber = self.data.inputID;
			data.VCode = self.data.inputVcode;
		}
		if (ConfirmData.IsRedeemCode) {
			data.RedeemCode = common.isNullOrEmpty(self.data.inputRedeemCode) ? ConfirmData.RedeemCode : self.data.inputRedeemCode;
		}
		data.BusinessSourceID = 18;//业务来源
		data.BusinessSourceData = "VIP";//业务自定义数据
		//data.RedirectURL = encodeURIComponent(self.pageUrl)//第三方回调URL
		self.setData({
			processing:true
		})
		common.invokeAPI(self.domain + "a/vip/API/order/submit", data, {
			successCallback: function (res) {
				self.setData({
					processing: false
				})
				if (ConfirmData.IsRedeemCode || common.isNullOrEmpty(res.d.PayOrderId)) {
					var payresultURl = self.domain + "a/vip/" + getApp().globalData.mallId + "/order/payresult?orderNo=" + res.d.OrderNo;
					common.goRoutePage(payresultURl)
				} else {
					var payURl = self.domain + "a/pay/" + getApp().globalData.mallId + "/pay/payorder?id=" + res.d.PayOrderId;
					common.goRoutePage(payURl);
				}
			}, 
			errorCallback: function (err) {
				self.setData({
					processing: false
				})
				if (err.m == 403) {
					//去开卡
					var redirect = self.pageUrl;
					var obcUrl = self.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
					common.goRoutePage(obcUrl, "redirectTo");
				}
				if (err.m == 9202) {
					var payURl = self.domain + "a/pay/" + getApp().globalData.mallId + "/pay/payorder?id=" + res.d.PayOrderId;
					common.goRoutePage(payURl);
				} else {
					common.showToast(err.e);
				}
			}
		})

	},
	// 订单总计 模板数据处理
	sumInfoData:function(){
		let self = this;
		var cashToPay = 0;
		var confirmData = self.data.confirmdata;
		var priceSpec = self.data.pricedata.PriceSpecList[self.data.priceIndex];
		var cashDiscount = confirmData.RemainMoney;
		if (priceSpec.isUnderEvent) {
			cashToPay = priceSpec.CashPrice;
		}else {
			cashToPay = priceSpec.OriginalPrice;
		}
		if (confirmData.IsExchangeCompensate && self.data.pricedata.OperateType == 8) {
			var disCountCash = (cashToPay * 1000 - confirmData.RemainMoney * 1000) / 1000;
			if (disCountCash < 0) {
				cashDiscount = parseFloat(cashToPay);
				cashToPay = "0.00";
			}
			else {
				cashDiscount = parseFloat(confirmData.RemainMoney);
				cashToPay = parseFloat(disCountCash);
			}
		}
		self.setData({
			cashToPay: parseFloat(cashToPay).toFixed(2) ,
			cashDiscount: cashDiscount
		})
	},
	verifyBuyValid: function (){
		let self = this;
		var priceIndex = self.data.priceIndex;
		var priceSpec = self.data.pricedata.PriceSpecList[priceIndex];
    self.setData({
      canBuy: priceSpec.CanBuy,
      message: priceSpec.BuyErrorMessage
    })
    self.sumInfoData();
		// var canBuy = true;
		// var message = "";
		// var operateType = self.data.pricedata.OperateType;
		// var ConfirmData = self.data.confirmdata;
		// switch (operateType) {
		// 	case 1://初次购买
		// 		{
		// 			if (!priceSpec.isFirstTimeLimit && priceSpec.isRenewLimit) {
		// 				canBuy = false;
		// 				message = "仅限续费";
		// 			}else if (!priceSpec.isFirstTimeLimit && priceSpec.canExchangeCard) {
		// 				canBuy = false;
		// 				message = "仅限切换卡级";
		// 			}
		// 			break;
		// 		}
		// 	case 2://续费
		// 		{
		// 			if (!ConfirmData.NowRebuyDayBeforeExpired) {
		// 				canBuy = false;
		// 				message = "会员有效期大于" + ConfirmData.RebuyDayBeforeExpired + "天，不可续费";
		// 			}else if (!priceSpec.isRenewLimit && priceSpec.isFirstTimeLimit) {
		// 				canBuy = false;
		// 				message = "仅限初次开通";
		// 			}else if (!priceSpec.isRenewLimit && priceSpec.canExchangeCard) {
		// 				canBuy = false;
		// 				message = "仅限切换卡级";
		// 			}
		// 			break;
		// 		}
		// 	case 6://激活
		// 		{
		// 			if (priceSpec.isFirstTimeLimit) {
		// 				canBuy = false;
		// 				message = "仅限初次开通";
		// 			}else if (priceSpec.isRenewLimit) {
		// 				canBuy = false;
		// 				message = "仅限续费";
		// 			}else if (priceSpec.canExchangeCard) {
		// 				canBuy = false;
		// 				message = "仅限切换卡级";
		// 			}
		// 			break;
		// 		}
		// 	case 8://变更卡级
		// 		{
		// 			var nowExchangeBool = false;
		// 			if (ConfirmData.ExchangeCardList != null && ConfirmData.ExchangeCardList.length > 0) {
		// 				for (var i = 0; i < ConfirmData.ExchangeCardList.length; i++) {
		// 					if (ConfirmData.ExchangeCardList[i] == priceSpec.CardLevelID) {
		// 						nowExchangeBool = true;
		// 					}
		// 				}
		// 			}
		// 			if (!ConfirmData.NowExchangeCardBeforeExpired) {
		// 				canBuy = false;
		// 				message = "当前卡过期前不支持购买此卡";
		// 			}else if (!ConfirmData.NowExchangeCardUnderPeriod) {
		// 				canBuy = false;
		// 				message = "卡有效期大于" + ConfirmData.ExchangeDayBeforeExpired + " 天，不支持购买此卡";
		// 			}else if (!nowExchangeBool) {
		// 				canBuy = false;
		// 				message = "当前卡过期前不支持购买此卡";
		// 			}else if (!priceSpec.canExchangeCard && priceSpec.isFirstTimeLimit) {
		// 				canBuy = false;
		// 				message = "仅限初次开通";
		// 			}else if (!priceSpec.canExchangeCard && priceSpec.isRenewLimit) {
		// 				canBuy = false;
		// 				message = "仅限续费";
		// 			}
		// 			break;
		// 		}
		// 	default:
		// }
		// if (canBuy) {
		// 	if (!priceSpec.isValidSku) {
		// 		canBuy = false;
		// 		message = "此规格已失效";
		// 	}else if (priceSpec.isSaleCountLimit) {
		// 		canBuy = false;
		// 		message = "限购" + priceSpec.SaleCountLimit + "次";
		// 	}
		// }
		// self.setData({
		// 	canBuy:canBuy,
		// 	message: message
		// })
    // self.sumInfoData();
	},
	//选择价格消息
	choosePrice:function(e){
		let self = this;
		var index = e.currentTarget.dataset.index;
		self.setData({
			priceIndex:index
		})
		self.verifyBuyValid()
	},
	//卡等级切换
	choosecardLevel:function(e){
		let self = this;
		var index = e.currentTarget.dataset.index;
		var carlevelID = self.data.confirmdata.CardLevelList[index].ID;
		self.setData({
			cardIndex:index,
			priceIndex:0
		})
		self.getPriceSpec(0, carlevelID);
	},
	hideRefuseConModal: function () {
		this.setData({
			isshow: false,
		})
		var redeemCodeUrl = this.domain + "a/vip/" + getApp().globalData.mallId + "/RedeemCode/Index";
		common.goRoutePage(redeemCodeUrl)
	},
	/**
   * 生命周期函数--监听页面加载
   */
	onLoad: function (options) {
		this.setData({
			redeemCode: common.isNullOrEmpty(options.redeemCode) ? '' : options.redeemCode,
      paymemberID: common.isNullOrEmpty(options.paymemberID) ? '' : options.paymemberID

		})
		this.getdata();
	},

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
	onReady: function () { },

  /**
   * 生命周期函数--监听页面显示
   */
	onShow: function () {
		// 页面显示
	},
}))
