// views/shopping/components/mc-pointsForCash/index.js
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    // 接口数据
    itemList: {
      type: Object,
      value: '',
      observer: function(val, oldval) {
        if (val?.list?.length > 0) {
          let tempEArr = []
          val.list?.forEach(item => {
            //if (!item.isinseckill){
            tempEArr.push({
              ShopID: item.sid,
              PropertyValueIds: item.proIds, //要求传proIds替代skuid
              BuyCount: item.qua,
              Price: item.p,
              Points: item.b,
              SumPrice: item.sp,
              RefID: item.seckillid,
            })
            //}
          })
          let tempd = {
            ExtendIn_Items: tempEArr,
          }
          this.setData({
            tempE: { tempd: tempd, gaID: val?.gaID, gOrderID: val?.gOrderID, gLadderID: val?.gLadderID },
          })
          this.getPointforCrash()
        }
      },
    },

    userInfo: {
      type: Object,
      value: '',
      observer: function(val, oldval) {
        this.setData({
          userData: val,
        })
      },
    },
    isClear: {
      type: Boolean,
      value: false,
      observer: function(val, oldval) {
        if (val) {
          //清除所有
          this.setData({
            inputPoint: '',
            promotionObj: {},
            // promotionObjOrg: {},
          })
          // this.getPointforCrash('clear')
        }
      },
    },
    disabled: {
      type: Object,
      value: '',
      observer: function(val, oldval) {
        this.setData({
          canClick: val,
        })
      },
    },
    discountdata: {
      type: Object,
      value: '',
      observer: function(val, oldval) {
        if (!common.isNullOrEmpty(val)) {
          this.setData({
            discountObj: val,
          })
          if (val.isClear) {
            this.setData({
              inputPoint: '',
              promotionObj: {},
            })
          }
          this.getPointforCrash()
        }
      },
    },
  },

  /**
   * 组件的初始数据
   */
  data: {
    jifen: getApp().globalData.jifen,
    canuse: true,
    isshowMask: false,
    showTipsConfirm: false,
    pointDialog: {
      tit: `${getApp().globalData.jifen}抵现`,
      isShowBottomBtn: false,
      height: '40%',
      isShowClose: true,
      isShow: false,
      showDiscount: false, //shi否展示抵扣的价格
    },
    jiubiDisArr: [
      { tit: `不使用${getApp().globalData.jifen}`, cur: true },
      { tit: `使用${getApp().globalData.jifen}`, cur: false },
    ],
    inputPoint: '',
    promotionObj: { show: false },
    promotionObjOrg: {},
    tempE: [],
    userData: {},
    canClick: {},
    focus: false,
    discountObj: { Vcodes: [], DiscountList: '', addrId: '' },
  },

  /**
   * 组件的方法列表
   */
  methods: {
    getPointforCrash(gettype) {
      const self = this
      wx.showLoading({
        mask: true,
        title: '加载中',
      })
      const types = common.isNullOrEmpty(self.data.inputPoint) ? 0 : 1
      let postData = {
        type: types,
        UseBonus: self.data.inputPoint,
        ExtendIn: JSON.stringify(self.data.tempE.tempd),
        ...self.data.discountObj,
      }
      var url = api.ApiRootUrl_Shopping + 'Order/GetPromotionPriceWithTips?_mid=' + getApp().globalData.mallId
      if (self.data.tempE?.gaID > 0) {
        url = api.ApiRootUrl_Shopping + 'Order/GetPromotionPriceForGroup?_mid=' + getApp().globalData.mallId
        postData = { ...postData, gaID: self.data.tempE.gaID, gOrderID: self.data.tempE.gOrderID, gLadderID: self.data.tempE.gLadderID }
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res.m == 1) {
            const obj = res.d.Promotions.find(item => {
              item.PromotionPoints = Math.abs(item.PromotionPoints)
              item.showUnUsedTips = !common.isNullOrEmpty(item.UnUsedTips)
              return item.PromotionType == 900
            })
            self.setData({
              inputPoint: parseInt(self.data.inputPoint) > 0 ? self.data.inputPoint : obj?.PromotionPoints,
              promotionObj: obj?.PromotionType ? { show: true, ...obj } : { show: false },
              ['pointDialog.showDiscount']: !self.data.jiubiDisArr[0].cur && !self.data.discountObj.isClear,
            })
            if (types == 0) {
              self.setData({
                promotionObjOrg: obj,
              })
            }
            if (gettype == 'trigger') {
              self.setData({
                ['pointDialog.isShow']: false,
              })
              self.triggerEvent('getPromotion', { UseBonus: self.data.inputPoint, type: types })
            }
          } else if (m == 9999) {
            const obj = res.d.Promotions.find(item => {
              item.PromotionPoints = Math.abs(item.PromotionPoints)
              return item.PromotionType == 900
            })
            self.setData({
              inputPoint: obj?.PromotionPoints,
              promotionObj: obj?.PromotionType ? { show: true, ...obj } : { show: false },
              promotionObjOrg: obj,
            })
          } else {
            self.setData({
              inputPoint: '',
              promotionObj: { show: false },
              promotionObjOrg: {},
            })
          }
        },
        errorCallback: function(res) {
          wx.hideLoading()
          self.setData({
            inputPoint: '',
            promotionObj: { show: false },
            promotionObjOrg: {},
          })
        },
      })
    },
    handlerShowTips() {
      this.setData({
        showTipsConfirm: true,
      })
    },
    handleConfirmTips() {
      this.setData({
        showTipsConfirm: false,
      })
    },
    handleJiubiRadio(e) {
      let rindex = e.currentTarget.dataset.index
      let jarr = this.data.jiubiDisArr
      jarr.forEach((item, index) => {
        item.cur = index == rindex
      })
      this.setData({
        jiubiDisArr: jarr,
        ['promotionObj.showDiscount']: !jarr[0].cur,
        ['discountObj.isClear']: !jarr[0].cur,
        ['pointDialog.height']: rindex == 1 ? '60%' : '40%',
      })
    },
    handleShowPointDialog() {
      if (this.data.canClick.hasNochooseDelivery) {
        common.showToast('请先选择配送方式')
        return
      }
      this.setData({
        ['pointDialog.isShow']: true,
      })
    },
    closePointPop() {
      this.setData({
        ['pointDialog.isShow']: false,
      })
    },
    handleChangePointAll() {
      this.setData({
        inputPoint: this.data.promotionObjOrg.PromotionPoints,
      })
      this.getPointforCrash()
    },
    handleSaveInput() {
      if (common.isNullOrEmpty(this.data.inputPoint) && !this.data.jiubiDisArr[0].cur) {
        common.showToast('请输入抵扣金额')
        return
      }
      this.setData({
        ['pointDialog.isShow']: false,
        ['discountObj.isClear']: !this.data.jiubiDisArr[0].cur,
      })
      if (this.data.focus) {
        this.getPointforCrash('trigger')
      } else {
        this.setData({
          ['pointDialog.showDiscount']: !this.data.jiubiDisArr[0].cur,
        })
        const types = common.isNullOrEmpty(this.data.inputPoint) || this.data.jiubiDisArr[0].cur ? 0 : 1
        this.triggerEvent('getPromotion', { UseBonus: this.data.inputPoint, type: types })
      }
    },
    handleInputPoint(e) {
      let value = e.detail.value
      if (value === 0) {
        // common.showToast('请输入大于0的整数')
      } else if (value > this.data.promotionObjOrg.PromotionPoints) {
        common.showToast(this.data.promotionObjOrg.InputTips)
        value = this.data.promotionObjOrg.PromotionPoints
        this.setData({
          inputPoint: value,
        })
      } else {
        this.setData({
          inputPoint: value,
        })
      }
    },
    handleinputblur() {
      if (common.isNullOrEmpty(this.data.inputPoint) || this.data.inputPoint == 0) {
        this.setData({
          inputPoint: '',
        })
        common.showToast('请输入大于0的整数')
        return
      }
      this.setData({
        focus: false,
      })
      this.handleInputRules()
      this.getPointforCrash()
    },
    handleinputfocus(e) {
      this.setData({
        focus: true,
      })
    },
    //控制输入的积分为rate的整数倍数且向上取整
    handleInputRules() {
      let input = this.data.inputPoint
      let rate = this.data.promotionObjOrg.RatePoints
      if (common.isNullOrEmpty(rate) || rate == 0) return
      if (input % rate != 0) {
        let temp = Math.ceil(input / rate) * rate
        this.setData({
          inputPoint: Math.min(this.data.promotionObj.PromotionPoints, temp),
        })
      }
    },
  },
})
