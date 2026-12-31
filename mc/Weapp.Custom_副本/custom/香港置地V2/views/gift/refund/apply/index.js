const giftPageRefresh = require('../../utils/pageRefresh')
const { formatMoney } = require('../../../../extra/extraUtils/money')
const { formatExchangePeriod } = require('../../utils/exchangePeriod')
// views/tuan/refund/index.js
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

// Activity countdown comes from GetGiftInfoDetail, not the order's payment countdown.
function getRefundRemainingText(gift) {
  if (!gift.IsShowCountdown) return ''
  const parseTime = value => new Date(String(value || '').replace(/-/g, '/')).getTime()
  const now = parseTime(gift.CurrentTime)
  const start = parseTime(gift.ExchangeStartTime)
  const end = parseTime(gift.ExchangeEndTime)
  const minutes = Math.ceil(((now < start ? start : end) - now) / 60000)
  if (!Number.isFinite(minutes) || minutes <= 0) return ''
  const days = Math.floor(minutes / 1440)
  const hours = Math.floor(minutes / 60)
  const duration = days > 0 ? `${days}天` : hours > 0 ? `${hours}小时` : `${minutes}分钟`
  return `${now < start ? '距离开始时间' : '距离结束时间'} ${duration}`
}
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      recordInfo: {}, //订单数据
      refundPrice: '', //总价
      refundPriceParts: [], // 后台试算结果的数字／单位分段，仅供样式展示
      buyerMsg: '',
      refundRemainingText: '',
      refundExchangePeriod: '',
      reasonFocused: false,
    },
    //获取数据
    getdata: function() {
      let _this = this
      var postData = {
        mid: getApp().globalData.mallId,
        id: _this.options.id,
        m: common.getUid(),
      }
      common.invokeAPI(api.ApiRootUrl_Gift + 'giftmanager/GiftOrderDetail', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            //if (res.d && res.d.PayOrderCreated)
            //self.data._refundIndex = '/Refund/ApplyDetail';//退款申请详情页，仅限支付中心退款单使用
            var recordInfo = res.d
            if (!common.isNullOrEmpty(recordInfo.Thumbnail)) recordInfo.Thumbnail = common.formatImgUrl(recordInfo.Thumbnail, 750, 375, 4, 80, 'jpg')
            else recordInfo.Photo = common.formatImgUrl(recordInfo.Photo, 750, 375, 4, 80, 'jpg')

            _this.calculate(1)
            _this.setData({
              recordInfo,
            })
            _this.getRefundGiftInfo(recordInfo.GiftID)
          }
        },
      })
    },
    // Order details do not supply the activity dates; use the real GiftID to read them.
    getRefundGiftInfo: function(giftId) {
      const request = this._refundGiftRequest = (this._refundGiftRequest || 0) + 1
      this.setData({ refundRemainingText: '', refundExchangePeriod: '' })
      if (!giftId) return
      common.invokeAPI(api.ApiRootUrl_Gift + 'giftmanager/GetGiftInfoDetail', {
        mid: getApp().globalData.mallId,
        gid: giftId,
        m: common.getUid(),
      }, {
        successCallback: res => {
          if (request !== this._refundGiftRequest) return
          this.setData({
            refundRemainingText: res && res.d ? getRefundRemainingText(res.d) : '',
            refundExchangePeriod: formatExchangePeriod(res && res.d),
          })
        },
        // An unavailable gift must not interrupt order refunds.
        errorCallback: function() {},
      })
    },
    //输入框内容获取
    textarea: function(e) {
      var msg = e.detail.value.slice(0, 200)
      this.setData({
        buyerMsg: msg,
      })
      return msg
    },
    focusReason: function() {
      this.setData({ reasonFocused: true })
    },
    blurReason: function() {
      this.setData({ reasonFocused: false })
    },
    //数量获取
    callbackA: function(e) {
      var count = e.detail.count
      this.calculate(count)
    },
    calculate(count) {
      // let recordInfo = this.data.recordInfo
      // let refundPrice = ''
      // if (recordInfo.GiftPayType == 0 || recordInfo.RealFee > 0) {
      //   refundPrice = (recordInfo.RealFee / recordInfo.RealCount) * count + getApp().globalData.jifen
      // }
      // if (recordInfo.GiftPayType == 1) {
      //   refundPrice += recordInfo.RealFee > 0 ? ' + ' : ''
      //   refundPrice += recordInfo.AllMoney / recordInfo.RealCount * 1000 * count / 1000 + '元'
      // }
      // if (recordInfo.DiscountMoney > 0) {
      //   refundPrice = (recordInfo.RealFee / recordInfo.RealCount) * count + getApp().globalData.jifen
      //   let unitPrice = recordInfo.PayMoney ? Math.floor(recordInfo.PayMoney / recordInfo.RealCount * 100) / 100 : ''
      //   refundPrice += recordInfo.PayMoney ? ' + ' + unitPrice * 1000 * count / 1000 + '元' : ''
      // }
      // this.setData({
      //   refundPrice,
      //   count,
      // })
      var postData = {
        MallID: getApp().globalData.mallId,
        OrderId: this.options.id,
        Count: count,
      }
      let that = this
      common.invokeAPI(api.ApiRootUrl_Gift + 'giftmanager/GetRefundAmont', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            let refundPrice = ''
            if (res.d.GiftPayType == 0) {
              refundPrice = res.d.RefundBonus + getApp().globalData.jifen
            }
            if (res.d.GiftPayType == 1) {
              refundPrice = res.d.RefundBonus > 0 ? res.d.RefundBonus + getApp().globalData.jifen : ''
              refundPrice += res.d.RefundBonus > 0 && res.d.RefundAmount > 0 ? ' + ' : ''
              refundPrice += res.d.RefundAmount > 0 ? formatMoney(res.d.RefundAmount) + '元' : ''
            }
            const refundPriceParts = []
            if (res.d.GiftPayType == 0 || (res.d.GiftPayType == 1 && res.d.RefundBonus > 0)) {
              refundPriceParts.push({ value: res.d.RefundBonus, unit: getApp().globalData.jifen })
            }
            if (res.d.GiftPayType == 1 && res.d.RefundAmount > 0) {
              refundPriceParts.push({ value: formatMoney(res.d.RefundAmount), unit: '元' })
            }
            that.setData({
              refundPrice,
              refundPriceParts,
              count,
            })
          }
        },
      })
    },
    poparch: common.throttle(function() {
      if (this.data.count.toString().includes('.')) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: '退款数量必须为整数',
        })
        return
      }
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        OrderId: self.data.recordInfo.ID,
        Count: self.data.count,
        Reason: self.data.buyerMsg,
        DataSource: 11,
      }
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      common.invokeAPI(api.ApiRootUrl_Gift + 'GiftManager/RefundOrder', postData, {
        successCallback: function(res) {
          wx.hideLoading()
          giftPageRefresh.markChanged()
          common.goRoutePage(getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/detail?id=' + res.d.ID + '&oid=' + encodeURIComponent(self.data.recordInfo.ID)) ////跳转退款详情页
        },
        errorCallback: function(res) {
          common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          wx.hideLoading()
        },
      })
    }),
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        jifen: getApp().globalData.jifen,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (giftPageRefresh.shouldRefresh(this)) this.getdata()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      //this.getdata();
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this._refundGiftRequest = (this._refundGiftRequest || 0) + 1
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)
