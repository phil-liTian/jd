// components/mc-head/mc-head.js
const app = getApp()
const common = require('../../utils/common.js')
const siteCommon = require('../../utils/config/site.js')
const apiDomain = `${getApp().globalData.domain}api/goldpark/`

var startPoint;

Component({
  properties: {
    showGold: {
      type: Boolean,
      value: false,//false 不展示 true展示
      observer: function (newVal) {
        if (newVal) {
          this.checkMalls()
        }
      }
    },
  },

  observers: {
    'isShowButton': function (show) {
      if (show && this.data.isGoldCoinChanged) {
        console.log('show = ' + show)
        setTimeout(() => {
          this.initBtn()
          this.setData({
            isGoldCoinChanged: false
          })
        }, 100)
      }
    }
  },

  data: {
    buttonTop: -50,
    buttonLeft: 0,
    windowHeight: '',
    windowWidth: '',
    buttonWidth: '',
    isShow: false,
    isShowButton: false,
    isExcess: true,
    isShowExchange: false,
    isShowMalls: false,
    isResult: false,
    isNoMallList: false,
    isShowMask: false,
    isFadeIn: false,
    extantGoldCoin: 0,//现有金币数量
    checkIndex: 0,//选中的商场index
    inputValue: '',
    mallList: [], //商场列表
    mallData: {}, //选中的商场
    focus: true,
    inputSapce: 160,
    ckAgreement: false,
    isGoldCoinChanged: false, //金币数量是否有变化，需要重新计算浮层宽度
  },

  methods: {
    stopTouchMove: function () { return },
    buttonStart: function (e) {
      startPoint = e.touches[0]
    },
    buttonMove: function (e) {
      var endPoint = e.touches[e.touches.length - 1]
      var translateX = endPoint.clientX - startPoint.clientX
      var translateY = endPoint.clientY - startPoint.clientY
      startPoint = endPoint
      var buttonTop = this.data.buttonTop + translateY
      var buttonLeft = this.data.buttonLeft + translateX
      let buttonWidth = this.data.buttonWidth;
      //判断是移动否超出屏幕
      if (buttonLeft + buttonWidth >= this.data.windowWidth) {
        buttonLeft = this.data.windowWidth - buttonWidth;
      }
      if (buttonLeft <= 0) {
        buttonLeft = 0;
      }
      if (buttonTop <= 0) {
        buttonTop = 0
      }
      if (buttonTop + 40 >= this.data.windowHeight) {
        buttonTop = this.data.windowHeight - 40;
      }
      this.setData({
        buttonTop: buttonTop,
        buttonLeft: buttonLeft
      })
    },
    buttonEnd: function (e) {
      let buttonLeft = this.data.buttonLeft;
      let windowWidth = this.data.windowWidth;
      let buttonWidth = this.data.buttonWidth;
      if (buttonLeft + buttonWidth / 2 <= windowWidth / 2) {
        while (buttonLeft > 0) {
          this.setData({
            buttonLeft: buttonLeft--
          })
        }
      } else {
        while (buttonLeft < windowWidth - buttonWidth) {
          this.setData({
            buttonLeft: buttonLeft++
          })
        }
      }

    },
    getExtantGoldCoin() {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(apiDomain + 'Member/GetGold', postData, {
        successCallback: res => {
          if (res.d != null) {
            let gold = res.d.Gold;
            that.setData({
              extantGoldCoin: gold,
              isGoldCoinChanged: true
            })
            that.initBtn()
          }
        },
        errorCallback: res => {
          console.log('/Member/GetGold', res)
          common.showToast(res.e);
        },
      })
    },

    getMallList() {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
      }

      common.invokeAPI(apiDomain + 'Member/GetMallList', postData, {
        successCallback: res => {
          if (res.d != null) {
            let mallList = res.d;
            that.setData({
              mallList: mallList
            })
            console.log('that.data.mallList = ', that.data.mallList)
            if (mallList.length > 0) {
              that.getExtantGoldCoin();
              let promiseArray = [];
              for (var i in mallList) {
                mallList[i].isChecked = false
                mallList[i].Bonus = '';
                mallList[i].Gold = '';
                mallList[i].ConfigBonus = '';
                mallList[i].ConfigGold = '';
                promiseArray.push(that.getMallBonus(mallList[i].MallId))
              }
              Promise.all(promiseArray).then(function (res) {
                let list = that.data.mallList.sort(function (a, b) { return b.Gold - a.Gold })
                let mallData = that.data.mallData;
                for (var i in list) {
                  list[i].isChecked = i == that.data.checkIndex
                  mallData = i == that.data.checkIndex ? list[i] : mallData
                }
                that.setData({
                  mallList: list,
                  mallData
                })

                console.log('mallData = ', mallData)
              })
            } else {
              that.setData({
                isNoMallList: true
              })
            }
          }
        },
        errorCallback: res => {
          console.log('/Member/GetGold', res)
          if (res.m != 403) {
            common.showToast(res.e);
          }
        },
      })
    },
    getMallBonus(mallid) {
      let item = new Promise((resolve, reject) => {
        let that = this
        let postData = {
          MallID: mallid,
        }
        common.invokeAPI(apiDomain + 'Member/GetMallBonus', postData, {
          successCallback: res => {
            if (res.d != null) {
              let mallList = that.data.mallList;
              for (var i in mallList) {
                if (mallList[i].MallId == res.d.MallId) {
                  mallList[i].Bonus = res.d.Bonus;
                  mallList[i].Gold = res.d.Gold;
                  mallList[i].ConfigBonus = res.d.ConfigBonus;
                  mallList[i].ConfigGold = res.d.ConfigGold;
                }
              }
              that.setData({
                mallList: mallList
              })
            }
            resolve();
          },
          errorCallback: res => {
            console.log('/Member/GetGold', res)
            common.showToast(res.e);
            resolve();
          },
        })
      })
      return item
    },
    bonusExchange: function () {
      let that = this
      let mallid = this.data.mallData.MallId;
      let inputValue = this.data.inputValue;

      let postData = {
        FromMallId: mallid,
        ToMallId: getApp().globalData.mallId,
        Gold: inputValue
      }
      common.invokeAPI(apiDomain + 'Member/BonusExchange', postData, {
        successCallback: res => {
          if (res.m == 1) {
            this.setData({
              isResult: true,
              isShowExchange: false,
              focus: false
            })
            that.getExtantGoldCoin();
            that.getMallBonus(mallid);
          }
          wx.hideLoading()
        },
        errorCallback: res => {
          console.log('/Member/GetGold', res)
          wx.hideLoading()
          common.showToast(res.e);
        },
      })
    },

    goldCoinTap: function () {
      var token = common.getCookie(siteCommon.Cookie_TokenName);
      if (!token) {
        let redirectUrl = getApp().globalData.redirectUrl
        if (redirectUrl) {
          common.goAuthPage(decodeURIComponent(redirectUrl));
          return
        }
        common.goAuthPage();
        return

      }
      this.setData({
        ckAgreement: true
      });
    },

    showExchange: function () {
      this.getMallList();
      this.setData({
        isFadeIn: true,
        isShowExchange: true,
        isShowButton: false,
        isShowMask: true,
        isShowMalls: false,
        isResult: false,
        focus: true
      })
    },
    closeExchange: function () {
      this.setData({
        isShowButton: true,
        isShowMask: false,
        isFadeIn: false,
        focus: false
      })
    },

    changeMall: function () {
      this.setData({
        isShowExchange: false,
        isShowMalls: true,
        focus: false
      })
    },

    backToExchange: function () {
      this.setData({
        isShowExchange: true,
        isShowMalls: false,
        focus: true
      })
    },

    closeMalls: function () {
      this.setData({
        isShowButton: true,
        isFadeIn: false,
        isShowMask: false,
        focus: false
      })
    },
    closeResult: function () {
      this.setData({
        isShowButton: true,
        isShowMask: false,
        isFadeIn: false,
        inputValue: "",
        focus: false,
        isExcess: true,
      })
    },
    exchangeAgain: function () {
      this.setData({
        isResult: false,
        isShowExchange: true,
        focus: true
      })
    },
    closeMask: function () {
      this.setData({
        isShowButton: true,
        isShowMask: false,
        isFadeIn: false,
        focus: false,
      })
    },
    selectMall: function (e) {
      var index = e.currentTarget.dataset.index;
      let mallList = this.data.mallList;
      let mallData = {};
      for (var i in mallList) {
        if (index == i) {
          mallList[i].isChecked = true
          mallData = mallList[i]
        } else {
          mallList[i].isChecked = false
        }
      }
      this.setData({
        checkIndex: index,
        mallList: mallList,
        mallData: mallData,
        isShowExchange: true,
        isShowMalls: false,
        inputValue: "",
        isExcess: true,
        focus: true,
      })
      // if(mallData.Bonus == 0){
      //   this.setData({
      //     isExcess : true
      //   })
      // }
    },
    onKeyInput: function (e) {
      let val = e.detail.value <= 0 ? '' : e.detail.value;
      val = this.isNumber(val) ? val : this.data.inputValue
      let maxGold = this.data.mallData.Gold;
      let bomus = this.data.mallData.Bonus;
      this.setData({
        isExcess: common.isNullOrEmpty(val) ? true : val > maxGold ? true : bomus > 0 ? false : true,
        inputValue: val,
      })
    },
    isNumber(val) {
      var n = Number(val);
      return !isNaN(n)
    },

    allExchange: function () {
      let maxGold = this.data.mallData.Gold;
      this.setData({
        inputValue: maxGold,
        isExcess: false
      })
    },
    exchange: function () {
      if (!this.data.isExcess && !this.data.isNoMallList) {
        let mallid = this.data.mallData.MallId;
        let inputValue = this.data.inputValue;
        let that = this
        let postData = {
          MallID: mallid,
        }
        wx.showLoading({
          title: '金币兑换中...',
          mask: true,
        })
        common.invokeAPI(apiDomain + 'Member/GetMallBonus', postData, {
          successCallback: res => {
            if (res.d != null) {
              let mallList = that.data.mallList;
              let mallData = {};
              for (var i in mallList) {
                if (mallList[i].MallId == res.d.MallId) {
                  mallList[i].Bonus = res.d.Bonus;
                  mallList[i].Gold = res.d.Gold;
                  mallList[i].ConfigBonus = res.d.ConfigBonus;
                  mallList[i].ConfigGold = res.d.ConfigGold;
                  if (mallList[i].isChecked) {
                    mallData = mallList[i];
                  }
                }
              }
              that.setData({
                mallList: mallList,
                mallData: mallData,
                isExcess: inputValue > res.d.Gold ? true : false,
              })
              if (!that.data.isExcess) {
                if (inputValue < res.d.ConfigGold || inputValue % res.d.ConfigGold != 0) {
                  wx.hideLoading()
                  common.showToast("请输入" + res.d.ConfigGold + "的倍数");
                } else {
                  that.bonusExchange();
                }
              } else {
                wx.hideLoading()
              }
            } else {
              wx.hideLoading()
            }
          },
          errorCallback: res => {
            console.log('/Member/GetGold', res)
            wx.hideLoading()
            common.showToast(res.e);
          },
        })
      }
    },
    initBtn: function (isFirst) {
      let that = this
      wx.getSystemInfo({
        success: function (res) {
          console.log(res);
          // 屏幕宽度、高度
          console.log('height=' + res.windowHeight);
          console.log('width=' + res.windowWidth);
          var query = wx.createSelectorQuery().in(that);
          query.select('.cirbtn1').boundingClientRect(function (rect) {
            if (rect) {
              let buttonWidth = rect.width;
              let buttonTop = res.windowHeight * 0.8;
              let buttonLeft = res.windowWidth - buttonWidth;
              let isInRight = true;
              if (!isFirst) {
                isInRight = that.data.buttonLeft + that.data.buttonWidth / 2 > res.windowWidth / 2
              }
              console.log('isInRight = ' + isInRight)
              console.log('that.data.buttonLeft = ' + that.data.buttonLeft)
              // 高度,宽度 单位为px
              that.setData({
                windowHeight: res.windowHeight,
                windowWidth: res.windowWidth,
                buttonWidth: buttonWidth,
                buttonTop: isFirst ? buttonTop : that.data.buttonTop,
                buttonLeft: isFirst ? buttonLeft : isInRight ? buttonLeft : that.data.buttonLeft,
              })
            }
          }).exec();
        }
      })
    },
    confirmCallBack: function () {
      this.setData({
        ckAgreement: false
      })
      this.showExchange()
    },
    cancelCallBack: function () {
      this.setData({
        ckAgreement: false
      })
    }
  },
  lifetimes: {
    ready() {
      this.setData({ jifen: getApp().globalData.jifen });
    },
  },
  pageLifetimes: {
    show: function () {
      if ((getApp().globalData.domain.indexOf("-t") != -1 && getApp().globalData.mallId == 10001)
        || (getApp().globalData.domain.indexOf("-t") == -1 && getApp().globalData.mallId == 11470)) {
        this.setData({
          isShow: true,
          isShowButton: true
        })
        this.initBtn(true)
        var token = common.getCookie(siteCommon.Cookie_TokenName);
        if (token) {
          this.getExtantGoldCoin()
          return
        }
      }
    }
  }
})
