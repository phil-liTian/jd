// components/mc-poppay/mc-poppay.js

import common from '../../../../utils/common.js';


Component({
  /**
   * 组件的属性列表
   */
  properties: {
    isShow: {
      type: Boolean,
      value: false,

      observer: function (newVal) {
        this.setData({
          _isShow: newVal,
          _bottom: (!newVal ? "-100%" : "0px")
        })
      }
    },
    ruleId: {
      type: String,
      value: false,
      observer: function (newVal) {
        this.setData({
          _ruleId: newVal,
        })
      }
    },
    packageId: {
      type: String,
      value: false,
      observer: function (newVal) {
        this.setData({
          _packageId: newVal,
        })
      }
    }
  },

  /**
   * 组件的初始数据
   */
  data: {
    _isShow: false,
    _bottom: "-100%",
    _packageId: "",
    _ruleId: "",
    sessionList: [],//场次列表
    activeIndex: 0,//选中的日期索引
    activeSessionIndexList: [],//选中的场次索引列表
    sessionDate: "",//选中的场次日期
    sessionItem: {},//选中的场次
    IsSelected:false,//判断是否选中场次
    noRemainCount:true,//验证场次是否可用
    groupIndex:"",//套餐索引
    couponIndex:"",//券索引
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //关闭弹框
    closepal() {
      clearInterval(this.data.setTimeInterval);
      this.setData({
        _isShow: false,
        _bottom: "-100%",
        sessionList: [],
        activeIndex: 0,
        activeSessionIndexList: [],
      });
      this.triggerEvent("closeCB");
    },
    checkSession: function () {
      let dateIndex = this.data.activeIndex;
      let sessionIndex = this.data.activeSessionIndexList[dateIndex]
      let session = {
        Date: this.data.sessionDate,
        session: this.data.sessionItem,
        groupIndex:this.data.groupIndex,
        couponIndex:this.data.couponIndex,
        dateIndex,
        sessionIndex
      }
      this.triggerEvent('checkSession', session);
      this.closepal();
    },
    getCouponSessionList: function (o) {
      
      this.setData({
        isLoading: true,
        id:o.id,
        packageId:o.packageId,
        ruleId:o.ruleId,
        groupIndex:o.groupIndex,
        couponIndex:o.couponIndex,
        activeIndex:o.dateIndex,
        [`activeSessionIndexList[${o.dateIndex}]`]:o.sessionIndex
      })
      var postData = {
        ID: o.id,
        PackageID: o.packageId,
        RuleID: o.ruleId,
        Mallid: getApp().globalData.mallId,
      };
      let url = "api/giftbag/CouponPackage/CouponSessionList";
      common.invokeAPI(getApp().globalData.domain + url, postData, {
        successCallback: (res) => {
          this.setData({
            isLoading: false
          })
          if (res != null || res.d != null) {
            let resultData = res.d;
            this.setData({
              sessionList: resultData
            })
          }
        },
        errorCallback: (res) => {
          common.showToast(res.e)
          this.setData({
            isLoading: false,
          })
          this.closepal();
        },
      });
    },

    checkCouponSession: function () {
      var postData = {
        SessionID: this.data.sessionId,
        ID: this.data.id,
        PackageID: this.data.packageId,
        RuleID: this.data.ruleId,
        Mallid: getApp().globalData.mallId,
      };

      let url = "api/giftbag/CouponPackage/CheckCouponSession";
      common.invokeAPI(getApp().globalData.domain + url, postData, {
        successCallback: (res) => {
          if (res.m == 1) {
            this.checkSession();
          }
        },
        errorCallback: (res) => {
          common.showToast(res.e);
          let activeIndex = this.data.activeIndex;
          let sessionIndex = this.data.activeSessionIndexList[activeIndex]
          let k = `sessionList[${activeIndex}].Sessions[${sessionIndex}].RemainCount`
          this.setData({
            activeSessionIndexList: [],
            [k]:0
          })       
        },
      });
    },
    selectSessionTime: function (e) {
      let index = e.currentTarget.dataset.index;
      this.setData({
        activeIndex: index,
        activeSessionIndexList: [],
        IsSelected:false
      })
    },
    selectSession: function (e) {
      let listIndex = e.currentTarget.dataset.listindex;
      let index = e.currentTarget.dataset.index;
      let sessionId = e.currentTarget.dataset.id;
      let sessionItem = e.currentTarget.dataset.item;
      let date = this.data.sessionList[listIndex].Date;
      this.setData({
        activeSessionIndexList: [],
        [`activeSessionIndexList[${listIndex}]`]: index,
        sessionId,
        sessionDate: date,
        sessionItem,
        IsSelected:true
      })
    }
  }
})