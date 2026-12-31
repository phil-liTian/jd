const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
import { getCheckBlackCard } from '../../../../extra/apis/card/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight,
      raidersCard: {},
      condition: {},
      ruleList: [],
      scrollleft: 0,
      yearConditionValue: '',
      dayConditionValue: '',
      CurrentMemberCardName: '',
      customGradeConditionList: [],
      curIndex: 0,
      needDayValue: '', // 当天需要消费的金额
      needYearValue: '', // 1年内需要消费的金额
      hasSaleValue: 0, // 当天消费金额
      hasYearSaleValue: 0, // 1年内的消费金额
      CurrentMemberCardLevel: 1, // 当前等级
      ConditionSumDayValue: '',
      ConditionSumYearValue: '',
      tabs: [
        {
          name: '升级',
        },
        {
          name: '保级',
        },
      ],
      changeTime: '',
      saveConditionValue: '', // 保级条件
      saveConditionValue1: '',
      saveConditionValue2: '', // 最高级保级条件
      nextLevel: true, // 是否有下一级
      saveConditionMoney: 0, // 最高级时候的消费金额
      scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      img0: '',
      img1: '',
      img2: '',
      img3: '',
      hasSaveLevel: true, // 是否有保级数据
      hasWhiteGold: false, // 最高级  是否有保级数据
      isCardAutoDegrade: false,
      hasData: true,
      headBarHeight: getApp().globalData.statusBarHeight + 44,
      cardEndTime: '',
      ConditionMaxValue: 0,
      regiTime: '', // 注册时间
      blackCardInfo: {
        isBlackCard: false,
        IsGloryBlackCard: false,
        upgradeTime: '',
      },
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.getCustomUserInfo()
      this.getMemberRaidersCard()
      this.getCheckBlackCard()
      this.getUserAndMallCard()
      this.getDemotionRuleList()
    },
    chooseTab (e) {
      const index = e.currentTarget.dataset.index
      const CurrentMemberCardLevel = this.data.CurrentMemberCardLevel
      if ((CurrentMemberCardLevel == 1 && index == 1) || (CurrentMemberCardLevel == 3 && index == 0)) {
        return
      }
      const hasSaveLevel = this.data.hasSaveLevel
      const isCardAutoDegrade = this.data.isCardAutoDegrade
      if (!hasSaveLevel || !isCardAutoDegrade) {
        return
      }

      this.setData({
        curIndex: index,
      })
    },
    getMemberRaidersCard: function () {
      let self = this
      common.invokeAPI(
        `${self.domain}api/user/User/GetMemberRaidersCard`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let raidersCard = res.d
            let memberCardConfigList = raidersCard.MemberCardConfigList
            let menberCardConfigID = raidersCard.MenberCardConfigID
            const curCardInfo = memberCardConfigList.filter(ele => ele.ID === menberCardConfigID)
            if (curCardInfo) {
              self.setData({
                CurrentMemberCardName: curCardInfo[0].Title,
                CurrentMemberCardLevel: curCardInfo[0].CardLevel,
              })
            }
            let currentLevel = 0
            for (var i in memberCardConfigList) {
              if (menberCardConfigID == memberCardConfigList[i].ID) {
                currentLevel = memberCardConfigList[i].CardLevel
              }
            }
            let cardItemWidth = 230
            let cardwidth = memberCardConfigList.length >= 4 ? memberCardConfigList.length - 1 : 2
            if (cardwidth == 2) {
              cardItemWidth = 343
            } else if (cardwidth == 1) {
              cardItemWidth = 686
            }
            raidersCard.cardItemWidth = cardItemWidth
            raidersCard.currentLevel = currentLevel - 1
            raidersCard.cardwidth = cardwidth

            // 若currentLevel大于2 当前等级居中显示
            let left = 0
            if (raidersCard.currentLevel >= 2) {
              left = (raidersCard.currentLevel - 1.5) * cardItemWidth
            }
            self.setData({
              raidersCard: raidersCard,
              scrollleft: left,
            })
          },
        }
      )
    },

    getGradeChangeRuleList: function () {
      let self = this
      common.invokeAPI(
        `${self.domain}api/user/User/GetGradeChangeRuleListV2`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let ruleList = res.d
            for (var i in ruleList.MCGradeChangeRuleList) {
              ruleList.MCGradeChangeRuleList[i].MemberCardPhoto = common.formatImgUrl(
                ruleList.MCGradeChangeRuleList[i].MemberCardPhoto,
                710,
                420,
                1,
                100,
                '_raw'
              )
            }
            self.setData({
              ruleList: ruleList,
            })
          },
        }
      )
    },

    getMallCardUpCondition: function () {
      let self = this
      common.invokeAPI(
        `${self.domain}api/user/User/GetMallCardUpCondition`,
        { MallID: getApp().globalData.mallId },
        {
          successCallback: function (res) {
            let condition = res.d
            self.setData({
              condition: condition,
            })
            console.log('condition', condition)
            const CurrentMemberCardName = self.data.CurrentMemberCardName
            if (condition.GradeConditionList && condition.GradeConditionList.length > 0 && CurrentMemberCardName != '白金卡') {
              console.log('有下一级')
              self.setData({
                nextLevel: true,
              })
              self.drowCricle()
            } else {
              console.log('无下一级')
              // 无下一级
              self.setData({
                nextLevel: false,
                curIndex: 1,
              })
            }
            self._isUpgrade() // 是否开启升降级
          },
        }
      )
    },

    async getCheckBlackCard () {
      const res = await getCheckBlackCard()
      // res.d = {
      //   IsBlackCard: true,
      //   IsGloryBlackCard: false,
      //   UpgradeTime: '2022-04-08 13:59:23',
      // }
      let upgradeTime = ''
      if (res?.d?.UpgradeTime) {
        upgradeTime = res.d.UpgradeTime.split(' ')[0] || ''
      }
      this.setData({
        blackCardInfo: {
          isBlackCard: res?.d?.IsBlackCard || false,
          IsGloryBlackCard: res?.d?.IsGloryBlackCard || false,
          upgradeTime: upgradeTime,
        },
      })
    },
    getCustomUserInfo () {
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/common/GetUserAndMallCard`, postData, {
        successCallback: res => {
          console.log('用户信息', res)
          const regiTime = common.dateFormat(res.d.RegisterTime, 'yyyy年M月d日')
          this.setData({
            regiTime,
          })
        },
      })
    },
    getUserAndMallCard: function () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/user/user/GetUserAndMallCard`, postData, {
        successCallback: async res => {
          if (res.d !== null) {
            let info = res.d

            if (info.SyncState != 2) {
              var redirect = self.pageUrl
              var obcUrl = `${self.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${encodeURIComponent(redirect)}`
              common.goRoutePage(obcUrl, 'redirectTo')
            } else {
              self.getChangeTime() // 卡等级变更时间
              // self.getGradeChangeRuleList() //升降级规则从crm获取
              self.getGradeChangeRuleList2() // 升降级规则  从定制后台获取

              await self.getMallCardUpCondition()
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
        },
      })
    },

    _isUpgrade () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv2/xtd/GetMallCardUpgradeDowngradeSetting`, postData, {
        successCallback: res => {
          console.log('是否降级', res)
          this.setData({
            isCardAutoDegrade: res.d.isCardAutoDegrade, // 是否开启降级 true开启   false不开启
          })
          self.getCustomUpCondition() // 升级
        },
      })
    },
    getChangeTime () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/customv2/xtd/GetGradeRecord`, postData, {
        successCallback: res => {
          if (res.d && res.d.length > 0) {
            const changeTime = common.dateFormat(res.d[res.d.length - 1].createTime, 'yyyy年M月d日')
            self.setData({
              changeTime,
            })
          }
        },
      })
    },

    // 白金保级规则
    getDemotionRuleList: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/custom/Common/QueryMemberDemotionConditionAsync`, postData, {
        successCallback: function (res) {
          let result = res.d
          if (res.d != null) {
            const MallCardPreDeDetailList = result.MallCardPreDeDetailList
            const max = Math.max.apply(
              Math,
              MallCardPreDeDetailList.map(function (o) {
                return o.ConditionValue
              })
            )
            console.log('max', max)
            const index = MallCardPreDeDetailList.findIndex(ele => ele.ConditionValue == max)
            console.log('index', index)

            const ConditionValue = MallCardPreDeDetailList[index].ConditionValue // 条件金额
            const MallCardConditionValue = MallCardPreDeDetailList[index].MallCardConditionValue // 消费金额

            self.setData({
              cardEndTime: common.dateFormat(result.EndTime, 'yyyy年M月d日'),
              saveConditionValue2: ConditionValue,
              saveConditionMoney: MallCardConditionValue,
              showConditionValue: parseFloat((ConditionValue- MallCardConditionValue).toFixed(2)),
              hasWhiteGold: true,
              hasData: true,
            })
            const degrees = (MallCardConditionValue / ConditionValue) * 360
            console.log('degrees白金保级', degrees)
            var end = -((2 * Math.PI) / 360) * degrees
            self.drawProgressbg('canvasArc3', end, 3, degrees)
          } else {
            self.setData({
              hasWhiteGold: false,
            })
          }
        },
        errorCallback: () => {
          self.setData({
            hasWhiteGold: false,
          })
        },
      })
    },
    saveLevelCondition (CurrentMemberCardID) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/custom/common/GetGradeChangeRuleList`, postData, {
        successCallback: res => {
          console.log('保级规则', res)
          const filterArr = res.d.filter(ele => ele.CurrentMemberCardConfigID == CurrentMemberCardID).filter(item => item.GradeType == 1)

          if (filterArr.length > 0) {
            const gradeList = filterArr[0].GradeConditionList
            const max = Math.max.apply(
              Math,
              gradeList.map(function (o) {
                return o.ConditionValue
              })
            )
            const index = gradeList.findIndex(ele => ele.ConditionValue === max)

            const ConditionMaxValue = gradeList[index].ConditionValue // 条件金额

            console.log('ConditionMaxValue1', ConditionMaxValue)
            const hasYearSaleValue = this.data.hasYearSaleValue
            self.setData({
              ConditionMaxValue, // 最大的条件金额
              hasSaveLevel: true,
              saveConditionValue1: ConditionMaxValue,
              saveConditionValue: this.thousandSeparator(ConditionMaxValue - hasYearSaleValue), // 保级还需消费
            })
            const saveConditionValue = ConditionMaxValue

            const degrees = (hasYearSaleValue / saveConditionValue) * 360
            console.log('degrees1', degrees)
            var end = -((2 * Math.PI) / 360) * degrees
            self.drawProgressbg('canvasArc2', end, 2, degrees)
            self.setData({
              hasData: true,
            })
          } else {
            self.setData({
              hasSaveLevel: false,
            })
          }
        },
      })
    },
    thousandSeparator (num) {
      return (
        num &&
        (num.toString().indexOf('.') != -1
          ? num.toString().replace(/(\d)(?=(\d{3})+\.)/g, function ($1, $2) {
            return `${$2},`
          })
          : num.toString().replace(/(\d)(?=(\d{3})+\b)/g, function ($1, $2) {
            return `${$2},`
          }))
      )
    },
    getCustomUpCondition () {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${self.domain}api/custom/common/GetMallCardUpCondition`, postData, {
        successCallback: res => {
          const GradeConditionList = res.d.GradeConditionList
          const CurrentMemberCardID = res.d.CurrentMemberCardID

          if (GradeConditionList) {
            // 有下级
            for (const item of GradeConditionList) {
              item.needValue = item.ConditionValue - item.CurrentConditionValue
            }
            // 升级需要 当天消费的金额
            const curday = GradeConditionList.filter(ele => ele.UpGradeTimeCondition == 3)
            if (curday.length > 0) {
              self.setData({
                ConditionSumDayValue: curday[0].ConditionSumValue,
                hasSaleValue: curday[0].CurrentConditionValue,

                needDayValue: this.thousandSeparator(((curday[0].ConditionSumValue*100 - curday[0].CurrentConditionValue*100)/100).toFixed(2)),
              })
            }
            // 升级需要 1年内消费的金额
            const curYear = GradeConditionList.filter(ele => ele.UpGradeTimeCondition == 2)
            if (curYear.length > 0) {
              self.setData({
                ConditionSumYearValue: curYear[0].ConditionSumValue,
                hasYearSaleValue:curYear[0].CurrentConditionValue,
                needYearValue: this.thousandSeparator(((curYear[0].ConditionSumValue*100 - curYear[0].CurrentConditionValue*100)/100).toFixed(2)),
              })
            }
            self.setData({
              customGradeConditionList: GradeConditionList,
              hasData: true,
            })
          }
          console.log('是否降级', self.data.isCardAutoDegrade)
          const isCardAutoDegrade = self.data.isCardAutoDegrade
          if (isCardAutoDegrade) {
            // 开启降级
            if (!self.data.nextLevel) {
              // 没有下一级   调用第三方降级
              self.setData({
                hasData: true,
              })
              self.getDemotionRuleList()
            } else {
              // 有下一级 调用保级接口
              self.saveLevelCondition(CurrentMemberCardID)
            }
          } else {
            // 关闭降级
            if (!self.data.nextLevel) {
              self.setData({
                hasWhiteGold: false,
                hasData: true,
              })
            } else {
              self.setData({
                hasSaveLevel: false,
                hasData: true,
              })
            }
          }
        },
      })
    },
    getGradeChangeRuleList2 () {
      const params = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${this.domain}api/custom/xtd/GetCardRuleConfig`, params, {
        successCallback: res => {
          let ruleList = res.d
          console.log('升降级规则', ruleList)
          for (const item of ruleList) {
            if (item.UpgradeRules) {
              item.UpgradeRules = item.UpgradeRules.split('\n')
            }
            if (item.DegradationRules) {
              item.DegradationRules = item.DegradationRules.split('\n')
            }
            item.CardPhoto = common.formatImgUrl(item.CardPhoto, 710, 420, 1, 100, '_raw')
          }

          this.setData({
            ruleList,
          })
        },
      })
    },
    // 循环循环绘制圆
    drowCricle: async function () {
      const GradeConditionList = this.data.condition.GradeConditionList
      const todays = GradeConditionList.filter(ele => ele.ConditionTitle === '今日消费')
      const years = GradeConditionList.filter(ele => ele.ConditionTitle === '最近一年消费')
      const arrs = [...todays, ...years]
      // 循环绘制圆
      arrs.forEach((ele, index) => {
        var id = `canvasArc${index}`
        // var end = -(ele.number / ele.endNum) * 2 * Math.PI
        // 绘制的圆弧度数
        var degrees = ele.ProgressRate

        var end = -((2 * Math.PI) / 360) * degrees
        console.log('end', end)
        setTimeout(() => {
          this.drawProgressbg(id, end, index, degrees)
        }, 100)
      })
    },

    drawProgressbg: function (id, end, index, degrees) {
      console.log('id', id)
      console.log('index', index)

      let that = this
      // 页面渲染完成
      var cxt_arc = wx.createCanvasContext(id) // 创建并返回绘图上下文context对象。
      var w, h, l
      wx.createSelectorQuery()
        .select(`.cir${index}`)
        .boundingClientRect(function (rect) {
          w = rect.width / 2
          h = rect.height / 2
          l = 12 // 线宽度

          // 背景圆弧
          cxt_arc.setLineWidth(l)
          if (id == 'canvasArc1' || id == 'canvasArc2' || id == 'canvasArc3') {
            // 年内消费
            cxt_arc.setStrokeStyle('#FCF5E9')
          } else {
            cxt_arc.setStrokeStyle('#FFF8F1')
          }

          cxt_arc.setLineCap('round')
          cxt_arc.beginPath() // 开始一个新的路径
          cxt_arc.arc(w, h, w - l, 0, 2 * Math.PI, true) // 设置一个原点(w,h)，半径为100的圆的路径到当前路径
          cxt_arc.stroke() // 对当前路径进行描边

          // 进度圆弧 0和 180度特殊处理
          if (end != '0') {
            cxt_arc.setLineWidth(l)
            if (id == 'canvasArc1' || id == 'canvasArc2' || id == 'canvasArc3') {
              // 年度
              cxt_arc.setStrokeStyle('#F4DBB5')
            } else {
              cxt_arc.setStrokeStyle('#FFC392')
            }
            cxt_arc.setLineCap('round')
            cxt_arc.beginPath() // 开始一个新的路径
            const startDegree = 0
            const per = (degrees / 360) * 100
            var percent = 360 * ((per - 0) / (100 - 0)) // 计算结果
            console.log('percent', per)
            // cxt_arc.arc(w, h, w - l, (Math.PI * 1) / 2, end + (Math.PI * 1) / 2, true)
            cxt_arc.arc(
              w,
              h,
              w - l,
              (startDegree * Math.PI) / 180 - 0.5 * Math.PI,
              (percent * Math.PI) / 180 + (startDegree * Math.PI) / 180 - 0.5 * Math.PI,
              false
            )
            cxt_arc.stroke() // 对当前路径进行描边
          }
          cxt_arc.draw(false, () => {
            setTimeout(() => {
              wx.canvasToTempFilePath({
                canvasId: id,
                success: res => {
                  that.setData({
                    [`img${index}`]: res.tempFilePath,
                  })
                },
              })
            }, 200)
          })
        })
        .exec()
    },
  })
)
