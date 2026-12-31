// views/activity/join/index.js
import { getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");

import initCalendar, {
  getSelectedDay,
  setTodoLabels,
  disableDay,
  switchView,
  enableArea,
  enableDays
} from '../../../extra/calendar/index';

const app = getApp();


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    isopenDatePick: false,
    isWriteRI: false,
    promotionID: -1,
    activityInfo: {},
    choiceSessionDateList: [],
    choiceSessionDateListShow: [],
    choiceSessionModelList: [],
    enabledarr: [],
    sessionSelected: [],
    selectedDate: "",
    sessionID: -1,
    freeOrScore: "",
    freeOrScoreDec: "免费参与",
    scoreUnit: "none",
    scoreUnitDec: "积分+ ",
    price: "none",
    priceUnit: "none",
    proportion: '-1'
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let promotionID = options.id;
    this.setData({
      promotionID: promotionID
    })
    this.getAmountExchangeRule();
  },

  async getAmountExchangeRule() {
    await getAmountExchangeRule({
      MallID: getApp().globalData.mallId,
    }).then(res => {
      if (res.m == 1 && res.d.bizCode == 1) {
        this.setData({
          proportion: res.d.data.Proportion
        })
      }
      this.getChoiceList();
    }).catch(err => {
      this.getChoiceList();
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },
  openDatePick: function () {
    var isopenDatePick = true;

    this.setData({
      isopenDatePick: isopenDatePick
    })
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
  },


  switchView() {
    if (!this.weekMode) {
      switchView('week');
    } else {
      switchView();
    }
  },

  cancelfuc() {
    var isopenDatePick = false;
    this.setData({
      isopenDatePick: isopenDatePick,
      selectedDate: ""
    })
  },
  submitfuc() {
    var isopenDatePick = false;
    let selectedDate = this.data.selectedDate;
    console.log(selectedDate)
    let choiceSessionDateList = this.data.choiceSessionDateList;
    let dateJson = {};
    for (var i in choiceSessionDateList) {
      if (choiceSessionDateList[i].SessionDate == selectedDate) {
        dateJson = choiceSessionDateList[i];
      }
    }
    this.htmlSelect(dateJson);
    this.dataChoice(dateJson.SessionDate);
    this.sessionData(dateJson.SessionDate);
    this.setData({
      isopenDatePick: isopenDatePick
    })
  },

  getChoiceList: function () {
    let that = this;
    let promotionID = this.data.promotionID;
    let activityInfo = this.data.activityInfo;
    let freeOrScore = this.data.freeOrScore;
    let freeOrScoreDec = this.data.freeOrScoreDec;
    let scoreUnit = this.data.scoreUnit;
    let price = this.data.price;
    let priceUnit = this.data.priceUnit;
    let scoreUnitDec = this.data.scoreUnitDec;

    let postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: promotionID
    }
    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Activity/GetChoiseSessionList', postData, {
      successCallback: function (res) {
        if (res && res.d) {
          activityInfo = res.d;
          let isAudit = res.d.IsAudit;
          let isWriteRI = res.d.IsWriteRI;
          let choiceSessionDateList = res.d.ChoiceSessionDateList;
          let choiceSessionModelList = res.d.ChoiceSessionModelList;
          let enabledarr = [];
          let moreDate = false;
          if (choiceSessionDateList.length == 0 || choiceSessionModelList.length == 0) {
            return;
          }
          activityInfo.orgPhoto = activityInfo.Photo;
          activityInfo.Photo = common.formatImgUrl(activityInfo.Photo, 750, 375, 1, 100, '_raw');
          if (res.d.PayType == 0) {
            freeOrScoreDec = '免费参与'
          } else if (res.d.PayType == 1) {
            //积分支付
            freeOrScoreDec = res.d.PayBonus;
            scoreUnit = 'display';
            scoreUnitDec = '积分';
          } else if (res.d.PayType == 2) {
            //金额支付
            freeOrScore = 'none';
            price = 'display';
            priceUnit = 'display';
          } else if (res.d.PayType == 3) {
            //混合支付
            scoreUnit = 'display';
            price = 'display';
            priceUnit = 'display';
            freeOrScoreDec = res.d.PayBonus;
          }
          //日期排序
          choiceSessionDateList.sort(function (a, b) {
            return a.SessionDate > b.SessionDate ? 1 : -1;
          });
          if (choiceSessionDateList.length >= 6) {
            moreDate = true;
          }
          for (var i = 0; i < choiceSessionDateList.length; i++) {
            //格式化日期
            if (i == 0) {
              choiceSessionDateList[i].type = "active"
            } else {
              choiceSessionDateList[i].type = ""
            }
            choiceSessionDateList[i].SessionDate = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yyyy-MM-dd');
            choiceSessionDateList[i].date = common.dateFormat(choiceSessionDateList[i].SessionDate, 'yy年MM月dd日');
            //初始化日期选择控件数据
            enabledarr.push(choiceSessionDateList[i].SessionDate);
          }
          for (var i = 0; i < choiceSessionModelList.length; i++) {
            choiceSessionModelList[i].SessionDate = common.dateFormat(choiceSessionModelList[i].SessionDate, 'yyyy-MM-dd');
            //格式化场次选择时间
            choiceSessionModelList[i].SessionStartTime = common.dateFormat(choiceSessionModelList[i].SessionStartTime, 'HH:mm');
            choiceSessionModelList[i].SessionEndTime = common.dateFormat(choiceSessionModelList[i].SessionEndTime, 'HH:mm');
            choiceSessionModelList[i].IsAudit = isAudit;
            choiceSessionModelList[i].type = "";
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
            scoreUnitDec: scoreUnitDec
          })
          that.htmlSelect(choiceSessionDateList[0]);
          that.sessionData(choiceSessionDateList[0].SessionDate);
          that.initCalendar(enabledarr);
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg
        });
      }
    });
  },

  initCalendar: function (enabledarr) {
    let that = this;
    let choiceSessionDateList = this.data.choiceSessionDateList;
    let selectedDate = this.data.selectedDate;
    if (this.data.moreDate) {
      selectedDate = enabledarr[0];
      this.setData({
        selectedDate: selectedDate
      })
    }
    for (var i in enabledarr) {
      enabledarr[i] = common.dateFormat(enabledarr[i], 'yyyy-M-d');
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
        selectedDate = currentSelect.year + "-" + currentSelect.month + "-" + currentSelect.day;
        selectedDate = common.dateFormat(selectedDate, 'yyyy-MM-dd');
        that.setData({
          selectedDate: selectedDate
        })
      },
      whenChangeMonth(current, next) {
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
      afterCalendarRender(ctx) {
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
        ];
        // 异步请求
        setTimeout(() => {
          setTodoLabels({
            pos: 'bottom',
            dotColor: '#40',
            days: data
          });
          disableDay(1);
        }, 1000);
        //enableArea(['2019-3-7', '2019-3-28']);
        // 设置可选日期
        enableDays(enabledarr);
        //enableDays(['2019-03-07', '2019-03-28']);
      }
    });
  },

  sessionData: function (date) {
    let sessionSelected = [];
    let choiceSessionModelList = this.data.choiceSessionModelList;
    for (var i = 0; i < choiceSessionModelList.length; i++) {
      if (date == choiceSessionModelList[i].SessionDate) {
        //初始化场次数据
        sessionSelected.push(choiceSessionModelList[i]);
      }
    }
    //时间排序
    sessionSelected.sort(function (a, b) {
      return a.SessionStartTime > b.SessionStartTime ? 1 : -1;
    });
    this.setData({
      sessionSelected: sessionSelected
    })
  },

  htmlSelect: function (curSelect) {
    let choiceSessionDateList = this.data.choiceSessionDateList;
    let indexNum = choiceSessionDateList.indexOf(curSelect);
    let showArr = choiceSessionDateList.slice(indexNum, indexNum + 5);
    this.setData({
      choiceSessionDateListShow: showArr
    })
  },

  dataChoiceTap: function (e) {
    let sessionDate = e.currentTarget.dataset.date;
    this.dataChoice(sessionDate);
  },

  dataChoice: function (sessionDate) {
    let choiceSessionDateListShow = this.data.choiceSessionDateListShow;
    let choiceSessionDateList = this.data.choiceSessionDateList;
    for (var i in choiceSessionDateListShow) {
      choiceSessionDateListShow[i].type = "";
      if (choiceSessionDateListShow[i].SessionDate == sessionDate) {
        choiceSessionDateListShow[i].type = "active";
      }
    }
    for (var i in choiceSessionDateList) {
      choiceSessionDateList[i].type = "";
      if (choiceSessionDateList[i].SessionDate == sessionDate) {
        choiceSessionDateList[i].type = "active";
      }
    }
    this.setData({
      choiceSessionDateListShow: choiceSessionDateListShow,
      choiceSessionDateList: choiceSessionDateList
    })
    this.sessionData(sessionDate);
  },

  sessionChoice: function (e) {
    let sessionID = e.currentTarget.dataset.id;
    this.setData({
      sessionID: sessionID
    })
  },

  nextTap: function () {
    let sessionID = this.data.sessionID;
    let isWriteRI = this.data.isWriteRI;
    let activityInfo = this.data.activityInfo;
    if (sessionID == -1) {
      wx.showToast({
        icon: 'none',
        duration: 2000,
        title: "请选择活动场",
      });
      return;
    }

    // common.goRoutePage(this.domain + "a/hui/" + app.globalData.mallId + '/activity/InfoConfirm?id=' + this.data.promotionID + "&sessionid=" + sessionID);
    // if (isWriteRI){
    //   //common.goRoutePage(this.domain + "a/hui/" + app.globalData.mallId + '/activity/signupV2?id=' + this.data.promotionID + "&sessionid=" + sessionID);
    // }else{
    //   common.goRoutePage(this.domain + "a/hui/" + app.globalData.mallId + '/activity/InfoConfirm?id=' + this.data.promotionID + "&sessionid=" + sessionID);
    // }
    //新天地
    var signUpResult = this.domain + "a/custom/" + getApp().globalData.mallId + '/xtd/activityConfirm?id=' + this.data.promotionID + "&Photo=" + encodeURIComponent(activityInfo.orgPhoto) + '&writeri=' + isWriteRI + "&sessionid=" + sessionID;
    common.goRoutePage(signUpResult);
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

}))