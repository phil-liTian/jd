const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userInfo: { avatar: getApp().globalData.defaultImgUrl, name: '猫酷用户' },
      BCOrderId: '',
      OrderTradeNo: '',
      detailsdata: {},
      isShowpop: false,
      time: {}, //倒计时消息
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      dateNow: 0, //服务器当前时间
      timeDiff: 0, //服务器当前时间与手机当前时间差
      dialog: {
        type: '', //区分退款和取消订单
        title: '提示',
        content: '',
        showCancel: false,
      },
      alertOrderid: '', //取消订单确认收货时候用到的orderid
      postinfortop: '',
      postinfotit: '',
      isShowInvoice: false,
      invoiceShow: false,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        BCOrderId: options.orderid,
        OrderTradeNo: options.ordertradeno,
        postinfortop: (480 / 1624) * getApp().globalData.windowHeight,
        postinfotit: (690 / 1624) * getApp().globalData.windowHeight,
      })
      if (common.isLogin()) {
        this.getUserInfo()
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.modal = this.selectComponent('#showImage')
      if (this.data.detailsdata?.OrderDetailList?.length > 0) {
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        this.setData({
          dateNow: dateNow,
        })
        this.handleInterval()
      }
      this.getdetaildata()
    },
    closepal: function() {
      this.setData({
        isShowpop: false,
      })
      wx.showModal()
    },
    //获取用户信息
    getUserInfo() {
      let url = api.ApiRootUrl_User + 'user/GetUserAndMallCard'
      let data = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(url, data, {
        successCallback: res => {
          if (res?.d) {
            this.setData({
              userInfo: {
                name: res.d.NickName,
                avatar: res.d.Avatar || getApp().globalData.defaultImgUrl,
              },
            })
          }
        },
      })
    },
    //获取详情页数据
    getdetaildata() {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var url = api.ApiRootUrl_Shopping + 'BatchCustom/Order/GetDetail?_mid=' + getApp().globalData.mallId
      common.invokeAPI(
        url,
        { BCOrderId: self.data.BCOrderId, OrderTradeNo: self.data.OrderTradeNo },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res?.d) {
              let result = res.d
              result.oStatusName = result.OrderStatusName
              result?.OrderDetailList?.forEach(item => {
                item.Photo = common.formatImgUrl(item.Photo.replace('//i1.mallcoo.cn/', ''), 750, 750, 1, 100)
                item.showSalePrice = common.numSeparateFormat(parseFloat(item.Price).toFixed(2)).split('.')
                item.subdes = `${item.Property1ValueName}｜${item.Property2ValueName}`
                let refundName = item.CanRefund ? '申请退款' : item.CanSaleAfter ? '申请售后' : ''

                var urlApplyRefund = `${self.domain}a/shopping/${getApp().globalData.mallId}/Order/ApplyRefund?orderId=${item.OrderID}&orderDetailId=${
                  item.OrderDetailID
                }&orderStatus=${result.OrderStatus}`
                if (item.CanSaleAfter) {
                  urlApplyRefund += '&refundType=1'
                }
                if (item.ShowRefundBtn) {
                  urlApplyRefund = `${self.domain}a/shopping/${getApp().globalData.mallId}/Order/ApplyRefundDetail?returnOrderId=${
                    item.ReturnOrderId
                  }&orderId=${result.OrderID}&orderDetailId=${item.OrderDetailID}&shopid=${result.ShopID}`
                  refundName = '退款详情'
                }
                item.refundName = refundName
                item.urlApplyRefund = urlApplyRefund
              })
              result.showProPirce = common.numSeparateFormat(parseFloat(result.SubPromotionPrice).toFixed(2)).split('.')
              result.showPayPirce = common.numSeparateFormat(parseFloat(result.TotalPrice2).toFixed(2)).split('.')
              result.info = `${result.Receiver} ${common.mobileDimmed(result.ReceiverPhone)}`
              result.OrderTime = common.dateFormat(result.OrderTime, 'yyyy-MM-dd HH:mm:ss')
              result.PayTime = common.isNullOrEmpty(result.PayTime) ? '' : common.dateFormat(result.PayTime, 'yyyy-MM-dd HH:mm:ss')
              result.ExpressStatusDes = result.ExpressStatus == 1 ? '服务已完成' : '服务待使用'
              result.DepositStatusDes = result.DepositStatus == 1 ? '服务已完成' : '服务待使用'
              result.gotoOrderurl = self.domain + 'a/custom/' + getApp().globalData.mallId + '/shopping/batchorders/olist?BCOrderID=' + result.ID
              result.underLinePayURL = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/order/transferAcount/index?orderTradeID=${
                result.OrderTradeID
              }&type=batch`
              result.gotoRefundurl = self.domain + 'a/custom/' + getApp().globalData.mallId + '/shopping/batchorders/refundDetail?BCOrderID=' + result.ID
              let dateNow = +new Date(result.ServerTime)
              let timeDiff = Date.now() - dateNow
              this.setData({
                detailsdata: result,
                timeDiff: timeDiff,
                dateNow: dateNow,
                ['showTransferData.shopID']: result.ShopID,
              })
              if (result.BCOrderStatus == 1 && result.OrderCan.CanPay) {
                //待支付开启倒计时
                self.handleInterval()
              }
            } else {
              common.showToast(res?.e || '请求失败,请重试')
            }
          },
          errorCallback: err => {
            wx.hideLoading()
            if (err?.m == -1 || err?.m == -2) {
              common.goHomePage()
              return
            } else {
              common.showToast(err?.e || '请求失败,请重试')
            }
          },
        },
      )
    },

    //取消退款
    cancelReturnOrder: function(e) {
      let id = e.currentTarget.dataset.id
      let dialog = this.data.dialog
      dialog.content = '确定要取消退款申请吗？'
      dialog.type = '2'
      this.setData({
        showCancel: true,
        dialog,
        BCOrderRefundID: id,
      })
    },

    //获取当前地址是否因为疫情无法配送的提示
    //倒计时处理
    countdown: function() {
      //obj:dom对象 end:过期时间
      let self = this

      if (self.data.detailsdata.BCOrderStatus == 1) {
        //付款倒计时
        var end = +new Date(self.data.detailsdata.PayRemainTime)
        let dateNow = self.data.dateNow
        if (dateNow < end) {
          var leftTime = parseInt((end - dateNow) / 1000)
          var s = leftTime % 60 //秒
          var m = parseInt(leftTime / 60) //分
          self.setData({
            time: { m: m, s: s },
          })
          dateNow += 1000
          self.setData({
            dateNow: dateNow,
          })
        } else {
          clearInterval(self.data.setTimeInterval)
          self.data.detailsdata.BCOrderStatus = 12
          self.data.detailsdata.BCOrderStatusName = '交易关闭'
        }
      }

      self.setData({
        detailsdata: self.data.detailsdata,
      })
    },
    closepayToast() {
      this.setData({
        isShow: false,
      })
    },

    //跳转支付
    goPay: function(res) {
      this.popPay.accquireOrderInfo(this.data.detailsdata.PayOrderID)
      this.setData({
        isShow: true,
      })
    },
    closepayToast: function() {
      this.setData({
        isShow: false,
      })
    },

    //取消订单
    btnCanleOrder: function(e) {
      let orderTradeId = this.data.detailsdata.OrderTradeID
      let dialog = this.data.dialog
      dialog.type = '1'
      dialog.content = '确认取消订单？'
      this.setData({
        showCancel: true,
        dialog,
        alertOrderid: orderTradeId,
      })
    },
    //处理定时器
    handleInterval: function() {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    timeInterval: function() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    //复制功能
    copytext: function(e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        showToast: false,
        success: function(res) {
          common.showToast('复制成功')
        },
      })
    },
    
    //联系客服
    btncontact() {
      this.modal.showModal({
        isShowWxQR: true,
      })
    },

    //取消订单
    hideRefuseConModal: function(e) {
      let self = this
      let type = e.currentTarget.dataset.type
      if (e.type == 'cancelCallBack') {
        self.setData({
          showCancel: false,
        })
        return
      }

      if (type == 1) {
        //取消订单
        var orderTradeId = self.data.alertOrderid
        var url = api.ApiRootUrl_Shopping + 'BatchCustom/Order/Cancel?_mid=' + getApp().globalData.mallId + '&orderTradeId=' + orderTradeId
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function(res) {
              if (res.m == 1) {
                wx.showToast({
                  title: '订单取消成功',
                  icon: '',
                  image: '',
                  duration: 10,
                  mask: true,
                  success: function(res) {
                    wx.navigateBack({
                      delta: 1,
                    })
                  },
                  fail: function(res) {},
                  complete: function(res) {},
                })
              } else {
                common.showToast(res.e)
              }
            },
          },
        )
      } else {
        //取消退款
        var url = api.ApiRootUrl_Shopping + 'BatchCustomOrder/CancelOrderRefund'
        var postData = {
          MallID: getApp().globalData.mallId,
          BCOrderRefundID: self.data.detailsdata.BCOrderRefundID,
        }
        common.invokeAPI(url, postData, {
          successCallback: function(res) {
            if (res.m == 1) {
              wx.showToast({
                title: '取消成功',
                duration: 10,
                mask: true,
                success: function(res) {
                  self.setData({
                    showCancel: false,
                  })
                  setTimeout(() => {
                    wx.navigateBack({
                      delta: 1,
                    })
                  }, 1500)
                },
              })
            } else {
              common.showToast(res.e)
            }
          },
        })
      }
    },

    //预览弹框
    reviewClick(e) {
      const url = e.currentTarget.dataset.url
      const type = e.currentTarget.dataset.type
      this.setData({
        reviewpics: url,
        isShowPreview: true,
        reviewtype: type,
      })
    },

    invoiceShowClick() {
      let self = this
      self.setData({
        invoiceShow: !self.data.invoiceShow,
      })
    },

    //发票处理
    closeinvoicepop() {
      this.setData({
        isShowInvoice: false,
      })
    },

    invoiceID() {
      this.closeinvoicepop()
      this.getdetaildata()
    },
    handleinvoiceBtn() {
      let data = this.data.detailsdata
      switch (data.InvoiceStatus) {
        case 0:
          this.setData({
            isShowInvoice: true,
          })
          break
        case 1:
          //开发票
          common.goRoutePage(
            `${this.domain}a/shopping/${getApp().globalData.mallId}/invoicedetail?orderId=${data.OrderTradeID}&ActType=${data.ActType}`,
          )
          break
        case 10:
          //发票组件详情
          common.goRoutePage(
            `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/detail?orderno=${data.InvoiceOrderNo}&InvoiceMallId=${
              data.InvoiceMallId
            }&ActType=${this.data.detailsdata.ActType}`,
          )
          break
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
  }),
)
