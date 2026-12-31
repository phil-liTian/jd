/**
 * 首页、个人中心、自定义页面通用数据整合
 * @author shenyang
 * @datetime 2020-7-3
 */
const api = require('../../utils/config/api.js')
const common = require('../../utils/common.js')
const initPageData = require('../../utils/page/initPageData.js')
var _this
function setPage(page) {
  _this = page
  initPageData.setPage(common.extend(page, ext))
}

var ext = {
  //重载页面的内容
  loadCustomPageData: function() {
    _this.loadPageData(async function() {
      if (common.isLogin()) {
        if (_this.data.pageJson.some(item => item && (item?.Name == '新鸿基-小程序-首页-用户信息组件' || item?.Name == '新鸿基-小程序-个人中心组件'))) {
          _this.getCustomCenterInfo() // 个人信息
          _this.getexpireddata() // 获取到期积分
          _this.getMyCouponCount_Custom() // 券包
          await _this.getlvgrade()
          _this.getGradeChangeRuleList() // 升级条件
        }
      }
      _this.data.pageJson.map(async (item, index) => {
        if (item?.Name == '新鸿基-小程序-首页-用户信息组件') {
          if (common.isLogin()) {
            _this.getNoticeFavoriteAndCheckinCount_Custom() // 未读消息
            _this.getUnreadMsg()
          }
        } else if (item?.Name == '新鸿基-小程序-首页-直播组件') {
          _this.getlivelist() // 直播列表
        } else if (item?.Name == '新鸿基-小程序-限时秒杀组件') {
          _this.getQueryGoodsList() // 限时秒杀
        } else if (item?.Name == '新鸿基-小程序-首页Tab组件') {
          //筛选出定制tab的menulist数组
          let oldlist = _this.data.pageJson.filter(item => {
            return item && item.PageAsse == 2 && item.IndexMenuType == 0
          })
          let newlist = oldlist.map(item => {
            return item.MenuItemList
          })
          var menulist = []
          newlist.forEach(item => {
            menulist.push(...item)
          })
          item.MenuItemList = menulist
          var key = `pageJson[${index}]`
          _this.setData({
            key: item,
            swiper: {             //tab功能清单
                autoplay: false,
                interval: 5000,
                duration: 1000,
                current: 0,
                itemnum:4,
              }
          })
        } else if (item?.Name == '新鸿基-小程序-积分换礼组件') {
          _this.getgifttab()
        }
      })
    })
  },
  /***************************定制功能**********************************/
  // 定制GetUserAndMallCard
  getCustomCenterInfo() {
    var self = _this
    var login = common.isLogin()
    if (!login) {
      return
    }
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetUserAndMallCard`, postData, {
      isShowLoading: true,
      successCallback(res) {
        if (res.d) {
          let data = res.d
          if (common.isNullOrEmpty(data.Avatar)) {
            data.Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          } else if (data.Avatar.indexOf('http') < 0) {
            data.Avatar = `https://i1.mallcoo.cn/${data.Avatar.replace(/\//g, '').replace(/sp_mall/g, 'sp_mall/')}`
          }
          if (!common.isNullOrEmpty(data.CardPhoto)) {
            data.CardPhoto = common.formatImgUrl(data.CardPhoto, 622, 368, 0, 100, '_raw')
          } else {
            data.CardPhoto = common.formatImgUrl('sp_mall/58/z7/h2/b5-9d74-40b9-9858-72ea5207ce03.jpg', 622, 368, 0, 100, '_raw')
          }
          data.NickName = !!data.UserName ? data.UserName : data.NickName
          data.Bonus = common.numSeparateFormat(data.Bonus)
          data.cardtypeClass = `cardtype${data.CardLevel}`
          self.setData({
            conditionData: data,
          })
        }
      },
      errorCallback(err) {},
    })
  },
  // 到期积分数据
  getexpireddata() {
    var self = _this
    var login = common.isLogin()
    if (!login) {
      return
    }
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/common/GetMallClearBonus`, postData, {
      isShowLoading: true,
      successCallback(res) {
        if (res.d) {
          let result = res.d
          let conditionData = self.data.conditionData
          conditionData.cleardata = result.slice(0, 2)
          conditionData.cleardata.forEach(item => {
            item.ClearTime = common.dateFormat(item.ClearTime, 'yyyy-MM-dd')
            item.ClearTime = self.getDay(-1, '-', item.ClearTime)
            item.ClearTime = common.dateFormat(item.ClearTime, 'yyyy年MM月dd日')
          })
          var cleararr = conditionData.cleardata[0]
          conditionData.expiredtip = `您有${cleararr.ClearBonus}积分即将于${cleararr.ClearTime}清零，请及时使用`
          self.setData({
            conditionData: conditionData,
          })
        }
      },
    })
  },

  // 我的券包，展示可用券数
  getMyCouponCount_Custom: function() {
    let that = _this
    var postData = {
      MallId: getApp().globalData.mallId,
      SearchType: 1,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/Coupon/GetMyCouponCount`, postData, {
      successCallback: function(res) {
        let pageJson = that.data.pageJson
        var quanNum = res.d
        var obj = {}
        var loginStatus = ''
        var couponCount = {}
        pageJson.map((item, index) => {
          if (item && (item.Name == '新鸿基-小程序-个人中心组件' || item.Name == '新鸿基-小程序-首页-用户信息组件')) {
            couponCount = `pageJson[${index}].CouponCount`
            that.setData({
              [couponCount]: quanNum,
            })
          }
        })
      },
      errorCallback: function(res) {
        // that.showError(res);
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  // 绿卡1自动升级
  getlvgrade() {
    let self = _this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${self.domain}api/custom/xhj/GetMemberUpgradeTag`, postData, {
      successCallback: function(res) {
        let result = res.d
        let conditionData = self.data.conditionData
        if (!common.isNullOrEmpty(result)) {
          conditionData.lvgradetag = result
          self.setData({
            conditionData: conditionData,
          })
        }
      },
    })
  },
  // 升级条件
  getGradeChangeRuleList() {
    let self = _this
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(`${self.domain}api/custom/common/GetMallCardUpCondition`, postData, {
      successCallback: function(res) {
        let result = res.d
        let ruleList = res.d.GradeConditionList
        let conditionData = self.data.conditionData
        if (res.m == 1 && ruleList !== null && result !== null) {
          // 处理升级条件数据
          ruleList.forEach(item => {
            // 等级二时，目标消费值写死50000
            if (conditionData.CardLevel == 2) {
              item.ConditionSumValue = '50000'
            }

            item.schedule = (item.CurrentConditionValue / item.ConditionSumValue) * 100
            item.schedule = item.schedule > 100 ? 100 : parseInt(item.schedule)
            item.CurrentConditionValue1 = common.numSeparateFormat(item.CurrentConditionValue)
            item.ConditionSumValue1 = common.numSeparateFormat(item.ConditionSumValue)

            if (item.UpGradeTimeConditionDes == '本财年内再消费') {
              item.conditiontit = `自然年内累计消费满RMB ${item.ConditionSumValue1}` || {}
            } else if (item.UpGradeTimeConditionDes == '今日内再消费') {
              item.conditiontit = `当日消费满RMB ${item.ConditionSumValue1}` || {}
            }

            var conditionsumtit = []
            if (ruleList.length == 1) {
              conditionsumtit.push(item.conditiontit)
            } else {
              conditionsumtit.push(`${item.conditiontit}或`)
            }
            ruleList.conditionsumtit = conditionsumtit
          })
          // 筛选upGradeTimeCondition为 5（对应自然年消费）
          conditionData.yearcondition = ruleList.filter(item => {
            return item.UpGradeTimeCondition == 5
          })
          conditionData.conditionsumtit = ruleList.conditionsumtit[0] || {}
          conditionData.yearcondition = conditionData.yearcondition[0] || {}
          conditionData.result = result
          conditionData.ruleList = ruleList.slice(0, 2)

          // 绿卡等级且(当前消费满5w或者lvgradetag为true时)
          conditionData.isshowlvtag =
            conditionData.CardLevel == 2 && (conditionData.yearcondition.CurrentConditionValue > 50000 || conditionData.lvgradetag == true)
          if (!common.isNullOrEmpty(conditionData.cleardata)) {
            // 绿卡等级时，有清零积分同时又是(绿卡消费满5w或lvgradetag为true时)显示底部绿条
            if (conditionData.isshowlvtag) {
              conditionData.cardtypeClass = `cardtype${conditionData.CardLevel} cardlv2`
            } else {
              conditionData.cardtypeClass = `cardtype${conditionData.CardLevel} cardlv1`
            }
          } else {
            // 等级二时，无清零积分同时又是(绿卡消费满5w或lvgradetag为true时)显示底部绿条
            if (conditionData.isshowlvtag) {
              conditionData.cardtypeClass = `cardtype${conditionData.CardLevel} cardlv3`
            }
          }
        }
        self.setData({
          conditionData: conditionData,
        })
      },
    })
  },
  getmallconfigValue: function() {
    let self = _this
    let malllogo = self.data.malllogo
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'Online_service_logo',
    }
    common.invokeAPI(`${that.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: res => {
        if (res.d) {
          let ConfigValue = JSON.parse(res.d.ConfigValue)
          let conditionData = self.data.conditionData
          malllogo = ConfigValue.logo
          self.setData({
            conditionData: conditionData,
            malllogo: malllogo,
          })
        }
      },
      errorCallback: res => {},
    })
  },
  // 处理定时器
  handleInterval: function() {
    let self = _this
    let dzstrike = self.data.dzstrike
    if (dzstrike.list == null || dzstrike.list.length == 0) {
      return
    }
    if (dzstrike.intervalStarted) {
      return
    }
    self.setData({
      intervalStarted: true,
    })
    // todo 开启定时器
    self.timeInterval()
  },
  scountDown: function() {
    let self = _this
    let dzstrike = self.data.dzstrike
    let list = dzstrike.list
    let dateNow = dzstrike.dateNow
    if (list.length == 0) return
    for (var i in list) {
      var tuan = list[i]
      if (dateNow < tuan.start) {
        // 团购未开始
        var leftTime = parseInt((tuan.start - dateNow) / 1000)
        var day = parseInt(leftTime / 3600 / 24)
        console.log(`day = ${day}`)
        if (day == 0) {
          // 团购开始倒计时
          tuan.time = self.wen(leftTime)
        }
        tuan.day = day
      } else if (dateNow < tuan.end) {
        // 团购进行中
        var endTime = parseInt((tuan.end - dateNow) / 1000)
        var endday = parseInt(endTime / 3600 / 24)
        if (endday == 0) {
          // 团购开始倒计时
          tuan.time = self.wen(endTime)
        }
        tuan.endday = endday
      }
      list[i] = tuan
    }
    dzstrike.list = list
    dateNow += 1000
    dzstrike.dateNow = dateNow
    self.setData({
      dzstrike: dzstrike,
    })
  },
  wen: function(leftTime) {
    let s = leftTime % 60
    let m = parseInt((leftTime / 60) % 60)
    let h = parseInt((leftTime / 3600) % 24)

    let ss = s < 10 ? `0${s}` : s
    let mm = m < 10 ? `0${m}` : m
    let hh = h < 10 ? `0${h}` : h

    let time = {
      hour: hh,
      minute: mm,
      second: ss,
    }

    return time
  },
  timeInterval: function() {
    let self = _this
    let dzstrike = self.data.dzstrike
    dzstrike.setTimeInterval = setInterval(function() {
      self.scountDown()
    }, 1000)

    self.setData({
      dzstrike: dzstrike,
    })
  },
  // 获取未读消息数、关注品牌数、签到次数
  getNoticeFavoriteAndCheckinCount_Custom: function() {
    let that = _this
    common.invokeAPI(
      `${getApp().globalData.domain}api/user/user/GetNoticeFavoriteAndCheckinCount`,
      {
        MallId: getApp().globalData.mallId,
      },
      {
        successCallback: function(res) {
          if (res.d != null) {
            let isOpenCheckIn = res.d.IsOpenCheckin
            that.setData({
              isOpenCheckIn: isOpenCheckIn,
            })
            let pageJson = that.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].Name == '新鸿基-小程序-首页-用户信息组件') {
                  // eslint-disable-next-line @typescript-eslint/no-unused-vars
                  const { UnReadNoticeCount, ...rest } = res.d || {}
                  pageJson[item].NoticeInfo = rest
                }
              }
              that.setData({
                pageJson: pageJson,
              })
            }
          }
        },
        errorCallback: function(res) {
          // that.showError(res);
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      },
    )
  },
  // 获取消息中心2.0未读消息
  getUnreadMsg() {
    let that = _this
    common.invokeAPI(
      `${api.ApiRoutUrl_Msg2}notifyMessage/getUnReadMessageCount`,
      {
        mallId: getApp().globalData.mallId,
      },
      {
        successCallback: function(res) {
          if (res.d != null) {
            let pageJson = that.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item]?.Name === '新鸿基-小程序-首页-用户信息组件') {
                  const m = pageJson[item]
                  const { count: UnReadNoticeCount } = res.d
                  m.UnReadNoticeCount = UnReadNoticeCount
                  m.NoticeInfo = {
                    UnReadNoticeCount,
                    ...(m?.NoticeInfo || {}),
                  }
                }
              }
              that.setData({
                pageJson: pageJson,
              })
            }
          }
        },
      },
    )
  },
  // 获取直播列表
  getlivelist() {
    let self = _this
    let postData = {
      MallID: getApp().globalData.mallId,
      PageIndex: '1',
      PageSize: '10',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHG/GetLiveRooms`, postData, {
      successCallback(res) {
        if (res.d) {
          let result = res.d
          let livedata = self.data.livedata
          result.map(item => {
            if (!common.isNullOrEmpty(item.Logo)) {
              item.Logo = common.formatImgUrl(item.Logo, 180, 180, 1, 80, '_raw')
            } else {
              item.Logo = 'https://res.mallcoo.net/img/noimage1.png'
            }
          })

          livedata.homelive = result[0]
          self.setData({
            livedata: livedata,
          })
        }
      },
    })
  },
  // 限时秒杀
  getQueryGoodsList() {
    let self = _this
    let postData = {
      MallID: getApp().globalData.mallId,
      PageIndex: '1',
      PageSize: '100',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHJ/QueryGoodsList`, postData, {
      successCallback(res) {
        if (res.d) {
          let result = res.d
          let dzstrike = self.data.dzstrike
          result.map(item => {
            item.price = common.numSeparateFormat(item.price)
          })
          dzstrike.list = result
          self.setData({
            dzstrike: dzstrike,
          })
          if (self.data.dzstrike.list != null && self.data.dzstrike.list.length > 0) {
            let timeDiff = self.data.dzstrike.timeDiff
            let dateNow = Date.now() - timeDiff
            self.setData({
              dateNow: dateNow,
            })
            self.handleInterval()
          }
        }
      },
    })
  },
  showCode(e) {
    this.getMallCard(e)
  },
  // 上一页
  prevImg: function() {
    let self = _this
    let swiper = self.data.swiper
    let current = self.data.swiper.current
    if (current > 0) {
      swiper.current = current - 1
    } else {
      return
    }

    self.setData({
      swiper: swiper,
    })
  },

  // 下一页
  nextImg: function() {
    let self = _this
    let swiper = self.data.swiper
    let current = self.data.swiper.current
    self.data.pageJson.map((item, index) => {
      if (item && item.Name == '新鸿基-小程序-首页Tab组件') {
        var obj = item.MenuItemList
        if (current < obj.length && current != obj.length - 4) {
          swiper.current = current + 1
        } else {
          return
        }
      }
    })

    self.setData({
      swiper: swiper,
    })
  },
  // 定制积分换礼组件
  getgifttab() {
    let self = _this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHG/GetConfig`, postData, {
      successCallback(res) {
        if (res.d) {
          var result = res.d
          var dzgiftdata = self.data.dzgiftdata
          dzgiftdata.Tabs = result.Tabs
          dzgiftdata.Gotos = result.Gotos
          self.setData({
            dzgiftdata: dzgiftdata,
          })
          self.getgiftlist(0)
        }
      },
    })
  }, // 定制积分换礼列表
  getgiftlist(item) {
    let self = _this
    let postData = self.data.dzgiftdata.Tabs[item]
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XHG/GetHomeGiftSource`, postData, {
      successCallback(res) {
        if (res.d) {
          var result = res.d
          var dzgiftdata = self.data.dzgiftdata
          result.forEach(item => {
            if (!common.isNullOrEmpty(item.Img)) {
              item.Img = common.formatImgUrl(item.Img, 330, 330, 1, 100, '_raw').replace(/sp_mall/g, 'sp_mall/')
            }
          })

          dzgiftdata.giftlist = result
          self.setData({
            dzgiftdata: dzgiftdata,
          })
        }
      },
    })
  },
  // 切换tab
  tabclick(e) {
    let self = _this
    let dzgiftdata = self.data.dzgiftdata
    let curidx = e.currentTarget.dataset.index
    dzgiftdata.curidx = curidx
    self.setData({
      dzgiftdata: dzgiftdata,
    })
    self.getgiftlist(curidx)
  },
  // 查看更多
  showgifturl() {
    let self = _this
    var dzgiftdata = self.data.dzgiftdata
    dzgiftdata.isshowmore = true
    self.setData({
      dzgiftdata: dzgiftdata,
    })
  },
  hidegifturl() {
    let self = _this
    var dzgiftdata = self.data.dzgiftdata
    dzgiftdata.isshowmore = false
    self.setData({
      dzgiftdata: dzgiftdata,
    })
  },
  // 活动列表跳转第三方小程序
  gotother: function(e) {
    let appid = e.currentTarget.dataset.appid
    let path = e.currentTarget.dataset.path || ''
    let extra = e.currentTarget.dataset.extra || {}

    wx.navigateToMiniProgram({
      appId: appid,
      path: path,
      extra: extra,
      success(res) {
        console.log('成功跳转第三方小程序')
      },
      fail: function(res) {
        wx.showModal({
          title: '提示',
          content: '跳转小程序失败',
          showCancel: false,
          confirmText: '确认',
        })
      },
    })
  },
  // 显示升级规则弹框
  showupcondpop() {
    var self = _this
    self.data.conditionData.isshowuppop = true
    self.setData({
      conditionData: self.data.conditionData,
    })
    self.GetuserArticle()
  },
  hideupcondpop() {
    var self = _this
    self.data.conditionData.isshowuppop = false
    self.setData({
      conditionData: self.data.conditionData,
    })
  },
  // 获取会籍制度地址
  GetuserArticle: function() {
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: ' XHJ_MembershipSystem_URL',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: function(res) {
        var ConfigValue = JSON.parse(res.d.ConfigValue)
        let conditionData = _this.data.conditionData
        var obj = ConfigValue.filter(item => {
          return item.CardLevel == conditionData.CardLevel
        })
        conditionData.articleUrl = obj[0].URL
        conditionData.elevatorRulesUrl = obj[0].ElevatorRulesUrl
        _this.setData({
          conditionData: conditionData,
        })
      },
      errorCallback: function(res) {},
    })
  },
  /***************************定制功能**********************************/
  /*******************************重写标准的功能**************************/
  // 跳转链接
  initUrl: function() {
    var redirect = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`
    var obcUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
    var openCardUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/register?redirectUrl=${encodeURIComponent(redirect)}` // 注册即开卡
    var ccUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/changecard?_type=changecard&redirectUrl=${encodeURIComponent(redirect)}`
    var loginUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/login?redirectUrl=${encodeURIComponent(redirect)}`
    var pointListUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Point/List`
    var userRightUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`
    var checkInUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Checkin/Detail`
    var raidersUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Raiders`
    var notOpenCheckTipUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Checkin/NotOpenCheckTip`
    let favourlistUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/Shop/FavouriteList` // 跳转链接
    let noticelistUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List` // 跳转链接
    let userinfoUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Info` // 跳转链接
    let selfIntegralurl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/selfIntegral` // 跳转自助积分页
    let couponUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // 券包列表
    var urlJson = {
      obcUrl: obcUrl,
      openCardUrl: openCardUrl,
      ccUrl: ccUrl,
      loginUrl: loginUrl,
      pointListUrl: pointListUrl,
      userRightUrl: userRightUrl,
      checkInUrl: checkInUrl,
      raidersUrl: raidersUrl,
      notOpenCheckTipUrl: notOpenCheckTipUrl,
      favourlistUrl: favourlistUrl,
      noticelistUrl: noticelistUrl,
      userinfoUrl: userinfoUrl,
      selfIntegralurl: selfIntegralurl,
      couponUrl: couponUrl,
    }
    this.setData({
      urlJson: urlJson,
    })
  },
  // 限时秒杀跳转第三方地址
  gotostrike(e) {
    let appid = e.currentTarget.dataset.appid
    let url = e.currentTarget.dataset.path || ''
    wx.navigateToMiniProgram({
      appId: appid,
      path: url,
      success(res) {
        console.log('成功跳转第三方小程序')
      },
      fail: function(res) {
        wx.showModal({
          title: '提示',
          content: '跳转小程序失败',
          showCancel: false,
          confirmText: '确认',
        })
      },
    })
  },
  // 限时秒杀查看更多跳转小程序
  GetStrikeMore: function() {
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'XHJ_GoodsPageIndex',
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
      successCallback: function(res) {
        if (!common.isNullOrEmpty(res.d)) {
          let ConfigValue = JSON.parse(res.d.ConfigValue)
          let appid = ConfigValue.AppID
          let url = ConfigValue.PageIndex || ''
          wx.navigateToMiniProgram({
            appId: appid,
            path: url,
            success(res) {
              console.log('成功跳转第三方小程序')
            },
            fail: function(res) {
              wx.showModal({
                title: '提示',
                content: '跳转小程序失败',
                showCancel: false,
                confirmText: '确认',
              })
            },
          })
        }
      },
      errorCallback: function(res) {},
    })
  },
  // 头部调用loadPageData方法，不调参数
  loadPageDataadd: function() {
    this.loadPageData()
    this.getLocationDZ(this.data.dzmalllist)
    this.Getmallconfig()
  },
  /*****************************重写标准的功能****************************************/
}

module.exports = {
  setPage,
}
