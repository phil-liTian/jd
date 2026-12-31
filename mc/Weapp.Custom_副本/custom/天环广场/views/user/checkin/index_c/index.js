const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    isShowDiscountMcComfirm: false,
		rewardslistdata:[],// 所有奖品列表
		checkindata:{},// 签到数据
		ruleurl:'',// 签到规则url
		checkinresultdata:{},
    ischeckin:true,// 是否已经签到
		alertData:{},
		resultdata:{},
		activedata:[],
		isSignin: true,
		confirmBtnEventName: '',
		isshowpage:false,
		isOpenCheckIn:1,
    // checkrewardslist:[],
    rewardsdata:{},
		groupCheckedPop: false,
    groupCheckPop: false,
    checkedMall: '',
		btnStatus: false,
		memberCardListStr:'',
		isOpenMemberCard: false, // 是否限制会员等级签到
		memberCardPop: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    // 执行日历初始化
		let self = this
		this.getIsOpencheckin()
    // this.getcheckRewards();
		
		this.setData({
			ruleurl: `${self.domain}a/user/${getApp().globalData.mallId}/Checkin/Rule`,
      jifen: getApp().globalData.jifen,
		})
	},
	// 改变checkbox的状态 
	changeBtnStatus () {
		this.setData({
			btnStatus: !this.data.btnStatus,
		})
	},
  groupCheckedPopConfirm (){
    this.setData({
      groupCheckedPop: false,
    })
  },
  groupCheckPopCancel () {
    this.setData({
      groupCheckPop: false,
    })
	},
	memberCardPopConfirm (){
		this.setData({
      memberCardPop: false,
    })
	},
  groupCheckPopConfirm () {
    let btnStatus = this.data.btnStatus
    this.setData({
      groupCheckPop: false,
    })
    common.setCookie(siteCommon.Cookie_User_Checkin_Group, btnStatus ? '1' : '0')
    this.checkin()
  },
	// 返回
	goback:function (){
		if (getCurrentPages().length == 1) { // 说明当前是第一页
			common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
		  } else {
			wx.navigateBack({
			  delta: 1,
			})
		  }
	},
	// 获取是否开启签到
	getIsOpencheckin: function () {
		let self = this
		var postData = {
			MallId: getApp().globalData.mallId,
			IsCheckMemberCard: true,
		}
		wx.showLoading({
			title: '加载中',
		})
    common.invokeAPI(`${api.ApiRootUrl_User}user/CheckinBefore`, postData, {
			successCallback: function (res) {
				wx.hideLoading()
				if (res!= null && res.d != null) {			
          self.groupCheck(res)
				}else{// 请求失败默认开启
					self.getUserAndMallCard() 
				}
				// self.setData({
				// 	isOpenCheckIn: isOpenCheckIn
				// })
				
			},errorCallback:function (err){
				
				wx.hideLoading()
				if(err.m == 2054){
					self.groupCheck(err)
				}else if(err.m == 2000){
					self.setData({
						isOpenCheckIn:0,
						isshowpage:false,
					})
				}else if(err.m == 2058){
					let isOpenMemberCard = err.d.IsOpenMemberCard
					if(isOpenMemberCard){
						let memberCardListStr = err.d.MemberCardListStr
						self.setData({
							isOpenMemberCard: err.d.IsOpenMemberCard,
							memberCardListStr: memberCardListStr,
							memberCardPop: true,				
							isshowpage:true,
						})
					} 
				}
				else{
				self.getUserAndMallCard()
				// common.showToast(err.e);
				console.log('err.e',err.e)
				}
			},
		})
	},
  // 获取签到奖励预览
  getcheckRewards:function (){
    let self = this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${api.ApiRootUrl_User}User/GetCheckinRuleSummary`, postData, {
      successCallback: function (res) {
        if (res && res.d != null && res.d.RuleList != null && res.d.RuleList.length > 0){
          var data = res.d
          data.EffectTime = common.dateFormat(data.EffectTime,'yyyy.MM.dd')
          data.EffectEndTime = common.dateFormat(data.EffectEndTime, 'yyyy.MM.dd')
          for(var i in data.RuleList){
            var rewardsdata = data.RuleList[i]
            if (rewardsdata.RewardType == 1) {// 积分
              rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/6chcab6d-fcae-451f-85a1-55e64cd7a1c6.png'
              rewardsdata.title = `连续签到${rewardsdata.RewardTitle}`
              rewardsdata.subtitle = `送${rewardsdata.RewardContent}`
              rewardsdata.iconclass = '1'
            } else if (rewardsdata.RewardType == 2){// 券
              rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/69hfaa6e-0fd3-416d-baec-644493f42740.png'
              rewardsdata.title = `连续签到${rewardsdata.RewardTitle}`
              rewardsdata.subtitle = `送${rewardsdata.RewardSummary}${rewardsdata.Num}`
              rewardsdata.iconclass = '2'
            } else if (rewardsdata.RewardType == 3) {// 抽奖机会
              rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/61h2a001-b4b9-4570-ac4f-76101ac76787.png'
              rewardsdata.title = `连续签到${rewardsdata.RewardTitle}`
              rewardsdata.subtitle = `送抽奖机会${rewardsdata.Num}`
              rewardsdata.iconclass = '3'
            }
          }
          var lastdata = {
            img: 'https://i1.mallcoo.cn/sp_mall/69h0aa45-157e-4ad7-8fe1-f760fdb9d089.png',
            title: '更多签到奖励',
            subtitle: '敬请期待!',
            iconclass: '4',
            RewardType:100,
          }
          data.RuleList.push(lastdata)
          self.setData({
            rewardsdata:data,
            checkrewardslist:data.RuleList,
          })
        }

      },
    })

  },
  //
  showdetail:function (e){
    let self = this
    var data = e.currentTarget.dataset.itemdata
    
    var rewardType = data.RewardType
    var desc = '连续签到后将获得以上奖品'
    var img = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/check1.png'
    var canceltext = ''
    var btntype = 1
    var buttonName = '确定'
    var content = data.RewardContent
    if (rewardType == 1 || rewardType == 100) {// 积分
     return
    } 
    self.setData({
      isShowDiscountMcComfirm: true,
    })
    self.setData({
      alertData: { title: content, img: img, desc: desc, btnname: buttonName, canceltext: canceltext, type: btntype }, 
      confirmBtnEventName:'',

    })

  },
  groupCheck: function (res) {
    var isOpenCheckIn = res.d.IsOpenCheckin
    let isCheckInForGroup = res.d.IsCheckInForGroup
    let isOpenCheckinForGroup = res.d.IsOpenCheckinForGroup
    let isCheckIn = res.d.IsCheckIn
    // isOpenCheckinForGroup = true
    if (!isOpenCheckIn) {
      // 没有配置
    } else {// 开启签到的时候查看会员卡然后获取相关信息
      let isHideCheckinGroupPop = common.getCookie(siteCommon.Cookie_User_Checkin_Group) == '1' ? true : false
      if (isOpenCheckinForGroup) {
        if (isCheckIn) {
          this.getUserAndMallCard()
        } else {
          if (!isCheckInForGroup) {
            if (!isHideCheckinGroupPop) {
              this.setData({
                groupCheckedPop: false,
                groupCheckPop: true,
              })
              this.getUserAndMallCard(true)
            } else {
              this.getUserAndMallCard()
            }
          } else {
            this.setData({
              groupCheckedPop: true,
              groupCheckPop: false,
              checkedMall: res.d.MallName,
            })
            this.getUserAndMallCard()
          }
        }
      } else {
        this.getUserAndMallCard()
      }
    }
  },
	getUserAndMallCard: function (isGroupCheck) {
		let self = this
		var postData = {
			MallId: getApp().globalData.mallId,
		}
		common.invokeAPI(`${api.ApiRootUrl_User}user/GetUserAndMallCard`, postData, {
			successCallback: function (res) {
				if (res.d != null) {
					let info = res.d
					if (info.SyncState != 2) {
						var redirect = self.pageUrl
						var obcUrl = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
						common.goRoutePage(obcUrl, 'redirectTo')

					} else {
						self.setData({
							isshowpage:true,
						})
						self.selectComponent('#canlender').showCalendar()
            if (!isGroupCheck){
              self.checkin()
            }else{
              self.getCheckinDetail()
              self.couponList()
            }
						self.getcheckdata()
					}

				}
			},
			errorCallback: function (res) {
				// self.showError(res);
				wx.showToast({
					icon: 'none',
					duration: 2000,
					title: res.e ? res.e : res.errMsg,
				})
				wx.navigateBack({
					
				})
			},
		})
	},
	changeName (type){
		if(type == 1){
			this.setData({
				confirmBtnEventName: 'showpoint',
			})
		}else if(type == 2){
			this.setData({
				confirmBtnEventName: 'getcouponbtn',
			})
		} else if (type == 3){
			this.setData({
				confirmBtnEventName: 'golottery',
			})
		}
	},
	showpoint (){
		this.setData({ isShowDiscountMcComfirm: false })
	},
	getcouponbtn (){
		let self = this
		self.setData({ isShowDiscountMcComfirm: false })
		// self.getcoupon({ currentTarget: { dataset: { itemdata: { TranID: self.data.resultdata.TranID, PutOnID: self.data.resultdata.PutInID}}}});
    var url = `${self.domain}a/coupon/${getApp().globalData.mallId}`
    common.goRoutePage(url)
	},
	golottery (){
		let self = this
		this.setData({ isShowDiscountMcComfirm: false })
		var url = `${self.domain}a/lottery/${getApp().globalData.mallId}?biid=${self.data.resultdata.LotteryID}`
		common.goRoutePage(url)
	},
	getcheckdata:function (){
		let self = this
		var postData = {
			MallID: getApp().globalData.mallId,
			UserID:15264,
		}
		var url = `${api.ApiRootUrl_User}` + 'User/GetUserCheckInList'

		common.invokeAPI(url, postData, {
			successCallback: function (res) {
				if (res != null && res.m == 1 && res.d != null) {
					 var data = res.d
					 var list =[]
           for(var i=data.length-1;i>=0; i--){
						 var datelist = common.dateFormat(data[i].CheckInTime, 'yyyy-MM-dd')
             list.push(datelist)
					 }
					 self.setData({
						 activedata:list,
					 })

					self.selectComponent('#canlender').showCalendar()
					// self.showCurCheckin(res.d.RewardType, res.d.TranID, res.d.PutInID, res.d.Content, res.d.LotteryCount, res.d.LotteryID, res.d.Desc, res.d.IsGiveSucess);//签到ID
					// self.setData({
					// 	ischeckin: false,
					// 	resultdata: res.d,
					// 	isShowDiscountMcComfirm: true
					// })common.dateFormat(item2.OverdueTime, 'yyyy-MM-dd HH:mm')

				}
				// self.getCheckinDetail();
				// self.couponList();
			},
			// errorCallback: function (res) {
			// 	self.setData({
			// 		ischeckin: true
			// 	})
			// 	self.getCheckinDetail();
			// 	self.couponList();
			// }
		})
	},
	checkin:function (){
		let self = this 
		var postData = {
			MallID: getApp().globalData.mallId,
		}
        var url = `${api.ApiRootUrl_User}` + 'User/CheckinV2'

		common.invokeAPI(url, postData, {
			successCallback: function (res) {
			if (res != null && res.m == 1 && res.d != null) {
            self.showCurCheckin(res.d.RewardType, res.d.TranID, res.d.PutInID, res.d.Content, res.d.LotteryCount, res.d.LotteryID, res.d.Desc, res.d.IsGiveSucess, res.GetCouponResponse)// 签到ID
					self.setData({
						ischeckin: false,
						resultdata: res.d,
					})
					self.changeName(res.d.RewardType)
 
				}
				self.getCheckinDetail()
				self.couponList()
			},
			errorCallback: function (res) {
        // wx.showToast({
        //   icon: 'none',
        //   duration: 2000,
        //   title: "恭喜您\r\n签到成功"
        // });
				self.setData({
					ischeckin: true,
				})
				self.getCheckinDetail()
				self.couponList()
			},
		})

	},
	// 签到弹框
  showCurCheckin: function (rewardType, tranID, putOnID, content, lotterycount, lotteryID, Desc, isgivesucess, couponResponse) {
		var buttonName = ''
		let self = this
		if ((rewardType != 1 && rewardType != 2 && rewardType != 3) || isgivesucess == false) {
			// 本次签到无奖励
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: '恭喜您\r\n签到成功',
      })
			return
		}
    let showDiscountMcComfirm = true
		var desc = Desc
    var title =''
		var img = ''
		var canceltext=''
		var btntype = 2
		if (rewardType == 1) {// 积分
			buttonName = '确定'
      content = `恭喜您获得${content}${getApp().globalData.jifen}`
			img = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/check3.png'
			btntype = 1
		} else if (rewardType == 2) {// 券
			// desc = content;
			// content= "恭喜您获得" + content;
      if (couponResponse != null){
        if (couponResponse.m == 1){
          buttonName = '查看券包'
          img = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/check2.png'
          canceltext = '取消'
          btntype = 2
        }else{
          showDiscountMcComfirm = false
          if (common.isNullOrEmpty(couponResponse.e)) {
            common.showToast('领券失败')
          }
          else {
            common.showToast(`领券失败，${couponResponse.e}`)
          }
        }
      }else{
        showDiscountMcComfirm = false
        common.showToast('领券失败')
      }
		}else if (rewardType == 3) { // 抽奖
			buttonName = '去抽奖'
			img = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/check1.png'
			canceltext = '取消'
			btntype = 2
			content='恭喜您获得抽奖机会'
			desc = `${lotterycount}次抽奖机会`
		}
		self.setData({
      isShowDiscountMcComfirm: showDiscountMcComfirm,
			alertData: { title: content, img: img, desc: desc, btnname: buttonName, canceltext: canceltext,type:btntype},
		})

	},
	// 连续签到天数、日期、签到总积分
	getCheckinDetail: function () {
		let self = this
		var postData = {
			MallID: getApp().globalData.mallId,
		}
		var url = `${api.ApiRootUrl_User}`  + 'User/GetCheckinDetail'
		common.invokeAPI(url, postData, {
			successCallback: function (res) {
				if (res != null && res.m == 1 && res.d != null) {
					var d = res.d
          if (common.isNullOrEmpty(d.CheckinBonusSum)){
            d.CheckinBonusSum = 0
          }
          if (common.isNullOrEmpty(d.ContinueDay)){
            d.ContinueDay = 0
          }
          self.setData({
            checkindata:d,
					})
				}else{
          self.setData({
            checkindata: { CheckinBonusSum: 0, ContinueDay:0},
          })
        }
			},
		})
	},

	couponList: function () {// 券列表页面
	  let self = this
		var postData = {
			MallID: getApp().globalData.mallId,
			pageIndex: 1,
			pageSize: 100,
		}
		var url = `${api.ApiRootUrl_User}`  + 'User/GetRewardList'

		common.invokeAPI(url, postData, {
			successCallback: function (res) {
				if (res != null) {
					if (res.d == null || res.d.length == 0) {// 没数据
					
					}
					else if (res.d.length > 0) {// 有数据时
					  var data = res.d
						for (var i in data){
							var strdata = data[i].CheckinDateString
							strdata = strdata.replace(/\./g, '-')
							data[i].CheckinDateString = strdata // common.dateFormat(data[i].CheckinDateString, 'yyyy-MM-dd');
							if (data[i].RewardType == 1){// 领积分
								
							} else if (data[i].RewardType == 3){// 抽奖
								var url = `${self.domain}a/lottery/${getApp().globalData.mallId}?biid=${data[i].LotteryID}`
								data[i].url = url
							} else if (data[i].RewardType == 2) {// 券 或者直接领取
								var url = `${self.domain}a/coupon/${getApp().globalData.mallId}`// + "/MyCoupon/Details?couponID=" + data[i].CouponID;
								data[i].url = url
								data[i].Name = common.isNullOrEmpty(data[i].Name) ? '' : data[i].Name
								data[i].SubTitle = common.isNullOrEmpty(data[i].SubTitle) ? '' : data[i].SubTitle
								var iconTypeName = data[i].IconTypeName
                data[i].defaultShopLogo = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${(iconTypeName == '停') ? 'logo2' : 'logo'}.png`
								if (iconTypeName == '代') {
									data[i].typeName = '代金券'
									data[i].icon = 'ptag-1'
								}
								else if (iconTypeName == '折') {
									data[i].typeName = '折扣券'
									data[i].icon = 'ptag-2'
								}
								else if (iconTypeName == '兑') {
									data[i].typeName = '兑换券'
									data[i].icon = 'ptag-3'
								}
								else if (iconTypeName == '惠') {
									data[i].typeName = '优惠券'
									data[i].icon = 'ptag-4'
								}
								else if (iconTypeName == '停') {
									data[i].typeName = '停车券'
									data[i].icon = 'ptag-5'
								}
								else if (iconTypeName == '团') {
									data[i].typeName = '团购券'
									data[i].icon = 'ptag-6'
								}
							}
					  }
						self.setData({
							rewardslistdata:data,
						})
					}
				}

			},
		})
	},

	// 领取券
	getcoupon:function (e){
		let self = this
		var currentdata = e.currentTarget.dataset.itemdata
		if (common.isNullOrEmpty(currentdata.TranID) || common.isNullOrEmpty(currentdata.PutOnID)) {
			common.showToast('签到id或投放id为空')
			return
		}
		var postData = {
			MallID: getApp().globalData.mallId,
			TranID: currentdata.TranID,
			PutOnID: currentdata.PutOnID,
			IsFromWX: false,
		}
		var url = `${api.ApiRootUrl_User}` + 'User/GetCoupon'
		common.invokeAPI(url, postData, {
			successCallback: function (res) {
				if (res == null) {
					common.showToast('领券失败')
				}
				else if (res.m != 1) {
					if (common.isNullOrEmpty(res.e)) {
						common.showToast(`领券失败(${res.m})`)
					}
					else {
						common.showToast(`领券失败，${res.e}(${res.m})`)
					}
				} else {
					self.setData({
						pageIndex:1,
					})
					self.checkin()
					// window.location.reload();
					// detail.couponList();
				}
			},errorCallback:function (res){
				common.showToast(res.e)
			},
		})

	},
	getSelectData:function (){

	},
	
	// 查看更多
	getmorerewards:function (){
		common.goRoutePage(`${this.domain}a/user/${getApp().globalData.mallId}/checkin/list`)
	},
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {},

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {},

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {},

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {},

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {},

  archpop: function () {
    this.setData({ isShowDiscountMcComfirm: true })
  },

  cancel (e){
    console.log(e)
    this.setData({ isShowDiscountMcComfirm: false })
		
  },
}))
