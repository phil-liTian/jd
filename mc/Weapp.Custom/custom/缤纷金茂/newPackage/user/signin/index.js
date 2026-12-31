const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const homeUtil = require('/Request.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      ActivityName: '活动名称',
      begin: '',
      end: '',
      num: '0%',
      progresswidth: 0,
      dataList: [], //签到数据
      isShow: false, //是否显示活动规则
      isAllSigned: false, //是否已经全部签到
      isShowAllSignedTip: false, //点击"立即签到"是否显示所有签到已经完成的提示框
      isVipLogined: false, //是否已vip登录
      isVipLoginedTip: false, //是否显示点击签到未登录提示
      animationData: {},
      backgroundImg: '',
      clockInPalces: [],
      RewardDescription: '',
      ActivityId: 0,
      RewardStatus: 1,
      checkInStatus: 1,
      RewardType: 0,
      RewardGameList: [],
      signinHeight: '',
      ActivityDescription: '',
      userISSubscribe: false,
    },
    closeRegistered: function() {
      this.setData({
        isVipLoginedTip: false,
      })
    },
    //查看游戏规则
    viewRuleHandle: function() {
      this.setData({
        isShow: true,
      })
    },
    //点击立即签到
    //判断用户是否登录
    //判断用户是否关注公众号
    clickSignHandle: function() {
      let _this = this
      let { isVipLogined } = this.data
      if (isVipLogined) {
        _this.CheckINHandle()
      } else {
        this.setData({
          isVipLoginedTip: true,
        })
      }
    },
    closeISSubscribe: function() {
      this.setData({
        ISSubscribe: false,
      })
    },
    //会员打卡
    CheckINHandle: function() {
      let _this = this
      let { isAllSigned } = _this.data
      if (isAllSigned) {
        if (_this.data.RewardStatus == 1) {
          homeUtil.AllSigned(
            _this.data.ActivityId,
            function(data) {
              _this.setData({ isShowAllSignedTip: true })
              _this.loadData()
            },
            function() {}
          )
        } else {
          _this.setData({ isShowAllSignedTip: true })
        }
      } else {
        this.signInHandle()
      }
    },
    //扫码签到
    signInHandle() {
      let _this = this
      wx.scanCode({
        success(res) {
          homeUtil.UserISSubscribe(
            common.getUid(),
            function(data) {
              if (data.ISSubscribe) {
                setTimeout(() => {
                  _this.loadData()
                }, 1000)
              } else {
                _this.setData({
                  ISSubscribe: true,
                })
              }
            },
            function(res) {
              _this.setData({
                ISSubscribe: true,
              })
            }
          )
          console.log(res)
        },
      })
    },
    //已全部签到完成
    allSignedHandle: function() {
      this.setData({
        isShowAllSignedTip: true,
      })
    },
    viewRewardHandle: function() {
      this.loadData()
      let gotoPageUrl = ''
      switch (this.data.RewardType) {
        case 1:
          //https://m-t.mallcoo.cn/a/user/10296/Point/List
          gotoPageUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
          break
        case 2:
          //https://m-t.mallcoo.cn/a/coupon/10296
          gotoPageUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}`
          break
        case 3:
          //https://m-t.mallcoo.cn/a/lottery/10296/?biid=游戏id
          gotoPageUrl = `${getApp().globalData.domain}a/lottery/${getApp().globalData.mallId}/?biid=${this.data.RewardGameList[0].Id}`
          break
      }
      common.goRoutePage(gotoPageUrl)
    },
    goSignHandle: function() {
      let pageUrl = this.pageUrl
      common.goAuthPage(encodeURIComponent(pageUrl))

      // common.goRoutePage("https://"+getApp().domain+"/a/user/"+getApp().globalData.mallId+"/login")
      // console.log('去注册')
    },
    schedule: function() {
      var animation = wx.createAnimation({
        duration: 1000,
      })
      animation.width(this.data.progresswidth + 'rpx').step()
      this.setData({
        animationData: animation.export(),
      })
    },
    loadData: function() {
      let _this = this
      homeUtil.SearchData(
        _this.data.ActivityId,
        function(data) {
          let dataList = []
          let checkinCount = 0
          data.clockInPalces.forEach(item => {
            console.info(common.isLogin())
            if (!common.isLogin()) {
              item.Checked = false
            }
            dataList.push({ name: item.ClockIn, isSign: item.Checked, backImg: common.formatImgUrl(item.iconImg, 240, 240) })
            if (item.Checked) {
              checkinCount += 1
            }
          })
          let isAllSigned = false
          if (checkinCount == data.clockInPalces.length) {
            isAllSigned = true
          }
          let RewardDescription = ''
          if (data.IsRewardCoupon) {
            RewardDescription = '奖励'
            data.CouponRuleList.forEach((item, index) => {
              RewardDescription += index + 1 + '.' + item.MallOrShopName + '发放的' + item.Name + item.RewardCount + '张\n'
            })
          } else if (data.IsPointsReward) {
            RewardDescription = '奖励'
            RewardDescription += '积分' + data.Points
          } else if (data.Islottery) {
            RewardDescription = '奖励抽奖机会'
            data.RewardGameList.forEach((item, index) => {
              RewardDescription += index + 1 + '.抽奖机会' + item.Name + item.RewardCount + '次\n'
            })
          }

          _this.setData({
            ActivityName: data.ActivityName,
            begin: data.Begin,
            end: data.End,
            num: data.Percentage,
            dataList: dataList,
            clockInPalces: data.clockInPalces,
            progresswidth: Math.floor((checkinCount / data.clockInPalces.length) * 436),
            backgroundImg: common.formatImgUrl(data.BackgroundPicture, 750, 1350),
            RewardDescription: RewardDescription,
            isAllSigned: isAllSigned,
            RewardStatus: data.RewardStatus,
            checkInStatus: data.status,
            RewardType: data.RewardType,
            RewardGameList: data.RewardGameList,
            ActivityDescription: data.ActivityDescription,
          })
          _this.schedule()
        },
        function() {}
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.data.ActivityId = options.ActivityId

      this.schedule()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      let { windowHeight, statusBarHeight } = app.globalData,
        height = windowHeight - statusBarHeight - 323 + 'px'

      this.setData({ signinHeight: height })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        isVipLogined: common.isLogin(),
      })
      this.loadData()
    },
  })
)
