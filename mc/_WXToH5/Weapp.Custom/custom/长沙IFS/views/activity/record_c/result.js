// views/activity/record/result.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      orderNo: '',
      pay: {},
      errorBt: '返回',
      signUpTitle: '',
      signUpResult: '',
      successImg: 'https://i1.mallcoo.cn/sp_mall/7550a800-9cf7-41d6-a603-46d491f4aa38.png',
      errorImg: 'https://i1.mallcoo.cn/sp_mall/7453a4fe-b08b-4eac-b693-b17ed7ea0322.png',
      bgSucColor: '#5000FF',
      bgErrColor: '#FAFAFA',
      isSuccess: true,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let orderNo = options.id
      let resM = options.m
      let promotionID = options.pid
      this.setData({
        orderNo: orderNo,
        resM,
        promotionID,
      })
      if (resM) {
        this.ShowFail(resM)
        return
      }
      if (orderNo) {
        this.getOrderPayState()
      } else {
        this.getActivityInfo()
      }
    },

    getOrderPayState: function() {
      let pay = this.data.pay
      let errorBt = this.data.errorBt
      let signUpResult = this.data.signUpResult
      let signUpTitle = this.data.signUpTitle
      let that = this
      let isSuccess = this.data.isSuccess
      var postData = {
        OrderNo: this.data.orderNo,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetOrderPayState', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            pay = res.d
            var state = res.d.PayState
            if (state == 1) {
              that.setData({
                pay: pay,
              })
              that.getActivityInfo()
            } else if (state == 2) {
              signUpTitle = '待支付'
              signUpResult = '未完成支付，请重新支付'
              errorBt = '去支付'
              isSuccess = false
            } else if (state == 3) {
              signUpTitle = '支付超时'
              signUpResult = '当前支付超时导致订单已关闭，请重新报名精彩活动'
              errorBt = '返回活动列表'
              isSuccess = false
            }
            that.setData({
              pay: pay,
              errorBt,
              signUpResult,
              signUpTitle,
              isSuccess,
            })
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    errorTap: function() {
      if (this.data.orderNo) {
        let pay = this.data.pay
        if (pay.PayState == 2) {
          let detail = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${this.data.pay.PromotionID}&oid=${
            this.data.pay.OrderID
          }&sessionid=${this.data.pay.SessionID}`
          common.goRoutePage(detail)
        } else if (pay.PayState == 3) {
          let list = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/index?t=1'
          common.goRoutePage(list)
        }
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      //clearInterval(this.data.setTimeInterval);
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    getActivityInfo: function() {
      let signUpResult
      let that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        PromotionID: this.data.orderNo ? this.data.pay.PromotionID : this.data.promotionID,
        UserToken: common.getAuthToken(),
        Version: 2,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetActivityInfoV2', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            let _bonus = false
            let _free = true
            let _price = false
            let _audit = false
            let signUpTitle = '提交成功'
            if (res.d.IsDeductionBonus) {
              _free = false
              _bonus = true
            }
            if (res.d.IsNeedFee) {
              _free = false
              _price = true
            }
            if (res.d.IsAudit) {
              _audit = true
            }
            if (_audit) {
              if (_free) {
                //免费
                signUpResult = '请耐心等待审核结果'
              }
              if (_bonus) {
                //单积分支付
                signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的' + getApp().globalData.jifen
              }
              if (_price) {
                //单金额支付
                signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额'
              }
              if (_bonus && _price) {
                //混合支付
                signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额和' + getApp().globalData.jifen
              }
            } else {
              //无需审核
              signUpTitle = '报名成功'
              signUpResult = '已成功报名，请留意入场时间以免错过精彩活动'
            }

            that.setData({
              signUpTitle: signUpTitle,
              signUpResult: signUpResult,
              isSuccess: true,
            })
          }
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    checkDetail: function() {
      if (this.data.pay.SessionID > 0) {
        let signUpDetail = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${this.data.pay.PromotionID}&oid=${
          this.data.pay.OrderID
        }&sessionid=${this.data.pay.SessionID}`
        common.goRoutePage(signUpDetail)
      } else {
        let myActivity = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpRecord`
        common.goRoutePage(myActivity)
      }
    },
    backToList: function() {
      var pages = getCurrentPages() //当前页面栈
      let index = 0
      for (var i in pages) {
        if (pages[i].route == 'views/promotion/index/index') {
          index = i
        }
      }
      if (index != 0) {
        let number = pages.length - index - 1
        wx.navigateBack({
          delta: number,
        })
      } else {
        let list = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/index?t=1'
        common.goRoutePage(list, 'redirectTo')
      }
    },
    ShowFail: function(resM) {
      let signUpTitle = '提交失败'
      let signUpResult = ''
      switch (resM) {
        case '505':
          signUpResult = '所有剩余场次您均已报名参与'
          break
        case '508':
          signUpResult = '太火爆了，所有场次均已报满'
          break
        case '520':
          signUpResult = '来晚了一步，所有场次报名时间已结束'
          break
        case '523':
          signUpResult = '您的' + getApp().globalData.jifen + '不足，无法报名'
          break
        default:
          break
      }
      this.setData({
        signUpTitle,
        signUpResult,
        isSuccess: false,
      })
    },
  }),
)
