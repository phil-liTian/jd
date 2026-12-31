// custom/activity/invite.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
var $mid = getApp().globalData.mallId
var $Domain_custom_API = api.ApiRootUrl_Custom
var $Domain_custom_WebSite = `${getApp().globalData.domain}a/custom/`
var $Domain_invite_API = `${getApp().globalData.domain}api/invite/`
import { getUserAndMallCard2 } from '../../../extra/apis/common.js'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      inviteData: {},
      isShow: false,
      isQrShow: false,
      tuanName: '',
      cancelOrderShow: false,
      miniQrcode: '',
      billUrl: '',
      mallLogo: 'https://i1.mallcoo.cn/sp_mall/71wc12a7-85ff-438d-b5ff-4d9fc6b813d5.png',
      userAvatar: '',
      userNickName: '',
      mallTitle: '',
      showtab: false,
      shopName: '',
      shopLogo: 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png',
      shopFloor: '',
      shopTelphone: '',
      delivertypeName: '',
      isMember: false,
      currentSwiper: 0,
      isRewardShow: false,
      IsEmployee: null, // 1=员工 2=非员工 0=未知
      isEmployeeLimitShow: false,
      subscribeMessageConfig: [
        {
          msgkey: 900, // key值根据msg.js中的来
          template: null,
        },
      ],
      posterdata: {}, //海报分享数据
      beginShare: false,
    },
    async AuthApply () {
      const AuthApplyId = await this.requestSubscribeMessageByMsgkey(900)
      const ActivityID = this.data.inviteData.ID
      let postData = {
        ActivityID,
        AuthApplyId,
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/invite/invite/AuthApply`, postData, {
        successCallback: function (res) {
          console.log('订阅兑换通知成功')
        },
        errorCallback: function (res) {
          console.log('订阅兑换通知失败')
        },
      })
    },
    //分享
    sharepop () {
      this.AuthApply()
      // 检查员工权限限制
      if (this.checkEmployeeLimit()) {
        return // 不是员工且活动开启员工专享，阻止分享
      }
      if (this.data.isMember) {
        this.setData({
          beginShare: true,
        })
      } else {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?_ops_id=23&redirectUrl=${encodeURIComponent(this.pageUrl)}`,
          'reLaunch'
        )
      }
    },
    //关闭分享弹框
    closepal () {
      this.setData({
        beginShare: false,
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (option) {
      console.log(this.data.navigationBarHeight)
      this.getInvitingActivity()
      this.getUserAndMallCard()
      this.getUserAndMallCard2()
      $mid = getApp().globalData.mallId
      $Domain_invite_API = `${getApp().globalData.domain}api/invite/`
      this.setData({
        id: option.id,
        jifen: getApp().globalData.jifen,
      })
    },
    
    // 检查员工权限限制
    checkEmployeeLimit () {
      const { IsEmployee, inviteData } = this.data
      // 确保 IsEmployee 已加载（1=员工 2=非员工 0=未知）
      if (IsEmployee === null) return false
      // 活动开启员工专享 且 用户不是员工时显示提示
      if (inviteData.IsEmployeeExclusive && IsEmployee !== 1) {
        this.setData({ isEmployeeLimitShow: true })
        return true // 需要阻止操作
      }
      return false // 不需要阻止操作
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (res) {
      if (!this.data.isMember) {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?_ops_id=23&redirectUrl=${encodeURIComponent(this.pageUrl)}`,
          'reLaunch'
        )
        return false
      }
      let _this = this
      var inviteData = _this.data.inviteData
      console.log(
        common.getShareUrl(
          `${$Domain_custom_WebSite +
            $mid 
          }/invite/poster?id=${ 
            inviteData.ID 
          }&type=${ 
            inviteData.ActivityType 
          }&uid=${ 
            common.getUid() 
          }&ItSelf=${ 
            inviteData.ItSelf 
          }&from=singlemessage`
        )
      )
      //console.log(common.formatImgUrl(inviteData.UserShareContent.Poster, 300, 300, 3, 100, '_raw'))
      if (!_this.data.isShow) {
        return
      }
      if (this.data.beginShare) {
        this.setData({
          beginShare: false,
        })
      }
      let path1 = common.getShareUrl(`${$Domain_custom_WebSite + $mid}/invite/poster?id=${inviteData.ID}&uid=${common.getUid()}&from=singlemessage`)
      let path2 = common.getShareUrl(
        `${$Domain_custom_WebSite +
          $mid 
        }/invite/poster?id=${ 
          inviteData.ID 
        }&type=${ 
          inviteData.ActivityType 
        }&uid=${ 
          common.getUid() 
        }&ItSelf=${ 
          inviteData.ItSelf 
        }&from=singlemessage`
      )
      return {
        title: inviteData.UserShareContent.Title,
        path: inviteData.ActivityType == 2 ? path2 : path1,
        imageUrl: common.formatImgUrl(inviteData.UserShareContent.Poster, 500, 400, 3, 100, 'jpg'),
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.inviteData.UserShareContent.Title,
        query: `id=${this.data.id}&changeMid=${getApp().globalData.mallId}`,
      }
    },
    getInvitingActivity: function () {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI(`${$Domain_invite_API}Invite/GetInvitingActivityByOnLine`, postData, {
        successCallback: function (res) {
          var data = res.d
          if (data.Photo) {
            data.Photo = common.formatImgUrl(data.Photo, 750, 548, 3, 100, 'jpg')
          } else {
            data.Photo = 'https://i1.mallcoo.cn/sp_mall/65jecf0b-c1bc-438d-89e2-a6c36c2ad9f2.jpg'
          }
          let startTime = new Date(data.StartTime.replace(new RegExp('-', 'gm'), '/')).getTime()
          let endTime = new Date(data.EndTime.replace(new RegExp('-', 'gm'), '/')).getTime()
          let nowTime = new Date().getTime()
          console.log(`${startTime},${nowTime}`)
          if (nowTime < startTime) {
            data.btnType = 1 //活动未开始
          } else if (nowTime > endTime) {
            data.btnType = 3 //活动已结束
          } else {
            data.btnType = 2 //活动进行中
          }
          data.TimeShow = `${common.dateFormat(data.StartTime, 'yyyy.MM.dd')} - ${common.dateFormat(data.EndTime, 'yyyy.MM.dd')}`
          let ruleList = data?.InviteRewardRuleList
          if (!common.isNullOrEmpty(ruleList)) {
            data.partsCouponEmpty = false
            for (var i in ruleList) {
              let num = i % 5
              switch (num) {
              case 0:
                ruleList[i].colorStyle = 'swiper-red'
                break
              case 1:
                ruleList[i].colorStyle = 'swiper-brown'
                break
              case 2:
                ruleList[i].colorStyle = 'swiper-yellow'
                break
              case 3:
                ruleList[i].colorStyle = 'swiper-blue'
                break
              case 4:
                ruleList[i].colorStyle = 'swiper-pink'
                break
              }
              ruleList[i].couponCount = 0
              ruleList[i].showType = 0
              for (var n in ruleList[i].CouponRuleList) {
                ruleList[i].couponCount += ruleList[i].CouponRuleList[n].RewardCount
                if (ruleList[i].CouponRuleList[n].RemainCount == 0) {
                  data.partsCouponEmpty = true
                  ruleList[i].partsCouponEmpty = true
                }
              }
              ruleList[i].gameCount = 0
              for (var m in ruleList[i].RewardGameList) {
                ruleList[i].gameCount += ruleList[i].RewardGameList[m].RewardCount
                ruleList[i].RewardGameList[m].showTime =
                  `${common.dateFormat(ruleList[i].RewardGameList[m].EStartTime, 'yyyy.MM.dd HH:mm') 
                  } - ${ 
                    common.dateFormat(ruleList[i].RewardGameList[m].EEndTime, 'yyyy.MM.dd HH:mm')}`
              }
              ruleList[i].tuanCount = 0
              for (var m in ruleList[i].RewardTuanList) {
                ruleList[i].tuanCount += ruleList[i].RewardTuanList[m].Count
              }
              ruleList[i].manZengCount = 0
              for (var m in ruleList[i].RewardManZengList) {
                ruleList[i].manZengCount += ruleList[i].RewardManZengList[m].Count
              }
              let IsRewardBonus = ruleList[i].IsRewardBonus ? 1 : 0
              let IsRewardCoupon = ruleList[i].IsRewardCoupon ? 1 : 0
              let IsRewardGame = ruleList[i].IsRewardGame ? 1 : 0
              let IsRewardTuan = ruleList[i].IsRewardTuan ? 1 : 0
              let IsRewardManZeng = ruleList[i].IsRewardManZeng ? 1 : 0

              let IsShowTuan = IsRewardBonus + IsRewardCoupon + IsRewardGame
              ruleList[i].IsShowTuan = IsShowTuan
              let IsShowManzeng = IsRewardBonus + IsRewardCoupon + IsRewardGame + IsRewardTuan
              ruleList[i].IsShowManzeng = IsShowManzeng
            }
            let nodata = {}
            nodata.showType = 1
            ruleList.push(nodata)
          }

          let miniurl2 = `/${getApp().globalData.mallId}/ivt/pst?uid=${common.getUid()}&type=${data.ActivityType}&ItSelf=${data.ItSelf}`
          let miniurl1 = `/${getApp().globalData.mallId}/ivt/pst?uid=${common.getUid()}`
          let url1 = `${$Domain_custom_WebSite + $mid}/invite/poster?id=${data.ID}&uid=${common.getUid()}&from=singlemessage`
          console.log('----url1',url1)
          let url2 =
            `${$Domain_custom_WebSite +
            $mid 
            }/invite/poster?id=${ 
              data.ID 
            }&type=${ 
              data.ActivityType 
            }&uid=` +
            `&ItSelf=${ 
              data.ItSelf 
            }${common.getUid() 
            }&from=singlemessage`
          _this.setData({
            inviteData: data,
            isShow: true,
            posterdata: {
              titType: data.ActivityType == 2 ? 10 : 8,
              Bonus: 0,
              SkuPrice: 0,
              MarketPrice: 0,
              Name: data.ShareContent.Title,
              goodsImg: common.formatImgUrl(data.ShareContent.Poster, 582, 316, 1, 100, 'jpg'),
              miniQrcode:
                `${api.ApiRootUrl_LiteApp
                }WxMiniAppCode/GetWxaShortCodeV2?appId=${
                  getApp().globalData.appId
                }&path=${
                  encodeURIComponent(data.ActivityType == 2 ? miniurl2 : miniurl1)
                }&mallId=${
                  getApp().globalData.mallId}`, //分享链接地址
              title: data.ShareContent.Title,
              path: common.getShareUrl(data.ActivityType == 2 ? url2 : url1),
              imageUrl: common.formatImgUrl(data.ShareContent.Poster, 582, 316, 1, 100, 'jpg'),
              bImg: 'https://i1.mallcoo.cn/sp_mall/7c10zceb-8f0c-483c-a669-251a251f7294.png', //爆款图标
            },
          })
          console.log('222', _this.data.posterdata.path)
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
          setTimeout(function () {
            wx.navigateBack({
              delta: 1,
            })
          }, 1500)
        },
      })
    },
    getUserAndMallCard: function () {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI(`${api.ApiRootUrl_Custom}common/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          var data = res.d
          _this.setData({
            TotalBonus: data.TotalBonus,
            isMember: !common.isNullOrEmpty(data.CardNo),
          })
          if (common.isNullOrEmpty(data.CardNo)) {
            wx.hideShareMenu()
          }
        },
        errorCallback: function (res) {
          console.log('GetUserAndMallCard----获取用户信息失败')
        },
      })
    },
    getUserAndMallCard2 () {
      getUserAndMallCard2({ MallId: getApp().globalData.mallId })
        .then(res => {
          if (res != null && res.d != null) {
            const IsEmployee = res.d.IsEmployee // 1=员工 2=非员工 0=未知
            this.setData({ IsEmployee })
          }
        }).catch(error => {
          console.error(error)
        })
    },
    gotoRecordPage: function () {
      if (this.data.isMember) {
        common.goRoutePage(`${$Domain_custom_WebSite + $mid}/invite/record?btntype=${this.data.inviteData.btnType}`)
      } else {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?_ops_id=23&redirectUrl=${encodeURIComponent(this.pageUrl)}`,
          'reLaunch'
        )
      }
    },
    gotoRewardPage: function () {
      if (this.data.isMember) {
        common.goRoutePage(`${$Domain_custom_WebSite + $mid}/invite/reward?btntype=${this.data.inviteData.btnType}`)
      } else {
        common.goRoutePage(
          `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?_ops_id=23&redirectUrl=${encodeURIComponent(this.pageUrl)}`,
          'reLaunch'
        )
      }
    },
    onSwiperChange: function (e) {
      this.setData({
        currentSwiper: e.detail.current,
      })
    },
    getRewardDetail: function (e) {
      let index = e.currentTarget.dataset.index
      let rewardDetail = this.data.inviteData.InviteRewardRuleList[index]
      if (!common.isNullOrEmpty(rewardDetail.RewardManZengList) && rewardDetail.RewardManZengList.length > 0) {
        rewardDetail.RewardManZengList.forEach(item => {
          let startTime = item.txtEnableTime.split('~')[0]
          let s = common.dateFormat(startTime, 'yyyy.MM.dd HH:mm')
          let endTime = item.txtEnableTime.split('~')[1]
          let e = common.dateFormat(endTime, 'yyyy.MM.dd HH:mm')
          item.txtEnableTimeFormat = `${s} - ${e}`
        })
      }
      this.setData({
        rewardDetail: rewardDetail,
        isRewardShow: true,
      })
    },
    closeRewardPop: function () {
      this.setData({
        isRewardShow: false,
      })
    },
    // 关闭员工限制弹窗
    closeEmployeeLimitPop () {
      this.setData({ isEmployeeLimitShow: false })
      const pageUrl = getApp().globalData.homePageUrl
      common.goRoutePage(pageUrl, 'reLaunch')
    },
  })
)
