const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const site = require('../utils/site')
import commonBehavior from '../../../extra/components/commonBehavior.js'
import initCalendar, { getSelectedDay, setTodoLabels, disableDay, switchView, enableArea, enableDays,setThis } from '../newCalendar/index.js'
Component({
  data: {
    navigationBarHeight: getApp().globalData.statusBarHeight + 44,
    isopenDatePick: false,
    isWriteRI: false,
    promotionID: -1,
    activityInfo: {},
    choiceSessionDateList: [],

    choiceSessionDateListShow: [],
    choiceSessionModelList: [],
    enabledarr: [],

    sessionSelected: [],
    selectedDate: '',
    sessionID: -1,
    freeOrScore: '',
    freeOrScoreDec: '',
    scoreUnit: 'none',
    scoreUnitDec: `${getApp().globalData.jifen}+ `,
    price: 'none',
    priceUnit: 'none',

    nextBtnDisabled: true, //多场次的时候如果都报名则底部下一步按钮置灰切不可点击
    modelSelected: [], //选择的场次集合
    modelSelectedListShow: false,
    authApplyId: '', //消息订阅通知返回的业务id
    total: '',
  },
  properties:{
    promotionID:{
      type: null,
      value: 0,
    },
    authApplyId:{
      type: String,
      value: '',
    },
    calendar:{
      type:Object,
      value:{},
    },
  },
  ready (){
    this.getChoiceList()
    setThis(this)
  },
  detached (){
    setThis(null)
  },
  behaviors: [commonBehavior],
  methods:{
    openDatePick: function () {
      var isopenDatePick = true

      this.setData({
        isopenDatePick: isopenDatePick,
      })
    },
    switchView () {
      if (!this.weekMode) {
        switchView('week')
      } else {
        switchView()
      }
    },

    cancelfuc () {
      var isopenDatePick = false
      this.setData({
        isopenDatePick: isopenDatePick,
        selectedDate: '',
      })
    },
    submitfuc () {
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
      this.dataChoiceTap(dateJson.SessionDate)
      // this.dataChoice(dateJson.SessionDate)
      this.sessionData(dateJson.SessionDate)
      this.setData({
        isopenDatePick: isopenDatePick,
      })
    },
    getChoiceList: function () {
      let that = this
      let promotionID = this.data.promotionID
      let activityInfo = this.data.activityInfo
      let freeOrScore = this.data.freeOrScore
      let freeOrScoreDec = this.data.freeOrScoreDec
      let scoreUnit = this.data.scoreUnit
      let price = this.data.price
      let priceUnit = this.data.priceUnit
      let scoreUnitDec = this.data.scoreUnitDec

      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: promotionID,
        Version: 2,
      }
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetSimpleChoiseSessionList`, postData, {
        successCallback: function (res) {
          if (res && res.d) {
            activityInfo = res.d
            let isAudit = res.d.IsAudit
            let isWriteRI = res.d.IsWriteRI
            let choiceSessionDateList = res.d.ChoiceSessionDateList
            let choiceSessionModelList = res.d.ChoiceSessionModelList
            let enabledarr = []
            let moreDate = false
            if (choiceSessionDateList.length == 0 || choiceSessionModelList.length == 0) {
              return
            }
            activityInfo.Photo = common.formatImgUrl(activityInfo.Photo, 120, 120, 1, 80, 'jpg')
            if (res.d.PayType == 0) {
              freeOrScoreDec = res.d.IsHideFeeTip ? '' : '免费参与'
            } else if (res.d.PayType == 1) {
              //积分支付
              freeOrScoreDec = res.d.PayBonus
              scoreUnit = 'display'
              scoreUnitDec = getApp().globalData.jifen
            } else if (res.d.PayType == 2) {
              //金额支付
              freeOrScore = 'none'
              price = 'display'
              priceUnit = 'display'
              price = res.d.PayAmount
            } else if (res.d.PayType == 3) {
              //混合支付
              scoreUnit = 'display'
              price = 'display'
              priceUnit = 'display'
              freeOrScoreDec = res.d.PayBonus
              price = res.d.PayAmount
            }
            //日期排序
            choiceSessionDateList.sort(function (a, b) {
              return a.SessionDate > b.SessionDate ? 1 : -1
            })
            if (choiceSessionDateList.length >= 6) {
              moreDate = true
            }
            for (var i = 0; i < choiceSessionDateList.length; i++) {
              //格式化日期
              if (i == 0) {
                choiceSessionDateList[i].type = 'active'
              } else {
                choiceSessionDateList[i].type = ''
              }
              choiceSessionDateList[i].SessionDate = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy-MM-dd')
              choiceSessionDateList[i].date = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy.MM.dd')
              //初始化日期选择控件数据
              enabledarr.push(choiceSessionDateList[i].SessionDate)
            }
            for (var i = 0; i < choiceSessionModelList.length; i++) {
              choiceSessionModelList[i].SessionDate = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy-MM-dd')
              choiceSessionModelList[i].date = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy.MM.dd')
              //格式化场次选择时间
              choiceSessionModelList[i].SessionStartTime = common.dateFormat(choiceSessionModelList[i].SessionStartTime, 'HH:mm')
              choiceSessionModelList[i].SessionEndTime = common.dateFormat(choiceSessionModelList[i].SessionEndTime, 'HH:mm')
              choiceSessionModelList[i].IsAudit = isAudit
              choiceSessionModelList[i].type = ''
            }
            choiceSessionModelList.forEach(item => {
              choiceSessionDateList.forEach(ele => {
                if (item.SessionDate == ele.SessionDate) {
                  item.week = ele.Week
                }
              })
            })
            if (activityInfo.IsOpenSingCountLimit) {
              activityInfo.signTips = `每人最多可报名${activityInfo.PersionSignQuantity}人次`
              activityInfo.signTips += activityInfo.PersionSessionSignQuantity > 0 ? `，单个场次最多可报名${activityInfo.PersionSessionSignQuantity}人次` : ''
              if (activityInfo.IsSignCycleLimit) {
                const cycleTypeMap = {
                  1: '每日',
                  2: '每周',
                  3: '每月',
                }
                const typeStr = cycleTypeMap[activityInfo.CycleLimitType]
                activityInfo.signTips += `，每人${typeStr}最多可报名${activityInfo.CycleSessionLimitCount}场次${activityInfo.CyclePersionRemaining}人次`
              }
            }
            that.setData({
              choiceSessionDateList: choiceSessionDateList,
              choiceSessionModelList: choiceSessionModelList,
              enabledarr: enabledarr,
              isWriteRI: isWriteRI,
              moreDate: moreDate,
              activityInfo: activityInfo,
              freeOrScore: freeOrScore,
              freeOrScoreDec: freeOrScoreDec,
              scoreUnit: scoreUnit,
              price: price,
              priceUnit: priceUnit,
              scoreUnitDec: scoreUnitDec,
              total: activityInfo.PayAmount,
              isAudit,
            })
            that.htmlSelect(choiceSessionDateList[0])
            that.sessionData(choiceSessionDateList[0].SessionDate)
            that.initCalendar(enabledarr)
            console.log(that,'tttttttttttttt')
            if (activityInfo.IsUserSignLimit) {
              that.setData({
                nextBtnDisabled: true,
              })
              common.showToast('已达报名次数上限')
            }
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e ? res.e : res.errMsg)
        },
      })
    },

    initCalendar: function (enabledarr) {
      let that = this
      let choiceSessionDateList = this.data.choiceSessionDateList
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
        afterTapDay: (currentSelect, allSelectedDays) => {
          // console.log('===============================');
          // console.log('当前点击的日期', currentSelect);
          // console.log(
          //   '当前点击的日期是否有事件标记: ',
          //   currentSelect.hasTodo || false
          // );
          // allSelectedDays && console.log('选择的所有日期', allSelectedDays);
          // console.log('getSelectedDay方法', getSelectedDay());
          selectedDate = `${currentSelect.year}-${currentSelect.month}-${currentSelect.day}`
          selectedDate = common.dateFormat(selectedDate, 'yyyy-MM-dd')
          that.setData({
            selectedDate: selectedDate,
          })
        },
        whenChangeMonth (current, next) {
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
        afterCalendarRender (ctx) {
          //console.log(ctx);
          const data = [
            // {
            //   year: '2019',
            //   month: '3',
            //   day: '10'
            // },{
            //   year: '2019',
            //   month: '3',
            //   day: '15'
            // },{
            //   year: '2019',
            //   month: '3',
            //   day: '25'
            // },
            // {
            //   year: 2019,
            //   month: 3,
            //   day: 18,
            //   todoText: '待办'
            // }
          ]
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

    sessionData: function (date) {
      let sessionSelected = []
      let choiceSessionModelList = this.data.choiceSessionModelList
      for (var i = 0; i < choiceSessionModelList.length; i++) {
        if (date == choiceSessionModelList[i].SessionDate) {
          //初始化场次数据
          sessionSelected.push(choiceSessionModelList[i])
        }
      }
      //时间排序
      sessionSelected.sort(function (a, b) {
        return a.SessionStartTime > b.SessionStartTime ? 1 : -1
      })

      // var isenable = false;
      // for (var i = 0; i < sessionSelected.length; i++) {
      //   var useSignStatus = sessionSelected[i].UserSignStatus;
      //   var auditStatus = sessionSelected[i].AuditStatus;
      //   if (useSignStatus == null || useSignStatus == -1) {
      //     isenable = true;
      //     break;
      //   } else if (auditStatus == 3) {
      //     isenable = true;
      //     break;
      //   }
      // }
      let modelSelected = this.data.modelSelected
      modelSelected.forEach(item => {
        sessionSelected.forEach(ele => {
          if (item.SessionID == ele.SessionID) {
            ele.isSelected = true
            ele.numbers = item.numbers
            ele.isNotEnough = item.isNotEnough
          }
        })
      })
      this.setData({
        sessionSelected: sessionSelected,
        // nextBtnDisabled: !isenable
      })
      this.calculation()
    },
    htmlSelect: function (curSelect) {
      let choiceSessionDateList = this.data.choiceSessionDateList
      let indexNum = choiceSessionDateList.indexOf(curSelect)
      let showArr = choiceSessionDateList.slice(indexNum, indexNum + 5)
      this.setData({
        choiceSessionDateListShow: showArr,
      })
    },

    dataChoiceTap (e) {
      const { sessionSelected } = this.data
      let sessionDate = typeof e === 'object' ? e.currentTarget.dataset.date : e
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        SessionDate: sessionDate,
      }
      // this._prevSelectedCount = (this.data.sessionSelected || []).filter(v => v.isSelected)

      //避免重复调用场次数据，之前选择过日期已调用过接口的日期就不再重新调用接口了
      if (this.allSessionDate) {
        let filteritem = this.allSessionDate.filter(item => {
          return item.hasget == true && item.SessionDate == sessionDate
        })
        if (filteritem.length > 0) {
          this.setData({
            choiceSessionModelList: filteritem[0].sdata,
          })
          this.dataChoice(sessionDate)

          return
        }
      }
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetSimpleChoiseSessionListByDate`, postData, {
        successCallback: res => {
          if (res.m == 1) {
            let allSessionDate = this.allSessionDate || []
            let result = res.d
            if (result.length > 0) {
              result.forEach(item => {
                item.SessionDate = common.dateFormat(item.SessionDate, 'yyyy-MM-dd')
                item.date = common.dateFormat(item.SessionDate, 'yyyy.MM.dd')
                //格式化场次选择时间
                item.SessionStartTime = common.dateFormat(item.SessionStartTime, 'HH:mm')
                item.SessionEndTime = common.dateFormat(item.SessionEndTime, 'HH:mm')
              })
              this.setData({
                choiceSessionModelList: result,
              })
              allSessionDate.push({ SessionDate: sessionDate, hasget: true, sdata: result })
              this.allSessionDate = allSessionDate
              this.dataChoice(sessionDate)
            }
          }
        },
        errorCallback: res => {
          common.showToast(res.e ? res.e : res.errMsg)
        },
      })
    },

    dataChoice: function (sessionDate) {
      let choiceSessionDateListShow = this.data.choiceSessionDateListShow
      let choiceSessionDateList = this.data.choiceSessionDateList

      for (var i in choiceSessionDateListShow) {
        choiceSessionDateListShow[i].type = ''

        if (choiceSessionDateListShow[i].SessionDate == sessionDate) {
          choiceSessionDateListShow[i].type = 'active'
        }
      }
      for (var i in choiceSessionDateList) {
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

    sessionChoice: function (e) {
      let sessionID = e.currentTarget.dataset.id
      let isSelected = e.currentTarget.dataset.isselected
      let isSuccess = e.currentTarget.dataset.issuccess
      let isfully = e.currentTarget.dataset.isfully
      if (isSuccess == 1 || isfully) {
        return
      }
      const { activityInfo } = this.data
      let cycleSessionLimitCount = this.data.activityInfo.CycleSessionLimitCount
      let signSessionIdList = this.data.activityInfo.SignSessionIdList
      let isSignCycleLimit = this.data.activityInfo.IsSignCycleLimit
      const SignLimitCount = activityInfo.SignLimitCount
      if (isSignCycleLimit && !isSelected) {
        const cycleTypeMap = {
          1: '单日',
          2: '每周',
          3: '每月',
        }
        const typeStr = cycleTypeMap[this.data.activityInfo.CycleLimitType] || ''
        this.setData({ typeStr })

        const uniqueSessionIds = new Set(signSessionIdList)
        uniqueSessionIds.add(sessionID)

        this.data.modelSelected.forEach(item => {
          uniqueSessionIds.add(item.SessionID)
        })

        if (uniqueSessionIds.size > cycleSessionLimitCount) {
          common.showToast(`已达${typeStr}报名场次上限`)
          return
        }
      }
      let modelSelected = this.data.modelSelected
      let sessionSelected = this.data.sessionSelected
      let limit = this.data.activityInfo.SignLimitCount
      if (isSelected) {
        modelSelected.forEach((item, index) => {
          if (item.SessionID == sessionID) {
            modelSelected.splice(index, 1)
            modelSelected.sort(function (a, b) {
              return `${a.SessionDate} ${a.SessionStartTime}` > `${b.SessionDate} ${b.SessionStartTime}` ? 1 : -1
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
      let choiceSessionModelList = this.data.choiceSessionModelList
      if (limit == 1) {
        // 如果报名次数是不限制的 并且用户最多可报名人次限制了 如果之前已有选中的人次总数已达到限制的人次 则提示无法选择
        if (modelSelected.length) {
          const _personTotal = modelSelected.reduce((pre, cur) => {
            return pre + cur.numbers
          }, 0)
          if (_personTotal === SignLimitCount && !isSignCycleLimit) {
            return common.showToast(`用户最多可报名${SignLimitCount}人次`)
          }
        }

        modelSelected = []
        choiceSessionModelList.forEach((item, index) => {
          if (item.SessionID != sessionID) {
            item.numbers = 0
            item.isSelected = false
          }
        })
      }
      sessionSelected.forEach((item, index) => {
        if (item.SessionID == sessionID) {
          item.numbers = 1
          item.isSelected = true
          item.isNotEnough = false
          modelSelected.push(item)
          modelSelected.sort(function (a, b) {
            return `${a.SessionDate} ${a.SessionStartTime}` > `${b.SessionDate} ${b.SessionStartTime}` ? 1 : -1
          })
        } else {
          if (limit == 1) {
            item.numbers = 0
            item.isSelected = false
            modelSelected.splice(index, 1)
          }
        }
      })

      this.setData({
        modelSelected,
        sessionSelected,
        choiceSessionModelList,
        sessionID,
      })
      this.calculation()
    },

    //取消选中
    cancelCallback: function (e) {
      let sessionID = e.detail.id
      let modelSelected = this.data.modelSelected
      let sessionSelected = this.data.sessionSelected
      modelSelected.forEach((item, index) => {
        if (item.SessionID == sessionID) {
          modelSelected.splice(index, 1)
          modelSelected.sort(function (a, b) {
            return `${a.SessionDate} ${a.SessionStartTime}` > `${b.SessionDate} ${b.SessionStartTime}` ? 1 : -1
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
    },
    //数量获取
    callbackA: function (e) {
      let sessionID = e.detail.id
      let modelSelected = this.data.modelSelected
      let sessionSelected = this.data.sessionSelected
      console.log(e.detail.count)
      modelSelected.forEach(item => {
        if (item.SessionID == sessionID) {
          item.numbers = parseInt(e.detail.count)
          item.isNotEnough = item.numbers > item.StoreCount ? true : false
          //console.log('item = ', item)
        }
      })
      sessionSelected.forEach(item => {
        if (item.SessionID == sessionID) {
          item.numbers = parseInt(e.detail.count)
          item.isNotEnough = item.numbers > item.StoreCount ? true : false
          console.log('item = ', item)
        }
      })
      this.setData({
        modelSelected,
        sessionSelected,
      })
      this.calculation()
    },

    nextTap: function () {
      if (this.data.sessions <= 0) {
        common.showToast('请选择活动场')
        return
      }
      let isSignCycleLimit = this.data.activityInfo.IsSignCycleLimit
      if (isSignCycleLimit && this.data.person > this.data.activityInfo.CyclePersionRemaining) {
        common.showToast(`${this.data.typeStr}报名最多剩余${this.data.activityInfo.SignLimitCount}人次`)
        return
      }
      if (this.data.person > this.data.activityInfo.SignLimitCount) {
        common.showToast(`最多可以报名${this.data.activityInfo.SignLimitCount}人次`)
        return
      }
      this.checkCount()
    },

    calculation: function () {
      let modelSelected = this.data.modelSelected
      let sessions = modelSelected.length
      let person = 0
      console.log('modelSelected = ', modelSelected)
      modelSelected.forEach(item => {
        person += item.numbers
      })
      let nextBtnDisabled = person > 0 ? false : true
      let total = (this.data.activityInfo.PayAmount * (person > 0 ? person : 1)).toFixed(2)
      this.setData({
        sessions,
        person,
        nextBtnDisabled,
        total,
      })
    },
    modelSelectedShow: function () {
      this.setData({
        modelSelectedListShow: !this.data.modelSelectedListShow,
      })
    },
    //点击下一步校验
    checkCount: function () {
      let that = this
      let modelSelected = this.data.modelSelected
      let marr = []
      modelSelected.forEach(item => {
        marr.push(item.SessionID)
      })
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        SessionIdList: marr,
      }
      let choiceSessionModelList = this.data.choiceSessionModelList
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}CheckSession`, postData, {
        successCallback: async function (res) {
          if (res && res.d) {
            let modelList = res.d
            let isNotEnough = false
            modelSelected.forEach(ele => {
              let isHave = false
              modelList.forEach(item => {
                if (item.SessionID == ele.SessionID) {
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
                    if (choiceSessionDateList.length > 6) {
                      that.htmlSelect(dateJson)
                    }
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
                if (choiceSessionDateList.length > 6) {
                  that.htmlSelect(dateJson)
                }
                that.dataChoice(dateJson.SessionDate)
                that.sessionData(dateJson.SessionDate)
                return
              }
            })
            if (isNotEnough) {
              return
            }
            let activityInfo = that.data.activityInfo
            let isWriteRI = that.data.isWriteRI
            let choiseSessionList = []
            modelSelected.forEach(item => {
              let obj = {
                SessionID: item.SessionID,
                Count: item.numbers,
              }
              choiseSessionList.push(obj)
            })

            common.setCookie(site.Cookie_ActivitySessionList, JSON.stringify(choiseSessionList))
            let authApplyId = that.data.authApplyId
            let url = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/signupV2?id=${that.data.promotionID}&isAudit=${
              activityInfo.IsAudit
            }&isWriteRI=${isWriteRI}&isMulti=true`
            url += authApplyId ? `&authApplyId=${authApplyId}` : ''
            let postData = {
              MallID: getApp().globalData.mallId,
              PromotionID: this.data.PromotionID,
            }
            let signList = []
            try{
              const {d:{SignInfoList}} = await common.invokeAPI(
                `${api.ApiRootUrl_Hui_Activity}GetSignUpInfo`,postData)
              signList = SignInfoList
            }catch(err){
              if(err.m === 509){
                signList = []
              }
            }
            const {d:{RealNameList}} = await common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}ActivityInfoConfirm`, 
              {...postData,Version: 1,ChoiseSessionList:common.getCookie(site.Cookie_ActivitySessionList)})
            if(RealNameList?.length > 0 && signList?.length > 0){
              common.goRoutePage(url)
            }else{
              that.triggerEvent('close',{url,person:that.data.person})
            }

          }
        },
        errorCallback: function (res) {
          common.showToast(res.e ? res.e : res.errMsg)
        },
      })
    },
  },
})