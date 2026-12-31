const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const { content } = require('../../../../utils/route/routeConfig.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      speed: ['下单', '付款', '发货', '完成'],
      speedIdx: 4,
      orderId: '',
      orderTradeId: '',
      orderTradeIdFromUrl: '', //传递过来的orderTradeId
      orderList: [],
      showBueryMsg: false,
      time: {}, //倒计时消息
      daytime: {}, //确认收货倒计时
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      dateNow: 0, //服务器当前时间
      timeDiff: 0, //服务器当前时间与手机当前时间差
      title: '',
      content: '',
      showCancel: false,
      alertOrderid: '', //取消订单确认收货时候用到的orderid
      confirmType: 0, // 弹框类型 1 取消订单 2.确认收货
      showCodeToast: false, //提货码弹框
      toastCodeData: {}, //提货码数据
      isShow: false,
      telPhoneList: '', //商户电话 目前只有一个
      isShowPhoneModal: false,
      seckill: {}, //秒杀data
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      pinTuanType: 0, //拼团显示的类型 2 邀请好友拼团 3 拼单成功 0 没有拼团
      //intervalStartedSeckill: false, //秒杀定时器是否开启
      //setTimeIntervalSeckill: "",
      posterdata: {}, //分享生成海报需要的数据
      postershow: false,
      isShowpop: false,
      isShowCoupoonCode: false,
      toastData: {},
      quanCode: {},
      invoiceShow: false,
      codeJson: { codeHide: true }, //享库存核销码
      xiangkucunCodeList: [],
      errorTipsShow: false,
      errorTips: '',
      isShowInvoice: false,
      showTelPopData: {
        isShow: false,
        items: [], //type:'pho',img,url,wx,
      },
      invoiceData: { invoiceConfig: {} },
      showImageData: {
        isShowWxQR: false,
        img: '',
      },
      showDiscountPopObj:{show: false,content:''},
      detailInfoArr: [], //用于展示订单编号下面的条目
    },
    //满减优惠提示框
    handleDiscountPop (e) {
      let item = e.currentTarget.dataset.item
      if ((item.PromotionType == 300 || item.PromotionType === 2010) && item.ShowTips ) {
        this.setData({
          showDiscountPopObj:{
            show:true,
            content:item.PromotionType === 2010 ? '当前会员优惠活动有优惠预算上限，实际优惠金额以活动剩余预算金额为准。' : '当前满减活动有满减优惠预算上限，实际优惠金额以活动剩余预算金额为准。',
          },
        })
      }
    },
    closeDiscountPop () {
      this.setData({
        ['showDiscountPopObj.show']:false,
      })
    },
    handlecancleImageAlert () {
      this.setData({
        ['showImageData.isShowWxQR']: false,
      })
    },
    //处理客服弹框关闭
    handleCanclePhoneAlert (e) {
      let item = e?.detail
      if (item?.type == 'img') {
        // 展示微信客服二维码
        this.setData({
          showImageData: {
            img: item.img,
            isShowWxQR: true,
          },
        })
      }
      this.setData({
        ['showTelPopData.isShow']: false,
      })
    },
    invoiceShowClick () {
      let self = this
      self.setData({
        invoiceShow: !self.data.invoiceShow,
      })
    },
    //发票处理
    closeinvoicepop () {
      this.setData({
        isShowInvoice: false,
      })
    },
    handleinvoiceBtn () {
      let data = this.data.orderList
      switch (data[0].InvoiceStatus) {
      case 0:
        this.setData({
          isShowInvoice: true,
        })
        break
      case 1:
        //开发票
        common.goRoutePage(`${this.domain}a/shopping/${getApp().globalData.mallId}/invoicedetail?orderId=${this.data.orderId}`)
        break
      case 10:
        //发票组件详情
        common.goRoutePage(
          `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/detail?orderno=${data[0].InvoiceOrderNo}&InvoiceMallId=${
            data[0].InvoiceMallId
          }`
        )
        break
      }
    },
    invoiceID () {
      this.closeinvoicepop()
      common.goRoutePage(`${this.domain}a/shopping/${getApp().globalData.mallId}/invoicedetail?orderId=${this.data.orderId}`)
    },
    newAddressData (newdata) {
      //表示地址选择的处理
      if (newdata.pageType == 1) {
        this.data.invoiceData.AddrId = newdata.addrId
        this.data.invoiceData.Mobile = newdata.Mobile
        this.data.invoiceData.UserName = newdata.UserName
        this.data.invoiceData.Address = newdata.Address
        this.setData({
          invoiceData: this.data.invoiceData,
        })
      }
    },
    goshopURL: function (e) {
      let shopId = e.currentTarget.dataset.shopid
      let ordertype = e.currentTarget.dataset.ordertype
      let url = `${this.domain}a/shopping/${getApp().globalData.mallId}/product/list?cateID=""&shopID=${shopId}`
      if (ordertype == 3) {
        //外卖订单
        url = `${this.domain}a/custom/${getApp().globalData.mallId}/foodorder/index?id=${shopId}`
      }
      common.goRoutePage(url)
    },
    //联系电话
    openPhoneModal: function () {
      let itms = this.data.showTelPopData.items
      if (itms?.length > 0) {
        if (itms?.length === 1) {
          itms.forEach(item => {
            if (item.type === 'url') {
              common.goRoutePage(item.url)
            } else if (item.type === 'pho') {
              if (item.tit === '') return
              wx.makePhoneCall({
                phoneNumber: item.tit,
              })
            } else if (item?.type == 'img') {
              // 展示微信客服二维码
              this.setData({
                showImageData: {
                  img: item.img,
                  isShowWxQR: true,
                },
              })
            }
          })
        } else {
          this.setData({
            ['showTelPopData.isShow']: true,
          })
        }
      } else {
        this.setData({
          isShowPhoneModal: true,
        })
      }
    },
    closePhoneModal: function () {
      this.setData({
        isShowPhoneModal: false,
      })
    },

    // 申请售后以及申请退款需要判断超过15天的订单
    gotoPageApply: function (e) {
      let self = this
      var shopItemData = e.currentTarget.dataset.itemdata
      wx.showLoading({
        title: '',
      })
      if (shopItemData.IsAllowReturn && shopItemData.OrderStatus == 8) {
        var url = `${api.ApiRootUrl_Shopping}Order/CheckOrderForReturn?_mid=${getApp().globalData.mallId}` // + '&orderId=' + self.data.orderId + "&orderDetailId=" + shopItemData.ID;
        var postData = {
          orderId: shopItemData.OrderID,
          orderDetailId: shopItemData.ID,
        }
        common.invokeAPI(url, postData, {
          successCallback: function (res) {
            wx.hideLoading()
            if (!res.d.IsAllowReturn) {
              common.showToast(res.d.Msg)
              return
            }
            common.goRoutePage(shopItemData.urlApplyRefund)
          },
          errorCallback (res) {
            wx.hideLoading()
            common.goRoutePage(shopItemData.urlApplyRefund)
          },
        })
      } else {
        common.goRoutePage(shopItemData.urlApplyRefund)
      }
    },

    getdata: function () {
      let self = this
      wx: wx.showLoading({
        title: '加载中',
        mask: true,
        success: function (res) {},
        fail: function (res) {},
        complete: function (res) {},
      })
      var url =
        `${api.ApiRootUrl_Shopping 
        }Order/GetDetail?_mid=${ 
          getApp().globalData.mallId 
        }&orderId=${ 
          self.data.orderId 
        }&orderTradeId=${ 
          self.data.orderTradeIdFromUrl 
        }&orderTradeNo=${ 
          self.data.orderTradeNo}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            wx.hideLoading()
            if (res.m == 1 && res.d != null) {
              let isHaveSeckill = false
              let amount = 0
              //获取商户电话配置
              self.getShop(res.d[0].ShopID)
              var data = res.d
              var detailBtmPrice = 0
              var detailBtmPoint = 0
              var detailBtmNum = 0
              var detailBtmPostFee = 0
              var totalDiscountPoints = 0
              var totalDiscountPrice = 0

              var detailBtmPostFeeToBonus = 0
              //金珼券优惠总额：累加每个商品明细的 GoldConchDeductAmount
              var totalGoldConchDeductAmount = 0
              data[0].CreateTime = common.dateFormat(new Date(data[0].CreateTime), 'yyyy-MM-dd HH:mm:ss')
              data[0].ReceiverPhone = common.isNullOrEmpty(data[0].ReceiverPhone) ? '' : common.mobileDimmed(data[0].ReceiverPhone)
              if (!common.isNullOrEmpty(data[0].SBDTimeStart) && !common.isNullOrEmpty(data[0].SBDTimeEnd)) {
                data[0].ishowtime = true
                data[0].sendtiem =
                  `${common.dateFormat(new Date(data[0].SBDTimeStart), 'yyyy-MM-dd HH:mm')}-${common.dateFormat(new Date(data[0].SBDTimeEnd), 'HH:mm')}`
              }
              //是拼单并且支付成功
              if (data[0].OrderType == 2 && data[0].OrderStatus == 2) {
                if (!!data[0].GroupOrderDetail) {
                  let typeNum = data[0].GroupOrderDetail.GroupOrderStatus
                  if (typeNum == 2 || typeNum == 3) {
                    self.setData({
                      pinTuanType: typeNum,
                    })
                    data[0].GroupOrderDetail.EndTimeorg = common.dateFormat(data[0].GroupOrderDetail.EndTime, 'yyyy-MM-dd HH-mm-ss')
                    if (common.isNullOrEmpty(data[0].GroupOrderDetail.LeaderAvatar)) {
                      data[0].GroupOrderDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                    } else {
                      if (data[0].GroupOrderDetail.LeaderAvatar.indexOf('http') == -1) {
                        data[0].GroupOrderDetail.LeaderAvatar = common.formatImgUrl(data[0].GroupOrderDetail.LeaderAvatar, 48, 48, 1, 80, 'jpg')
                      }
                    }
                    if (!!data[0].GroupOrderDetail.JoinList && data[0].GroupOrderDetail.JoinList.length > 0) {
                      for (var n in data[0].GroupOrderDetail.JoinList) {
                        if (common.isNullOrEmpty(data[0].GroupOrderDetail.JoinList[n].Avator)) {
                          data[0].GroupOrderDetail.JoinList[n].Avator = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                        } else {
                          if (data[0].GroupOrderDetail.JoinList[n].Avator.indexOf('http') == -1) {
                            data[0].GroupOrderDetail.JoinList[n].Avator = common.formatImgUrl(data[0].GroupOrderDetail.JoinList[n].Avator, 48, 48, 1, 80, 'jpg')
                          }
                        }
                      }
                    }
                  } else {
                    self.setData({
                      pinTuanType: typeNum,
                    })
                  }
                }
              }

              data[0].changeAddressUrl =
                `${self.domain 
                }a/shopping/${ 
                  getApp().globalData.mallId 
                }/User/UserAddressList` +
                '?type=1&attrId=' +
                `&callbackUrl=${ 
                  encodeURIComponent(self.pageUrl)}` //目前没有addid
              var showBueryMsg = false
              data[0].couponListUrl = `${self.domain}a/coupon/${getApp().globalData.mallId}`
              var allPromotionData = []
              var couponList = []
              var couponlength = 0
              var parkingFee = { show: false, value: 0 }
              for (var i in data) {
                var detail = data[i]
                for (var n in detail.PromotionList) {
                  var promotionItem = detail.PromotionList[n]
                  if (promotionItem.PromotionType != 901) {
                    amount += detail.PromotionList[n].PromotionPrice
                    totalDiscountPoints += detail.PromotionList[n].PromotionPoints
                  } else {
                    totalDiscountPoints -= detail.PromotionList[n].PromotionPoints
                  }
                  promotionItem.PromotionPriceShow = parseFloat(promotionItem.PromotionPrice).toFixed(2)
                  promotionItem.PromotionPointsShow = parseInt(promotionItem.PromotionPoints)
                  if (allPromotionData.length < 1) {
                    promotionItem.PromotionPriceShow = parseFloat(promotionItem.PromotionPrice).toFixed(2)
                    allPromotionData.push(promotionItem)
                  } else {
                    var hascontain = false
                    for (var m = 0; m < allPromotionData.length; m++) {
                      var allItem = allPromotionData[m]
                      if (promotionItem.PromotionType == allItem.PromotionType) {
                        if (allItem.PromotionType != 901) {
                          allItem.PromotionPrice += promotionItem.PromotionPrice
                          allItem.PromotionPoints += promotionItem.PromotionPoints
                        } else {
                          allItem.PromotionPoints -= promotionItem.PromotionPoints
                        }
                        allItem.PromotionPointsShow = parseInt(allItem.PromotionPoints)
                        allItem.PromotionPriceShow = parseFloat(allItem.PromotionPrice).toFixed(2)
                        hascontain = true
                      }
                      if (m == allPromotionData.length - 1 && !hascontain) {
                        hascontain = false
                      }
                    }
                    if (!hascontain) {
                      allPromotionData.push(promotionItem)
                    }
                  }
                }
                if (detail.DeliverType == 2) {
                  showBueryMsg = true
                }
                detailBtmPrice += detail.TotalPrice
                detailBtmPoint += detail.TotalPoints
                detailBtmNum += detail.ProductSum
                detailBtmPostFee += detail.PostFee
                // totalDiscountPoints += detail.TotalDiscountPoints;
                // totalDiscountPrice += detail.TotalDiscountPrice;

                detailBtmPostFeeToBonus += detail.PostFeeToBonus

                if (detail.OrderDetailSModelList) {
                  for (var j = 0; j < detail.OrderDetailSModelList.length; j++) {
                    if (detail.OrderDetailSModelList[j].IsInSeckill) {
                      isHaveSeckill = true
                      //seckillDiscount += detail.OrderDetailSModelList[j].DiscountPrice;
                    }
                    //累加金珼券抵扣金额
                    if (detail.GoldConchDeductAmount > 0) {
                      totalGoldConchDeductAmount += detail.GoldConchDeductAmount 
                    }
                    if (detail.OrderDetailSModelList[j].PickUp != null) {
                      var pickupstatusName = ''
                      switch (detail.OrderDetailSModelList[j].PickUp.PickUpStatus) {
                      case 1:
                        break
                      case 2:
                      case 3:
                      case 5:
                      case 6:
                        pickupstatusName = '提货超时'
                        break
                      case 4:
                        pickupstatusName = '已提货'
                        break
                      case 8:
                      case 9:
                      case 10:
                        pickupstatusName = '部分提货'
                        break
                      }
                      detail.OrderDetailSModelList[j].PickUp.pickupstatusName = pickupstatusName
                    }
                    detail.OrderDetailSModelList[j].PropertyValueNamesNew =
                      detail.OrderDetailSModelList[j].PropertyValueNames.indexOf(',') > -1
                        ? detail.OrderDetailSModelList[j].PropertyValueNames.replace(',', ' ; ')
                        : detail.OrderDetailSModelList[j].PropertyValueNames
                    if (detail.IsCouponOrder && !detail.IsAllRefund) {
                      couponlength += detail.OrderDetailSModelList[j].BusinessIDList.length
                      couponList.push({
                        title: detail.OrderDetailSModelList[j].PropertyValueNames,
                        coupon: {
                          BusinessIDList: detail.OrderDetailSModelList[j].BusinessIDList,
                          showCustomCode: true,
                          pageRef: self,
                          pageUrl: self.pageUrl,
                          maxDisplay: '',
                          isOnlyQuanToast: true,
                          // quanList
                        },
                      })
                    }
                    var urlold = 'i1.mallcoo.cn/'
                    var url = detail.OrderDetailSModelList[j].ProductPhoto
                    url = common.isNullOrEmpty(url) ? '' : url
                    if (url.indexOf(urlold) != -1) {
                      url = url.substring(url.indexOf(urlold) + urlold.length)
                    }
                    var detailUrl = `${self.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${detail.OrderDetailSModelList[j].ProductID}`
                    if (data[0].OrderType == 3) {
                      //外卖订单需要跳转到外卖平台
                      detailUrl = `${self.domain}a/custom/${getApp().globalData.mallId}/foodorder/index?id=${detail.OrderDetailSModelList[j].ShopID}`
                    }
                    detail.OrderDetailSModelList[j].godetailUrl = detailUrl
                    //设置分享海报数据
                    if (self.data.pinTuanType == 2) {
                      let miniurl = `/${getApp().globalData.mallId}/shpg/det?id=${detail.GroupOrderDetail.ProductID}&gorderID=${
                        detail.GroupOrderDetail.ID
                      }&PropertyValueIds=${detail.GroupOrderDetail.PropertyValueIds}`
                      self.setData({
                        posterdata: {
                          Bonus: detail.InvitePoint,
                          SkuPrice: detail.InvitePrice,
                          MarketPrice: detail.InviteMarketPrice,
                          Name: detail.OrderDetailSModelList[j].ProductName, //商品名称
                          goodsImg: common.formatImgUrl(url, 750, 750, 4, 80, 'jpg'), //商品图片
                          miniQrcode:
                            `${api.ApiRootUrl_LiteApp 
                            }WxMiniAppCode/GetWxaShortCodeV2?appId=${ 
                              getApp().globalData.appId 
                            }&path=${ 
                              encodeURIComponent(miniurl) 
                            }&mallId=${ 
                              getApp().globalData.mallId}`,
                          bImg: 'https://i1.mallcoo.cn/sp_mall/6fnc1aad-454f-40ff-8462-5a962b4a222e.png', //爆款图标
                          shopID: detail.OrderDetailSModelList[j].ShopID, //商户id
                        },
                      })
                    }

                    var src = common.formatImgUrl(url, 71 * 2, 65 * 2, 1, 100)
                    detail.OrderDetailSModelList[j].ProductPhoto = src
                    detail.OrderDetailSModelList[j].sharePhoto = common.formatImgUrl(url, 500, 400, 1, 80, 'jpg')
                    detail.OrderDetailSModelList[j].SalePrice = parseFloat(detail.OrderDetailSModelList[j].SalePrice).toFixed(2)
                    detail.OrderDetailSModelList[j].Points = parseFloat(detail.OrderDetailSModelList[j].Points)
                    var refundBtnDesc = ''
                    var urlApplyRefund = ''
                    var btnClass = ''
                    if (
                      detail.OrderDetailSModelList[j].IsAllowReturn &&
                      detail.OrderDetailSModelList[j].ReturnOrderStatus != 2 &&
                      detail.OrderDetailSModelList[j].ReturnOrderStatus != 5
                    ) {
                      urlApplyRefund =
                        `${self.domain 
                        }a/shopping/${ 
                          getApp().globalData.mallId 
                        }/Order/ApplyRefund?orderId=${ 
                          detail.ID 
                        }&orderDetailId=${ 
                          detail.OrderDetailSModelList[j].ID 
                        }&orderStatus=${ 
                          detail.OrderStatus}`
                      refundBtnDesc = common.isNullOrEmpty(detail.OrderDetailSModelList[j].ReturnOrderStatusName)
                        ? ''
                        : detail.OrderDetailSModelList[j].ReturnOrderStatusName
                      if (detail.OrderStatus == 2) {
                        refundBtnDesc = '申请退款'
                      } else if (detail.OrderStatus == 8) {
                        refundBtnDesc = '申请售后'
                        urlApplyRefund += '&refundType=1'
                      } else {
                        btnClass = 'redbtn'
                      }
                      if (detail.OrderStatus == 3 && detail.TransportFormType == 0) {
                        refundBtnDesc = '申请退款'
                      }
                    } else if (detail.OrderDetailSModelList[j].ReturnOrderStatus == 2) {
                      urlApplyRefund =
                        `${self.domain 
                        }a/shopping/${ 
                          getApp().globalData.mallId 
                        }/Order/ApplyRefundDetail?returnOrderId=${ 
                          detail.OrderDetailSModelList[j].ReturnOrderID 
                        }&orderId=${ 
                          detail.ID 
                        }&orderDetailId=${ 
                          detail.OrderDetailSModelList[j].ID 
                        }&shopid=${ 
                          res.d[0].ShopID}`
                      refundBtnDesc = '退款审核失败'
                    } else if (detail.OrderDetailSModelList[j].IsReturned) {
                      urlApplyRefund =
                        `${self.domain 
                        }a/shopping/${ 
                          getApp().globalData.mallId 
                        }/Order/ApplyRefundDetail?returnOrderId=${ 
                          detail.OrderDetailSModelList[j].ReturnOrderID 
                        }&orderId=${ 
                          detail.ID 
                        }&orderDetailId=${ 
                          detail.OrderDetailSModelList[j].ID 
                        }&shopid=${ 
                          res.d[0].ShopID}`
                      refundBtnDesc = detail.OrderDetailSModelList[j].ReturnOrderStatusName
                      btnClass = 'redbtn'
                    } else {
                    }
                    // // 临时
                    // urlApplyRefund = self.domain + "a/shopping/" + getApp().globalData.mallId + "/Order/ApplyRefundDetail?returnOrderId=621" + "&orderId=1000380" + "&orderDetailId=138005"  ;
                    detail.OrderDetailSModelList[j].urlApplyRefund = urlApplyRefund
                    detail.OrderDetailSModelList[j].refundBtnDesc = refundBtnDesc //refundBtnDesc;
                    detail.OrderDetailSModelList[j].btnClass = btnClass //refundBtnDesc;
                    detail.OrderDetailSModelList[j].OrderStatus = detail.OrderStatus
                  }
                }
                var postinforshow = ''
                if (detail.DeliverType == 1) {
                  postinforshow = detail.DeliverTypeName
                } else {
                  postinforshow = detail.TransportFormTypeName
                }
                if (detail.PostFee > 0) {
                  postinforshow += `(${common.numFormat(detail.PostFee, 2)}元)`
                } else {
                  postinforshow += '(免费)'
                }
                detail.postinforshow = postinforshow
                parkingFee.show = parkingFee.show || detail.ShowParkingFee
                if (detail.ShowParkingFee) {
                  parkingFee.value += detail.ParkingFee
                }
                detail.infoArr = self.handleInfo(detail)
              }
              data[0].couponList = couponList
              data[0].couponlength = couponlength
              data[0].PromotionList = allPromotionData
              data[0].parkingFee = parkingFee
              var detailBtmPostFeeshow
              if (detailBtmPostFee > 0) {
                detailBtmPostFeeshow = `${common.numFormat(detailBtmPostFee, 2)}元`
              } else {
                detailBtmPostFeeshow = '免费'
              }
              data[0].detailBtmPrice = parseFloat(detailBtmPrice).toFixed(2)
              data[0].detailBtmPoint = parseFloat(detailBtmPoint)
              //优惠
              data[0].totalDiscountPrice = parseFloat(totalDiscountPrice).toFixed(2)
              data[0].totalDiscountPoints = parseFloat(totalDiscountPoints)
              //金珼券优惠总额，保留两位小数
              data[0].GoldConchDeductAmount = parseFloat(totalGoldConchDeductAmount / 10).toFixed(2)
              // data[0].discountRate =

              //原订单金额（含金珼券支付金额）
              data[0].origintotalPrice = (parseFloat(amount) + parseFloat(detailBtmPrice) + parseFloat(data[0].GoldConchDeductAmount)).toFixed(2)
              data[0].origintotalPoints = parseFloat(totalDiscountPoints) + parseFloat(detailBtmPoint)
              data[0].detailBtmNum = detailBtmNum
              data[0].detailBtmPostFeeshow = detailBtmPostFeeshow
              data[0].detailBtmPostFeeToBonus = detailBtmPostFeeToBonus
              if (data[0].OrderStatus == 1) {
                //待支付开启倒计时
                data[0].payurl = `${self.domain}a/pay/${getApp().globalData.mallId}/pay/payorder?id=${data[0].PayOrderID}`
                //self.handleInterval();
              }
              // if(data[0].OrderStatus ==4){
              // 	self.handleInterval();//15天自动确认收货，确认收货倒计时
              // }

              if (data[0].OrderStatus == 2 && data[0].TransportFormType == 0 && data[0].CanPickUp) {
                var urlGetCoupon = `${self.domain}a/shopping/${getApp().globalData.mallId}/product/getCoupon?oid=${data[0].ID}`
                data[0].urlGetCoupon = urlGetCoupon
              }
              //已发货或已成功
              if (data[0].DeliverType != 1) {
                if (data[0].OrderStatus == 4 || data[0].OrderStatus == 8) {
                  if (data[0].ExpressComCode != null && data[0].ExpressComCode != '' && data[0].ExpressNumber != null && data[0].ExpressNumber != '') {
                    var urlExpressList = `${self.domain}a/shopping/${getApp().globalData.mallId}/Express/ExpressList?orderId=${data[0].ID}`
                    data[0].urlExpressList = urlExpressList
                  }
                }
              }
              if (data[0].OrderStatus == 8 && !data[0].IsComment) {
                var commenturl = ''
                commenturl = `${self.domain}a/shopping/${getApp().globalData.mallId}/Product/CommentAdd?orderId=${data[0].ID}`
                data[0].commenturl = commenturl
              }

              var speedIdx = 1
              switch (data[0].OrderStatus) {
              case 1:
                speedIdx = 1
                break
              case 3:
                if (data[0].DeliverType == 1 || [9, 12, 13].includes(data[0].ProductSource3TP)) {
                  speedIdx = 3
                  break
                }
              case 2:
              case 5:
              case 6:
                speedIdx = 2
                break
              case 4:
              case 11:
                speedIdx = 3
                break
              case 7:
              case 8:
              case 10:
                speedIdx = 4
                break
              }
              let dateNow = +new Date(data[0].ServerTime)
              let timeDiff = Date.now() - dateNow
              let seckill = {}
              if (isHaveSeckill) {
                seckill.isHaveSeckill = true
                seckill.amount = amount
              } else {
                seckill.isHaveSeckill = false
              }
              if (data[0].DeliverType == 1) {
                self.data.speed[2] = '备货'
              }
              if ([9, 10, 12, 13].includes(data[0].ProductSource3TP)) {
                self.data.speed[2] = '充值'
              }
              self.setData({
                speedIdx: speedIdx,
                showBueryMsg: showBueryMsg,
                orderList: data,
                timeDiff: timeDiff,
                dateNow: dateNow,
                orderId: data[0].ID,
                orderTradeId: data[0].OrderTradeID,
                seckill: seckill,
                speed: self.data.speed,
                ['invoiceData.invoiceConfig']: {
                  SupportVATInvoice: data[0].SupportVATInvoice,
                  VATInvoiceTips: data[0].VATInvoiceTips,
                },
              })

              if (
                data[0].OrderStatus == 1 ||
                ((data[0].OrderStatus == 3 || data[0].OrderStatus == 2) && data[0].DeliverType == 1) ||
                data[0].OrderStatus == 4
              ) {
                //待支付开启倒计时
                self.handleInterval()
              }
            } else {
              common.showToast(res.e)
            }
          },
          errorCallback: function (err) {
            wx.hideLoading()
            let errorCode = err.m
            if (!!errorCode && (errorCode == -1 || errorCode == -2)) {
              common.goHomePage()
              return
            } else {
              common.showToast(err.e)
            }
          },
        }
      )
    },
    //处理订单编号下面的展示内容
    handleInfo (detail) {
      let arr = []
      if ([9, 12, 13].includes(detail.ProductSource3TP)) {
        arr.push({ Name: '充值号码', Value: detail.RechargeMobile })
        if (!common.isNullOrEmpty(detail.RechargeAmount) && detail.RechargeAmount > 0) {
          arr.push({ Name: '充值金额', Value: `${detail.RechargeAmount}元` })
        }
      } else if (detail.RechargeList?.length) {
        detail.RechargeList.forEach(item => {
          if (!common.isNullOrEmpty(item.Value)) {
            arr.push(item)
          }
        })
      }
      return arr
    },
    //获取商户信息
    getShop: function (shopid) {
      let self = this
      let sid = shopid

      var url = `${api.ApiRootUrl_Shopping}shop/GetShop?_mid=${getApp().globalData.mallId}&sid=${sid}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              //新版本客服
              let its = self.data.showTelPopData.items
              if (res.d.OpenShopService) {
                let img = common.isNullOrEmpty(res.d.ServicePhoto) ? '' : common.formatImgUrl(res.d.ServicePhoto)
                let tit = common.isNullOrEmpty(res.d.ServiceTitle) ? '' : res.d.ServiceTitle
                its.push({ type: 'pho', tit: res.d.ServiceTel, img: '', url: '' })
                its.push({ type: 'img', tit: tit, img, url: '' })
              } else {
                if (!common.isNullOrEmpty(res.d.Telphone)) {
                  self.data.telPhoneList = res.d.Telphone
                }
                self.setData({
                  telPhoneList: self.data.telPhoneList,
                })
              }
              if (!common.isNullOrEmpty(res.d.QyWxKfUrl)) {
                its.push({ type: 'url', tit: '企微客服', img: '', url: res.d.QyWxKfUrl })
              }
              self.setData({
                ['showTelPopData.items']: its,
              })
            }
          },
        }
      )
    },
    //海报分享
    sharepop: function () {
      this.setData({
        isShowpop: true,
      })
    },
    onlyShowQuanCodeToast: function (e) {
      var quandata = e.detail
      this.setData({
        quanCode: quandata,
        isOnlyQuanToast: quandata.isRealyOnlyShowQuanToast,
      })
      if (this.data.isShowCoupoonCode && this.data.orderList[0].couponlength > 1) {
        this.setData({
          toastData: quandata,
        })
      }
    },
    showToastCopon: function (e) {
      this.setData({
        toastData: e.detail,
      })
    },
    //享库存兑换码
    xiangkucunCouponCode (e) {
      let itemdata = e.currentTarget.dataset.item

      if (!common.isNullOrEmpty(itemdata)) {
        //多个券码弹框点击
        if (itemdata.codeDisable) return
        itemdata.codeHide = false
        this.setData({
          codeJson: itemdata,
        })
        return
      }
      let oid = e.currentTarget.dataset.id
      let url = `${api.ApiRootUrl_Shopping}Order/GetOrderVercode`
      let postData = {
        OrderId: oid,
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(url, postData, {
        successCallback: res => {
          if (res?.d) {
            var data = res.d
            data.forEach(item => {
              item.barCodeUrl =
                `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateBarCode?code=${item.Code}&w=710&h=140`
              item.qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${item.Code}&w=440&h=440`
              let statusname = ''
              item.codeDisable = true
              if (item.Status == 1) {
                statusname = '已核销'
              } else if (item.Status == 2) {
                statusname = '已退款'
              } else {
                item.codeDisable = false
              }
              item.statusname = statusname
              item.Photo = common.formatImgUrl(item.Photo, 160, 160, 1, 80, 'jpg')
              item.timeS = `${common.dateFormat(item.StartTime, 'MM-dd HH:ss')}-${common.dateFormat(item.EndTime, 'MM-dd HH:ss')}`
              item.cardNo = data[0].Code
              item.barCodeUrl = item.barCodeUrl
              item.qrCodeUrl = item.qrCodeUrl
              item.codeHide = true
              item.RefreshTime = 0
              item.VerificationCode = item.Code
            })
            if (data.length === 1) {
              data[0].codeHide = false
              this.setData({
                codeJson: data[0],
              })
            } else {
              this.setData({
                xiangkucunCodeList: data,
                isShowCoupoonCode: true,
              })
            }
          }
        },
      })
    },
    codeClose () {
      this.setData({
        'codeJson.codeHide': true,
      })
    },
    //兑换码
    couponCode: function (e) {
      if (this.data.orderList[0].couponlength < 2) {
        this.showToastCopon({ detail: this.data.quanCode })
      } else {
        this.setData({
          isShowCoupoonCode: true,
        })
      }
    },
    //提货券
    pickUpCode: function (e) {
      let self = this
      var oid = e.currentTarget.dataset.oid
      self.setData({
        showCodeToast: true,
      })
      var url = `${api.ApiRootUrl_Shopping}Coupon/GetCoupon?_mid=${getApp().globalData.mallId}&oid=${oid}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (res) {
            if (res.m == 1 && res.d && res.d.Coupon) {
              var data = res.d.Coupon
              // self.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + qrCode + "&w=440&h=440"
              data.VCode_href = `${self.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${data.VCode}&w=440&h=440`
              self.setData({
                toastCodeData: data,
              })
            }
          },
        }
      )
    },
    //复制功能
    copytext: function (e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        success: function (res) {},
        // fail: function (err) {
        //   common.showToast(err || '复制失败请重试')
        // }
      })
    },
    //取消订单跟确认收货弹框
    hideRefuseConModal: function (e) {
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
        var url = `${api.ApiRootUrl_Shopping}Order/ConfirmReceive?_mid=${getApp().globalData.mallId}&orderId=${orderTradeId}`
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function (res) {
              if (res.m == 1) {
                wx.showToast({
                  title: '取消成功',
                  icon: '',
                  image: '',
                  duration: 10,
                  mask: true,
                  success: function (res) {
                    self.getdata()
                  },
                  fail: function (res) {},
                  complete: function (res) {},
                })
              } else {
                common.showToast(res.e)
                //dialog(res.e);
              }
            },
          }
        )
      }

      if (self.data.confirmType == 1) {
        //取消订单
        var orderTradeId = self.data.alertOrderid
        var url = `${api.ApiRootUrl_Shopping}Order/CancelOrder?_mid=${getApp().globalData.mallId}&orderTradeId=${orderTradeId}`
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function (res) {
              if (res.m == 1) {
                wx.showToast({
                  title: '订单取消成功',
                  icon: '',
                  image: '',
                  duration: 10,
                  mask: true,
                  success: function (res) {
                    wx.navigateBack({
                      delta: 1,
                    })
                  },
                  fail: function (res) {},
                  complete: function (res) {},
                })
              } else {
                common.showToast(res.e)
              }
            },
          }
        )
      }
    },
    //确认收货
    confirmReceive: function (e) {
      var self = this
      var orderTradeId = self.data.orderList[0].ID
      self.setData({
        showCancel: true,
        title: '提示',
        content: '确认已收货？',
        confirmType: 2,
        alertOrderid: orderTradeId,
      })
    },
    //支付
    goPay: function () {
      this.popPay.accquireOrderInfo(this.data.orderList[0].PayOrderID)
      this.setData({
        isShow: true,
      })
    },
    closepayToast: function () {
      this.setData({
        isShow: false,
      })
    },
    //取消订单
    btnCanleOrder: function (e) {
      var self = this
      var orderTradeId = e.currentTarget.dataset.orderid
      self.setData({
        showCancel: true,
        title: '提示',
        content: '确认取消订单？',
        confirmType: 1,
        alertOrderid: orderTradeId,
      })
    },

    // 再次购买
    buyagain: function (e) {
      let self = this

      var shopOderDetailList = self.data.orderList

      var oderShoplist = []
      for (var i in shopOderDetailList) {
        for (var j in shopOderDetailList[i].OrderDetailSModelList) {
          var data = shopOderDetailList[i].OrderDetailSModelList[j]
          var listdata = { propertyValueIds: data.PropertyValueIds, productId: data.ProductID, quantity: data.Quantity }
          oderShoplist.push(listdata)
        }
      }

      var url =
        `${api.ApiRootUrl_Shopping 
        }Userinfo/AddShoppingCartBatch?_mid=${ 
          getApp().globalData.mallId 
        }&sid=${ 
          self.data.orderList[0].ShopID 
        }&itemsStr=${ 
          JSON.stringify(oderShoplist)}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function (result) {
            if (result.m == 1) {
              if (shopOderDetailList[0].OrderType == 3) {
                //外卖订单需要跳转到外卖平台
                common.goRoutePage(`${self.domain}a/custom/${getApp().globalData.mallId}/foodorder/index?id=${shopOderDetailList[0].ShopID}`)
                return
              }
              common.goRoutePage(`${self.domain}a/shopping/${getApp().globalData.mallId}/user/shoppingcart`)
            } else {
              let content = common.isNullOrEmpty(result?.e) ? '' : result.e
              let title = ''
              if (result.m == 50004) {
                title = '本商品仅限以下会员卡等级购买'
              }
              self.setData({
                errorTipsShow: true,
                errorTips: { content: content, title: title },
              })
            }
          },
          errorCallback: function (res) {
            let content = common.isNullOrEmpty(res?.e) ? '' : res.e
            let title = ''
            if (res.m == 50004) {
              title = '本商品仅限以下会员卡等级购买'
            }
            self.setData({
              errorTipsShow: true,
              errorTips: { content: content, title: title },
            })
          },
        }
      )
    },
    errconfirmFuc () {
      this.setData({
        errorTipsShow: false,
      })
    },
    //倒计时处理
    countdown: function () {
      //obj:dom对象 end:过期时间
      let self = this

      if (self.data.orderList[0].OrderStatus == 1) {
        //付款倒计时
        var end = +new Date(self.data.orderList[0].PayRemainTime)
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
          self.data.orderList[0].OrderStatus = 12
          self.data.orderList[0].OrderStatusName = '交易关闭'
        }
      }
      if (self.data.orderList[0].OrderStatus == 4 && self.data.orderList[0].DeliverType == 2) {
        //确认收货倒计时以小时为单位
        var end = +new Date(self.data.orderList[0].ReceiptRemainTime)
        let dateNow = self.data.dateNow
        if (dateNow < end) {
          var leftTime = parseInt((end - dateNow) / 1000)
          var day = parseInt(leftTime / 3600 / 24)
          var hour = parseInt((leftTime / 3600) % 24)
          var minutes = parseInt((leftTime / 60) % 60)
          var seconds = parseInt(leftTime % 60)
          self.setData({
            daytime: { day: day, hour: hour, min: minutes, seconds: seconds },
          })
          dateNow += 1000
          self.setData({
            dateNow: dateNow,
          })
        } else {
          //倒计时结束自动确认收货
          clearInterval(self.data.setTimeInterval)
          self.data.orderList[0].OrderStatus = 8
          self.data.orderList[0].OrderStatusName = '交易完成'
          var url = `${api.ApiRootUrl_Shopping}Order/ConfirmReceive?_mid=${getApp().globalData.mallId}&orderId=${self.data.orderId}`
          common.invokeAPI(
            url,
            {},
            {
              successCallback: function (res) {
                if (res.m == 1) {
                }
              },
            }
          )
        }
      }

      if ((self.data.orderList[0].OrderStatus == 3 || self.data.orderList[0].OrderStatus == 2) && self.data.orderList[0].DeliverType == 1) {
        //确认收货倒计时以小时为单位
        let list = this.data.orderList
        let self = this
        //var now = +new Date();
        //let dateNow = +new Date() - self.data.timeDiff;// +new Date();// +new Date(order.ServiceTimestamp * 1000);//ServiceTimestamp +new Date();
        let dateNow = self.data.dateNow
        if (list.length == 0) return
        for (var i in list) {
          var order = list[i].OrderDetailSModelList
          for (var j in order) {
            var pickup = order[j].PickUp
            if (pickup != null && pickup.ExpirTime != null) {
              var end = +new Date(common.dateFormat(pickup.TimeShowType == 1 ? pickup.PickUpStatDate : pickup.ExpirTime, 'yyyy/MM/dd HH:mm:ss'))
              if (dateNow < end) {
                var leftTime = parseInt((end - dateNow) / 1000)
                var day = parseInt(leftTime / 3600 / 24)
                var hour = parseInt((leftTime / 3600) % 24)
                var minutes = parseInt((leftTime / 60) % 60)
                var seconds = parseInt(leftTime % 60)

                pickup.daytime = { day: day, hour: hour, min: minutes, seconds: seconds }
                if (pickup.TimeShowType == 2) {
                  pickup.timeInfo = `提货剩余时间：${day}天${hour}小时${minutes}分${seconds}秒`
                } else if (pickup.TimeShowType == 1) {
                  //提货开始倒计时
                  pickup.timeInfo = `提货时间未到 （请于${day}天${hour}小时${minutes}分${seconds}秒后提货）`
                }
                //dateNow += 1000;
              } else {
                if (pickup.TimeShowType == 2) {
                  (pickup.PickUpStatus = 2), (order.pickUpStatusName = '提货超时')
                } else if (pickup.TimeShowType == 1) {
                  //提货开始倒计时
                  clearInterval(self.data.setTimeInterval)
                  self.setData({
                    intervalStarted: false,
                    dateNow: 0,
                    orderList: [],
                  })
                  self.getdata() //重新获取数据
                }
              }
            }
            //order[j].PickUp= pickup;
          }
          dateNow += 1000
        }

        if (list.length > 0) {
          this.setData({
            orderList: list,
            dateNow: dateNow,
          })
        } else {
          this.setData({
            dataNone: 'display',
          })
        }
      }

      self.setData({
        orderList: self.data.orderList,
      })
    },

    //处理定时器
    handleInterval: function () {
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      //todo 开启定时器
      this.timeInterval()
    },
    timeInterval: function () {
      var self = this
      var setTimeInterval = setInterval(function () {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },
    // //获取服务器时间
    // getServerTime: function () {
    //   let self = this
    //   let url = api.ApiRootUrl_Shopping + 'seckill/getservertime';
    //   common.invokeAPI(url, {}, {
    //     successCallback: function (res) {
    //       if (res.d != null) {
    //         let time = res.d
    //         let serverTime = +new Date(common.dateFormat(time, 'yyyy/MM/dd HH:mm:ss'))
    //         self.setData({
    //           serverTime: serverTime
    //         })
    //         self.handleInterval()
    //       }

    //     },
    //     errorCallback: function (res) {

    //     },
    //   }
    //   )
    // },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        orderId: common.isNullOrEmpty(options.orderId) ? '' : options.orderId,
        orderTradeId: common.isNullOrEmpty(options.orderTradeId) ? '' : options.orderTradeId,
        orderTradeIdFromUrl: common.isNullOrEmpty(options.orderTradeId) ? '' : options.orderTradeId,
        orderTradeNo: common.isNullOrEmpty(options.orderTradeNo) ? '' : options.orderTradeNo,
        jifen: getApp().globalData.jifen,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      //this.getdata();
      this.popPay = this.selectComponent('#popPay')
    },
    closepal: function () {
      this.setData({
        isShowpop: false,
      })
    },
    sendposter: function () {
      this.selectComponent('#showposter').sendposter()
      this.setData({
        isShowpop: false,
      })
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {
      let self = this
      self.setData({
        isShowpop: false,
      })
      let url = `${this.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${this.data.orderList[0].GroupOrderDetail.ProductID}&gorderID=${
        this.data.orderList[0].GroupOrderDetail.ID
      }` //跳转链接;g
      return {
        title: this.data.orderList[0].OrderDetailSModelList[0].ProductName,
        path: common.getShareUrl(url),
        imageUrl: this.data.orderList[0].OrderDetailSModelList[0].sharePhoto,
      }
    },
    onShareTimeline: function () {
      return {
        title: this.data.orderList[0].OrderDetailSModelList[0].ProductName,
        query:
          `orderId=${ 
            this.data.orderId 
          }&orderTradeId=${ 
            this.data.orderTradeId 
          }&orderTradeIdFromUrl=${ 
            this.data.orderTradeIdFromUrl 
          }&orderTradeNo=${ 
            this.data.orderTradeNo 
          }&changeMid=${ 
            getApp().globalData.mallId}`,
      }
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      console.log('onShow')
      if (this.data.listdata != null && this.data.listdata.length > 0) {
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        this.setData({
          dateNow: dateNow,
        })
        this.handleInterval()
      }
      if (!this.data.isShowPhoneModal) {
        this.getdata()
      }
      this.setData({
        showTelPopData: {
          isShow: false,
          items: [], //type:'pho',img,url,wx,
        },
      })

      //this.getList(true);
    },
  })
)
