const common = require('../../../utils/common.js')
const initPageData = require('../../../extra/page/initPageData.js')
const master = require('../../../utils/app/master.js')
Page(
  master.build({
    data: {
      statusBarHeight: getApp().globalData.statusBarHeight,
      backgroundValue: 'rgba(255,255,255,0)',
      isFirstIn: true, // 是否首次进入个人中心页面
      isLogin: false,
      globalSetting: {},
      pageJson: [],
      ua_page: 'center',
      mainClass: 'wrap wrap_v2',
      mainStyle: '',
      menuBottom: '',
      fAdBottom: '',
      bottomMenuHeight: '',
      isOpenCheckIn: false, // 会员消息相关
      syncErrCode: 0, // 开卡失败状态
      isNotFillFieldForReCreateMallCard: false, // 重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: '', // 会员卡条形码
        qrCodeUrl: '', // 会员卡二维码
        cardNo: '', // 卡号
        cardTitle: '', // 卡标题
        codeHide: true, // 是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) / 2}px`,
      },
      urlJson: {}, // 跳转地址集合
      giftHide: false, // 礼包是否关闭
      giftMemerberHide: false, // 完善个人资料是否关闭
      countdown: '刷新', // 刷新倒计时
      intervalStarted: false, // 倒计时是否开始
      ref: true, // 是否可以刷新会员卡信息
      cardNo: '',
      setTimeInterval: '',
      // 测试绑定手机号码
      isShowPhone: false,
      nearby: {}, // 距离最近的一个商场对象
      isShowModal: false, // 距离弹窗
      popShow: false, // 弹窗广告的切换
      longImgPageIndex: 1, // 长图的pageIndex
      isAddminiShow: false,
      pageTitle: '',
      loadPageData: {},
      pageUrl: '',
      // 微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },
        {
          msgkey: 204,
          template: null,
        },
        {
          msgkey: 503,
          template: null,
        },
      ],
      IsGrayTheme: '',
      needRenderLoginTemps: false,
      renderData: {},
      hasReqCoupon: false,
    },
    autologinCallback () {
      this.setData({
        isLogin: common.isLogin(),
      })
    },
    // 处理数字
    formatCount: function (num) {
      return num > 1e5 ? `${parseInt((num / 1e4).toFixed(2))}W` : num
    },

    // 获取会员卡级列表,此处等同于获取幸福值卡级列表
    getMallCardList: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/GetMemberCardConfig`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var result = res.d
            if (result.length > 0) {
              for (var i = 0; i < result.length; i++) {
                var data = result[i]
                data.CardPhoto = common.formatImgUrl(data.Photo, 582, 320, 3, 80, '_raw')
              }
            }
            let pageJson = self.data.pageJson
            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心幸福值模块') {
                  pageJson[item].cardList = result
                }
              }
              self.setData({
                pageJson: pageJson,
              })
            }
          }
        },
      })
    },

    getWbValueData () {
      const postData = {
        MallId: getApp().globalData.mallId,
      }
      const api = `${getApp().globalData.domain}api/customv2/WuYue/HappinessDetail`
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d) {
            let happinesses = res.d.happinesses
            const happinessValue = res.d.happinessValue
            const curLevelId = res.d.cardTypeID
            const pageJson = this.data.pageJson
            let currentCardIndex = 0

            if (pageJson != null) {
              for (var item in pageJson) {
                if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心幸福值模块') {
                  pageJson[item].wbValue = happinessValue

                  let innerCardIndex = happinesses.findIndex(item => item.cardTypeID == curLevelId && !item.isUpAndDownGrade) // 是否是内部卡,针对内部卡做特殊处理
                  if (innerCardIndex >= 0) {
                    let innerCard = happinesses[innerCardIndex]
                    innerCard.originIndex = innerCardIndex
                    innerCard.isCurrentLevel = true
                    happinesses = [].concat(innerCard)
                  } else {
                    happinesses = happinesses.filter(item => item.isUpAndDownGrade) // 去除内部卡
                    happinesses.forEach((item, index) => {
                      // 处理权益列表数据
                      if (item.happinessRights && item.happinessRights.length > 0) {
                        item.happinessRights.forEach(subitem => {
                          subitem.icon = common.formatImgUrl(subitem.icon)
                        })
                      }
                      // 当前等级
                      if (item.cardTypeID == curLevelId) {
                        item.isCurrentLevel = true
                        currentCardIndex = index // 当前等级卡片index
                      }
                      // 进度条比例
                      item.percent = (happinessValue / item.maxHappinessValue) * 100
                      item.percent = item.percent > 100 ? 101 : item.percent
                    })
                  }

                  pageJson[item].currentCardIndex = currentCardIndex
                  pageJson[item].wbList = happinesses
                } else if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心用户信息') {
                  pageJson[item].wbValue = this.formatCount(happinessValue)
                }
              }
              this.setData({
                pageJson: pageJson,
              })
            }
          }
        },
        errorCallback: err => {},
      })
    },

    // 幸福值卡片切换
    cardChange (val) {
      const index = val.detail.current
      const pageJson = this.data.pageJson
      if (pageJson != null) {
        for (var item in pageJson) {
          if (
            pageJson[item] &&
            (pageJson[item].Name == '吾悦集团-小程序-个人中心幸福值模块' || pageJson[item].Name == '吾悦集团-小程序-个人中心用户卡级展示')
          ) {
            pageJson[item].currentCardIndex = index
          }
        }
        this.setData({
          pageJson: pageJson,
        })
      }
    },
    // 展示权益弹窗
    showRightDeatil (item) {
      const data = item.currentTarget.dataset.obj
      this.setData({
        isShowRightDetail: true,
        rightDeatilData: data,
      })
    },
    /**
     * 获取会员标签信息
     */
    GetUserTagByUserID: function () {
      var self = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/BFC/GetUserTagByUserID`, postData, {
        successCallback (res) {
          let pageJson = self.data.pageJson
          if (pageJson != null) {
            for (var item in pageJson) {
              if (pageJson[item]) {
                pageJson[item].isLogin = self.data.isLogin
              }
              if (pageJson[item] && pageJson[item].Name == '吾悦集团-小程序-个人中心-用户组件') {
                if (!common.isNullOrEmpty(res.d.TagTitle)) {
                  var icon = common.formatImgUrl(res.d.Photo, 480, 654)
                  // pageJson[item].UserInfo.cardTitle = res.d.TagTitle
                  pageJson[item].UserInfo.tagTitle = res.d.TagTitle
                  pageJson[item].UserInfo.tagTelNum = res.d.TelNum
                  pageJson[item].UserInfo.tagTelPhoto = icon
                }
              }
            }
            self.setData({
              pageJson: pageJson,
            })
          }
        },
        errorCallback (err) {},
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let id = options.id
      initPageData.setPage(this)
      let mallid = common.getCookie('selectMallId')
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      let loadPageData = {
        // MallID: getApp().globalData.mallId,
        PageType: 2,
        Platform: 11,
        AppId: getApp().globalData.appId,
      }
      this.setData({
        loadPageData: loadPageData,
      })
      this.loadPageData()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getMallExtentionConfig(
        {
          MallID: 10000,
          ConfigKey: 'XCWY_CustomRights',
        },
        this.initUrl
      )
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      var obj = wx.getLaunchOptionsSync()
      this.setData({
        scene: obj.scene,
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
      }
      this.loadPageData()
    },
    closecallback () {
      this.setData({
        isAddminiShow: false,
        isFirstIn: true,
      })
    },
    _getLabel () {
      const postData = {
        MallId: getApp().globalData.mallId,
        UID: common.getUid(),
      }
      common.invokeAPI(`${this.domain}api/customv2/Member/UserTagList`, postData, {
        successCallback: res => {
          this.setData({
            labelData: res.d.slice(0, 5),
          })
        },
        errorCallback: error => {},
      })
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        isFirstIn: true,
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},
    getMallExtentionConfig: function (postData, callback) {
      common.invokeAPI(`${this.domain}api/custom/MallExtentionConfig/GetMallExtentionConfig`, postData, {
        successCallback: function (res) {
          if (callback) {
            callback(res.d)
          }
        },
      })
    },
    // 获取全局页面数据
    getMallCardLevel: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/custom/common/GetUserAndMallCard`, postData, {
        successCallback: function (res) {
          if (res.d !== null) {
            self.setData({
              cardLevel: res.d.CardLevel,
              CardTitle: res.d.CardTitle,
            })
          }
        },
        errorCallback: function (res) {},
      })
    },

    getMallCardUpCondition: function () {
      let self = this
      let postData = { MallID: getApp().globalData.mallId }
      // postData={ MallID: 10310 }
      common.invokeAPI(`${self.domain}api/custom/XCWY/UpgradeDifference`, postData, {
        successCallback: function (res) {
          let condition = res.d
          if (condition.GradeConditionList && condition.GradeConditionList.length > 0) {
            if (condition.GradeConditionList.length >= 2) {
              condition.GradeConditionList = condition.GradeConditionList.slice(0, 2)
            }
            var list = condition.GradeConditionList
            list.forEach(element => {
              element.ConditionValue = Math.round(element.ConditionValue)
            })
            condition.GradeConditionList = list
          }
          if (condition != null && condition.DeGradeCondition != null && condition.DeGradeCondition.TotalAmountBonus != null) {
            condition.DeGradeCondition.TotalAmountBonus = Math.round(condition.DeGradeCondition.TotalAmountBonus)
          }
          self.setData({
            condition: condition,
          })
          if (condition.GradeConditionList && condition.GradeConditionList.length > 0) {
            console.log('condition.GradeConditionList', condition.GradeConditionList)
          }
        },
      })
    },

    // swiper滑动切换
    swiperChange (e) {
      let self = this
      var idx = e.detail.current
      if (idx >= 2) {
        self.setData({
          scrollleft: 80 * (idx + 1),
        })
      } else {
        self.setData({
          scrollleft: 0,
        })
      }
      self.setData({
        indexNum: idx,
      })
    },

    // 切换弹框中等级
    exchangecard (e) {
      let self = this
      var navigitionIndex = e.currentTarget.dataset.index
      if (navigitionIndex >= 2) {
        self.setData({
          scrollleft: 80 * (navigitionIndex + 1),
        })
      } else {
        self.setData({
          scrollleft: 0,
        })
      }
      self.setData({
        indexNum: navigitionIndex,
      })
    },

    // 打开弹框
    viewright () {
      var that = this
      that.setData({
        showright: true,
      })
    },
    // 关闭弹框
    closepal () {
      var that = this
      that.setData({
        showright: false,
      })
    },
    gotoright () {
      var that = this
      that.setData({
        showright: false,
      })
      common.goRoutePage(that.data.urlJson.userRightUrl)
    },
    // 跳转到优惠券
    gotoMyCoupon: function () {
      let isLogin = this.data.isLogin
      let myCouponUrl = `${getApp().globalData.domain}a/coupon/${getApp().globalData.mallId}` // 跳转链接
      if (isLogin) {
        common.goRoutePage(myCouponUrl)
      } else {
        common.goAuthPage(myCouponUrl)
      }
    },
    // 跳转到消息列表
    gotoMsg: function () {
      let isLogin = this.data.isLogin
      let myMsgUrl = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Notice/List`
      if (isLogin) {
        common.goRoutePage(myMsgUrl)
      } else {
        common.goAuthPage(myMsgUrl)
      }
    },

    UpgradeDifference: function () {
      let self = this
      let postData = { MallID: getApp().globalData.mallId }
      // postData={ MallID: 10310 }
      common.invokeAPI(`${self.domain}api/custom/XCWY/UpgradeDifference`, postData, {
        successCallback: function (res) {
          let data = self.data.pageJson
          for (let item in data) {
            if (data[item] && data[item].Name == '吾悦集团-小程序-个人中心-用户组件') {
              data[item].UpgradeDifference = res.d
              if (data[item].UpgradeDifference.GradeConditionList) {
                let GradeYearConditions = {
                  '1': '1年内',
                  '2': '2年内',
                  '3': '3年内',
                  '4': '4年内',
                  '5': '5年内',
                  '63': '3个月内',
                  '66': '6个月内',
                  '69': '9个月内',
                }
                data[item].UpgradeDifference.GradeConditionList.forEach(item => {
                  let UpGradeTimeConditions = {
                    '1': '',
                    '2': '近1年内',
                    '3': '当天',
                    '4': '当月',
                    '5': '本财年',
                    '6': `办卡之日起${GradeYearConditions[item.GradeYearCondition]}`,
                    '7': `变为当前等级之日起${GradeYearConditions[item.GradeYearCondition]}`,
                    '8': '最近30天',
                    '9': '最近90天',
                    '11': '连续三个月',
                  }
                  switch (item.UpGradeCondition) {
                    case 1:
                      item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}消费`
                      break
                    case 2:
                      item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}增加积分`
                      break
                    case 3:
                      item.UpGradeConditiontxt = `${UpGradeTimeConditions[item.UpGradeTimeCondition]}消费积分`
                      break
                  }
                  item.schedule = parseInt((item.CurrentConditionValue / item.ConditionSumValue) * 100)
                })
              }
            }
          }
          self.setData({
            pageJson: data,
          })
        },
      })
    },

    HierarchicalPrivilege: function () {
      let self = this
      let postData = { MallID: getApp().globalData.mallId }
      common.invokeAPI(`${self.domain}api/custom/XCWY/HierarchicalPrivilege`, postData, {
        successCallback: function (res) {
          let data = self.data.pageJson
          let caedindex = 0
          for (let item in data) {
            if (data[item] && (data[item].Name == '吾悦集团-小程序-个人中心-用户组件' || data[item].Name == '吾悦集团-小程序-个人中心用户卡级展示')) {
              res.d.forEach((item, index) => {
                item.CardImg = common.formatImgUrl(item.CardImg)
                item.Hierarchicals.forEach(i => {
                  i.HierarchicalIco = common.formatImgUrl(i.HierarchicalIco)
                })
                if (self.data.UserInfo?.CardLevel == item.CardLevel) {
                  item.isCurrentLevel = true
                } else {
                  item.isCurrentLevel = false
                }
              })
              data[item].HierarchicalPrivilege = res.d
              self.setData({
                pageJson: data,
                indexNum: caedindex,
              })
            }
          }
        },
      })
    },
  })
)
