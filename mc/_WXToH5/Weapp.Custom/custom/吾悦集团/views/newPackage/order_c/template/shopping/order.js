const common = require("../../../../../utils/common.js");
const data = {
  loading: false,//加载状态
		pi:1,
		pc:1,
		ps:10,
		//currentorderType: 0,//全部0:全部，1：待付款，2：待发货，3：待收货，4：已收货，5：待评价)
		airline: '',//客服
		mallconfigdata: 0,
		orderStatus: 0,
		loadmsg: "加载中",
		dataNone: "none",
		_loadlist: true, //是否加载列表，如果列表已到达尾部，不需要再加载
		listdata: [],//列表数据
		navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
		windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
		expriemData: '',
		time: {},//倒计时时间
		dateNow: 0, //服务器当前时间
		timeDiff: 0, //服务器当前时间与手机当前时间差
		intervalStarted: false, //定时器是否开启
		setTimeInterval: "",
		statusText: "",//订单状态
		statusClass: "",//订单状态颜色
		categories: [
				{
				Id: 0,
				Name: "全部",
			}, {
				Id: '1',
				Name: "待付款",
			},
			{
				Id: '3',
				Name: "待收货",
			},
			{
				Id: '6',
				Name: "售后",
			},
      {
        Id: '4',
        Name: "已收货",
      },
      {
        Id: '5',
        Name: "待评价",
      }
		],
		indexNum: 0,
		title: '',
		content: '',
		showCancel: false,
		alertOrderid:'',//取消订单确认收货时候用到的orderid  
		confirmType: 0,// 弹框类型 1 取消订单 2.确认收货，
		toastCodeData:{},//提货码数据
		showCodeToast: false,//提货码弹框 
		mnot:0,//其他页面跳转到订单列表的参数 分别对应categories的分类  
		posterdata:{},//邀请好友信息
};
const fn = {
  getList: function (first) { //first:是否初次加载
		let self = this;
		if (!this.data._loadlist) {
			return
		}
		var postData = {
			_mid: getApp().globalData.mallId,
			pi: self.data.pi,
			ps: self.data.ps,
			orderType: self.data.orderStatus
		};
		this.setData({
			loading: true
		});
		var url = self.domain + 'api/shopping/order/GetList?_mid=' + getApp().globalData.mallId + '&pi=' + self.data.pi + "&ps=" + self.data.ps + "&orderType=" + self.data.orderStatus 
		common.invokeAPI(url, {}, {
			successCallback: function (res) {
				var list = null;//订单List
				if (res != null && res.d != null)
					list = res.d;
				if (list == null) {
					let loadmsg;
					let dataNone = "none";
					if (first) {
						loadmsg = "";
						dataNone = "display";
					} else {
						loadmsg = "以上为全部";
					}
					self.setData({
						_loadlist: false,
						loadmsg: loadmsg,
						dataNone: dataNone
					})
				} else {
					let loadmsg;
					let dataNone = "none";
					if (list.length == 0) {
						if (first) {
							loadmsg = "";
							dataNone = "display";
						} else {
							loadmsg = "以上为全部";
						}
						self.setData({
							loadmsg: loadmsg,
							dataNone: dataNone,
						})
					} else {
						if (list.length < self.data.ps) {
							self.setData({
								_loadlist: false,
								loadmsg: "以上为全部",
							})
						}
						self.handel(list);
						self.data.pi += 1;
					}
				}
				self.handleInterval();
				self.setData({
					loading: false,
					pi:self.data.pi
				})
			}, 
			errorCallback: function (err) {
				common.showToast(err.e);
			}
		})

	},
	handel: function (data) {
		let self = this;
		// var bindButton = false;
	  var list = self.data.listdata;
		var itemlist = data;
		let dateServer = +new Date(itemlist[0].ServerTime);
		let timeDiff = Date.now() - dateServer;
		//console.log(JSON.stringify(result));
		self.setData({
			timeDiff: timeDiff,
			dateNow: Date.now() - timeDiff
		})
		for (var i in itemlist) {
			var orderhref = "";
			var remaintime = +new Date(itemlist[i].PayRemainTime);
			if (itemlist[i].OrderStatus == 1) {
				orderhref = self.domain + "a/shopping/" + getApp().globalData.mallId + "/Order/Detail?orderTradeId=" + itemlist[i].OrderTradeID;
			} else {
				orderhref = self.domain + "a/shopping/" + getApp().globalData.mallId + "/Order/Detail?orderId=" + itemlist[i].ID;
			}

			itemlist[i].orderhref = orderhref;
			//聚合售后内容
			// var urlApplyRefund ='';
			// var refundBtnDesc ='';
			// var urlApplyRefundDetail ='';
			for (var j in itemlist[i].ShopIDList){
				var ShopID = itemlist[i].ShopIDList[j];
				for (var m in itemlist[i].ShopOrderDetailDic[ShopID]){
					var orderDetail = itemlist[i].ShopOrderDetailDic[ShopID][m];
					var urlold = "i1.mallcoo.cn/";
					var url = orderDetail.Photo;
					if (url.indexOf(urlold) != -1) {
						url = url.substring(url.indexOf(urlold) + urlold.length);
					}
					orderDetail.img = common.formatImgUrl(url, 71 * 2, 65 * 2, 1,100);
					orderDetail.Price = parseFloat(orderDetail.Price).toFixed(2);
					orderDetail.Bonus = parseFloat(orderDetail.Bonus).toFixed(2);
				}
			} 
			itemlist[i].TotalPrice = parseFloat(itemlist[i].TotalPrice).toFixed(2);
			itemlist[i].TotalPoints = parseFloat(itemlist[i].TotalPoints).toFixed(2);
			itemlist[i].PostFee = parseFloat(itemlist[i].PostFee).toFixed(2);
			if (itemlist[i].ExpressComCode != null && itemlist[i].ExpressComCode != "" && itemlist[i].ExpressNumber != null && itemlist[i].ExpressNumber != "") {
				var urlExpressList = self.domain + "a/shopping/" + getApp().globalData.mallId + "/Express/ExpressList?orderId=" + itemlist[i].ID;
				itemlist[i].urlExpressList = urlExpressList;
			}
			var commenturl ='';
			if (itemlist[i].OrderStatus == 8 && !itemlist[i].IsComment ) {
				 commenturl = self.domain + "a/shopping/" + getApp().globalData.mallId + "/Product/CommentAdd?orderId=" + itemlist[i].ID;
			}
			itemlist[i].commenturl = commenturl;
			var dealStatusClass = '';
			switch (itemlist[i].OrderStatus) {
				case 1://待支付
					dealStatusClass = 'waitpay';
				 break;
				case 2://2已经支付 4已经发货
				case 4:
					dealStatusClass = 'waitreceiv';
					break; 
				case 5://5退款申请中 退款审核失败
					dealStatusClass = 'aftersale';
					break; 
			}
			if((itemlist[i].OrderStatus == 2 || itemlist[i].OrderStatus == 3 || itemlist[i].OrderStatus == 4 ) && itemlist[i].GroupOrderStatus == 3){
				dealStatusClass = 'haspayed';
			}
			if(itemlist[i].OrderType==2){
				if(itemlist[i].OrderStatus ==2 && itemlist[i].GroupOrderStatus==2){
					//黄色
					dealStatusClass = 'waitreceiv';
				}else if(itemlist[i].GroupOrderStatus==4 && (itemlist[i].OrderStatus ==3 || itemlist[i].OrderStatus ==2) && (itemlist[i].IsRefunding ==true || (itemlist[i].IsAllRefund ==true  &&itemlist[i].IsRefunding==false))){
					 //红色
					 dealStatusClass = 'aftersale';
				}else if(itemlist[i].GroupOrderStatus==3 && ( ((itemlist[i].orderStatus==2 || itemlist[i].orderStatus ==3 ) && itemlist[i].IsRefund==false && itemlist[i].IsRefunding==false) || itemlist[i].orderStatus==4) ){
					//绿色
					dealStatusClass = 'haspayed';
				}
}
			itemlist[i].dealStatusClass = dealStatusClass;
      
			//再次购买跳转到
			//itemlist[i].buyagainurl = '';
			list.push(itemlist[i]);
			
		}

		self.setData({
			listdata:list
		})
		
	},
   //提货券
  pickUpCode:function(e){
    let self = this;
    var oid = e.currentTarget.dataset.oid;
    self.setData({
      showCodeToast: true,
    })
    var url = self.domain + 'api/shopping/Coupon/GetCoupon?_mid=' + getApp().globalData.mallId + '&oid=' + oid ;
    common.invokeAPI(url, {}, {
      successCallback: function (res) {
        if (res.m == 1 && res.d && res.d.Coupon){
          var data = res.d.Coupon ;
          // self.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + qrCode + "&w=440&h=440"
          data.VCode_href = self.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + data.VCode + "&w=440&h=440";
           self.setData({
             toastCodeData:data
           })
        }
      }
    });

  },
	//获取商场客服配置
	getMallConfig: function () {
		let self = this;
		//var postData = { id: self.data.id, _mid: getApp().globalData.mallId };
		common.invokeAPI(self.domain + 'api/shopping/Config/GetMallConfigByMallID?_mid=' + getApp().globalData.mallId, {}, {
			successCallback: function (res) {
				if (res != null && res.d != null) {
					if (!common.isNullOrEmpty(res.d.CustServiceStatus) && res.d.CustServiceStatus == 1) {
						self.setData({
							airline: self.domain + "a/shopping/" + getApp().globalData.mallId + "/CustomerService",
							mallconfigdata: res.d.CustServiceStatus
						})
					}

				}

			}
		})
	},
	//取消订单跟确认收货弹框
	hideRefuseConModal: function (e) {

		let self = this;
		if (e.type == "cancelCallBack") {
			self.setData({
				showCancel: false,
			})
			return;
		}
		if (self.data.confirmType == 2) {
			// 确认收货
			var orderTradeId = self.data.alertOrderid;
			var url = self.domain + 'api/shopping//Order/ConfirmReceive?_mid=' + getApp().globalData.mallId + '&orderId=' + orderTradeId;
			common.invokeAPI(url, {}, {
				successCallback: function (res) {
					if (res.m == 1) {
						wx: wx.showToast({
							title: '确认收货成功',
							icon: '',
							image: '',
							duration: 10,
							mask: true,
							success: function (res) {
								self.setData({
									_loadlist: true,
									dataNone: "none",
									pi: 1,
									ps: 10,
									loadmsg: "",
									listdata: [], //清空列表
									confirmType:0,
									showCancel: false,
								})
								self.getList(true);
							},
							fail: function (res) { },
							complete: function (res) { },
						})
						// dialog("取消成功", function () {
						// 	orderList.initData();
						// });
					}
					else {
						common.showToast(res.e);
						//dialog(res.e);
					}
				}
			});
		}

		if (self.data.confirmType == 1) {
			//取消订单
			var orderTradeId = self.data.alertOrderid;
			var url = self.domain + 'api/shopping//Order/CancelOrder?_mid=' + getApp().globalData.mallId + '&orderTradeId=' + orderTradeId
			common.invokeAPI(url, {}, {
				successCallback: function (res) {
					if (res.m == 1) {
						wx: wx.showToast({
							title: '取消成功',
							icon: '',
							image: '',
							duration: 10,
							mask: true,
							success: function (res) {
								self.setData({
									_loadlist: true,
									dataNone: "none",
									pi: 1,
									ps: 10,
									loadmsg: "",
									listdata: [], //清空列表
									confirmType: 0,
									showCancel: false,
								})

								self.getList(true);

							},
							fail: function (res) { },
							complete: function (res) { },
						})
						// dialog("取消成功", function () {
						// 	orderList.initData();
						// });
					}
					else {
						common.showToast(res.e);
						//dialog(res.e);
					}
				}
			});

		}


	},
	//确认收货
	confirmReceive:function(e){
		var self = this;
		var orderTradeId = e.currentTarget.dataset.orderid;
		self.setData({
			showCancel: true,
			title: '提示',
			content: '确认已收货？',
			confirmType: 2,
			alertOrderid:orderTradeId
		})
	},
  //取消订单
	btnCanleOrder:function(e){
		var self = this;
		var orderTradeId = e.currentTarget.dataset.orderid;
		self.setData({
			showCancel: true,
			title: '提示',
			content: '确认取消订单？',
			confirmType: 1,
			alertOrderid: orderTradeId
		})
	},
  // 再次购买
	buyagain:function(e){
		let self = this;
		var shopOderDetailList = e.currentTarget.dataset.shopitem;
		var oderShoplist=[];
		for(var i in shopOderDetailList){
       var data = shopOderDetailList[i];
			var listdata = { 'propertyValueIds': data.PropertyValueIds, productId: data.ProductID, quantity: data.Quantity};
			oderShoplist.push(listdata);
		}
		
		var url = self.domain + 'api/shopping/Userinfo/AddShoppingCartBatch?_mid=' + getApp().globalData.mallId + "&sid=" + shopOderDetailList[0].ShopID + "&itemsStr=" + JSON.stringify(oderShoplist); 
		common.invokeAPI(url, {}, {
			successCallback: function (result) {
				if (result.m == 1) {
					common.goRoutePage(self.domain + "a/shopping/" + getApp().globalData.mallId + "/user/shoppingcart");
				} else {
					common.showToast(res.e);
				}

			}, errorCallback: function (res) {
				common.showToast(res.e);
			}
		})
	},
	//处理定时器
	handleInterval: function () {
		if (this.data.listdata == null || this.data.listdata.length == 0) {
			return;
		}
		if (this.data.intervalStarted) {
			return;
		}
		this.setData({
			intervalStarted: true,
		});
		//todo 开启定时器
		this.timeInterval();
	},
	timeInterval: function () {
		var self = this;
		var setTimeInterval = setInterval(function () {
			self.countdown();
		}, 1000);
		self.setData({
			setTimeInterval: setTimeInterval
		});
	},
	countdown: function () {

		let list = this.data.listdata;
		let self = this;
		//var now = +new Date();
		let dateNow = +new Date() - self.data.timeDiff;// +new Date();// +new Date(order.ServiceTimestamp * 1000);//ServiceTimestamp +new Date();
		if (list.length == 0)
			return;
		for (var i in list) {
			var order = list[i];
			switch (order.OrderStatus) {
				case 1://待支付
					var exprietime = +new Date(order.PayRemainTime);
					var severtime = +new Date(order.ServerTime);
					console.log('剩余时间' + (exprietime - dateNow) / 1000 );
					if (dateNow < exprietime  ) {
						order.statusText = '待支付';
						order.statusClass = 'cor-blue';
						var leftTime = (exprietime - dateNow)/1000 ;
						var s = parseInt(leftTime % 60);//秒
						var m = parseInt(leftTime / 60 % 60);//分
						let time = {
							minute: m,
							second: s
						};
						order.time = time;
						//dateNow += 1000;
					} else {
						//self.getList();
						//clearInterval(self.data.setTimeInterval)
						//list.splice(i,1);
						order.OrderStatus = 12,
						order.OrderStatusName = '交易关闭',
						order.dealStatusClass = '';
					}
					
					break;
			}
			list[i] = order;
		}
		
		if (list.length > 0) {
			this.setData({
				listdata: list,
				dateNow: dateNow,
			});
		} else {
			this.setData({
				loadmsg: '',
				dataNone: "display"
			})
		}


	},

	//订单状态按钮点击
	orderstateBtnClicked: common.throttle(function (e) {
		var self = this;
		var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum;
		var status = self.data.categories[navigitionIndex].Id;
		this.setData({
			indexNum: navigitionIndex,
			orderStatus: status,
			_loadlist: true,
			dataNone: "none",
			pi:1,
			ps:10,
			loadmsg: "",
			listdata: [] //清空列表
		})
		if (e != undefined) {
			this.getList(true);
		}
  }, 300),
  loadMore: function () {
		//console.log("loadMore");
		this.getList(false);
  },
  //关闭
closepal: function () {
	this.setData({
		isShowpop: false,
	})
},
//邀请好友
sharepop:function(e){
	self.setData({
		posterdata:{
		 Bonus:detail.InvitePoint,
		 SkuPrice:detail.InvitePrice,
		 MarketPrice:detail.InviteMarketPrice,
		 Name: detail.OrderDetailSModelList[j].ProductName,//商品名称
		 goodsImg:common.formatImgUrl(url,750, 750, 4, 80, 'jpg'),//商品图片
		 miniQrcode:self.domain + 'a/liteapp/api/WxMiniAppCode/GetWxaCodeUnlimit2?appid=' + getApp().globalData.appId + '&path=' + encodeURIComponent(miniurl),//分享链接地址
		 bImg:'https://i1.mallcoo.cn/sp_mall/6fnc1aad-454f-40ff-8462-5a962b4a222e.png',//爆款图标
		 shopID:detail.OrderDetailSModelList[j].ShopID//商户id
	 }
	})
}
}
const expObjShopping = {
  data,
  fn
}
module.exports = expObjShopping
