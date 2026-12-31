const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      showPassPort: false,
      userInfo: { avatar: getApp().globalData.defaultImgUrl, name: '猫酷用户' },
      COrderId: '',
      OrderTradeNo: '',
      detailsdata: {},
      isShowpop: false,
      time: {}, // 倒计时消息
      intervalStarted: false, // 定时器是否开启
      setTimeInterval: '',
      dateNow: 0, // 服务器当前时间
      timeDiff: 0, // 服务器当前时间与手机当前时间差
      title: '',
      content: '',
      showCancel: false,
      alertOrderid: '', // 取消订单确认收货时候用到的orderid
      confirmType: 0, // 弹框类型 1 取消订单 2.确认收货
      postinfortop: '',
      postinfotit: '',
      showTransferData: { isShow: false, shopID: '' }, // 选择配送方式
      isShowInvoice: false,
      invoiceShow: false,
      showSurperTips: false, // 顶部物流提醒说明
      isShowPreview: false, // 是否显示预览弹框
      reviewpics: {}, // 预览图片数据
      reviewtype: '',
      invoiceData: {}, // 发票信息
    },
    invoiceShowClick() {
      let self = this
      self.setData({
        invoiceShow: !self.data.invoiceShow,
      })
    },
    // 发票处理
    closeinvoicepop() {
      this.setData({
        isShowInvoice: false,
      })
    },
    invoiceID() {
      this.closeinvoicepop()
      common.goRoutePage(`${this.domain}a/shopping/${getApp().globalData.mallId}/invoicedetail?orderId=${this.data.detailsdata.OrderID}`)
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
          // 开发票
          common.goRoutePage(
            `${this.domain}a/shopping/${getApp().globalData.mallId}/invoicedetail?orderId=${data.OrderID}&ActType=${this.data.detailsdata.ActType}`,
          )
          break
        case 10:
          // 发票组件详情
          common.goRoutePage(
            `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/detail?orderno=${data.InvoiceOrderNo}&InvoiceMallId=${
              data.InvoiceMallId
            }&ActType=${this.data.detailsdata.ActType}`,
          )
          break
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        COrderId: options.orderid,
        OrderTradeNo: options.ordertradeno,
        postinfortop: (480 / 1624) * getApp().globalData.windowHeight,
        postinfotit: (690 / 1624) * getApp().globalData.windowHeight,
      })
      if (common.isLogin()) {
        this.getUserInfo()
      }
      // this.getdetailData()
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
      if (this.data.detailsdata?.OrderDetailList?.length > 0) {
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        this.setData({
          dateNow: dateNow,
        })
        this.handleInterval()
      }
      this.newAddressData()
    },
    UpdateAddress(newdata) {
      let url = `${api.ApiRootUrl_Shopping}CustomOrder/UpdateReceiveAddress`
      let data = {
        MallId: getApp().globalData.mallId,
        COrderID: this.data.COrderId,
        UserAddressID: newdata.addrId,
      }
      common.invokeAPI(url, data, {
        successCallback: res => {
          if (res.m == 1) {
            common.showToast('修改成功')
          } else {
            common.showToast(res?.e || '修改失败，请重试')
          }
        },
        errorCallback: err => {
          common.showToast(err?.e || '修改失败，请重试')
        },
      })
    },
    // 修改地址回掉
    newAddressData(newdata) {
      if (newdata?.pageType == 3) {
        if (newdata?.addrId) {
          Promise.all([this.UpdateAddress(newdata)]).then(() => {
            this.getdetailData()
          })
        }
      } else if (newdata?.pageType == 1) {
        this.data.invoiceData.AddrId = newdata.addrId
        this.data.invoiceData.Mobile = newdata.Mobile
        this.data.invoiceData.UserName = newdata.UserName
        this.data.invoiceData.Address = newdata.Address
        this.setData({
          invoiceData: this.data.invoiceData,
        })
      } else {
        this.getdetailData(true)
      }
    },
    // 通行证弹框
    passport() {
      this.setData({
        showPassPort: true,
      })
    },
    closepalpass() {
      this.setData({
        showPassPort: false,
      })
    },
    closepal: function() {
      this.setData({
        isShowpop: false,
      })
    },
    // 获取用户信息
    getUserInfo() {
      let url = `${api.ApiRootUrl_User}user/GetUserAndMallCard`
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
    // 获取是否提示疫情提醒
    getAddressTips() {
      let url = `${api.ApiRootUrl_Shopping}/CustomOrder/AddressCheck`
      let data = {
        MallId: getApp().globalData.mallId,
        ShopID: this.data.detailsdata.ShopID,
        OrderID: this.data.detailsdata.OrderID,
      }
      common.invokeAPI(url, data, {
        errorCallback: err => {
          if (err?.m == 4202) {
            this.setData({
              showSurperTips: true,
            })
          }
        },
      })
    },
    // 获取详情页数据
    getdetailData(showLoading) {
      let self = this
      if (showLoading) {
        wx.showLoading({
          title: '加载中',
          mask: true,
        })
      }
      var url = `${api.ApiRootUrl_Shopping}CustomOrder/GetDetail?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(
        url,
        { COrderId: self.data.COrderId, OrderTradeNo: self.data.OrderTradeNo },
        {
          successCallback: res => {
            wx.hideLoading()
            if (res?.d) {
              let result = res.d
              result.oStatusName = result.OrderStatusName
              result?.OrderDetailList?.forEach(item => {
                item.Photo = common.formatImgUrl(item.Photo.replace('//i1.mallcoo.cn/', ''), 750, 750, 1, 100)
                item.showSalePrice = common.numSeparateFormat(parseFloat(item.SalePrice).toFixed(2)).split('.')
                // 品鉴箱标准版ActType==5
                item.subdes =
                  result.ActType === 5 ? `${item.PropertyValueNames}` : `${item.Property1ValueName}｜${item.Property2ValueName}｜${item.WinesLabelName} `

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
                let url = `${self.domain}a/view/shopping/newpreview?fixtype=fixOrderDetail&shopcartid=${item.COrderID},${item.ID},${
                  self.data.OrderTradeNo
                }&ShopID=${result.ShopID}&mallId=${getApp().globalData.mallId}&isauth=${common.isLogin() ? 'login' : 'none'}`
                item.goPreviewURL = url
              })
              result.showProPirce = common.numSeparateFormat(parseFloat(result.PromotionPrice).toFixed(2)).split('.')
              result.showPayPirce = common.numSeparateFormat(parseFloat(result.TotalPrice).toFixed(2)).split('.')
              result.serverType =
                result.DeliverType == 1
                  ? `配送 ${result.TransportFormTypeName} (${result.PostFee > 0 ? result.PostFee : '免费'})`
                  : `储存(${result.ServiceFee > 0 ? result.ServiceFee : '免费'})`
              result.info = `${result.Receiver} ${common.mobileDimmed(result.ReceiverPhone)} `
              result.address = `${result.Province} ${result.City}  ${result.District} `
              result.addressinfo = `${result.Town}${result.ReceiveAddress} `
              result.OrderTime = common.dateFormat(result.OrderTime, 'yyyy-MM-dd HH:mm:ss')
              result.PayTime = common.isNullOrEmpty(result.PayTime) ? '' : common.dateFormat(result.PayTime, 'yyyy-MM-dd HH:mm:ss')
              result.ExpressStatusDes = result.ExpressStatus == 1 ? '服务已完成' : '服务待使用'
              result.DepositStatusDes = result.DepositStatus == 1 ? '服务已完成' : '服务待使用'
              result.urlExpressList = `${self.domain}a/shopping/${getApp().globalData.mallId}/Express/ExpressList?orderId=${result.OrderID}&sourceType=1`
              result.commentURL = `${self.domain}a/shopping/${getApp().globalData.mallId}/Product/CommentAdd?orderId=${result.OrderID}`
              result.underLinePayURL = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/order/transferAcount/index?orderTradeID=${
                result.OrderTradeID
              }`
              result.gotoOrderurl = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/olist?BCOrderID=${result.BCOrderID}`
              result.commentListURL = `${self.domain}a/shopping/${getApp().globalData.mallId}/Product/commentlist?productID=${result.ProductID}`
              result.addressURL = `${self.domain}a/shopping/${
                getApp().globalData.mallId
              }/User/UserAddressList?pageType=3&attrId=''&callbackUrl=${encodeURIComponent(self.pageUrl)}`
              let dateNow = +new Date(result.ServerTime)
              let timeDiff = Date.now() - dateNow
              this.setData({
                detailsdata: result,
                timeDiff: timeDiff,
                dateNow: dateNow,
                ['showTransferData.shopID']: result.ShopID,
              })
              if (result.COrderStatus == 1 && result.CanPay) {
                // 待支付开启倒计时
                self.handleInterval()
              }
              // 受疫情影响的订单是否展示提示
              this.getAddressTips()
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
    // 获取当前地址是否因为疫情无法配送的提示
    // 倒计时处理
    countdown: function() {
      // obj:dom对象 end:过期时间
      let self = this

      if (self.data.detailsdata.COrderStatus == 1) {
        // 付款倒计时
        var end = +new Date(self.data.detailsdata.PayRemainTime)
        let dateNow = self.data.dateNow
        if (dateNow < end) {
          var leftTime = parseInt((end - dateNow) / 1000)
          var s = leftTime % 60 // 秒
          var m = parseInt(leftTime / 60) // 分
          self.setData({
            time: { m: m, s: s },
          })
          dateNow += 1000
          self.setData({
            dateNow: dateNow,
          })
        } else {
          clearInterval(self.data.setTimeInterval)
          self.data.detailsdata.COrderStatus = 12
          self.data.detailsdata.oStatusName = '交易关闭'
        }
      }

      self.setData({
        detailsdata: self.data.detailsdata,
      })
    },
    // 确认收货
    confirmReceive: function(e) {
      var self = this
      var orderTradeId = self.data.detailsdata.ID
      self.setData({
        showCancel: true,
        title: '提示',
        content: '确认已收货？',
        confirmType: 2,
        alertOrderid: orderTradeId,
      })
    },
    closepayToast() {
      this.setData({
        isShow: false,
      })
    },
    // 支付
    goPay: function() {
      this.popPay.accquireOrderInfo(this.data.detailsdata.PayOrderID)
      this.setData({
        isShow: true,
      })
    },
    // 取消订单
    btnCanleOrder: function(e) {
      var self = this
      var orderTradeId = self.data.detailsdata.OrderTradeID
      self.setData({
        showCancel: true,
        title: '提示',
        content: '确认取消订单？',
        confirmType: 1,
        alertOrderid: orderTradeId,
      })
    },
    // 选择配送方式
    handleConfirmTransferType(e) {
      this.setData({
        ['showTransferData.isShow']: false,
      })
      common.goRoutePage(
        `${this.domain}a/shopping/${getApp().globalData.mallId}/order/confirm?COrderID=${this.data.detailsdata.ID}&transfer=${e.detail.transfer}&uniqueID=${
          e.detail.UniqueID
        }`,
      )
    },
    canleTransferType() {
      this.setData({
        ['showTransferData.isShow']: false,
      })
    },
    // 再次购买
    buyagain() {
      let postData = {
        MallID: getApp().globalData.mallId,
        COrderID: this.data.detailsdata.ID,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}//CustomOrder/GetOrderDistributCode`, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d && res?.d.SelfBuy) {
            let type = (res.d.type = 3 ? 'supply' : 'distributer')
            common.goRoutePage(
              `${this.domain}a/shopping/${getApp().globalData.mallId}/order/confirm?COrderID=${this.data.detailsdata.ID}&transfer=transfer` +
                `&distributionCode=${type},${res.d.DistributCode}`,
            )
          } else {
            this.setData({
              ['showTransferData.isShow']: true,
              chooseorderid: this.data.detailsdata.ID,
            })
          }
        },
        errorCallback: res => {
          this.setData({
            ['showTransferData.isShow']: true,
            chooseorderid: this.data.detailsdata.ID,
          })
        },
      })
    },
    // 处理定时器
    handleInterval: function() {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      // todo 开启定时器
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
    // 复制功能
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
    // 取消订单跟确认收货弹框
    hideRefuseConModal: function(e) {
      let self = this
      if (e.type == 'cancelCallBack') {
        self.setData({
          showCancel: false,
        })
        return
      }
      if (self.data.confirmType == 2) {
        // 确认收货
        var orderTradeId = self.data.alertOrderid
        var url = `${api.ApiRootUrl_Shopping}CustomOrder/OrderReceipt?_mid=${getApp().globalData.mallId}&COrderID=${orderTradeId}`
        common.invokeAPI(
          url,
          { COrderID: orderTradeId },
          {
            successCallback: function(res) {
              if (res.m == 1) {
                wx.showToast({
                  title: '确认收货成功',
                  icon: '',
                  image: '',
                  duration: 10,
                  mask: true,
                  success: function(res) {
                    self.getdetailData()
                  },
                  fail: function(res) {},
                  complete: function(res) {},
                })
              } else {
                common.showToast(res.e)
                // dialog(res.e);
              }
            },
          },
        )
      }

      if (self.data.confirmType == 1) {
        // 取消订单
        var orderTradeId = self.data.alertOrderid
        var url = `${api.ApiRootUrl_Shopping}Order/CancelOrder?_mid=${getApp().globalData.mallId}&orderTradeId=${orderTradeId}`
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
      }
    },

    // 预览弹框
    reviewClick(e) {
      const url = e.currentTarget.dataset.url
      const type = e.currentTarget.dataset.type
      this.setData({
        reviewpics: url,
        isShowPreview: true,
        reviewtype: type,
      })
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
