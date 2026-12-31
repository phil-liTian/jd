const giftPageRefresh = require('../utils/pageRefresh')
const { formatMoney, formatNonZeroMoney } = require('../../../extra/extraUtils/money')
const { formatExchangePeriod } = require('../utils/exchangePeriod')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

function getOrderRemainingText(gift) {
  if (!gift.IsShowCountdown) return ''
  const parseTime = value => new Date(String(value || '').replace(/-/g, '/')).getTime()
  const now = parseTime(gift.CurrentTime)
  const start = parseTime(gift.ExchangeStartTime)
  const end = parseTime(gift.ExchangeEndTime)
  const until = now < start ? start : end
  const minutes = Math.ceil((until - now) / 60000)
  if (!Number.isFinite(minutes) || minutes <= 0) return ''
  const days = Math.floor(minutes / 1440)
  const hours = Math.floor(minutes / 60)
  const duration = days > 0 ? `${days}天` : hours > 0 ? `${hours}小时` : `${minutes}分钟`
  return `${now < start ? '距离开始时间' : '距离结束时间'} ${duration}`
}


function formatOrderExchangeTime(value) {
  const match = String(value || '').match(/^(\d{4})-(\d{1,2})-(\d{1,2})[ T](\d{1,2}):(\d{2})/)
  if (!match) return value || ''
  const hour = Number(match[4])
  return `${match[1]}年${Number(match[2])}月${Number(match[3])}日${hour < 12 ? '上午' : '下午'}${hour % 12 || 12}:${match[5]}`
}

// Figma 21823:48679: map the existing status result to presentation only.
function getOrderStatusPresentation(statusName) {
  let orderStatusClass = ''
  if (statusName.indexOf('兑换成功') === 0) orderStatusClass = 'is-success'
  else if (/^(兑换失败|退款审核驳回)/.test(statusName)) orderStatusClass = 'is-failure'
  else if (/^(待支付|退款中|退款审核中)/.test(statusName)) orderStatusClass = 'is-pending'
  else if (statusName.indexOf('已退款') === 0) orderStatusClass = 'is-refunded'
  return {
    orderStatusClass,
    orderStatusLabel: statusName.replace(/\(/g, '（').replace(/\)/g, '）'),
  }
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      rid: '',
      ispopshow: false,
      items: [],
      recordInfo: {},
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      giftWebDomain: getApp().globalData.domain + 'a/gift/', //web域名
      vCodeUrl: getApp().globalData.domain + 'a/home/',
      isSiconIime: false, //倒计时是否显示
      time: null, //倒计时时间
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '', //定时器
      mutipay: false, //
      mallId: getApp().globalData.mallId,
      domain: getApp().globalData.domain,
      isComfirm: false,
      customQuanData: {}, //券组件数据
      refundOrderInfo: {},
      isFadeIn: false,
      orderRemainingText: '',
      orderExchangePeriod: '',
      orderUnitBonus: '',
      orderUnitMoney: '',
      orderStatusClass: '',
      orderStatusLabel: '',
      orderExchangeTime: '',
      exchangeFailureVisible: false,
      exchangeFailureOrderId: '',
    },
    // //弹框
    // showpop:function(e){
    //   let VCode = e.currentTarget.dataset.code,
    //     logourl = e.currentTarget.dataset.logourl,
    //     name = e.currentTarget.dataset.name

    //   // this.setData({
    //   //   customQuanData: {
    //   //     quanCode: {
    //   //       isDefaultPics: true,
    //   //       LogoList: [logourl],
    //   //       Name: name,
    //   //       Subtitle: '',
    //   //       ShowType: 1,
    //   //       GetInfoGroupCouponList: [{
    //   //         VCode: VCode,
    //   //         IsPwdForVerify: false,
    //   //         UseState: 3,
    //   //         State: 3,
    //   //       }]
    //   //     }
    //   //   }
    //   // })
    // },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        mallId: options.mallId,
        jifen: getApp().globalData.jifen,
        rid: options.rid,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
      const refresh = giftPageRefresh.shouldRefresh(this)
      const order = this.data.recordInfo
      const expired = giftPageRefresh.resumeCountdown(this, order ? [order] : [])
      if (refresh || expired) this.giftOrderDetail()
      else if (order && order.Status == 2 && order.PayStatus == 1) {
        this.countdown()
        this.timeInterval()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this._giftHiddenAt = Date.now()
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this._giftPresentationRequest = (this._giftPresentationRequest || 0) + 1
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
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
        mid: getApp().globalData.mallId,
        id: _this.options.rid,
        m: common.getUid(),
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GiftOrderDetail',
        postData,
        {
          successCallback: function(res) {
            var recordInfo = res.d
            recordInfo.Photo = common.formatImgUrl(recordInfo.Photo, 750, 375, 4, 80, 'jpg')
            if (recordInfo.Thumbnail) {
              recordInfo.Thumbnail = common.formatImgUrl(recordInfo.Thumbnail, 750, 375, 4, 80, 'jpg')
            }
            recordInfo.RealFeeOrg = recordInfo.RealFee
            recordInfo.PayMoneyOrg = recordInfo.PayMoney
            recordInfo.RealFee = common.numSeparateFormat(recordInfo.RealFee)
            recordInfo.PayMoney = common.numSeparateFormat(formatNonZeroMoney(recordInfo.PayMoney))
            recordInfo.AllMoney = common.numSeparateFormat(formatNonZeroMoney(recordInfo.AllMoney))
            recordInfo.DiscountMoney = common.numSeparateFormat(formatNonZeroMoney(recordInfo.DiscountMoney))

            _this.handleQuanData(recordInfo)
            _this.handleData(recordInfo) //綁定數據
            _this.maybeShowExchangeFailure(recordInfo)
            _this.updateOrderPresentation(recordInfo)
            // 倒计时
            if (res.d.Status == 2 && res.d.PayStatus == 1 && res.d.CountdownSeconds > 0) {
              _this.timeInterval()
            }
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
    // Only the current exchange flow may show a result dialog, never history browsing.
    maybeShowExchangeFailure(recordInfo) {
      const orderId = String(recordInfo.ID || this.options.rid || '')
      if (!/^\d+$/.test(orderId)) return
      if (String(this.options.exchangeResultOrderId || '') !== orderId) return
      const reason = this.data.items.find(item => item.name === '失败原因')
      const cancelled = recordInfo.Status == -3
      const couponFailed = recordInfo.Status != 1 && recordInfo.Status != 2 && reason && (reason.con === '发券失败' || reason.con === '券发放失败')
      if (!cancelled && !couponFailed) return
      const key = `${orderId}:${cancelled ? 'cancelled' : 'coupon-failed'}`
      this._shownExchangeFailures = this._shownExchangeFailures || Object.create(null)
      if (this._shownExchangeFailures[key]) return
      this._shownExchangeFailures[key] = true
      this.setData({
        exchangeFailureVisible: true,
        exchangeFailureOrderId: orderId,
        isComfirm: false,
        isShow: false,
      })
    },
    closeExchangeFailure() {
      this.setData({ exchangeFailureVisible: false })
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId, 'redirectTo')
    },
    showExchangeFailureDetails() {
      const orderId = this.data.exchangeFailureOrderId
      if (!orderId) return
      this.setData({ exchangeFailureVisible: false })
      // Enter ordinary details without the exchange-flow marker, so it cannot reopen.
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId + '/recorddetail?rid=' + encodeURIComponent(orderId), 'redirectTo')
    },
    // Presentation only: historical unit price comes from this order, not current gift pricing.
    updateOrderPresentation(recordInfo) {
      const count = Math.max(1, Number(recordInfo.RealCount) || 1)
      const perItem = value => common.numSeparateFormat(((Number(value) || 0) / count).toFixed(2).replace(/\.?0+$/, ''))
      this.setData({
        orderUnitBonus: perItem(recordInfo.RealFeeOrg),
        orderUnitMoney: common.numSeparateFormat(formatMoney((Number(recordInfo.PayMoneyOrg) || 0) / count)),
        orderExchangeTime: formatOrderExchangeTime(recordInfo.CreateTime),
        orderRemainingText: '',
        orderExchangePeriod: '',
      })
      const request = this._giftPresentationRequest = (this._giftPresentationRequest || 0) + 1
      if (!recordInfo.GiftID) return
      // 兑换期读取礼品详情接口的起止日期；订单付款倒计时继续使用原处理。
      common.invokeAPI(this.data.giftAPIDomain + 'giftmanager/GetGiftInfoDetail', {
        mid: getApp().globalData.mallId,
        gid: recordInfo.GiftID,
        m: common.getUid(),
      }, {
        successCallback: res => {
          if (request !== this._giftPresentationRequest) return
          this.setData({
            orderRemainingText: res.d ? getOrderRemainingText(res.d) : '',
            orderExchangePeriod: formatExchangePeriod(res.d),
          })
        },
        errorCallback: () => {},
      })
    },
    //处理券组件数据
    handleQuanData(data, order_status) {
      var GoodsInfos = data.GoodsInfos
      var order_status = data.Status
      if (order_status == 1) {
        if (data.CouponList && data.CouponList.length > 0) {
          this.setData({
            customQuanData: {
              BusinessIDList: data.BusinessIDList,
              showCustomCode: true,
              pageRef: this,
              pageUrl: this.pageUrl,
              maxDisplay: 2,
              // quanList
            },
          })
        }
      } else {
        if (data.GiftCoupons && data.GiftCoupons.length > 0) {
          let quanList = data.GiftCoupons.map(item => {
            return {
              ID: item.CardVoucherRealID,
              showCustomText: true,
              quanText: `X${item.Count || 1}`,
            }
          })
          this.setData({
            customQuanData: {
              maxDisplay: 2, //最大展示条数
              quanList,
            },
          })
        }
      }
    },
    /**
     * 取消订单
     */
    cancelOrder: function() {
      let _this = this
      let modal_info = {
        title: '确定要取消订单吗？',
        content: '订单取消后系统会返回扣除的' + getApp().globalData.jifen + '！',
        cancel: 'confirmfunction',
        confirm: 'cancelfunction',
        confirmText: '确定',
        cancelText: '取消',
      }
      _this.setData({
        isComfirm: true,
        modal: modal_info,
      })
    },
    /**
     * 处理数据
     */
    handleData: function(recordInfo) {
      let allMoney = ''
      if (recordInfo.GiftPayType == 0 || recordInfo.RealFeeOrg > 0) {
        allMoney = recordInfo.RealFee + getApp().globalData.jifen
      }
      if (recordInfo.GiftPayType == 1) {
        allMoney += recordInfo.RealFeeOrg > 0 ? ' + ' : ''
        allMoney += recordInfo.AllMoney + '元'
      }
      let statusName = ''
      switch (recordInfo.Status) {
        case 1:
          if (recordInfo.IsHasRefund) {
            let refundOrderInfo = recordInfo.RefundOrderInfo
            let refundCount = 0 //申请退款数量
            let isHasRefunded = false //是否有已退款
            let isAllRefunded = true //是否全部已退款
            refundOrderInfo.forEach(ele => {
              refundCount += ele.Count
              isHasRefunded = ele.Status == 60 ? true : isHasRefunded
              isAllRefunded = ele.Status != 60 ? false : isAllRefunded
            })
            if (refundCount < recordInfo.RealCount || refundOrderInfo.length > 1) {
              statusName = '兑换成功'
              recordInfo.refundBtStr = '退款详情'
              if (isHasRefunded) {
                statusName += '(有退款)'
              }
              if (refundCount == recordInfo.RealCount && isAllRefunded) {
                statusName = '已退款'
              }
            }
            if (refundCount == recordInfo.RealCount && refundOrderInfo.length == 1) {
              switch (recordInfo.RefundStatus) {
                case 10:
                  statusName = '退款审核中'
                  recordInfo.refundBtStr = '退款详情'
                  break
                case 20:
                  statusName = '兑换成功'
                  if (recordInfo.IsAnyTimeRefund && recordInfo.ExpressType == 1) {
                    recordInfo.refundBtStr = '申请退款'
                  }
                  if (recordInfo.RefundCount > 0) {
                    statusName += '(部分券发放失败)'
                  }
                  break
                case 30:
                  statusName = '退款审核驳回'
                  recordInfo.refundBtStr = '退款详情'
                  break
                case 50:
                case 70:
                  statusName = '退款中'
                  recordInfo.refundBtStr = '退款详情'
                  break
                case 60:
                  statusName = '已退款'
                  recordInfo.refundBtStr = '退款详情'
                  break
              }
            }
          } else {
            statusName = '兑换成功'
            if (recordInfo.IsAnyTimeRefund && recordInfo.ExpressType == 1) {
              recordInfo.refundBtStr = '申请退款'
            }
            if (recordInfo.RefundCount > 0) {
              statusName += '(部分券发放失败)'
            }
          }

          break
        case 2:
          if (recordInfo.GiftPayType == 0) {
            statusName = '兑换中'
          } else {
            statusName = '待支付'
          }
          break
        case -3:
          statusName = '兑换失败'
          break
        default:
          statusName = '兑换失败'
          break
      }
      let data = [
        {
          name: '兑换编号',
          con: recordInfo.OrderNo,
        },
        {
          name: '兑换时间',
          con: recordInfo.CreateTime,
        },
        {
          name: '兑换数量',
          con: recordInfo.RealCount,
        },
        {
          name: '总价',
          con: allMoney,
        },
      ]
      if (recordInfo.DiscountMoney > 0) {
        let discountMoney = recordInfo.DiscountMoney + '元'
        let payMoney = recordInfo.RealFeeOrg > 0 ? recordInfo.RealFee + getApp().globalData.jifen + ' + ' : ''
        payMoney += recordInfo.PayMoney + '元'
        data.push(
          {
            name: '抵扣金额',
            con: discountMoney,
          },
          {
            name: '支付金额',
            con: payMoney,
          }
        )
      }
      data.push({
        name: '状态',
        con: statusName,
      })
      if (recordInfo.Status != 1 && recordInfo.Status != 2) {
        let reduceFeeStatusName = ''
        if (recordInfo.Status == -3) {
          reduceFeeStatusName = '用户取消'
        } else if (recordInfo.ReduceFeeStatus == 4) {
          reduceFeeStatusName = getApp().globalData.jifen + '扣除失败'
        } else if (recordInfo.ReduceFeeStatus == 2) {
          reduceFeeStatusName = getApp().globalData.jifen + '扣除超时'
        } else if (recordInfo.ReduceFeeStatus == 3) {
          reduceFeeStatusName = getApp().globalData.jifen + '已退还'
        } else if (recordInfo.PayStatus == -2) {
          reduceFeeStatusName = '支付超时'
        } else if (recordInfo.ReduceFeeStatus == 1 && recordInfo.SendCouponStatus == 0) {
          reduceFeeStatusName = '发券失败'
        } else if (recordInfo.ReduceFeeStatus == 0 && recordInfo.SendCouponStatus == 0) {
          reduceFeeStatusName = getApp().globalData.jifen + '扣除失败'
        } else {
          reduceFeeStatusName = '用户取消'
        }
        if (recordInfo.RefundCount > 0) {
          if (recordInfo.RefundCount == recordInfo.RealCount) {
            reduceFeeStatusName = '券发放失败'
          }
        }
        data.push({
          name: '失败原因',
          con: reduceFeeStatusName,
        })
      }
      if (recordInfo.RefundCount > 0) {
        data.push({
          name: '已退款数量',
          con: recordInfo.RefundCount,
        })
      }
      if (recordInfo.RefundBonus > 0 || recordInfo.RefundAmount > 0) {
        let text = recordInfo.RefundBonus > 0 ? recordInfo.RefundBonus + getApp().globalData.jifen : ''
        if (recordInfo.RefundAmount > 0) {
          if (common.isNullOrEmpty(text)) {
            text += formatMoney(recordInfo.RefundAmount) + '元'
          } else {
            text += ' + ' + formatMoney(recordInfo.RefundAmount) + '元'
          }
        }
        data.push({
          name: '已退款金额',
          con: text,
        })
      }
      data.push({
        name: '兑换方式',
        con: recordInfo.ExchangeMethod ? recordInfo.ExchangeMethod : recordInfo.ExpressType == 1 ? '快递' : '到店兑换',
      })
      if (recordInfo.IsShowTakePlace) {
        data.push({
          name: '兑换地址',
          con: recordInfo.TakePlace,
        })
      } else if (recordInfo.ExpressType == 1) {
        data.push({
          name: '收货地址',
          con: recordInfo.ShippingName + '\t\t\t\t' + recordInfo.ShippingMobile + '\r\n' + recordInfo.ProvincialAreas + '\r\n' + recordInfo.ShippingAddress,
        })
      }
      let time = null
      if (recordInfo.Status == 2 && recordInfo.PayStatus == 1 && recordInfo.CountdownSeconds > 0) {
        time = {
          minute: Math.floor(recordInfo.CountdownSeconds / 60).toFixed(0),
          second: recordInfo.CountdownSeconds % 60,
        }
      }
      this.setData({
        items: data,
        ...getOrderStatusPresentation(statusName),
        recordInfo: recordInfo,
        time: time,
        mutipay: recordInfo.Status == 1 && recordInfo.GiftPayType == 1 && recordInfo.PayStatus == 2,
      })
    },
    /**
     * 开启定时器
     */
    timeInterval: function() {
      var _this = this
      if (_this.data.intervalStarted) {
        return
      }
      var setTimeInterval = setInterval(function() {
        _this.countdown()
      }, 1000)
      _this.setData({
        setTimeInterval: setTimeInterval,
        intervalStarted: true,
      })
    },
    /**
     * 倒计时
     */
    countdown: function() {
      let _this = this
      let order = this.data.recordInfo
      let time = null
      if (order.Status == 2 && order.PayStatus == 1 && order.CountdownSeconds > 0) {
        order.CountdownSeconds--
        if (order.CountdownSeconds > 0) {
          time = {
            minute: Math.floor(order.CountdownSeconds / 60).toFixed(0),
            second: order.CountdownSeconds % 60,
          }
        } else {
          common.invokeAPI(
            _this.data.giftAPIDomain + 'giftmanager/CancelGiftOrder',
            { mid: getApp().globalData.mallId, id: _this.options.rid, m: common.getUid(), ito: true },
            {
              successCallback: function(res) {
                giftPageRefresh.markChanged()
                common.showToast('您的订单已取消！', 'success')
                _this.setData({
                  intervalStarted: false,
                })
                clearInterval(_this.data.setTimeInterval)
                _this.giftOrderDetail()
              },
              errorCallback: function(res) {
                if (res.Code == 320) {
                  let pageUrl = this.pageUrl
                  common.goAuthPage(pageUrl)
                  return false
                }
                common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
              },
            },
            1
          )
        }
      }
      this.setData({
        time: time,
      })
    },
    //关闭
    closepal: function() {
      this.setData({
        isShow: false,
      })
    },
    payOrder: function() {
      giftPageRefresh.markChanged()
      this.popPay.accquireOrderInfo(this.data.recordInfo.PayOrderId)
      this.setData({
        isShow: true,
      })
    },
    cancelfunction: common.throttle(function() {
      let _this = this
      this.setData({
        isComfirm: false,
      })
      var postData = {
        mid: getApp().globalData.mallId,
        id: _this.options.rid,
        m: common.getUid(),
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/CancelGiftOrder',
        postData,
        {
          successCallback: function(res) {
            giftPageRefresh.markChanged()
            common.showToast('您的订单已取消！', 'success')
            _this.giftOrderDetail()
          },
          errorCallback: function(res) {
            if (res.Code == 320) {
              let pageUrl = this.pageUrl
              common.goAuthPage(pageUrl)
              return false
            }
            common.showToast(typeof res.e == 'undefined' ? '网络异常,请重试' : res.e)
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
    gotoGiftList() {
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/giftlist/index?oid=' + this.options.rid
      common.goRoutePage(url)
    },
    gotoCouponList: function() {
      var url = getApp().globalData.domain + 'a/coupon/' + getApp().globalData.mallId + '/MyCoupon/index'
      common.goRoutePage(url)
    },
    gotoDetail: function() {
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/detail?gid=' + this.data.recordInfo.GiftID
      common.goRoutePage(url)
    },
    refundDetail() {
      if (this.data.recordInfo.refundBtStr == '退款详情') {
        let refundOrderInfo = this.data.recordInfo.RefundOrderInfo
        // refundOrderInfo.forEach(element => {
        //   element.imgSrc = this.data.recordInfo.Thumbnail || this.data.recordInfo.Photo
        //   element.GiftName = this.data.GiftName
        // })
        // this.setData({
        //   refundOrderInfo,
        //   isFadeIn: refundOrderInfo.length > 1,
        // })
        if (refundOrderInfo.length == 1) {
          var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/detail?id=' + refundOrderInfo[0].ID + '&oid=' + encodeURIComponent(this.options.rid)
          common.goRoutePage(url)
          return
        }
        var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/giftlist/index?oid=' + this.options.rid
        common.goRoutePage(url)
      }
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/apply?id=' + this.options.rid
      common.goRoutePage(url)
    },
    gotoRefundDetail(e) {
      let id = e.currentTarget.dataset.rid
      var url = getApp().globalData.domain + 'a/gift/' + getApp().globalData.mallId + '/refund/detail?id=' + id + '&oid=' + encodeURIComponent(this.options.rid)
      common.goRoutePage(url)
    },
    refundDetailClose() {
      this.setData({
        isFadeIn: false,
      })
    },
  })
)
