const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const siteCommon = require('../../../../utils/config/site.js')
const api = require('../../../../utils/config/api.js')
const { getLocationPoint } = require('../../../../utils/util/locationUtil.js')
let handCheckin = false
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      menuHeight:0,
      statusBarHeight:getApp().globalData.statusBarHeight,
      navigationBarHeight: getApp().globalData.statusBarHeight + 40,
      isShowDiscountMcComfirm: false,
      rewardslistdata: [], //所有奖品列表
      checkindata: {}, //签到数据
      ruleurl: '', //签到规则url
      checkinresultdata: {},
      ischeckin: null, //是否已经签到
      alertData: {},
      resultdata: {},
      activedata: [],
      isSignin: true,
      confirmBtnEventName: '',
      isOpenCheckIn: 1,
      checkrewardslist: [],
      rewardsdata: {},
      groupCheckedPop: false,
      groupCheckPop: false,
      groupTips: '',
      checkedMall: '',
      btnStatus: false,
      memberCardListStr: '',
      isOpenMemberCard: false, //是否限制会员等级签到
      memberCardPop: false,
      checkinTypeName: '',
      isLogin: false,
      recommendData: '', //推荐位
      location: {},
      isshowqwpop: false, //是否显示企微提示弹框
      wecomdata: {}, //企微配置

      isinterednum: 1, //为了等加好企微后返回页面延迟拿到加企微状态设置的因为接口返回比较慢
      signInText:'', //签到提示文字
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      let isLogin = this.data.isLogin
      isLogin = common.isLogin() ? true : false
      this.setData({
        isLogin,
        ruleurl: this.domain + 'a/user/' + getApp().globalData.mallId + '/Checkin/Rule',
        jifen: getApp().globalData.jifen,
      })
      this.setMenuHeight()
    },

    //获取推荐位
    getRecommend: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 110,
        RefID: '',
        SubModuleID: 1101,
      }
      common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            res.d.Photo = common.formatImgUrl(res.d.Photo, 750, 200, 1, 100, '_raw')
            res.d.ResUrlModelList.forEach(item => {
              var imgUrl = common.formatImgUrl(item.Photo, 750, 200, 1, 100, '_raw')
              console.log(imgUrl, 'imgUrl')
              item.Photo = imgUrl
            })

            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      })
    },

    //改变checkbox的状态
    changeBtnStatus() {
      this.setData({
        btnStatus: !this.data.btnStatus,
      })
    },
    groupCheckedPopConfirm() {
      this.setData({
        groupCheckedPop: false,
      })
    },
    groupCheckPopCancel() {
      this.setData({
        groupCheckPop: false,
      })
    },
    memberCardPopConfirm() {
      this.setData({
        memberCardPop: false,
      })
    },
    locateoverPopConfirm() {
      this.setData({
        locateoverPop: false,
      })
    },
    groupCheckPopConfirm() {
      let btnStatus = this.data.btnStatus
      this.setData({
        groupCheckPop: false,
      })
      common.setCookie(siteCommon.Cookie_User_Checkin_Group, btnStatus ? '1' : '0')
      this.checkin()
    },
    //返回
    goback: function() {
      if (getCurrentPages().length == 1) {
        //说明当前是第一页
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },

    //获取是否关注企微
    getIsFollowWecom(callback) {
      var postData = {
        MallId: getApp().globalData.mallId,
        IsCheckMemberCard: true,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'Checkin/FollowStatusForWecom', postData, {
        successCallback: res => {
          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            this.setData({
              IsFollowedUserForWecom: result.IsFollowedUserForWecom,
            })
            console.log('IsFollowedUserForWecom', this.data.IsFollowedUserForWecom)
          }
          callback()
        },
      })
    },

    //获取是否开启签到
    //会强登，带用户信息的
    getIsOpencheckin: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        IsCheckMemberCard: true,
      }
      wx.showLoading({
        title: '加载中',
      })
      common.invokeAPI(api.ApiRootUrl_User + 'user/CheckinBefore', postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res != null && res.d != null) {
            self.groupCheck(res)
          } else {
            //请求失败默认开启
            self.getUserAndMallCard()
          }
        },
        errorCallback: err => {
          wx.hideLoading()
          if (err.m == 2054) {
            self.groupCheck(err)
          } else if (err.m == 2000) {
            self.setData({
              isOpenCheckIn: 0,
            })
          } else if (err.m == 2058) {
            let isOpenMemberCard = err.d.IsOpenMemberCard
            if (isOpenMemberCard) {
              let memberCardListStr = err.d.MemberCardListStr
              self.setData({
                isOpenMemberCard: err.d.IsOpenMemberCard,
                memberCardListStr: memberCardListStr,
                memberCardPop: true,
              })
            }
          } else {
            self.getUserAndMallCard()
            console.log('err.e', err.e)
          }
        },
      })
    },
    // 获取签到奖励预览
    getcheckRewards: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'User/GetCheckinRuleSummary', postData, {
        successCallback: res => {
          if (res && res.d != null && res.d.RuleList != null && res.d.RuleList.length > 0) {
            var data = res.d
            data.EffectTime = common.dateFormat(data.EffectTime, 'yyyy.MM.dd')
            data.EffectEndTime = common.dateFormat(data.EffectEndTime, 'yyyy.MM.dd')
            for (var i in data.RuleList) {
              var rewardsdata = data.RuleList[i]
              if (rewardsdata.RewardType == 1) {
                //积分
                rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/74wf1de9-e334-4d25-bac9-1df07ae6ed90.png'
                rewardsdata.title = this.data.checkinTypeName + '签到' + rewardsdata.RewardTitle
                rewardsdata.subtitle = '送' + rewardsdata.RewardContent
                rewardsdata.iconclass = '1'
              } else if (rewardsdata.RewardType == 2) {
                //券
                rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/69hfaa6e-0fd3-416d-baec-644493f42740.png'
                rewardsdata.title = this.data.checkinTypeName + '签到' + rewardsdata.RewardTitle
                rewardsdata.subtitle = '送' + rewardsdata.RewardSummary + rewardsdata.Num
                rewardsdata.iconclass = '2'
              } else if (rewardsdata.RewardType == 3) {
                //抽奖机会
                rewardsdata.img = 'https://i1.mallcoo.cn/sp_mall/61h2a001-b4b9-4570-ac4f-76101ac76787.png'
                rewardsdata.title = this.data.checkinTypeName + '签到' + rewardsdata.RewardTitle
                rewardsdata.subtitle = '送抽奖机会' + rewardsdata.Num
                rewardsdata.iconclass = '3'
              }
            }
            var lastdata = {
              img: 'https://i1.mallcoo.cn/sp_mall/70w714e5-649e-4767-a6ee-9b8c1ffa40f2.png',
              title: '更多签到奖励',
              subtitle: '敬请期待!',
              iconclass: '4',
              RewardType: 100,
            }
            data.RuleList.push(lastdata)
            let signInText = ''
            if(res.d.CheckinRuleDescribe){
                const str = res.d.CheckinRuleDescribe
                const reg = />[^<]+</g;
                signInText = str.match(reg)?.map(s => s.slice(1, -1).trim()).filter(Boolean).toString();
            }
            
            self.setData({
              rewardsdata: data,
              checkrewardslist: data.RuleList,
              signInText
            })
          }
        },
      })
    },
    showdetail: function(e) {
      let self = this
      var data = e.currentTarget.dataset.itemdata

      var rewardType = data.RewardType
      var desc = this.data.checkinTypeName + '签到后将获得以上奖品'
      var img = 'https://i1.mallcoo.cn/sp_mall/6cu952d4-6dee-4c81-8542-221f80eb5707.png'
      var canceltext = ''
      var btntype = 1
      var buttonName = '确定'
      var content = data.RewardContent
      if (rewardType == 1 || rewardType == 100) {
        //积分
        return
      }
      self.setData({
        isShowDiscountMcComfirm: true,
      })
      self.setData({
        alertData: { title: content, img: img, desc: desc, btnname: buttonName, canceltext: canceltext, type: btntype },
        confirmBtnEventName: '',
      })
    },
    groupCheck: function(res) {
      var isOpenCheckIn = res.d.IsOpenCheckin
      let isCheckInForGroup = res.d.IsCheckInForGroup
      let isOpenCheckinForGroup = res.d.IsOpenCheckinForGroup
      let isCheckIn = res.d.IsCheckIn
      let groupTips = res.d.GroupTips
      if (!isOpenCheckIn) {
        //没有配置
      } else {
        //开启签到的时候查看会员卡然后获取相关信息
        let isHideCheckinGroupPop = common.getCookie(siteCommon.Cookie_User_Checkin_Group) == '1' ? true : false
        if (isOpenCheckinForGroup) {
          if (isCheckIn) {
            this.getUserAndMallCard()
          } else {
            if (!isCheckInForGroup) {
              if (!isHideCheckinGroupPop) {
                this.setData({
                  groupCheckedPop: false,
                  groupTips,
                  groupCheckPop: true,
                })
                this.getUserAndMallCard(true)
              } else {
                console.log('~~~~~~~~~~~~~~~~')
                this.getUserAndMallCard()
              }
            } else {
              this.setData({
                groupCheckedPop: true,
                groupCheckPop: false,
                groupTips: '',
                checkedMall: res.d.MallName,
              })
              this.getUserAndMallCard()
            }
            // this.selectComponent('#canlender').showCalendar()  //签到完  刷新日历
          }
        } else {
          this.getUserAndMallCard()
        }
      }
    },
    getUserAndMallCard: function(isGroupCheck) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(api.ApiRootUrl_User + 'user/GetUserAndMallCard', postData, {
        successCallback: res => {
          if (res.d != null) {
            let info = res.d
            if (info.SyncState != 2) {
              var redirect = self.pageUrl
              var obcUrl = self.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirect)
              common.goRoutePage(obcUrl, 'redirectTo')
            } else {
              self.selectComponent('#canlender').showCalendar()
              console.log('获取用户信息成功')
              if (!isGroupCheck && handCheckin) {  //取消自动签到 添加一个变量 在签到 tap事件控制
                self.checkin()
              } else {
                self.getCheckinDetail()
                self.couponList()
              }
              self.getcheckdata()
            }
          }
        },
        errorCallback: res => {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          wx.navigateBack({})
        },
      })
    },
    changeName(type) {
      console.log(type)
      if (type == 1) {
        this.setData({
          confirmBtnEventName: 'showpoint',
        })
      } else if (type == 2) {
        this.setData({
          confirmBtnEventName: 'getcouponbtn',
        })
      } else if (type == 3) {
        this.setData({
          confirmBtnEventName: 'golottery',
        })
      }
    },
    showpoint() {
      this.setData({ isShowDiscountMcComfirm: false })
    },
    getcouponbtn() {
      this.setData({ isShowDiscountMcComfirm: false })
      var url = this.domain + 'a/coupon/' + getApp().globalData.mallId
      common.goRoutePage(url)
    },
    golottery() {
      let url = ''
      let resultdata = this.data.resultdata
      this.setData({ isShowDiscountMcComfirm: false })
      if (resultdata.LotteryVersion == 2 && !common.isNullOrEmpty(resultdata.LotteryUrl)) {
        url = resultdata.LotteryUrl
      } else {
        url = this.domain + 'a/lottery/' + getApp().globalData.mallId + '?biid=' + resultdata.LotteryID + '&_needLogin=1'
      }
      common.goRoutePage(url)
    },
    getcheckdata: function() {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        UserID: 15264,
      }
      var url = api.ApiRootUrl_User + '' + 'User/GetUserCheckInList'

      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res != null && res.m == 1 && res.d != null) {
            var data = res.d
            var list = []
            for (var i = data.length - 1; i >= 0; i--) {
              var datelist = common.dateFormat(data[i].CheckInTime, 'yyyy-MM-dd')
              list.push(datelist)
            }
            const isToday = (str) => {
              if(!str) return false
              const date = new Date(str);
              const today = new Date();
                return (
                  date.getFullYear() === today.getFullYear() &&
                  date.getMonth() === today.getMonth() &&
                  date.getDate() === today.getDate()
                );
            }
            self.setData({
              activedata: list,
              ischeckin:isToday(list[list.length - 1]) //判断今天是否签到
            })
            self.selectComponent('#canlender').showCalendar()
          }
        },
      })
    },
    checkin: function() {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      var url = api.ApiRootUrl_User + '' + 'User/CheckinV2'

      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res != null && res.m == 1 && res.d != null) {
            self.showCurCheckin(
              res.d.RewardType,
              res.d.TranID,
              res.d.PutInID,
              res.d.Content,
              res.d.LotteryCount,
              res.d.LotteryID,
              res.d.Desc,
              res.d.IsGiveSucess,
              res.GetCouponResponse
            ) //签到ID
            self.setData({
              ischeckin: true,
              resultdata: res.d,
            })
            self.changeName(res.d.RewardType)
          }
          self.getCheckinDetail()
          self.couponList()
          self.getcheckdata()
        },
        errorCallback: res => {
          self.setData({
            ischeckin: true,
          })
          common.showToast(res?.e)
          self.getCheckinDetail()
          self.couponList()
        },
      })
    },
    //签到弹框
    showCurCheckin: function(rewardType, tranID, putOnID, content, lotterycount, lotteryID, Desc, isgivesucess, couponResponse) {
      var buttonName = ''
      let self = this
      // rewardType 奖励类型（1：积分，2：券，3抽奖）
      if ((rewardType != 1 && rewardType != 2 && rewardType != 3) || isgivesucess == false) {
        //本次签到无奖励
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: '恭喜您\r\n签到成功',
        })
        return
      }
      let showDiscountMcComfirm = true
      var desc = Desc
      var title = ''
      var img = ''
      var canceltext = ''
      var btntype = 2
      if (rewardType == 1) {
        //积分
        buttonName = '确定'
        content = '恭喜您获得' + content + getApp().globalData.jifen
        img = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/check3.png'
        btntype = 1
      } else if (rewardType == 2) {
        //券
        if (couponResponse != null) {
          if (couponResponse.m == 1) {
            buttonName = '查看券包'
            img = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/check2.png'
            canceltext = '取消'
            btntype = 2
          } else {
            showDiscountMcComfirm = false
            if (common.isNullOrEmpty(couponResponse.e)) {
              common.showToast('领券失败')
            } else {
              common.showToast('领券失败，' + couponResponse.e)
            }
          }
        } else {
          showDiscountMcComfirm = false
          common.showToast('领券失败')
        }
      } else if (rewardType == 3) {
        //抽奖
        buttonName = '去抽奖'
        img = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/check1.png'
        canceltext = '取消'
        btntype = 2
        content = '恭喜您获得抽奖机会'
        desc = lotterycount + '次抽奖机会'
      }
      self.setData({
        isShowDiscountMcComfirm: showDiscountMcComfirm,
        alertData: { title: content, img: img, desc: desc, btnname: buttonName, canceltext: canceltext, type: btntype },
      })
    },
    //连续签到天数、日期、签到总积分
    getCheckinDetail: function() {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      var url = api.ApiRootUrl_User + '' + 'User/GetCheckinDetail'
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res != null && res.m == 1 && res.d != null) {
            var d = res.d
            if (common.isNullOrEmpty(d.CheckinBonusSum)) {
              d.CheckinBonusSum = 0
            }
            if (common.isNullOrEmpty(d.ContinueDay)) {
              d.ContinueDay = 0
            }
            self.setData({
              checkindata: d,
            })
          } else {
            self.setData({
              checkindata: { CheckinBonusSum: 0, ContinueDay: 0 },
            })
          }
        },
      })
    },

    couponList: function() {
      //券列表页面
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        pageIndex: 1,
        pageSize: 100,
        LotteryVersion: 0,
        LotteryUrl: null,
      }
      var url = api.ApiRootUrl_User + '' + 'User/GetRewardList'

      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res != null) {
            if (res.d == null || res.d.length == 0) {
              //没数据
            } else if (res.d.length > 0) {
              //有数据时
              var data = res.d
              for (var i in data) {
                var strdata = data[i].CheckinDateString
                strdata = strdata.replace(/\./g, '-')
                data[i].CheckinDateString = strdata //common.dateFormat(data[i].CheckinDateString, 'yyyy-MM-dd');
                if (data[i].RewardType == 1) {
                  //领积分
                } else if (data[i].RewardType == 3) {
                  //抽奖
                  if (data[i].LotteryVersion == 2 && !common.isNullOrEmpty(data[i].LotteryUrl)) {
                    data[i].url = data[i].LotteryUrl
                  } else {
                    data[i].url = self.domain + 'a/lottery/' + getApp().globalData.mallId + '?biid=' + data[i].LotteryID + '&_needLogin=1'
                  }
                } else if (data[i].RewardType == 2) {
                  //券 或者直接领取
                  var url = self.domain + 'a/coupon/' + getApp().globalData.mallId // + "/MyCoupon/Details?couponID=" + data[i].CouponID;
                  data[i].url = url
                  data[i].Name = common.isNullOrEmpty(data[i].Name) ? '' : data[i].Name
                  data[i].SubTitle = common.isNullOrEmpty(data[i].SubTitle) ? '' : data[i].SubTitle
                  var iconTypeName = data[i].IconTypeName
                  data[i].defaultShopLogo = `${getApp().globalData.domain_res}/mobile/css/1.0.0/images/wx-mini/quan/${
                    iconTypeName == '停' ? 'logo2' : 'logo'
                  }.png`
                  if (iconTypeName == '代') {
                    data[i].typeName = '代金券'
                    data[i].icon = 'ptag-1'
                  } else if (iconTypeName == '折') {
                    data[i].typeName = '折扣券'
                    data[i].icon = 'ptag-2'
                  } else if (iconTypeName == '兑') {
                    data[i].typeName = '兑换券'
                    data[i].icon = 'ptag-3'
                  } else if (iconTypeName == '惠') {
                    data[i].typeName = '优惠券'
                    data[i].icon = 'ptag-4'
                  } else if (iconTypeName == '停') {
                    data[i].typeName = '停车券'
                    data[i].icon = 'ptag-5'
                  } else if (iconTypeName == '团') {
                    data[i].typeName = '团购券'
                    data[i].icon = 'ptag-6'
                  }
                }
              }
              self.setData({
                rewardslistdata: data,
              })
            }
          }
        },
      })
    },

    //领取券
    getcoupon: function(e) {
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
      var url = api.ApiRootUrl_User + '' + 'User/GetCoupon'
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res == null) {
            common.showToast('领券失败')
          } else if (res.m != 1) {
            if (common.isNullOrEmpty(res.e)) {
              common.showToast('领券失败(' + res.m + ')')
            } else {
              common.showToast('领券失败，' + res.e + '(' + res.m + ')')
            }
          } else {
            self.setData({
              pageIndex: 1,
            })
            self.checkin()
          }
        },
        errorCallback: res => {
          common.showToast(res.e)
        },
      })
    },
    getSelectData: function() {},

    //查看更多
    getmorerewards: function() {
      common.goRoutePage(this.domain + 'a/user/' + getApp().globalData.mallId + '/checkin/list')
    },
    /**
     * 获取签到类型，连续||累计
     */
    getCheckinType() {
      return new Promise((resolve, reject) => {
        var postData = {
          MallID: getApp().globalData.mallId,
        }
        var url = api.ApiRootUrl_User + '' + 'Checkin/GetCheckinRuleBasicInfo'
        common.invokeAPI(url, postData, {
          successCallback: res => {
            if (res.d && res.m == 1) {
              let result = res.d
              if (!common.isNullOrEmpty(result.WecomConfigInfo)) {
                let qrCodeConfig = {
                  businessConfigId: result.WecomConfigInfo.ConfigID,
                  extend: {
                    codeType: 4,
                    width: 324,
                    height: 324,
                  },
                }
                this.setData({
                  qrCodeConfig,
                  wecomdata: result.WecomConfigInfo,
                })
              }
              this.setData({
                checkinTypeName: result.CheckinRewardRuleType == 2 ? '累计' : '连续',
                IsOpenCheckinForPosition: result.IsOpenCheckinForPosition,
                PositionAreaLimit: result.PositionAreaLimit,
                IsOpenCheckinForWecom: result.IsOpenCheckinForWecom,
              })
              resolve()
            }
          },
          errorCallback: res => {
            common.showToast(res.e)
            reject(res)
          },
        })
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      //执行日历初始化
      let checkindata = this.data.checkindata
      checkindata.ContinueDay = ' -- '
      checkindata.CheckinBonusSum = ' -- '
      // this.selectComponent('#canlender').showCalendar()
      this.setData({
        checkindata,
        isshowqwpop: false,
        isinterednum: 1,
      })

      this.initclick()
    },
    setMenuHeight(){
       const {height,top} = wx.getMenuButtonBoundingClientRect();
      this.setData({
        menuHeight: height + top,
      })
    },
    //签到逻辑初始化
    initclick() {
      this.getCheckinType().then(res => {
        if (common.isLogin()) {
          Promise.all([this.getMallSetting()]).then(() => {
            if (this.data.IsOpenCheckinForWecom) {
              //如果打开企微开关
              this.getIsFollowWecom(() => {
                this.checkAct()
              })
            } else {
              //如果未打开企微开关则是老逻辑
              if (!this.data.ischeckin) {
                //未签到
                //地理位置和企微，企微优先级更高
                if (this.data.IsOpenCheckinForPosition) {
                  //打开了地理位置要去授权地理位置权限
                  this.getlocate()
                } else {
                  //未打开授权地理位置则老逻辑，自动签到
                  this.getIsOpencheckin()
                }
              } else {
                //如果今天已经签到了则不需要再去获取地理位置
                this.getIsOpencheckin()
              }
            }
          })
        }

        this.getRecommend()
        this.getcheckRewards()
      })
    },

    //企微签到逻辑判断
    checkAct() {
      //登录回来先看是否已经签到
      if (!this.data.ischeckin) {
        //先展示loading
        if (this.data.isinterednum <= 2) {
          wx.showLoading({
            mask: true,
            title: '加载中',
          })
        }

        setTimeout(() => {
          //没有关注过则弹企微弹框去关注
          if (!this.data.IsFollowedUserForWecom) {
            this.handleInterval(() => {
              console.log('isinterednum', this.data.isinterednum)
              if (this.data.isinterednum == 2) {
                wx.hideLoading()
                this.setData({
                  isshowqwpop: true,
                })
                //生成企微二维码
                this.selectComponent('#mcQyCode').init(this.data.qrCodeConfig)
              }
            })
          } else {
            wx.hideLoading()
            //已关注企微则再授权地理位置
            if (this.data.IsOpenCheckinForPosition) {
              //打开了地理位置要去授权地理位置权限
              this.getlocate()
            } else {
              //未打开授权地理位置则老逻辑，自动签到
              this.getIsOpencheckin()
            }
          }
        }, 2000)
      } else {
        //如果今天已经签到了则不需要再去关注企微和获取地理位置
        this.getIsOpencheckin()
      }
    },

    //处理定时器
    handleInterval(callback) {
      if (this.data.IsFollowedUserForWecom || this.data.isinterednum > 2) {
        return
      }
      this.timeInterval()

      callback()
    },

    timeInterval() {
      this.getIsFollowWecom(() => {
        this.setData(
          {
            isinterednum: ++this.data.isinterednum,
          },
          () => {
            this.checkAct()
          }
        )
      })
    },

    //关闭企微弹框
    closepop() {
      this.setData({
        isshowqwpop: false,
      })
      // this.selectComponent('#canlender').showCalendar()
    },

    //获取商场配置信息
    getMallSetting() {
      let _this = this
      return new Promise(function(resolve, reject) {
        common.invokeAPI(
          api.ApiRootUrl_Home + 'Mall/Get',
          {
            ID: getApp().globalData.mallId,
          },
          {
            successCallback: function(res) {
              if (res != null && res.d != null) {
                _this.setData({
                  locationMall: res.d.Location,
                })
                console.log('商场坐标', res.d.Location)
              }
              resolve()
            },
            errorCallback: function(res) {
              reject(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            },
          }
        )
      })
    },

    //获取用户地理位置
    getlocate() {
      //登录以后根据IsOpenCheckinForPosition判断用户是否在可签到的地址范围内
      let that = this
      getLocationPoint({
        type: 'gcj02',
        convertTo: 'bd09',
        success(res) {
          console.log('用户地理位置', res)
          that.data.location = res
          that.joinFn()
        },
        fail(res) {
          console.log('fail', res)
          wx.showModal({
            title: '提示',
            content: '请您打开地理位置授权',
            success(res) {
              if (res.confirm) {
                wx.openSetting({
                  success(res) {
                    if (res['scope.userLocation']) {
                    }
                  },
                })
              }
            },
          })
        },
      })
    },

    async joinFn() {
      var lo = this.data.location,
        data = this.data.locationMall,
        dis = common.getDistance(lo.latitude, lo.longitude, data?.lat ? data?.lat : data.latitude, data?.lon ? data?.lon : data.longitude)
      this.setData({
        dis: dis,
      })

      //限制在5km内
      if (dis > this.data.PositionAreaLimit) {
        this.setData({
          locateoverPop: true,
        })
      } else {
        this.getIsOpencheckin()
      }
    },

    //点击去签到
    goChekin() {
      if (!this.data.isLogin) {
        //如果未登录则去登录
        var redirect = this.domain + 'a/user/' + getApp().globalData.mallId + '/checkin/detail'
        let Url = this.domain + 'a/user/' + getApp().globalData.mallId + '/login?redirectUrl=' + encodeURIComponent(redirect)
        common.goRoutePage(Url, 'redirectTo')
        return
      } else {
        //已登录
        this.setData({
          isinterednum: 2,
        })
        handCheckin = true
        this.initclick()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    archpop: function() {
      this.setData({ isShowDiscountMcComfirm: true })
    },

    cancel(e) {
      this.setData({ isShowDiscountMcComfirm: false })
    },
  })
)
