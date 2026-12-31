const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

var showNavigator = function (page, options) {
	page.setData({
		appId: options.appId, //"wxdce05c1655ba15bd"
		path: options.path || '', //""
		params: options.params || {}, //{}
	})
}

Page(
	master.build({
		/**
		 * 页面的初始数据
		 */
		data: {
			navigationBarHeight: app.globalData.statusBarHeight + 44,
			indicatorDots: false,
			autoplay: false,
			interval: 5000,
			duration: 1000,
			swiperIndex: 0,
			swiperTitle: '',
			imgUrls: ['http://iph.href.lu/280x180', 'http://iph.href.lu/280x180', 'http://iph.href.lu/280x180'],
			groupList: [], //全列表
			ReceiveCardID: 0,
			couponList: [], //当前卡级列表
			tID: 1,
			user: {
				NickName: '',
				Avatar: '',
				CardTitle: '',
				CardPhoto: '',
				CardID: 0,
			},
			isShowAlert: false,
			couponModel: {
				cchannel: '',
				cardid: '',
				cgid: '',
				crid: '',
			},
			alert: {
				alertTitle: '',
				confirmText: '',
				cancelText: '',
				alertContent: '',
				btnType: 1,
			},
			// 券弹窗详情展示
			showTicket: false,
			ticketData: null,
			customQuanData: null,
			ticketItemCoupon: null,
			ticketItem: null
		},
		//swiper
		swiperChange(e) {
			const self = this
			if (self.data.groupList && self.data.groupList.length > 0) {
				let card = self.data.groupList[e.detail.current]
				self.setData({
					swiperIndex: e.detail.current,
					swiperTitle: card.CardTitle,
					couponList: card.CouponGroupList,
				})
			}
		},

		getCouponGroup: function () {
			var self = this
			var n = {
				MallID: app.globalData.mallId,
				CouponChannel: self.data.tID == 1 ? 27 : 28,
			}
			common.invokeAPI(app.globalData.domain + 'api/custom/XYTGH/GetGiftCouponGroup', n, {
				successCallback: function (n) {
					if (n != null && n.d != null) {
						if (n.d && n.d.length > 0) {
							for (var i in n.d) {
								let cardlist = n.d[i]
								cardlist.CardPhoto = common.formatImgUrl(cardlist.CardPhoto, 196 * 2, 126 * 2, 1, 100, '_raw')
								for (var j in cardlist.CouponGroupList) {
									let infolist = cardlist.CouponGroupList[j]
									for (var s in infolist.CouponInfoList) {
										let couponinfo = infolist.CouponInfoList[s]
										couponinfo.Icon = common.formatImgUrl(couponinfo.Icon, 168 * 2, 75 * 2, 1, 100, '_raw')
									}
								}
							}
						}
						self.setData({
							groupList: n.d,
							ReceiveCardID: n.ReceiveCardID
						})

						if (self.data.user && self.data.user.CardID) {

							if (self.data.ReceiveCardID > 0 && self.data.tID == 1) {

								for (var i in self.data.groupList) {
									let group = self.data.groupList[i]
									if (group.CardID == self.data.ReceiveCardID) {
										self.setData({
											swiperIndex: i,
											swiperTitle: group.CardTitle,
											couponList: group.CouponGroupList,
										})
									}
								}

							} else {

								for (var i in self.data.groupList) {
									let group = self.data.groupList[i]
									if (group.CardID == self.data.user.CardID) {
										self.setData({
											swiperIndex: i,
											swiperTitle: group.CardTitle,
											couponList: group.CouponGroupList,
										})
									}
								}

							}

							if (common.isNullOrEmpty(self.data.swiperTitle)) {
								let group = self.data.groupList[0]
								self.setData({
									swiperIndex: 0,
									swiperTitle: group.CardTitle,
									couponList: group.CouponGroupList,
								})
							}
						}

					}
				},
				errorCallback: function (err) {
					common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
				},
			})
		},
		//获取用户信息
		getUserAndMallCard: function () {
			var self = this
			let postData = {
				MallID: app.globalData.mallId,
			}
			common.invokeAPI(app.globalData.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
				successCallback(res) {
					if (res.d) {
						let user = self.data.user
						user.NickName = res.d.NickName
						if (!common.isNullOrEmpty(res.d.UserName)) {
							user.NickName = res.d.UserName
						}
						user.CardTitle = res.d.CardTitle
						//会员卡图片
						let imgUserCard = res.d.CardPhoto
						if (!common.isNullOrEmpty(imgUserCard)) {
							imgUserCard = common.formatImgUrl(imgUserCard, 710, 420, 0, 100, '_raw')
						} else {
							imgUserCard = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 710, 420, 0, 100, '_raw')
						}
						user.CardPhoto = imgUserCard
						user.Avatar = self.getAvatar(res.d.Avatar, 100, 100)
						user.CardID = res.d.CardTypeID
						self.setData({
							user: user,
						})

						if (self.data.groupList && self.data.groupList.length > 0) {

							if (self.data.ReceiveCardID > 0 && self.data.tID == 1) {

								for (var i in self.data.groupList) {
									let group = self.data.groupList[i]
									if (group.CardID == self.data.ReceiveCardID) {
										self.setData({
											swiperIndex: i,
											swiperTitle: group.CardTitle,
											couponList: group.CouponGroupList,
										})
									}
								}

							} else {
								for (var i in self.data.groupList) {
									let group = self.data.groupList[i]
									if (group.CardID == user.CardID) {
										self.setData({
											swiperIndex: i,
											swiperTitle: group.CardTitle,
											couponList: group.CouponGroupList,
										})
									}
								}

							}

							if (common.isNullOrEmpty(self.data.swiperTitle)) {
								let group = self.data.groupList[0]
								self.setData({
									swiperIndex: 0,
									swiperTitle: group.CardTitle,
									couponList: group.CouponGroupList,
								})
							}
						}
					}
				},
				errorCallback(err) {
					common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
				},
			})
		},
		//确认领券
		confirmGetCoupon: function (e) {
			var self = this

			let model = self.data.couponModel
			let cchannel = model.cchannel
			let cardid = model.cardid
			let cgid = model.cgid
			let crid = model.crid

			var postData = {
				MallID: app.globalData.mallId,
				CouponChannel: cchannel,
				CouponRulesID: crid,
				CouponGroupID: cgid,
				CardID: cardid,
			}

			common.invokeAPI(app.globalData.domain + 'api/custom/XYTGH/GetCouponByChannel', postData, {
				successCallback: function (n) {
					//领取成功
					let cList = self.data.couponList
					if (cList && cList.length > 0) {
						for (var i in cList) {
							let group = cList[i]
							if (group.ID == cgid) {
								group.HasBeen = 1
							}
						}
						self.setData({
							couponList: cList,
						})
						common.showToast("领取成功")
					}
				},
				errorCallback: function (err) {
					common.showToast(typeof err.e == 'undefined' ? '网络异常,请重试' : err.e)
				},
			})

		},
		//领券
		getCoupon: function (e) {
			let { cchannel, cardid, cgid, crid } = e.detail;
			let cModel = {
				cchannel, cardid, cgid, crid
			}
			this.setData({
				isShowAlert: true,
				couponModel: cModel,
			})
		},

		onShow: function () {
			var self = this
		},
		onLoad: function (_options) {
			var self = this
			if (_options && _options.t) {
				var options = _options
				let tID = options.t
				this.setData({
					tID: tID,
				})

				self.getCouponGroup()
				self.getUserAndMallCard()
			} else {
				showError('参数不正确', function () {
					wx.navigateBack({})
				})
				return false
			}
		},
		//用户头像
		getAvatar: function (avatar, w, h) {
			if (!common.isNullOrEmpty(avatar)) {
				if (avatar.indexOf('http://') == 0) {
					return avatar.replace('http:', 'https:')
				} else {
					return common.formatImgUrl(avatar, w, h)
				}
			} else {
				return common.formatImgUrl('mc/56/46/5f/b0-7d5f-4940-bb9e-a09cb3002f0b.png')
			}
		},
		//券详情
		GetRuleByPutIDs(e) {
			console.log(e)
			const { ticketitemcoupon, ticketitem } = e.currentTarget.dataset;
			this.setData({
				ticketItemCoupon: ticketitemcoupon,
				ticketItem: ticketitem
			})
			let quan = this.selectComponent("#quan");
			quan.GetRuleTemplate(ticketitemcoupon.RuleID)
		}
	})
)