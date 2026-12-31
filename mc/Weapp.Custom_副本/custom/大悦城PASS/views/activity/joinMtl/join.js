// views/activity/join/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const site = require('../utils/site.js')

import initCalendar, { getSelectedDay, setTodoLabels, disableDay, switchView, enableArea, enableDays } from '../calendar/index'

Page(
  master.build({
    /**
     * 页面的初始数据
     */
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
      scoreUnitDec: '积分+ ',
      price: 'none',
      priceUnit: 'none',

      nextBtnDisabled: true, // 多场次的时候如果都报名则底部下一步按钮置灰切不可点击
      modelSelected: [], // 选择的场次集合
      modelSelectedListShow: false,
      authApplyId: '', // 消息订阅通知返回的业务id
      total: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let promotionID = options.id
      this.setData({
        scoreUnitDec: `${getApp().globalData.jifen}+ `,
        promotionID,
        authApplyId: options.authApplyId ? options.authApplyId : '',
      })
      this.getChoiceList()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},
    openDatePick: function () {
      var isopenDatePick = true

      this.setData({
        isopenDatePick: isopenDatePick,
      })
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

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
      this.dataChoice(dateJson.SessionDate)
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
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetChoiseSessionList`, postData, {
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
            activityInfo.Photo = common.formatImgUrl(activityInfo.Photo, 120, 120, 1, 100, '_raw')
            if (res.d.PayType == 0) {
              freeOrScoreDec = res.d.IsHideFeeTip ? '' : '免费参与'
            } else if (res.d.PayType == 1) {
              // 积分支付
              freeOrScoreDec = res.d.PayBonus
              scoreUnit = 'display'
              scoreUnitDec = getApp().globalData.jifen
            } else if (res.d.PayType == 2) {
              // 金额支付
              freeOrScore = 'none'
              price = 'display'
              priceUnit = 'display'
              price = res.d.PayAmount
            } else if (res.d.PayType == 3) {
              // 混合支付
              scoreUnit = 'display'
              price = 'display'
              priceUnit = 'display'
              freeOrScoreDec = res.d.PayBonus
              price = res.d.PayAmount
            }
            // 日期排序
            choiceSessionDateList.sort(function (a, b) {
              return a.SessionDate > b.SessionDate ? 1 : -1
            })
            if (choiceSessionDateList.length >= 6) {
              moreDate = true
            }
            for (var i = 0; i < choiceSessionDateList.length; i++) {
              // 格式化日期
              if (i == 0) {
                choiceSessionDateList[i].type = 'active'
              } else {
                choiceSessionDateList[i].type = ''
              }
              choiceSessionDateList[i].SessionDate = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy-MM-dd')
              choiceSessionDateList[i].date = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yy年MM月dd日')
              // 初始化日期选择控件数据
              enabledarr.push(choiceSessionDateList[i].SessionDate)
            }
            for (var i = 0; i < choiceSessionModelList.length; i++) {
              choiceSessionModelList[i].SessionDate = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy-MM-dd')
              choiceSessionModelList[i].date = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yy年MM月dd日')
              // 格式化场次选择时间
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
            })
            that.htmlSelect(choiceSessionDateList[0])
            that.sessionData(choiceSessionDateList[0].SessionDate)
            that.initCalendar(enabledarr)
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
          // console.log(current);
          // console.log(next);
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
          // console.log(ctx);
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
          // enableArea(['2019-3-7', '2019-3-28']);
          // 设置可选日期
          enableDays(enabledarr)
          // enableDays(['2019-03-07', '2019-03-28']);
        },
      })
    },

    sessionData: function (date) {
      let sessionSelected = []
      let choiceSessionModelList = this.data.choiceSessionModelList
      const nowTimes = Date.now() + 1000 * 60 * 30
      for (var i = 0; i < choiceSessionModelList.length; i++) {
        const item = choiceSessionModelList[i]
        if (date == item.SessionDate) {
          const itemTimes = new Date(`${item.SessionDate?.replace(/-/g, '/')} ${item.SessionStartTime}`).getTime()
          if(nowTimes <= itemTimes ) {
            // 初始化场次数据
            sessionSelected.push(item)
          }
        }
      }
      // 时间排序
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
      const sessionSelectedNew = sessionSelected.reduce((res, item) => {
        const {SessionStartTime} = item
        const timeGroup = +SessionStartTime.match(/^\d{2}/)?.[0]
        const nextTime = timeGroup + 1
        const index = res.findIndex(n => n.timeGroup === timeGroup)
        if(index === -1) {
          res.push({
            children: [item],
            timeGroup,
            timeGroupTitle: `${timeGroup}:00-${nextTime >= 24? '00': nextTime >= 10 ? nextTime : `0${nextTime}`}:00`,
          })
        }else {
          res[index].children.push(item)
        }
        return res
      }, [])
      this.setData({
        sessionSelected: sessionSelected,
        sessionSelectedNew,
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

    dataChoiceTap: function (e) {
      let sessionDate = e.currentTarget.dataset.date
      this.dataChoice(sessionDate)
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
      const {index, i, isselected:isSelected,issuccess:isSuccess, id:sessionID} = e.currentTarget.dataset
      if (+isSuccess === 1) {
        return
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
          [`sessionSelectedNew[${i}].children[${index}].isSelected`]: !isSelected,
        })
        this.calculation()
        return
      }
      let choiceSessionModelList = this.data.choiceSessionModelList
      if (limit == 1) {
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
        [`sessionSelectedNew[${i}].children[${index}].isSelected`]: !isSelected,
      })
      this.calculation()
    },

    // 数量获取
    callbackA: function (e) {
      let sessionID = e.detail.id
      let modelSelected = this.data.modelSelected
      let sessionSelected = this.data.sessionSelected
      console.log(e.detail.count)
      modelSelected.forEach(item => {
        if (item.SessionID == sessionID) {
          item.numbers = parseInt(e.detail.count)
          item.isNotEnough = item.numbers > item.StoreCount ? true : false
          // console.log('item = ', item)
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
      console.log(this.data.modelSelected)
    },
    checkCount: function () {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.promotionID,
        Version: 2,
      }
      let modelSelected = this.data.modelSelected
      let choiceSessionModelList = this.data.choiceSessionModelList
      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetChoiseSessionList`, postData, {
        successCallback: function (res) {
          if (res && res.d) {
            let modelList = res.d.ChoiceSessionModelList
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
                // 有场次无库存了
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
            // let sessionID = this.data.sessionID;
            let isWriteRI = that.data.isWriteRI
            let choiseSessionList = []
            modelSelected.forEach(item => {
              let obj = {
                SessionID: item.SessionID,
                Count: item.numbers,
              }
              choiseSessionList.push(obj)
            })

            console.log('choiseSessionList = ', choiseSessionList)
            common.setCookie(site.Cookie_ActivitySessionList, JSON.stringify(choiseSessionList))
            let authApplyId = that.data.authApplyId
            let url = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/signupV2?id=${that.data.promotionID}&isAudit=${
              activityInfo.IsAudit
            }&isWriteRI=${isWriteRI}&isMulti=true`
            url += authApplyId ? `&authApplyId=${authApplyId}` : ''
            common.goRoutePage(url)
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e ? res.e : res.errMsg)
        },
      })
    },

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
  })
)
