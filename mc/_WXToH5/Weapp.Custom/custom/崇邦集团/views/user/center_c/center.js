const common = require("../../../utils/common.js")
const initPageData = require("../../../extra/page/initPageData.js")
const master = require("../../../utils/app/master.js")
Page(
  master.build({
    data: {
      isLogin: false,
      isFirstIn: true, //是否首次进入
      pageJson: [],
      ua_page: "center",
      mainClass: "wrap wrap_v2",
      mainStyle: "",
      menuBottom: "",
      fAdBottom: "",
      bottomMenuHeight: "",
      isOpenCheckIn: false, //会员消息相关
      syncErrCode: 0, //开卡失败状态
      isNotFillFieldForReCreateMallCard: false, //重新开卡时，是否不需要填写会员开卡字段
      codeJson: {
        barCodeUrl: "", //会员卡条形码
        qrCodeUrl: "", //会员卡二维码
        cardNo: "", //卡号
        cardTitle: "", //卡标题
        codeHide: true, //是否隐藏,
        qrCodeStyle: `margin-top:${(getApp().globalData.statusBarHeight + 44) /
          2}px`,
      },
      urlJson: {}, //跳转地址集合
      giftHide: false, //礼包是否关闭
      giftMemerberHide: false, //完善个人资料是否关闭
      countdown: "刷新", //刷新倒计时
      intervalStarted: false, //倒计时是否开始
      ref: true, //是否可以刷新会员卡信息
      cardNo: "",
      setTimeInterval: "",
      //测试绑定手机号码
      isShowPhone: false,
      nearby: {}, //距离最近的一个商场对象
      isShowModal: false, //距离弹窗
      popShow: false, //弹窗广告的切换
      longImgPageIndex: 1, //长图的pageIndex
      isAddminiShow: false,
      pageTitle: "",
      loadPageData: {},
      pageUrl: "",
      //微信模板消息数据配置
      subscribeMessageConfig: [
        {
          msgkey: 203,
          template: null,
        },
      ],
    },

    onReady: function() {},
    onShow: function() {
      var obj = wx.getLaunchOptionsSync()
      console.log(
        "getApp().globalData.statusBarHeight:",
        getApp().globalData.statusBarHeight,
      )
      this.setData({
        scene: obj.scene,
        isLogin: common.isLogin(),
      })
      if (this.data.isFirstIn) {
        return
      }
      initPageData.setPage(this)
      if (common.isLogin()) {
        this.getUserAndMallCard()
        this.data.pageJson.map((item, index) => {
          if (item && item.PageAsse == 19) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 2) {
            this.getMyCouponCount()
          } else if (item && item.PageAsse == 101) {
            this.getNoticeFavoriteAndCheckinCount()
          } else if (item && item.PageAsse == 102) {
            this.getUserGiftPackage()
            this.getUserGiftPackageForMemerInfo()
          } else if (item && item.PageAsse == 103) {
            this.getMemberPlus()
          } else if (item && item.PageAsse == 108) {
            this.getDistribtutionSummary()
          }
        })
      }
    },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        isFirstIn: true,
      })
    },

    onHide: function() {},
    onLoad: function(options) {
      let id = options.id
      initPageData.setPage(this)
      let mallid = common.getCookie("selectMallId")
      if (!common.isNullOrEmpty(mallid) && getApp().globalData.isGroup) {
        console.log(mallid)
        getApp().setMallId(mallid)
        common.switchMall()
      }
      this.initUrl()
      this.directMallGet()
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
    onReachBottom() {
      this.reachBottom()
    },
    UpgradeDifference: function(index) {
      setTimeout(() => {
        let self = this
        let postData = {
          MallID: getApp().globalData.mallId,
        }
        common.invokeAPI(
          getApp().globalData.domain +
            "api/custom/common/GetMallCardUpCondition",
          postData,
          {
            successCallback: res => {
              if (res.d) {
                let GradeYearConditions = {
                  "1": "1年内",
                  "2": "2年内",
                  "3": "3年内",
                  "4": "4年内",
                  "5": "5年内",
                  "63": "3个月内",
                  "66": "6个月内",
                  "69": "9个月内",
                }

                let cardUpCondition = res.d
                cardUpCondition.nextConditionValue =
                  cardUpCondition.ConditionSumValue -
                  cardUpCondition.CurrentConditionValue
                cardUpCondition.barLength =
                  (cardUpCondition.CurrentConditionValue /
                    cardUpCondition.ConditionSumValue) *
                  100
                cardUpCondition.GradeConditionList.forEach(item => {
                  const UpGradeTimeConditions = {
                    "1": "",
                    "2": "近1年内",
                    "3": "当天",
                    "4": "当月",
                    "5": "本财年",
                    "6": `办卡之日起${
                      GradeYearConditions[item.GradeYearCondition]
                    }`,
                    "7": `变为当前等级之日起${
                      GradeYearConditions[item.GradeYearCondition]
                    }`,
                    "8": "最近30天",
                    "9": "最近90天",
                    "11": "连续三个月",
                  }
                  switch (item.UpGradeCondition) {
                    case 1:
                      item.UpGradeConditiontxt =
                        UpGradeTimeConditions[item.UpGradeTimeCondition] +
                        "消费"
                      break
                    case 2:
                      item.UpGradeConditiontxt =
                        UpGradeTimeConditions[item.UpGradeTimeCondition] +
                        "增加积分"
                      break
                    case 3:
                      item.UpGradeConditiontxt =
                        UpGradeTimeConditions[item.UpGradeTimeCondition] +
                        "消费积分"
                      break
                  }
                })
                self.setData({
                  [`pageJson[${index}]`]: {
                    ...self.data.pageJson[index],
                    cardUpCondition,
                  },
                })
              }
            },
          },
        )
      }, 0)
    },
    // 切换等级说明显示状态
    toggleLevelDesc() {
      this.setData({
        showLevelDesc: !this.data.showLevelDesc,
      })
    },
  }),
)
