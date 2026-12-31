// views/activity/detail/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const site = require('../../../extra/page/site.js')
import initCalendar, { setTodoLabels, disableDay, switchView, enableDays } from '../../../extra/calendar/index'
import { salesCountByDay } from '../../../extra/apis/iceCreamMuseum/index'
import { getChoiseSessionList } from '../../../extra/apis/active'
import { getMallExtentionConfig } from '../../../extra/apis/common'
function signUpJoinInFor() {
  const { domain, mallId } = getApp().globalData
  return `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/joininfor`
}
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      notShare: false,
      sessionID: '',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      promotionID: -1,
      promotionStartTime: '', //体验开始时间
      div_signUpInfo: 'none', //报名说明是否隐藏
      p_AuditInfo: 'none', //审核要求是否隐藏
      p_DeductionBonusInfo: 'none', //报名要求是否隐藏
      p_ConditionInfo: 'none', //报名条件是否隐藏
      span_DeductionBonus: 'display',
      span_DeductionBonusUnit: 'none',
      span_DeductionPrice: 'none',
      span_DeductionPriceUnit: 'none',
      span_DeductionBonus2: 'none',
      btnStart: 'none',
      freeOrScore: '',
      scoreUnit: 'none',
      price: 'none',
      priceUnit: 'none',
      btnStartStyle: '',
      scoreUnitDec: '积分+ ',
      freeOrScoreDec: '免费参与',
      btnStartDec: '立即报名',
      spanSignUp: '报名需扣减',
      span_DeductionBonus2Dec: '，若未通过审核，则会返还积分',
      span_DeductionBonusUnitDec: '积分+',
      activityInfo: {},
      shareData: {},
      beginShare: false,
      isLogin: false,
      isShowDiscountMcComfirm: false,
      isPayShow: false,
      signUpTitle: '提交成功',
      scorePayPop: false,
      onlyScore: false,
      choiceSessionDateList: [],
      choiceSessionDateListShow: [], //多场次日期
      choiceSessionModelList: [], //场次时间
      enabledarr: [],
      moreDate: false,
      sessionSelected: [], //场次
      modelSelected: [{ numbers: 1 }], //选择的场次集合
      isopenDatePick: false,
      sessions: 0,
      botHeight: '',
      Pact: [],
      RemainingCount: 0,
      showAllAct: false,
      showConfirm: false,
      confirmTitle: '确认报名吗?',
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      const { domain, mallId } = getApp().globalData
      const homeUrl = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/index`
      // wx.removeStorageSync('activity_session_list')
      this.setData({
        jifen: getApp().globalData.jifen,
        scoreUnitDec: getApp().globalData.jifen + '+',
        span_DeductionBonus2Dec: '，若未通过审核，则会返还' + getApp().globalData.jifen,
        span_DeductionBonusUnitDec: getApp().globalData.jifen + '+',
      })
      //console.log("options = " + JSON.stringify(options));
      let promotionID = options.id
      let RemainingCount = options.RemainingCount
      //console.log("promotionID = " + promotionID);
      //let isLogin = common.isLogin();
      this.setData({
        RemainingCount,
        promotionID: promotionID,
        homeUrl,
        //isLogin: isLogin
      })
      //this.getActivityInfo();
      this.setCanShare()
    },
    /* 设置是否可以分享 */
    setCanShare() {
      getMallExtentionConfig({
        ConfigKey: 'iceCreamNoShareIds',
      }).then(res => {
        if (!res.d) {
          return
        }
        const { ConfigValue } = res.d
        const id = this.options.id
        const notShare = JSON.parse(ConfigValue)?.some(n => +n === +id)
        if (notShare) {
          this.setData({
            notShare: true,
          })
          // wx.hideShareMenu({
          //   menus: ['shareAppMessage', 'shareTimeline'],
          // })
        }
      })
    },
    switchView() {
      if (!this.weekMode) {
        switchView('week')
      } else {
        switchView()
      }
    },
    hideConfirm() {
      this.setData({
        showConfirm: false,
      })
    },
    cancelfuc() {
      var isopenDatePick = false
      this.setData({
        isopenDatePick: isopenDatePick,
        selectedDate: '',
      })
    },
    showMoreAct() {
      const showAllAct = this.data.showAllAct
      this.setData({
        showAllAct: !showAllAct,
      })
    },
    submitfuc() {
      var isopenDatePick = false
      let selectedDate = this.data.selectedDate
      console.log(selectedDate)
      let choiceSessionDateList = this.data.choiceSessionDateList
      let dateJson = {}
      for (var i in choiceSessionDateList) {
        if (choiceSessionDateList[i].SessionDate == selectedDate) {
          dateJson = choiceSessionDateList[i]
        }
      }
      this.htmlSelect(dateJson)
      this.dataChoice(dateJson.SessionDate)
      this.sessionData(dateJson.SessionDate)
      this.setData({
        isopenDatePick: isopenDatePick,
      })
    },

    openDatePick: function() {
      var isopenDatePick = true

      this.setData({
        isopenDatePick: isopenDatePick,
      })
    },
    initCalendar: function(enabledarr) {
      let that = this
      let selectedDate = this.data.selectedDate
      if (this.data.moreDate) {
        selectedDate = enabledarr[0]
        this.setData({
          selectedDate: selectedDate,
        })
      }
      for (var i in enabledarr) {
        enabledarr[i] = common.dateFormat(enabledarr[i], 'yyyy-M-d')
      }
      initCalendar({
        // multi: true, // 是否开启多选,
        // disablePastDay: true, // 是否禁选过去日期
        defaultDay: enabledarr[0], // 初始化日历时指定默认选中日期，如：'2018-3-6' 或 '2018-03-06'
        /**
         * 选择日期后执行的事件
         * @param { object } currentSelect 当前点击的日期
         * @param { array } allSelectedDays 选择的所有日期（当mulit为true时，才有allSelectedDays参数）
         */
        afterTapDay: currentSelect => {
          selectedDate = currentSelect.year + '-' + currentSelect.month + '-' + currentSelect.day
          selectedDate = common.dateFormat(selectedDate, 'yyyy-MM-dd')
          that.setData({
            selectedDate: selectedDate,
          })
        },
        whenChangeMonth() {
          //console.log(current);
          //console.log(next);
        },
        /**
         * 日期点击事件（此事件会完全接管点击事件）
         * @param { object } currentSelect 当前点击的日期
         * @param { object } event 日期点击事件对象
         */
        // onTapDay(currentSelect, event) {
        //   console.log(currentSelect);
        //   console.log(event);
        // },
        /**
         * 日历初次渲染完成后触发事件，如设置事件标记
         */
        afterCalendarRender() {
          const data = []
          // 异步请求
          setTimeout(() => {
            setTodoLabels({
              pos: 'bottom',
              dotColor: '#40',
              days: data,
            })
            disableDay(1)
          }, 1000)
          //enableArea(['2019-3-7', '2019-3-28']);
          // 设置可选日期
          enableDays(enabledarr)
          //enableDays(['2019-03-07', '2019-03-28']);
        },
      })
    },
    _getMultiTimes(PromotionID, singleCount) {
      const postData = {
        MallID: getApp().globalData.mallId,
        PromotionID,
        Version: 2,
      }
      let { date } = this.options

      let that = this
      Promise.all([
        getChoiseSessionList(postData),
        salesCountByDay({
          activityID: PromotionID,
          day: date,
        }),
      ]).then(([res, res1]) => {
        const { d: dateListObj } = res1
        const dateList = Object.keys(dateListObj).map(n => ({ date: n, count: dateListObj[n] }))
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', dateList)
        date = decodeURIComponent(date)?.replace(/-/g, '/')
        res.d.ChoiceSessionDateList = res.d?.ChoiceSessionDateList?.filter(n => n?.SessionDate?.includes(date)) || []
        let isAudit = res.d.IsAudit
        let choiceSessionDateList = res.d.ChoiceSessionDateList //日期
        let choiceSessionModelList = res.d.ChoiceSessionModelList //场次

        let enabledarr = []
        let moreDate = false
        if (choiceSessionDateList.length == 0 || choiceSessionModelList.length == 0) {
          return
        }
        //日期排序
        choiceSessionDateList.sort(function(a, b) {
          return a.SessionDate > b.SessionDate ? 1 : -1
        })
        if (choiceSessionDateList.length >= 6) {
          moreDate = true
        }
        for (var i = 0; i < choiceSessionDateList.length; i++) {
          //格式化日期
          if (i === 0) {
            choiceSessionDateList[i].type = 'active'
          } else {
            choiceSessionDateList[i].type = ''
          }
          choiceSessionDateList[i].SessionDate = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy-MM-dd')
          choiceSessionDateList[i].date = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yy年MM月dd日')
          //初始化日期选择控件数据
          enabledarr.push(choiceSessionDateList[i].SessionDate)
        }
        for (var i = 0; i < choiceSessionModelList.length; i++) {
          choiceSessionModelList[i].SessionDate = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy-MM-dd')
          choiceSessionModelList[i].date = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yy年MM月dd日')
          //格式化场次选择时间
          choiceSessionModelList[i].SessionStartTime = common.dateFormat(choiceSessionModelList[i].SessionStartTime, 'HH:mm')
          choiceSessionModelList[i].SessionEndTime = common.dateFormat(choiceSessionModelList[i].SessionEndTime, 'HH:mm')
          choiceSessionModelList[i].IsAudit = isAudit
          choiceSessionModelList[i].type = ''
          /* 设置定制库存 */
          const dateItem = dateList.find(n => n.date === choiceSessionModelList[i]?.SessionStartTime)
          choiceSessionModelList[i].StoreRemaindCount = Math.min(Math.floor(dateItem?.count / singleCount) || 0, choiceSessionModelList[i].StoreRemaindCount)
        }
        choiceSessionModelList = choiceSessionModelList.filter(n => n.StoreRemaindCount)
        choiceSessionModelList.forEach(item => {
          choiceSessionDateList.forEach(ele => {
            if (item.SessionDate == ele.SessionDate) {
              item.week = ele.Week
            }
          })
        })
        that.setData({
          choiceSessionDateList: choiceSessionDateList,
          choiceSessionModelList: choiceSessionModelList,
          enabledarr: enabledarr,
          moreDate: moreDate,
        })
        that.htmlSelect(choiceSessionDateList[0])
        that.sessionData(choiceSessionDateList[0].SessionDate)
        that.initCalendar(enabledarr)
      })
    },
    htmlSelect: function(curSelect) {
      let choiceSessionDateList = this.data.choiceSessionDateList
      let indexNum = choiceSessionDateList.indexOf(curSelect)
      let showArr = choiceSessionDateList.slice(indexNum, indexNum + 5)
      this.setData({
        choiceSessionDateListShow: showArr,
      })
    },
    sessionData(date) {
      let sessionSelected = []
      let choiceSessionModelList = this.data.choiceSessionModelList
      for (var i = 0; i < choiceSessionModelList.length; i++) {
        if (date == choiceSessionModelList[i].SessionDate) {
          //初始化场次数据
          sessionSelected.push(choiceSessionModelList[i])
        }
      }
      //时间排序
      sessionSelected.sort(function(a, b) {
        return a.SessionStartTime > b.SessionStartTime ? 1 : -1
      })

      let modelSelected = this.data.modelSelected

      const modelSessionId = modelSelected[0]?.SessionID
      const selectedIndex = sessionSelected.findIndex(n => (modelSessionId ? n.SessionID === modelSessionId : n.StoreRemaindCount)) || 0
      modelSelected = [
        {
          ...sessionSelected[selectedIndex],
          numbers: Math.min(sessionSelected[selectedIndex]?.StoreRemaindCount, 1),
        },
      ]
      // const isWeekend = [6, 0].includes(moment(this.options.date).weekday())
      this.setData({
        modelSelected: modelSelected,
        sessionSelected: sessionSelected?.map((n, i) => {
          // const { SessionDate, SessionStartTime } = n
          return {
            isSelected: i === selectedIndex,
            ...n,
            // showSessionStartTime: isWeekend
            //   ? moment(`${SessionDate} ${SessionStartTime}`)
            //       .add('minutes', -15)
            //       .format('HH:mm')
            //   : SessionStartTime,
          }
        }),
      })
      this.calculation()
    },

    calculation: function() {
      let modelSelected = this.data.modelSelected
      let sessions = modelSelected.length
      let person = 0
      modelSelected.forEach(item => {
        person += item.numbers
      })
      this.setData({
        sessions,
        person,
      })
    },
    dataChoiceTap: function(e) {
      let sessionDate = e.currentTarget.dataset.date
      console.log('choiceSessionDateListShow = ', this.data.choiceSessionDateListShow)

      this.dataChoice(sessionDate)
    },
    dataChoice: function(sessionDate) {
      let choiceSessionDateListShow = this.data.choiceSessionDateListShow
      let choiceSessionDateList = this.data.choiceSessionDateList

      for (let i in choiceSessionDateListShow) {
        choiceSessionDateListShow[i].type = ''

        if (choiceSessionDateListShow[i].SessionDate == sessionDate) {
          choiceSessionDateListShow[i].type = 'active'
        }
      }
      for (let i in choiceSessionDateList) {
        choiceSessionDateList[i].type = ''
        if (choiceSessionDateList[i].SessionDate == sessionDate) {
          choiceSessionDateList[i].type = 'active'
        }
      }
      this.setData({
        choiceSessionDateListShow: choiceSessionDateListShow,
        choiceSessionDateList: choiceSessionDateList,
      })
      this.sessionData(sessionDate)
    },
    sessionChoice2(e) {
      const { index } = e.currentTarget.dataset
      const item = this.data.sessionSelected[index] || {}
      let modelSelected = this.data.modelSelected
      const { sessionID, isSelected } = item
      if (isSelected) {
        return
      }
      item.isSelected = true
      item.numbers = 1
      modelSelected = [item]
      this.setData(
        {
          sessionID,
          modelSelected,
          sessionSelected: this.data.sessionSelected?.map((n, i) => ({
            ...n,
            isSelected: i === index,
          })),
        },
        () => {
          this.calculation()
        },
      )
    },
    sessionChoice: function(e) {
      let sessionID = e.currentTarget.dataset.id
      let isSelected = e.currentTarget.dataset.isselected
      let isSuccess = e.currentTarget.dataset.issuccess
      if (isSuccess == 1) {
        return
      }
      let modelSelected = this.data.modelSelected

      let sessionSelected = this.data.sessionSelected
      if (isSelected) {
        modelSelected.forEach((item, index) => {
          if (item.SessionID == sessionID) {
            modelSelected.splice(index, 1)
            modelSelected.sort(function(a, b) {
              return a.SessionDate + ' ' + a.SessionStartTime > b.SessionDate + ' ' + b.SessionStartTime ? 1 : -1
            })
          }
        })
        sessionSelected.forEach(item => {
          if (item.SessionID == sessionID) {
            item.numbers = 0
            item.isSelected = false
          }
        })
        this.setData({
          sessionID,
          modelSelected,
          sessionSelected,
        })
        this.calculation()
        return
      }
      sessionSelected.forEach(item => {
        if (item.SessionID == sessionID) {
          item.numbers = 1
          item.isSelected = true
          item.isNotEnough = false
          modelSelected.push(item)
          modelSelected.sort(function(a, b) {
            return a.SessionDate + ' ' + a.SessionStartTime > b.SessionDate + ' ' + b.SessionStartTime ? 1 : -1
          })
        }
      })
      this.setData({
        modelSelected,
        sessionSelected,
        sessionID,
      })
      this.calculation()
    },
    callbackA: function(e) {
      let sessionID = e.detail.id
      let modelSelected = this.data.modelSelected
      let sessionSelected = this.data.sessionSelected
      console.log(e.detail.count)
      modelSelected.forEach(item => {
        if (item.SessionID == sessionID) {
          item.numbers = parseInt(e.detail.count)
          item.isNotEnough = item.numbers > item.StoreCount ? true : false
        }
      })
      sessionSelected.forEach(item => {
        if (item.SessionID == sessionID) {
          item.numbers = parseInt(e.detail.count)
          item.isNotEnough = item.numbers > item.StoreCount ? true : false
        }
      })
      this.setData({
        modelSelected,
        sessionSelected,
      })
      this.calculation()
    },
    getActivityInfo: function() {
      let div_signUpInfo = this.data.div_signUpInfo
      let p_AuditInfo = this.data.p_AuditInfo
      let p_DeductionBonusInfo = this.data.p_DeductionBonusInfo
      let p_ConditionInfo = this.data.p_ConditionInfo
      let span_DeductionBonus = this.data.span_DeductionBonus
      let span_DeductionBonusUnit = this.data.span_DeductionBonusUnit
      let span_DeductionPrice = this.data.span_DeductionPrice
      let span_DeductionPriceUnit = this.data.span_DeductionPriceUnit
      let span_DeductionBonus2 = this.data.span_DeductionBonus2
      let span_DeductionBonus2Dec = this.data.span_DeductionBonus2Dec
      let span_DeductionBonusUnitDec = this.data.span_DeductionBonusUnitDec
      let spanSignUp = this.data.spanSignUp
      let btnStart = this.data.btnStart
      let btnStartStyle = this.data.btnStartStyle
      let btnStartDec = this.data.btnStartDec
      let freeOrScore = this.data.freeOrScore
      let scoreUnit = this.data.scoreUnit
      let price = this.data.price
      let priceUnit = this.data.priceUnit
      let scoreUnitDec = this.data.scoreUnitDec
      let freeOrScoreDec = this.data.freeOrScoreDec
      wx.removeStorageSync('SignInfo')
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        UserToken: common.getAuthToken(),
        Version: 2,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetActivityInfo', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var promo = res.d
            freeOrScoreDec = promo.IsHideFeeTip ? '' : freeOrScoreDec
            const Pact = res.d.Pact.split('\n')
            that.setData({
              Pact,
            })
            that.getShareData(promo)
            promo.Photo = common.formatImgUrl(promo.Photo, 750, 338, 1, 100, '_raw')
            console.log(promo.Photo)
            let promotionStartTime = promo.StartTime
            let time = common.dateFormat(promo.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(promo.EndTime, 'yyyy.MM.dd')
            promo.time = time
            if (promo.IsMultiSession) {
              //获取多场次日期和时间
              that._getMultiTimes(that.data.promotionID, promo.SubTitle)
            }
            if (promo.IsNeedSignUp) {
              let actNumber = ''
              if (promo.IsAudit) {
                actNumber = '限' + promo.TotalCountLimit + '人'
              } else {
                if (promo.TotalCountLimit) {
                  actNumber = '剩余' + (promo.TotalCountLimit - promo.SignCount) + '人'
                }
                if (promo.IsFulled) {
                  //报名是否已经报满(True：已满；False：未满)
                  actNumber = '已满额'
                }
              }
              if (promo.IsSessionSignFull) {
                actNumber = '体验名额已满'
              }
              promo.actNumber = actNumber
            }
            //体验规则
            //var reg = new RegExp("\r\n", "g");
            //var reg1 = new RegExp("\n", "g");
            //var reg2 = new RegExp(" ", "g");
            //promo.Pact = promo.Pact.replace(reg2, "&nbsp;").replace(reg, "<br />").replace(reg1, "<br />");
            // promo.Article = promo.Article.replace(/\<img/gi, '<img style="width:100%;height:auto;display:block;margin: 0 auto; "');
            if (promo.IsNeedSignUp && (promo.IsNeedCardType || promo.IsBindMobile || promo.IsDeductionBonus || promo.IsAudit || promo.IsNeedFee)) {
              div_signUpInfo = 'display'
              //报名条件 start
              let conditionDesc = ''
              //绑定手机号
              if (promo.IsBindMobile) {
                p_ConditionInfo = 'display'
                conditionDesc = '报名时需提供手机号'
              }
              //付费会员
              if (promo.IsIncludeVipCard) {
                conditionDesc += '限' + promo.VipCardName
              }
              //会员等级
              if (promo.IsNeedCardType) {
                p_ConditionInfo = 'display'
                if (conditionDesc.length > 0) {
                  conditionDesc += '，'
                }
                if (promo.IsIncludeVipCard) {
                  if (promo.IsAllCardType) {
                    conditionDesc += '且为会员可参与'
                  } else {
                    conditionDesc += '且类型为:' + promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1) + '的会员参与。' //报名要求
                  }
                } else {
                  if (promo.IsAllCardType) {
                    conditionDesc += '限会员参与'
                  } else {
                    conditionDesc += '限' + promo.MallCardTypeName.substring(0, promo.MallCardTypeName.length - 1) + '会员参与。' //报名要求
                  }
                }
              }
              promo.conditionDesc = conditionDesc
              if (promo.IsAudit) {
                p_AuditInfo = 'display'
              }
              if (promo.IsDeductionBonus && promo.IsNeedFee) {
                p_DeductionBonusInfo = 'display'
                span_DeductionBonusUnit = 'display'
                span_DeductionPrice = 'display'
                span_DeductionPriceUnit = 'display'
                //审核要求
                if (promo.IsAudit) {
                  //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分跟支付金额。”这段话
                  span_DeductionBonus2 = 'display'
                  span_DeductionBonus2Dec = '，若未通过审核，则会返还' + that.data.jifen + '和金额'
                }
              } else {
                if (promo.IsDeductionBonus) {
                  p_DeductionBonusInfo = 'display'
                  span_DeductionBonusUnit = 'display'
                  span_DeductionBonusUnitDec = that.data.jifen
                  //审核要求
                  if (promo.IsAudit) {
                    //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还积分。”这段话
                    span_DeductionBonus2 = 'display'
                    span_DeductionBonus2Dec = '，若未通过审核，则会返还' + that.data.jifen
                  }
                }
                if (promo.IsNeedFee) {
                  p_DeductionBonusInfo = 'display'
                  span_DeductionBonus = 'none'
                  span_DeductionPrice = 'display'
                  span_DeductionPriceUnit = 'display'
                  spanSignUp = '报名需支付'
                  //审核要求
                  if (promo.IsAudit) {
                    //需要审核的报名则在“积分扣减”说明后面加上“，若未通过审核，则会返还支付金额。”这段话
                    span_DeductionBonus2 = 'display'
                    span_DeductionBonus2Dec = '，若未通过审核，则会返还金额'
                  }
                }
              }
            }
            //报名按钮的各种状态（已报名（又分为：待审核、报名失败（审核不通过）、已报名）、未报名、即将开始、报名结束）
            var btnStartDec = '立即报名',
              btnStartStyle = ''
            if (promo.Status == 3) {
              btnStartDec = '已结束'
              btnStartStyle = 'disabled'
              btnStart = 'display'
            } else {
              if (promo.IsNeedSignUp) {
                btnStart = 'display'
                if (promo.IsSignUp) {
                  //是否已报名
                  if (promo.IsMultiSession) {
                    //多场次
                    btnStartDec = '立即报名'
                    btnStartStyle = ''
                    if (promo.IsDeductionBonus || promo.IsNeedFee) {
                      if (promo.IsDeductionBonus && promo.Bonus < promo.DeductionBonus && that.data.isLogin) {
                        btnStartDec = that.data.jifen + '不足'
                        btnStartStyle = 'disabled'
                      }
                    }
                  } else {
                    if (promo.IsAudit) {
                      //需要审核
                      if (promo.AuditStatus == 1) {
                        //待审核
                        btnStartDec = '立即报名'
                      } else if (promo.AuditStatus == 2) {
                        //审核通过
                        btnStartDec = '查看券详情'
                      } else if (promo.AuditStatus == 3) {
                        //审核不通过
                        btnStartDec = '立即报名'
                      }
                    } else {
                      //不需要审核
                      if (promo.IsPayMent) {
                        btnStartDec = '查看券详情'
                      } else {
                        btnStartDec = '立即报名'
                      }
                    }
                    btnStartStyle = ''
                  }
                } else {
                  //未报名，即将开始，报名结束
                  if (promo.IsFulled) {
                    //报名是否已经报满(True：已满；False：未满)
                    btnStartDec = '已报满'
                    btnStartStyle = 'disabled'
                  } else {
                    var startTime = new Date(promo.SignStartTime.replace('-', '/').replace('-', '/'))
                    var endTime = new Date(promo.SignEndTime.replace('-', '/').replace('-', '/'))
                    var nowTime = new Date()
                    if (startTime > nowTime) {
                      //如果开始时间大于当前时间，即将开始
                      btnStartDec = '报名即将开始'
                      btnStartStyle = 'disabled'
                    } else if (startTime <= nowTime && endTime >= nowTime) {
                      //如果开始时间小于等于当前时间并且结束时间大于等于当前时间，报名
                      btnStartDec = '立即报名'
                      btnStartStyle = ''
                    } else if (endTime < nowTime) {
                      //如果结束时间小于当前时间，体验结束
                      btnStartDec = '已结束'
                      btnStartStyle = 'disabled'
                    }
                  }
                  if (promo.IsDeductionBonus || promo.IsNeedFee) {
                    if (promo.IsDeductionBonus && promo.Bonus < promo.DeductionBonus && that.data.isLogin) {
                      btnStartDec = that.data.jifen + '不足'
                      btnStartStyle = 'disabled'
                    }
                  }
                  if (!promo.IsDeductionBonus && !promo.IsNeedFee) {
                    btnStartDec = '立即预约'
                    btnStartStyle = ''
                  }
                  if (promo.IsSessionSignFull) {
                    btnStartDec = '已报满'
                    btnStartStyle = 'disabled'
                  }
                  if (promo.IsSessionTimeEnd) {
                    btnStartDec = '已结束'
                    btnStartStyle = 'disabled'
                  }
                }
                if (promo.IsMultiSession && btnStartDec == '立即报名' && promo.IsUserSignLimit) {
                  btnStartStyle = 'disabled'
                  promo.isShowUserSignLimit = true
                }
              } else {
                btnStart = 'none'
              }
            }

            if (promo.IsDeductionBonus && promo.IsNeedFee) {
              scoreUnit = 'display'
              price = 'display'
              priceUnit = 'display'
              freeOrScoreDec = promo.DeductionBonus
            } else {
              if (promo.IsDeductionBonus) {
                freeOrScoreDec = promo.DeductionBonus
                scoreUnit = 'display'
                scoreUnitDec = ' ' + that.data.jifen
                if (!promo.IsMultiSession && !promo.IsWriteRI) {
                  that.setData({
                    onlyScore: true,
                  })
                }
              }
              if (promo.IsNeedFee) {
                //需要钱
                freeOrScore = 'none'
                price = 'display'
                priceUnit = 'display'
              }
            }
            that.setData({
              promotionStartTime: promotionStartTime,
              div_signUpInfo: div_signUpInfo,
              p_AuditInfo: p_AuditInfo,
              p_DeductionBonusInfo: p_DeductionBonusInfo,
              p_ConditionInfo: p_ConditionInfo,
              span_DeductionBonus: span_DeductionBonus,
              span_DeductionBonusUnit: span_DeductionBonusUnit,
              span_DeductionPrice: span_DeductionPrice,
              span_DeductionPriceUnit: span_DeductionPriceUnit,
              span_DeductionBonus2: span_DeductionBonus2,
              span_DeductionBonus2Dec: span_DeductionBonus2Dec,
              span_DeductionBonusUnitDec: span_DeductionBonusUnitDec,
              spanSignUp: spanSignUp,
              btnStart: btnStart,
              btnStartStyle: btnStartStyle,
              btnStartDec: btnStartDec,
              freeOrScore: freeOrScore,
              freeOrScoreDec: freeOrScoreDec,
              scoreUnit: scoreUnit,
              price: price,
              priceUnit: priceUnit,
              scoreUnitDec: scoreUnitDec,
              activityInfo: promo,
              isCanSignUp: true,
            })
          }
        },
        errorCallback: function(res) {
          that.setData({
            isCanSignUp: true,
          })
          wx.showModal({
            content: res.e,
            showCancel: false,
            success: function(res) {
              if (res.confirm) {
                //这里是点击了确定以后
                wx.navigateBack({
                  delta: 1,
                })
              } else {
              }
            },
          })
        },
      })
    },

    signUp() {
      const { domain, mallId } = getApp().globalData
      let isLogin = this.data.isLogin
      let isCanSignUp = this.data.isCanSignUp
      if (!isCanSignUp) {
        return
      }
      if (!isLogin) {
        let url = this.getCurrentPageUrl()
        common.goAuthPage(url)
        return
      }
      let promo = this.data.activityInfo
      let SignUpRecord = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/sign-up-record`
      if (promo.IsSignUp) {
        //是否已报名
        if (promo.IsMultiSession) {
          //多场次
          wx.showModal({
            content: '您所有场次均已报名，请前往我的体验查看',
            success: function(res) {
              if (res.confirm) {
                //这里是点击了确定以后
                common.goRoutePage(SignUpRecord)
              } else {
              }
            },
          })
          return
        } else {
          if (!promo.IsPayMent) {
            wx.showModal({
              content: '您已报名该场次，请前往我的体验查看',
              success: function(res) {
                if (res.confirm) {
                  //这里是点击了确定以后
                  common.goRoutePage(SignUpRecord)
                } else {
                }
              },
            })
            return
          }
          if (promo.IsAudit) {
            //需要审核
            if (promo.AuditStatus == 1) {
              //待审核
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '您已报名，请耐心等待审核结果',
              })
              return
            }
          }
        }
      }

      //有会员等级限制且当前用户还不是会员
      if (promo && promo.IsNeedCardType) {
        if (!promo.IsMallCard) {
          let that = this
          wx.showModal({
            content: '您还不是会员，无法报名此体验。是否先去开通会员卡？',
            success: function(res) {
              if (res.confirm) {
                //这里是点击了确定以后
                let redirectUrl = that.getCurrentPageUrl()
                let Obc = that.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + encodeURIComponent(redirectUrl)
                common.goRoutePage(Obc)
              }
            },
          })
          return
        } else {
          var that = this
          var postData = {
            MallID: getApp().globalData.mallId,
          }
          common.invokeAPI(api.ApiRootUrl_User + 'MallCard/Get', postData, {
            successCallback: function(res) {
              if (promo.IsAllCardType) {
                //不需要判断会员卡等级
                that.checkOnlyScore()
              } else {
                //需要判断会员卡等级
                if (promo.MallCardTypeIDList.indexOf(res.d.CardTypeID) > -1) {
                  that.checkOnlyScore()
                } else {
                  wx.showToast({
                    icon: 'none',
                    duration: 2000,
                    title: '对不起，您的会员卡等级不符合报名条件',
                  })
                  return
                }
              }
            },
            errorCallback: function(res) {
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '对不起，获取会员卡信息失败',
              })
              return
            },
          })
        }
      } else {
        this.checkOnlyScore()
      }
    },

    checkOnlyScore: function() {
      let onlyScore = this.data.onlyScore
      if (onlyScore) {
        this.setData({
          scorePayPop: true,
        })
      } else {
        this.DeductionBonus()
      }
    },

    scorePayCancel: function() {
      this.setData({
        scorePayPop: false,
      })
    },

    scorePayConfirm: function() {
      this.setData({
        scorePayPop: false,
      })
      this.DeductionBonus()
    },

    DeductionBonus: function() {
      const { domain, mallId } = getApp().globalData
      let promo = this.data.activityInfo
      let that = this
      //是否需要扣减积分
      if (promo && (promo.IsDeductionBonus || promo.IsNeedFee)) {
        if (promo.IsDeductionBonus && promo.Bonus < promo.DeductionBonus) {
          //积分不够
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '您的' + that.data.jifen + '不足，无法报名',
          })
          return
        } else {
          //积分足够
          if (promo.IsMultiSession) {
            //多场次
            if (promo.IsSessionTimeEnd) {
              //报名结束
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '来晚了一步，所有场次报名时间已结束',
              })
              return
            } else {
              if (promo.IsSessionSignFull) {
                //场次已爆满
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '太火爆了，所有场次均已报满',
                })
                return
              }
              if (promo.IsUserNotSign) {
                //用户未报完所有场次，跳转场次选择
                // var signUpResult = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/DateChoice?id=${this.data.promotionID}&writeri=${promo.IsWriteRI}`
                // common.goRoutePage(signUpResult);
                that._goMultiJoin()
              } else {
                //用户已报完所有场次
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  title: '所有剩余场次您均已报名参与',
                })
                return
              }
            }
            return
          }

          if (promo && promo.IsWriteRI) {
            //跳转到报名信息填写页面（或展示填写报名信息的DIV）
            let ActivitySignUp = `${signUpJoinInFor()}?id=${this.data.promotionID}&isAudit=${promo.IsAudit}&isWriteRI=${promo.IsWriteRI}&SubTitle=${
              this.data.activityInfo.SubTitle
            }`
            common.goRoutePage(ActivitySignUp)
            return
          }
          this.SignPost()
        }
      } else {
        if (promo.IsMultiSession) {
          //多场次
          if (promo.IsSessionTimeEnd) {
            //报名结束
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '来晚了一步，所有场次报名时间已结束',
            })
            return
          } else {
            if (promo.IsSessionSignFull) {
              //场次已爆满
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '太火爆了，所有场次均已报满',
              })
              return
            }
            if (promo.IsUserNotSign) {
              //用户未报完所有场次，跳转场次选择
              // var signUpResult = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/DateChoice?id=${this.data.promotionID}&writeri=${promo.IsWriteRI}`
              //   common.goRoutePage(signUpResult);
              that._goMultiJoin()
            } else {
              //用户已报完所有场次
              wx.showToast({
                icon: 'none',
                duration: 2000,
                title: '所有剩余场次您均已报名参与',
              })
              return
            }
          }
          return
        }
        this.SignPost()
      }
    },
    async _goMultiJoin() {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        Version: 2,
      }
      if (that.data.sessions <= 0) {
        common.showToast('请选择体验场次')
        return
      }
      let persons = this.data.person
      let choiceSessionModelList = this.data.choiceSessionModelList

      let { modelSelected, activityInfo: promo } = this.data
      const selectedItem = modelSelected[0] || {}
      const { SessionDate, SessionStartTime, numbers } = selectedItem
      const { ID, DeductionBonus: Bonus, PayAmount } = promo
      /* 判断库存 */
      // await buySession({
      //   activityID: ID,
      //   day: SessionDate,
      //   sessionStart: SessionStartTime,
      //   num: numbers,
      //   bonus: Bonus,
      //   amount: PayAmount,
      // })

      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetChoiseSessionList', postData, {
        successCallback: res => {
          if (res && res.d) {
            let modelList = res.d.ChoiceSessionModelList
            let isNotEnough = false
            modelSelected.forEach(ele => {
              let isHave = false
              modelList.forEach(item => {
                if (item.SessionID === ele.SessionID) {
                  isHave = true
                  if (item.StoreCount < ele.numbers) {
                    common.showToast(`抱歉，${ele.date}${ele.week}${ele.SessionStartTime}-${ele.SessionEndTime}场次仅剩${item.StoreCount}人次`)
                    isNotEnough = true
                    ele.StoreCount = item.StoreCount
                    ele.isNotEnough = true
                    choiceSessionModelList.forEach(entity => {
                      if (entity.SessionID == item.SessionID) {
                        entity.StoreCount = item.StoreCount
                      }
                    })
                    that.setData({
                      modelSelected,
                      choiceSessionModelList,
                    })
                    let sessionDate = ele.SessionDate
                    let choiceSessionDateList = that.data.choiceSessionDateList
                    let dateJson = {}
                    choiceSessionDateList.forEach(entity => {
                      if (entity.SessionDate == sessionDate) {
                        dateJson = entity
                      }
                    })
                    for (var i in choiceSessionDateList) {
                      if (choiceSessionDateList[i].SessionDate == sessionDate) {
                        dateJson = choiceSessionDateList[i]
                      }
                    }
                    that.htmlSelect(dateJson)
                    that.dataChoice(dateJson.SessionDate)
                    that.sessionData(dateJson.SessionDate)
                    return
                  }
                }
              })
              if (!isHave) {
                //有场次无库存了
                common.showToast(`抱歉，${ele.date}${ele.week}${ele.SessionStartTime}-${ele.SessionEndTime}场次已无库存`)
                isNotEnough = true
                ele.StoreCount = 0
                ele.isNotEnough = true
                choiceSessionModelList.forEach(entity => {
                  if (entity.SessionID == ele.SessionID) {
                    entity.StoreCount = 0
                  }
                })
                that.setData({
                  modelSelected,
                  choiceSessionModelList,
                })
                let sessionDate = ele.SessionDate
                let choiceSessionDateList = that.data.choiceSessionDateList
                let dateJson = {}
                choiceSessionDateList.forEach(entity => {
                  if (entity.SessionDate == sessionDate) {
                    dateJson = entity
                  }
                })
                for (var i in choiceSessionDateList) {
                  if (choiceSessionDateList[i].SessionDate == sessionDate) {
                    dateJson = choiceSessionDateList[i]
                  }
                }
                that.htmlSelect(dateJson)
                that.dataChoice(dateJson.SessionDate)
                that.sessionData(dateJson.SessionDate)
                return
              }
            })
            if (isNotEnough) {
              return
            }
            let choiseSessionList = []
            modelSelected.forEach(item => {
              let obj = {
                SessionID: item.SessionID,
                Count: item.numbers,
              }
              choiseSessionList.push(obj)
            })
            common.setCookie(site.Cookie_ActivitySessionList, JSON.stringify(choiseSessionList))
            modelSelected = JSON.stringify(modelSelected)
            // eslint-disable-next-line max-len
            let signUpResult = `${signUpJoinInFor()}?SubTitle=${this.data.activityInfo.SubTitle}&id=${this.data.promotionID}&isWriteRI=${
              promo.IsWriteRI
            }&isAudit=${promo.IsAudit}&isMulti=${promo.IsMultiSession}&modelSelected=${modelSelected}&persons=${persons}`
            common.goRoutePage(signUpResult)
          }
        },
      })
    },

    SignPost: function() {
      const { domain, mallId } = getApp().globalData
      let that = this
      //跳转到报名信息填写页面（或展示填写报名信息的DIV）
      let ActivitySignUp = `${signUpJoinInFor()}?SubTitle=${this.data.activityInfo.SubTitle}&id=${this.data.promotionID}&isAudit=${promo.IsAudit}&isWriteRI=${
        promo.IsWriteRI
      }`

      if (promo && promo.IsWriteRI) {
        //跳转到报名信息填写页面（或展示填写报名信息的DIV）
        common.goRoutePage(ActivitySignUp)
        return
      } else {
        this.setData({
          btnStartDec: '提交中…',
          btnStartStyle: 'disabled',
        })
        var postData = {
          MallID: getApp().globalData.mallId,
          PromotionID: this.data.promotionID,
          PromotionName: this.data.activityInfo.Name,
          PromotionStartTime: this.data.promotionStartTime,
        }
        common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'SignUp', postData, {
          successCallback: function(res) {
            if (res && res.d) {
              if (res.d.SignResult) {
                var parUrl = ''
                let activityInfo = that.data.activityInfo
                let signUpResult = ''
                let _free = true
                let _bonus = false
                let _price = false
                let _audit = false
                let isShowDiscountMcComfirm = true
                let isPayShow = false
                let signUpTitle = '提交成功'
                if (activityInfo.IsDeductionBonus) {
                  _free = false
                  _bonus = true
                }
                if (activityInfo.IsNeedFee) {
                  _free = false
                  _price = true
                }
                if (activityInfo.IsAudit) {
                  _audit = true
                }
                if (_free) {
                  //无积分无金额
                  if (_audit) {
                    //需要审核
                    signUpResult = '请耐心等待审核结果'
                  } else {
                    //无需审核
                    signUpTitle = '报名成功'
                    signUpResult = '已成功报名，请留意入场时间以免错过精彩体验'
                  }
                } else {
                  //有支付积分金额
                  if (_audit) {
                    //需审核
                    if (_bonus) {
                      //单积分支付
                      signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + that.data.jifen
                    }
                    if (_price) {
                      //单金额支付
                      // parUrl = res.d.PayUrl
                      // isPayShow = true;
                      isShowDiscountMcComfirm = false
                      // let id = that.getQueryString(parUrl, "id");
                      // that.popPay.accquireOrderInfo(id);
                      common.goRoutePage(ActivitySignUp)
                    }
                  } else {
                    if (_price) {
                      //单金额支付
                      // parUrl = res.d.PayUrl
                      // isPayShow = true;
                      isShowDiscountMcComfirm = false
                      // let id = that.getQueryString(parUrl, "id");
                      // that.popPay.accquireOrderInfo(id);
                      common.goRoutePage(ActivitySignUp)
                    }
                    //无需审核
                    signUpResult = '已成功报名，请留意入场时间以免错过精彩体验'
                  }
                }

                // eslint-disable-next-line max-len
                let signUpDetail = `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/sign-up-detail?id=${that.data.promotionID}&oid=${res.d.OrderID}&sessionid=${res.d.SessionID}`

                that.setData({
                  signUpTitle: signUpTitle,
                  signUpDetail: signUpDetail,
                  signUpResult: signUpResult,
                  signResult: res.d,
                  isPayShow: isPayShow,
                  isShowDiscountMcComfirm: isShowDiscountMcComfirm,
                })
              }
            } else {
              that.ShowFail(res, '提交失败')
            }
          },
          errorCallback: function(res) {
            if (res.m == 329) {
              wx.showModal({
                content: '您还没有绑定手机号，无法报名此体验。是否去绑定手机号？',
                success: function(res) {
                  if (res.confirm) {
                    //这里是点击了确定以后
                    let redirectUrl = that.getCurrentPageUrl()
                    let Bindmobile = that.domain + 'a/user/' + getApp().globalData.mallId + '/bindmobile?redirectUrl=' + redirectUrl
                    common.goRoutePage(Bindmobile)
                  } else {
                  }
                },
              })
            } else if (res.m == 403) {
              wx.showModal({
                content: '您还不是会员，无法报名此体验。是否先去开通会员卡？',
                success: function(res) {
                  if (res.confirm) {
                    //这里是点击了确定以后
                    let redirectUrl = that.getCurrentPageUrl()
                    let Obc = that.domain + 'a/user/' + getApp().globalData.mallId + '/obc?redirectUrl=' + redirectUrl
                    common.goRoutePage(Obc)
                  } else {
                  }
                },
              })
            } else {
              that.ShowFail(res)
            }
          },
        })
      }
    },

    getQueryString: function(parUrl, name) {
      var reg = new RegExp('(^|&)' + name + '=([^&]*)(&|$)', 'i')
      var num = parUrl.indexOf('?')
      parUrl = parUrl.substr(num + 1).match(reg)
      if (parUrl != null) return unescape(parUrl[2])
      return null
    },

    closepay: function() {
      this.setData({
        isPayShow: false,
      })
      let signUpDetail = this.data.signUpDetail
      if (!common.isNullOrEmpty(signUpDetail)) {
        common.goRoutePage(signUpDetail)
      }
    },

    checkDetail: function() {
      let signUpDetail = this.data.signUpDetail
      if (!common.isNullOrEmpty(signUpDetail)) {
        common.goRoutePage(signUpDetail)
      }
    },

    backToList: function() {
      var pages = getCurrentPages() //当前页面栈
      let index = 0
      for (var i in pages) {
        if (pages[i].route === 'views/promotion/index/index') {
          index = i
        }
      }
      if (index !== 0) {
        let number = pages.length - index - 1
        wx.navigateBack({
          delta: number,
        })
      } else {
        let list = this.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/index?t=1'
        common.goRoutePage(list, 'redirectTo')
      }
    },

    ShowFail: function(res, message) {
      if (message) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: message,
        })
      } else {
        let that = this
        if (res.m == 505) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '所有剩余场次您均已报名参与',
          })
        } else if (res.m == 508) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '太火爆了，所有场次均已报满',
          })
        } else if (res.m == 520) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '来晚了一步，所有场次报名时间已结束',
          })
        } else if (res.m == 523) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: '您的' + that.data.jifen + '不足，无法报名',
          })
        } else {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        }
      }
      this.setData({
        btnStartDec: '提交失败',
        btnStartStyle: 'disabled',
      })
    },

    startTap: function() {
      let btnStartDec = this.data.btnStartDec
      switch (btnStartDec) {
        case '立即报名':
          if (this.data.btnStartStyle != 'disabled') {
            this.signUp()
            // this.setData({
            //   showConfirm: true,
            //   confirmTitle: '确认报名吗?',
            // })
          }
          break
        case '立即预约':
          if (this.data.btnStartStyle != 'disabled') {
            this.signUp()
            // this.setData({
            //   showConfirm: true,
            //   confirmTitle: '确认预约吗?',
            // })
          }
          break
        case '查看券详情':
          common.goRoutePage(this.domain + 'a/coupon/' + getApp().globalData.mallId + '/MyCoupon/Details?couponID=' + this.data.activityInfo.CouponID)
          break
      }
    },
    confirmOrder() {
      this.setData({
        showConfirm: false,
      })
      this.signUp()
    },
    getShareData: function(data) {
      let shareData = this.data.shareData
      if (common.isNullOrEmpty(data.ShareTitle)) {
        shareData.ShareTitle = data.Name
      } else {
        shareData.ShareTitle = data.ShareTitle
      }
      if (common.isNullOrEmpty(data.ShareContent)) {
        shareData.ShareContent = data.SubTitle
      } else {
        shareData.ShareContent = data.ShareContent
      }
      if (common.isNullOrEmpty(data.SharePhoto)) {
        shareData.SharePhoto = data.Photo
      } else {
        shareData.SharePhoto = data.SharePhoto
      }
      shareData.SharePhoto = common.formatImgUrl(shareData.SharePhoto, 200, 200, 3, 100, '_raw')
      this.setData({
        shareData: shareData,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      const query = wx.createSelectorQuery()
      query
        .select('.flm-footer')
        .boundingClientRect(rect => {
          let height = rect.height
          console.log('height', height)
          this.setData({
            botHeight: height * 2,
          })
        })
        .exec()
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.popPay = this.selectComponent('#popPay')
      let isLogin = common.isLogin()
      this.setData({
        isLogin: isLogin,
        activeDate: decodeURIComponent(this.options.date)?.replace(/\//g, '-'),
        isCanSignUp: false, //详情接口拉取完之后才能点击按钮
      })
      this.getActivityInfo()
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

    //点击分享操作
    shareThis: function() {
      this.setData({
        beginShare: true,
      })
    },

    closepal: function() {
      this.setData({
        beginShare: false,
      })
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.closepal()
      let shareUrl = this.shareUrl
      return {
        title: this.data.shareData.ShareTitle,
        path: shareUrl,
        imageUrl: this.data.shareData.SharePhoto,
      }
    },
    onShareTimeline: function() {
      this.closepal()
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
    getCurrentPageUrl() {
      const { id, date } = this.options
      const { domain, mallId } = getApp().globalData
      return `${domain}a/custom/${mallId}/qttgl/ice-cream-museum/detail?id=${id}&RemainingCount=${this.data.RemainingCount}date=${date}`
    },
  }),
)
