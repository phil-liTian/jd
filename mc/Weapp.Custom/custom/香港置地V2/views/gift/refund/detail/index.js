const giftPageRefresh = require('../../utils/pageRefresh')
const { formatMoney } = require('../../../../extra/extraUtils/money')
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

function formatRefundTime(value) {
  const match = String(value || '').match(/^(\d{4})-(\d{1,2})-(\d{1,2})[ T](\d{1,2}):(\d{2})/)
  if (!match) return value || ''
  const hour = Number(match[4])
  return `${match[1]}年${Number(match[2])}月${Number(match[3])}日${hour < 12 ? '上午' : '下午'}${hour % 12 || 12}:${match[5]}`
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      id: '',
      ispopshow: false,
      items: [],
      recordInfo: {},
      refundPriceParts: [],
      refundUpdateTime: '',
      exchangeTime: '',
      tel: '',
      isComfirm: false,
      isReapplyConfirm: false,
      cancelDialogTop: 0,
      isShowPhoneModal: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        jifen: getApp().globalData.jifen,
        id: options.id,
      })
      this.getMallData()
      this.giftOrderDetail()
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
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this._exchangeTimeRequest = (this._exchangeTimeRequest || 0) + 1
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
    /**
     * 获取兑换详情
     */
    giftOrderDetail: function() {
      let _this = this
      var postData = {
        MallID: getApp().globalData.mallId,
        id: _this.options.id,
      }
      common.invokeAPI(
        api.ApiRootUrl_Gift + 'GiftManager/GetRefundOrder',
        postData,
        {
          successCallback: function(res) {
            var recordInfo = res.d
            let data = [
              {
                name: '兑换编号',
                con: recordInfo.OrderNo,
              },
              {
                name: '礼品名称',
                con: recordInfo.GiftName,
              },
              {
                name: '申请时间',
                con: recordInfo.CreateTime,
              },
              {
                name: '申请数量',
                con: recordInfo.Count,
              },
              {
                name: '申请说明',
                con: recordInfo.RefundReason || '--',
              },
            ]
            recordInfo.refundPrice = ''
            if (recordInfo.GiftPayType == 0 || recordInfo.RefundBonus > 0) {
              recordInfo.refundPrice = recordInfo.RefundBonus + getApp().globalData.jifen
            }
            if (recordInfo.GiftPayType == 1) {
              recordInfo.refundPrice += recordInfo.RefundBonus > 0 && recordInfo.RefundAmount > 0 ? ' + ' : ''
              recordInfo.refundPrice += recordInfo.RefundAmount > 0 ? formatMoney(recordInfo.RefundAmount) + '元' : ''
              if (recordInfo.RefundBonus == 0 && recordInfo.RefundAmount == 0) {
                recordInfo.refundPrice = recordInfo.RefundBonus + getApp().globalData.jifen
              }
            }

            switch (recordInfo.Status) {
              case 10:
                recordInfo.stateStr = '提交退款申请'
                break
              case 30:
                recordInfo.stateStr = '退款审核驳回'
                break
              case 50:
              case 70:
                recordInfo.stateStr = '退款中'
                break
              case 60:
                recordInfo.stateStr = '已退款'
                break
            }
            const refundPriceParts = []
            if (recordInfo.GiftPayType == 0 || recordInfo.RefundBonus > 0 || (recordInfo.GiftPayType == 1 && recordInfo.RefundBonus == 0 && recordInfo.RefundAmount == 0)) {
              refundPriceParts.push({ value: recordInfo.RefundBonus, unit: getApp().globalData.jifen })
            }
            if (recordInfo.GiftPayType == 1 && recordInfo.RefundAmount > 0) {
              refundPriceParts.push({ value: formatMoney(recordInfo.RefundAmount), unit: '元' })
            }
            _this.setData({
              items: data,
              recordInfo: recordInfo,
              refundPriceParts,
              refundUpdateTime: formatRefundTime(recordInfo.UpdateTime),
              exchangeTime: formatRefundTime(recordInfo.ExchangeTime),
            })
          },
          errorCallback: function(res) {
            if (res.Code == 320) {
              let pageUrl = _this.pageUrl
              common.goAuthPage(pageUrl)
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          },
        },
        1
      )
    },

    reApply: function() {
      this.setData({
        isReapplyConfirm: true,
        cancelDialogTop: this.getCancelDialogTop(),
      })
    },
    closeReapplyDialog: function() {
      this.setData({ isReapplyConfirm: false })
    },
    confirmReapply: common.throttle(function() {
      if (!this.data.isReapplyConfirm) return
      this.setData({ isReapplyConfirm: false })
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        ID: this.options.id,
      }
      common.invokeAPI(api.ApiRootUrl_Gift + 'GiftManager/ReapplyRefundOrder', postData, {
        successCallback: function(res) {
          self.giftOrderDetail()
          wx.hideLoading()
        },
        errorCallback: function(res) {
          common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
          wx.hideLoading()
        },
      })
    }),
    getMallData: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Home + 'Mall/Get',
        { ID: getApp().globalData.mallId },
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              self.setData({
                tel: res.d.Telphone,
              })
            }
          },
        }
      )
    },

    /**
     * 取消订单
     */
    cancelOrder: function() {
      let _this = this
      let modal_info = {
        title: '确认取消退款申请吗？',
        cancel: 'confirmfunction',
        confirm: 'cancelfunction',
        confirmText: '取消退款',
        cancelText: '再想想',
      }
      _this.setData({
        isComfirm: true,
        cancelDialogTop: this.getCancelDialogTop(),
        modal: modal_info,
      })
    },

    getCancelDialogTop: function() {
      // Figma 22294:54528: y=188px, dialog height 356px, page width 393px.
      const info = wx.getWindowInfo ? wx.getWindowInfo() : wx.getSystemInfoSync()
      const scale = info.windowWidth / 393
      return Math.min(188 * scale, Math.max(20 * scale, (info.windowHeight - 356 * scale) / 2))
    },
    blockCancelTouch: function() {},

    cancelfunction: common.throttle(function() {
      const self = this
      this.setData({
        isComfirm: false,
      })
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        id: this.options.id,
      }
      common.invokeAPI(
        api.ApiRootUrl_Gift + 'GiftManager/CancelRefund',
        postData,
        {
          successCallback: function(res) {
            giftPageRefresh.markChanged()
            common.showToast('退款已取消！', 'success')
            wx.hideLoading()
            const orderId = self.options.oid
            if (orderId && orderId !== 'undefined' && orderId !== 'null') {
              const url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/recorddetail?rid=' + encodeURIComponent(orderId)
              common.goRoutePage(url, 'redirectTo')
            } else {
              // 兼容缺少原订单 ID 的旧链接，不将退款单 ID 当作订单 ID。
              wx.navigateBack({ delta: 1 })
            }
          },
          errorCallback: function(res) {
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
            wx.hideLoading()
          },
        },
        1
      )
    }),
    confirmfunction: common.throttle(function() {
      this.setData({
        isComfirm: false,
      })
    }),
    gotoCouponList: function() {
      var url = getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId + '/MyCoupon/index'
      common.goRoutePage(url)
    },
    gotoDetail: function() {
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/detail?gid=' + this.data.recordInfo.GiftID
      common.goRoutePage(url)
    },
    refundDetail: function() {
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/apply?gid=' + this.data.recordInfo.ID
      common.goRoutePage(url)
    },
    contact: function() {
      this.setData({
        isShowPhoneModal: true,
      })
    },
    // 关闭电话弹窗
    closePhoneModal: function() {
      this.setData({
        isShowPhoneModal: false,
      })
    },
  })
)
