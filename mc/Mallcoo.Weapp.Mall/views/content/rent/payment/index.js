const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
Page(master.build({

	/**
	 * 页面的初始数据
	 */
	data: {
		isShow: false,
		detailInfo: {},
		UseBonus: 0,
		TotalMoney: 0,
		switchChecked: true,
		showPopup: false,
		isShowpop: false, //显示手动调节弹框
		isOn: true, //开关
		isusepoint: true,
		PayMoney: 0,//最后支付的
		leaseOrderListUrl:`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/LeaseOrdersList`,
	},


	/**
	 * 生命周期函数--监听页面加载
	 */
	onLoad: function (options) {
		this._getLeaseDetail()
	},


	//开关
	switchOn() {
		let isusepoint = this.data.isusepoint
		let isOn = this.data.isOn
		isOn = !this.data.isOn
		isusepoint = isOn ? true : false
		this.setData({
			isOn,
			isusepoint,
		})

    if(isusepoint){
      //用积分抵扣
      this.handlePrice(this.data.detailInfo)
    }else{
      //不用积分，则全用金额
      let detailInfo = this.data.detailInfo
      this.setData({
        UseBonus:0,
        PayCost:detailInfo.TotalMoney + '元',
        totalUseFee:detailInfo.TotalMoney + '元',
      })
    }

	},


	//调整使用积分
	mAdjust() {
		this.setData({
			isShowpop: true
		})
	},

	//滑动组件的取消
	cancelact() {
		this.setData({
			isShowpop: false
		})
	},

	//滑动组件的确认
	confirmact() {
		let UseBonus = this.data.UseBonus
		let detailInfo = this.data.detailInfo
    if(this.data.isusepoint){
      //打开开关才会把使用的积分显示在总价上
      let rateMoney = UseBonus / detailInfo.BonusExchange
      detailInfo.useamout = rateMoney.toFixed(2)
      this.setData({
        isShowpop: false,
        PayCost:this.data.paySlideShow,
        detailInfo,
      })
    }else{
      this.setData({
        UseBonus:0,
        totalUseFee:detailInfo.TotalMoney+'元',
      })
    }	
	},

	//滑动滑块
	bindslidechanging(e) {
		const value = e.detail.value;
		const { detailInfo } = this.data;
		const BonusExchange = detailInfo.BonusExchange
		const rateMoney = value / BonusExchange
		const paySlide = detailInfo.TotalMoney>rateMoney? Math.abs((detailInfo.TotalMoney - rateMoney)).toFixed(2) : 0
		let paySlideShow = ''
		if(value){
			paySlideShow = Number(paySlide)?(value + '积分+' + paySlide + '元'):(value + '积分')
		}else{
			paySlideShow = paySlide + '元'
		}
		this.setData({
			UseBonus: value,
			paySlideShow,
			totalUseFee:paySlideShow,
		})
	},

	//获取租借信息数据
	_getLeaseDetail() {
		const params = {
			MallID: getApp().globalData.mallId,
			OrderNo: this.options.orderno,
		}
		common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/GetPayLeaseItemInfo`, params, {
			successCallback: (res) => {
				const result = res.d;

				//二次扫码查询是否有待支付订单，如果有待支付订单需要直接跳转支付页而不是支付确认页
				if(result.UFStatus==5 && !common.isNullOrEmpty(result.PayOrderID)){
					let url=getApp().globalData.domain + "a/pay/" + getApp().globalData.mallId + "/pay/payorder?id=" + result.PayOrderID
					common.goRoutePage(url);
					return
				}

				//如果UFStatus有值，说明是使用了积分但还没支付的情况，强制让回到租借订单列表页
				if(result.UFStatus>0){
					common.goRoutePage(this.data.leaseOrderListUrl)
				}

				result.LImage = common.formatImgUrl(result.LImage, 80, 80, 1, 100, '_raw')
				result.UseTime = result.UseTime.toFixed(2);
				result.UseMoney = result.UseMoney.toFixed(2);
				result.StatusName = this.getOrderStatus(result.Status).objStatus

				this.setData({
					detailInfo: result,
				})
				//处理计算数据
				this.handlePrice(result)
			},
			errorCallback: (err)=> {
				common.showToast(err.e || "网络出现异常,请重试");
				//支付完成后点击返回到确认页没有订单了让跳去订单列表页
				console.log('err.e',err.e)
				if(err.e=='当前订单状态异常'){
					console.log('111')
					common.goRoutePage(this.data.leaseOrderListUrl)
				}
			}
		})
	},

	//处理显示金额逻辑
	handlePrice(result){
		let isOn = this.data.isOn
		let UseBonus = this.data.UseBonus
		let totalUseFee = this.data.totalUseFee
		let UseBonusCal = this.data.UseBonusCal
		let PayCost = this.data.PayCost
		let detailInfo = this.data.detailInfo

		// 当前应支付总费用
		let totalfee = result.TotalMoney
		let TotalMoney = totalfee.toFixed(2)
		//当前可使用的积分可支付费用
		let canusefee = result.TotleBonus / result.BonusExchange
		let totalUseFee1 = ''
		let totalUseFee2 = ''
		if(result.IsOpenBonusExchange){
			//显示积分抵扣控件
			if(result.TotleBonus>=result.BonusExchange){
				//当前可支付积分足够兑换1个单位时才能使用积分支付
				if (canusefee >= totalfee) {
					//可使用的积分可以全部抵扣费用还有余，则全部抵扣掉
					detailInfo.useamout = TotalMoney
					UseBonus = Math.ceil(totalfee * result.BonusExchange)
					UseBonusCal = UseBonus
					totalUseFee1 = UseBonus + '积分'
					totalUseFee2 = TotalMoney + '元'

					//开关打开则用全部积分抵扣掉，否则用现金支付
					PayCost = isOn? totalUseFee1: totalUseFee2
					totalUseFee = UseBonus + '积分'
				} else {
					//可使用的积分不足以全部抵扣费用，则默认全部使用所有积分,积分+钱的方式混合支付
					detailInfo.useamout = canusefee.toFixed(2)
					UseBonus = result.TotleBonus
					UseBonusCal = UseBonus
					totalUseFee1 =TotalMoney +'元'
					totalUseFee2 = UseBonus + '积分' +'+' + (totalfee-canusefee).toFixed(2) +'元'
					if(result.TotleBonus >= result.BonusExchange){
						//混合支付
						PayCost = isOn? totalUseFee2: totalUseFee1
						totalUseFee = isOn? totalUseFee2: totalUseFee1
					}else{
						//可用积分还不足以支付最低兑换门槛则无法使用积分兑换
						PayCost = TotalMoney +'元'
					}
				}
			}else{
				//否则只能用钱支付
				PayCost = TotalMoney +'元'
			}
		}else{
			//如果没有显示积分抵扣控件
			PayCost = TotalMoney + '元'
		}
		this.setData({
			detailInfo,
			TotalMoney,
			UseBonus,
			PayCost,
			UseBonusCal,
			totalUseFee,
		})
	},

	// 确认支付
	goPay() {
		var postData = {
			MallID: getApp().globalData.mallId,
			OrderNo: this.options.orderno,
			UseMoney: this.data.detailInfo.UseMoney,
			OverMoney: this.data.detailInfo.OverMoney,
			UseBonus: this.data.UseBonus,
			AddressId: this.options.fid,
			LID: this.data.detailInfo.LID,
			CallbackUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/wxPaymentResult?orderNo=`,
			Count: this.data.detailInfo.Num,
		}
		common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/PayUseFee`, postData, {
			successCallback: res => {
				const resultData = res.d;
				if (resultData.PayOrderID != "" && resultData.PayOrderID != null) {
					common.goRoutePage(getApp().globalData.domain + "a/pay/" + getApp().globalData.mallId + "/pay/payorder?id=" + resultData.PayOrderID);

				} else if (resultData.PaySuccess == 1) {
					const url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/Lease/wxPaymentResult?orderNo=${resultData.OrderNo}`
					common.goRoutePage(url)
				}
			},
			errorCallback: (err)=> {
				common.showToast(err?.e || "网络出现异常,请重试");
				console.log('err.e',err?.e)
			}
		})
	},

	//获取交易状态值
	getOrderStatus(status) {
		let objStatus = ''
		// Status:1 交易成功；2交易关闭；3退款失败；4退款中；5待支付；6已预约；7待提货；8待归还；9待归还超时
		switch (status) {
			case 1:
				objStatus = "交易成功"
				break;
			case 2:
				objStatus = "交易关闭"
				break
			case 3:
				objStatus = "退款失败"
				break
			case 4:
				objStatus = "退款中"
				break;
			case 5:
				objStatus = "待支付"
				break;
			case 6:
				objStatus = "已预约"
				break;
			case 7:
				objStatus = "待提货"
				break;
			case 8:
				objStatus = "待归还"
				break;
			case 9:
				objStatus = "待归还"
				break;
			case 10:
				objStatus = "遗失"
				break;
			case 11:
				objStatus = "已归还待支付"
				break;
		}

		var obj = {
			objStatus,
		}
		return obj
	},

	//关闭租金说明弹框
	closePopup() {
		this.setData({
			showPopup: false,
		})
	},
	//租借说明
	showAppoint(e) {
		const { id } = e.currentTarget.dataset
		const params = {
			ID: id,
			MallID: getApp().globalData.mallId
		}
		common.invokeAPI(`${getApp().globalData.domain}api/custom/Lease/GetLeaseItemInfo`, params, {
			successCallback: res => {
				let result = res.d
				console.log('物品信息', res)
				const selArr = [{ Address: '请选择', AddressId: '' }]
				const StockAddressList = [...selArr, ...res.d.StockAddressList];

				let aValue, aid;
				StockAddressList.forEach(function (item, index) {
					if (item.IsDefault == 1) {
						aValue = index;
						aid = item.AddressId;
					}
				});

				//筛选出当前等级卡样信息
				let curitem = result.CardLevelCostList.filter((item)=>{
					return item.CardID == result.CardTypeID
				})
				let curitem1 = result.CardLevelCostList.filter((item)=>{
					return item.CardID != result.CardTypeID
				})

				// 会员专享数据
				if(!common.isNullOrEmpty(result.MemberCardConfigList)){
					let narr=[]
					result.MemberCardConfigList.map((item)=>{
						narr.push(item.Title)
					})
					let str = narr.join('、')
					this.setData({
						vipcards:str,
					})
				}

				this.setData({
					StockAddressList,
					goodsInfo: res.d,
					cardCur:curitem[0],
					cardlist:curitem1,
				}, function () {
					if (aid != null) {
						this.setData({
							addressValue: [aValue],
							addressid: aid
						})
					}
				})
				const ret = res.d;
				const DateLimitType = res.d.DateLimitType;
				let returnTimeDesc = '';
				const LeaseDateLimit = ret.LeaseDateLimit;
				if (DateLimitType == 2) {
					returnTimeDesc = `最晚归还时间：请于租借后${ret.LeaseTimeLimitEF}小时内归还`
				} else if (DateLimitType == 1) {
					if (LeaseDateLimit == 0) {
						returnTimeDesc = `最晚归还时间：请于当天${ret.LeaseTimeLimit.substring(0, ret.LeaseTimeLimit.lastIndexOf(":"))}前归还`
					} else if (LeaseDateLimit == 1) {
						const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1);
						returnTimeDesc = `最晚归还时间：请于次日${time.substring(0, time.lastIndexOf(":"))}前归还`
					} else if (LeaseDateLimit == 2) {
						const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1);
						returnTimeDesc = `最晚归还时间：请于第三天${time.substring(0, time.lastIndexOf(":"))}前归还`
					} else if (LeaseDateLimit == 6) {
						const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1);
						returnTimeDesc = `最晚归还时间：请于第七天${time.substring(0, time.lastIndexOf(":"))}前归还`
					} else if (LeaseDateLimit == 14) {
						const time = ret.LeaseTimeLimit.substring(ret.LeaseTimeLimit.lastIndexOf('.') + 1);
						returnTimeDesc = `最晚归还时间：请于第十五天${time.substring(0, time.lastIndexOf(":"))}前归还`
					}
				}
				this.setData({
					returnTimeDesc
				})
			}
		})
		this.setData({
			showPopup: true
		})
	},
	onReady: function () {
		this.popPay = this.selectComponent("#popPay");
	},
	/**
	 * 生命周期函数--监听页面显示
	 */
	onShow: function () {
		this._getLeaseDetail()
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