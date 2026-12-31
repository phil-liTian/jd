// views/activity/record/result.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isShowDiscountMcComfirm: false,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    orderNo: '',
    pay: {},
    // count: 3,
    result: '支付成功',
    resultInfo: '支付成功，活动订单提交成功',
    manual: ' 手动跳转',
    // setTimeInterval: "",
    isShowDiscountMcComfirm: false,
    signUpTitle: '提交成功',
    count:3,

  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let orderNo = options.id
    this.setData({
      orderNo: orderNo,
    })
    this.getOrderPayState()
  },
  async getActivityTicketConfig () {
    const {getActivityTicketConfig} = await  require.async('../../../newPackage/apis/activity')
    return getActivityTicketConfig({
      id: this.data.pay.PromotionID,
    }).then(res => {
      if (res?.d?.bizCode === 1) {
        const {data} = res.d
        this.setData({
          isBuyActive: !!data,
          bookingsId: data,
        })
      }
    })

  },

  getOrderPayState: function () {
    let pay = this.data.pay
    let result = this.data.result
    let resultInfo = this.data.resultInfo
    let manual = this.data.manual
    let that = this
    var postData = {
      OrderNo: this.data.orderNo,
      IsSearchDetail: 1,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetOrderPayState`, postData, {
      successCallback: async function (res) {
        if (res != null && res.d != null) {
          pay = res.d
          var state = res.d.PayState
          if (state == 1) {
            that.setData({
              pay: pay,
            })
            try{
              await that.getActivityTicketConfig()
            }catch (e) {
              console.log(e)
            }
            that.getActivityInfo()
            if(that.data.isBuyActive) {
              that.setData({
                showOrderDialog: true,
              })
            } else {
              that.timeInterval()
            }
          } else if (state == 2) {
            result = '待支付'
            resultInfo = '未完成支付，请重新支付'
            manual = '去支付'
          } else if (state == 3) {
            result = '支付超时'
            resultInfo = '当前支付超时导致订单已关闭，请重新报名精彩活动'
            manual = '返回活动列表'
          }
          const {SignSessionID} = res.d
          if(that.data.isBuyActive){
            that.data.orderIds = SignSessionID?.split(',')?.map(n => n?.split('|')[0])
            that.data.sessionIds = SignSessionID?.split(',')?.map(n => n?.split('|')[1])
          }
          that.setData({
            pay: pay,
            result: result,
            resultInfo: resultInfo,
            manual: manual,
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  timeInterval: function () {
    var self = this
    var setTimeInterval = setInterval(function () {
      console.log('setInterval')
      self.countDown()
    }, 1000)
    self.setData({
      setTimeInterval: setTimeInterval,
    })
  },

  countDown: function () {
    let count = this.data.count
    count -= 1
    console.log(count)
    if (count > 0) {
      this.setData({
        count: count,
      })
    } else {
      clearInterval(this.data.setTimeInterval)
      if(this.data.pay.SessionID > 0) {
        let signUpDetail = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${this.data.pay.PromotionID}&oid=${this.data.pay.OrderID}&sessionid=${this.data.pay.SessionID}`
        common.goRoutePage(signUpDetail,'reLaunch')
      }else{
        let myActivity = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpRecord`
        common.goRoutePage(myActivity,'reLaunch')
      }
    }
  },

  manualTap: function () {
    let pay = this.data.pay
    console.log('asdas',this.data.pay)
    if (pay.PayState == 1) {
      let signUpResult = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpResult?id=${this.data.pay.PromotionID}&success=true&oid=${this.data.pay.OrderID}&sessionid=${this.data.pay.SessionID}`
      common.goRoutePage(signUpResult)
      clearInterval(this.data.setTimeInterval)
    } else if (pay.PayState == 2) {
      let detail = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${this.data.pay.PromotionID}&oid=${this.data.pay.OrderID}&sessionid=${this.data.pay.SessionID}`
      common.goRoutePage(detail)
    } else if (pay.PayState == 3) {
      let list = `${this.domain}a/hui/${getApp().globalData.mallId}/promotion/index?t=1`
      common.goRoutePage(list)
    }
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    // clearInterval(this.data.setTimeInterval);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    // clearInterval(this.data.setTimeInterval);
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

  getActivityInfo: function () {
    let signUpResult
    let that = this
    var postData = {
      MallID: getApp().globalData.mallId,
      PromotionID: this.data.pay.PromotionID,
      UserToken: common.getAuthToken(),
      Version: 2,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetActivityInfo`, postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          let _bonus = false
          let _price = false
          let _audit = false
          let signUpTitle = '提交成功'
          if (res.d.IsDeductionBonus) {
            _bonus = true
          }
          if (res.d.IsNeedFee) {
            _price = true
          }
          if (res.d.IsAudit) {
            _audit = true
          }
          if (_audit) {
            if (_price) {
              // 单金额支付
              signUpResult = '请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额'
            }
            if (_bonus && _price) {
              // 混合支付
              signUpResult = `请耐心等待审核结果，若未审核成功，系统将自动退还已支付的金额和${getApp().globalData.jifen}`
            }
          } else {
            // 无需审核
            signUpTitle = '购票成功'
            signUpResult = '已成功购票，请留意入场时间以免错过精彩活动'
          }

          that.setData({
            signUpTitle: signUpTitle,
            signUpResult: signUpResult,
            isShowDiscountMcComfirm: true,
          })
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
  checkDetail: function () {   
    clearInterval(this.data.setTimeInterval)
    const {isBuyActive,bookingsId, orderIds,sessionIds} = this.data
    if(isBuyActive) {
      const {domain,mallId} = getApp().globalData
      common.goRoutePage(`${domain}a/hui/${mallId}/activity/detailV2?id=${bookingsId}&buyIds=${JSON.stringify(orderIds)}&buyActivityId=${this.data.pay.PromotionID}&buySessionId=${JSON.stringify(sessionIds)}`)
      return
    }
    if(this.data.pay.SessionID > 0) {
      let signUpDetail = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpDetail?id=${this.data.pay.PromotionID}&oid=${this.data.pay.OrderID}&sessionid=${this.data.pay.SessionID}`
      common.goRoutePage(signUpDetail,'reLaunch')
    }else{
      let myActivity = `${this.domain}a/hui/${getApp().globalData.mallId}/activity/SignUpRecord`
      common.goRoutePage(myActivity,'reLaunch')
    } 
   },

  backToList () {
    const {domain, mallId} = getApp().globalData
    let list = `${domain}a/hui/${mallId}/activity/SignUpRecord`
    common.goRoutePage(list, 'redirectTo')
  },
}))
