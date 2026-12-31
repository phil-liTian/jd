const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderId: '',
      returnOrderId: '',
      orderDetailId: '',
      speed: ['申请', '审核', '退货', '退款'],
      speedIdx: 2,
      refunddata: {},
      refundinfo: [
        {
          name: '订单编号',
          value: '',
        },
        {
          name: '店铺名称',
          value: '',
        },
        {
          name: '申请时间',
          value: '',
        },
        {
          name: '退款原因',
          value: '',
        },
        {
          name: '退款说明',
          value: '',
        },
      ],
      isShowPhoneModal: false,
      tel: '',
      showfillinbox: false,
      expressArr: [],
      isshowExpress: false,
      expressValue: [1],
      currentExpress: '',
      inputexpressinfor: '',

      title: '',
      content: '',
      showCancel: false,
      confirmType: 0, // 弹框类型 1 取消订单 2.确认收货
      isapplyrefund: '',
      isShowRefundAddress: false, //是否展示退货地址弹框
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        orderId: options.orderId,
        returnOrderId: options.returnOrderId,
        orderDetailId: options.orderDetailId,
        isapplyrefund: common.isNullOrEmpty(options.isapplyrefund) ? false : true,
      })
      this.getdata()
      this.getShop(options.shopid)
      this.getexpressdata()
    },
    closeAddressPop: function() {
      this.setData({
        isShowRefundAddress: false,
      })
    },
    //复制功能地址
    copyAddress: function(e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        success: function(res) {},
      })
    },
    //查看退货地址
    checkRefundAddress: function() {
      this.setData({
        isShowRefundAddress: true,
      })
    },
    //获取快递消息
    getexpressdata: function() {
      let self = this

      var url = api.ApiRootUrl_Shopping + 'Express/GetCompanys?_mid=' + getApp().globalData.mallId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d != null) {
              var explist = res.d
              self.setData({
                expressArr: explist,
              })
              // var list =[];
              // for(var i in explist){

              // }
            }
          },
        }
      )
    },
    getdata: function() {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
        success: function(res) {},
        fail: function(res) {},
        complete: function(res) {},
      })
      var url =
        api.ApiRootUrl_Shopping +
        '/Order/GetApplyReturnOrderDetail?_mid=' +
        getApp().globalData.mallId +
        '&orderId=' +
        self.data.orderId +
        '&returnOrderId=' +
        self.data.returnOrderId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res.m == 1 && res.d != null) {
              var data = res.d
              data.ApplyReturnTime = common.isNullOrEmpty(data.ApplyReturnTime) ? '' : common.dateFormat(data.ApplyReturnTime, 'yyyy-MM-dd HH:mm:ss')
              data.CheckReturnTime = common.isNullOrEmpty(data.CheckReturnTime) ? '' : common.dateFormat(data.CheckReturnTime, 'yyyy-MM-dd HH:mm:ss')
              data.priceAndPointDesc = self.getPriceDesc(data.PayType, data.MemberPay, data.ReturnAmount, data.ReturnBonus)
              var refundinfo = self.data.refundinfo
              refundinfo[0].value = data.OrderNo
              refundinfo[1].value = data.ShopName
              refundinfo[2].value = data.ApplyReturnTime
              refundinfo[3].value = data.ReturnReason
              refundinfo[4].value = common.isNullOrEmpty(data.ReturnNote) ? '--' : data.ReturnNote
              var speedIdx = 1
              var titleTips = ''
              var tipsinfor = ''
              var userDeliveryTimeDesc = ''
              var returnedTimeDesc = ''
              var userCancelTimeDesc = ''
              if (!common.isNullOrEmpty(data.AutoRejectTime)) {
                data.AutoRejectTime = common.dateFormat(data.AutoRejectTime, 'yyyy年MM月dd日 HH时mm分ss秒')
              }
              if (!common.isNullOrEmpty(data.ReturnedTime)) {
                returnedTimeDesc = common.dateFormat(new Date(data.ReturnedTime), 'yyyy-MM-dd') + ' ' + common.dateFormat(new Date(data.ReturnedTime), 'HH:mm')
              }
              if (!common.isNullOrEmpty(data.UserDeliveryTime)) {
                userDeliveryTimeDesc =
                  common.dateFormat(new Date(data.UserDeliveryTime), 'yyyy-MM-dd') + ' ' + common.dateFormat(new Date(data.UserDeliveryTime), 'HH:mm')
              }
              if (!common.isNullOrEmpty(data.UserCancelTime)) {
                userCancelTimeDesc =
                  common.dateFormat(new Date(data.UserCancelTime), 'yyyy-MM-dd') + ' ' + common.dateFormat(new Date(data.UserCancelTime), 'HH:mm')
              }
              if (data.ReturnOrderStatus != 2 && data.ReturnOrderStatus != 8) {
              }
              var dealtime = data.ApplyReturnTime
              if (data.ReturnOrderStatus == 1) {
                titleTips = '提交退款申请'
                speedIdx = 1
                tipsinfor = '我们将在3个工作日（少量商品需要额外3个工作日）内，审核您的退款申请。'
              } else if (data.ReturnOrderStatus == 2) {
                //退款驳回
                titleTips = '退款审核失败'
                speedIdx = 2
                tipsinfor = `审核说明：${data.RejectReason}`
                dealtime = data.CheckReturnTime
                data.urlApplyRefund =
                  self.domain +
                  'a/shopping/' +
                  getApp().globalData.mallId +
                  '/Order/ApplyRefund?orderId=' +
                  self.data.orderId +
                  '&orderDetailId=' +
                  self.data.orderDetailId +
                  '&orderStatus=' +
                  data.OrderStatus
              } else if (data.ReturnOrderStatus == 3) {
                //
                titleTips = '退款中'
                speedIdx = 4
                tipsinfor = '系统退款处理中，预计最长3-7个工作日退款金额将原路退还。如有问题，可咨询商家客服'
              } else if (data.ReturnOrderStatus == 4) {
                //退款失败 退回用户过成功接口返回失败
                titleTips = '已经退款'
                speedIdx = 4
                tipsinfor = '退款已退至您的账户，请注意查收，若还未收到该笔款，请联系您的原支付平台进行核实'
                dealtime = returnedTimeDesc
              } else if (data.ReturnOrderStatus == 5) {
                //退款失败 退回用户过程中接口返回失败
                titleTips = '退款失败'
                speedIdx = 4
                tipsinfor = '失败原因：' + data.ReturnFailReason
                dealtime = returnedTimeDesc
              } else if (data.ReturnOrderStatus == 6) {
                //审核通过
                speedIdx = 2
                dealtime = data.CheckReturnTime
                if (data.OrderStatus > 2) {
                  //退款退货
                  titleTips = '商家处理退货申请'
                  tipsinfor = '审核通过后请将物品发回商家'
                } else {
                  //只退款
                  titleTips = '商家处理退款申请'
                  tipsinfor = '审核成功后系统将会为您处理退款'
                }
                if (!data.WriteLogistics) {
                  tipsinfor = '审核通过后即可自动退款，再次期待您的惠顾'
                }
              } else if (data.ReturnOrderStatus == 7) {
                //退货中
                titleTips = '买家退货给商家'
                speedIdx = 3
                tipsinfor = '已发货给商家等待商家确认收货'
                dealtime = userDeliveryTimeDesc
              } else if (data.ReturnOrderStatus == 8) {
                //取消退款
                titleTips = '已取消退款'
                speedIdx = 4
                tipsinfor = '您已经取消退款，请重新发起'
                dealtime = userCancelTimeDesc
              }
              // 享库存商品
              if (!data.WriteLogistics) {
                self.data.speed.splice(2, 1)
              }
              data.titleTips = titleTips
              data.tipsinfor = tipsinfor
              data.dealtime = dealtime
              if (data.DeliverType != 1 && data.ReturnOrderStatus == 7) {
                //if (data.ExpressComCode != null && data.ExpressComCode != "" && data.ExpressNumber != null && data.ExpressNumber != "") {
                var urlExpressList =
                  self.domain +
                  'a/shopping/' +
                  getApp().globalData.mallId +
                  '/Express/ExpressList?orderId=' +
                  self.data.orderId +
                  '&returnOrderId=' +
                  self.data.returnOrderId +
                  '&eCompany=' +
                  data.ECompnay +
                  '&eNumber=' +
                  data.ENumber
                data.urlExpressList = urlExpressList
                //}
              }

              self.setData({
                refundinfo: refundinfo,
                speedIdx: speedIdx,
                refunddata: data,
                speed: self.data.speed,
              })
            }
          },
          errorCallback: function(err) {
            wx.hideLoading()
            common.showToast(err.e)
          },
        }
      )
    },
    // 申请售后以及申请退款需要判断超过15天的订单
    gotoPageApply: function(e) {
      let self = this
      var shopItemData = e.currentTarget.dataset.itemdata
      wx.showLoading({
        title: '',
      })
      if (shopItemData.IsAllowReturn && shopItemData.OrderStatus == 8) {
        var url = api.ApiRootUrl_Shopping + 'Order/CheckOrderForReturn?_mid=' + getApp().globalData.mallId // + '&orderId=' + self.data.orderId + "&orderDetailId=" + shopItemData.ID;
        var postData = {
          orderId: shopItemData.OrderID,
          orderDetailId: shopItemData.ID,
        }
        common.invokeAPI(url, postData, {
          successCallback: function(res) {
            wx.hideLoading()
            if (!res.d.IsAllowReturn) {
              common.showToast(res.d.Msg)
              return
            }
            common.goRoutePage(shopItemData.urlApplyRefund)
          },
          errorCallback(res) {
            wx.hideLoading()
            common.goRoutePage(shopItemData.urlApplyRefund)
          },
        })
      } else {
        common.goRoutePage(shopItemData.urlApplyRefund)
      }
    },
    //获取商户信息
    getShop: function(shopid) {
      let self = this
      let sid = shopid
      var url = api.ApiRootUrl_Shopping + 'shop/GetShop?_mid=' + getApp().globalData.mallId + '&sid=' + sid
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              if (!common.isNullOrEmpty(res.d.Telphone)) {
                self.data.tel = res.d.Telphone
              }
              self.setData({
                tel: self.data.tel,
              })
            }
          },
        }
      )
    },

    //取消订单跟确认收货弹框
    hideRefuseConModal: function(e) {
      let self = this
      if (e.type == 'cancelCallBack') {
        self.setData({
          showCancel: false,
        })
        return
      }
      if (self.data.confirmType == 2) {
        var url =
          api.ApiRootUrl_Shopping +
          '/Order/UserDelivered?_mid=' +
          getApp().globalData.mallId +
          '&eCompany=' +
          self.data.currentExpress.ID +
          '&returnOrderId=' +
          self.data.returnOrderId +
          '&eNumber=' +
          self.data.inputexpressinfor
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function(res) {
              wx.hideLoading()
              if (res.m == 1) {
                self.setData({
                  confirmType: 0,
                  showCancel: false,
                  showfillinbox: false,
                })
                self.getdata()
              }
            },
            errorCallback: function(err) {
              common.showToast(err.e)
            },
          }
        )
      }

      if (self.data.confirmType == 1) {
        //取消退款
        var url = api.ApiRootUrl_Shopping + '/Order/CancelReturnOrder?_mid=' + getApp().globalData.mallId + '&returnOrderId=' + self.data.returnOrderId
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function(res) {
              if (res.m == 1) {
                // common.showToast('取消成功')
                // self.getdata();
                wx.showToast({
                  title: '取消成功',
                  icon: '',
                  image: '',
                  duration: 10,
                  mask: true,
                  success: function(res) {
                    self.setData({
                      confirmType: 0,
                      showCancel: false,
                    })
                    var delta = 1
                    if (self.data.isapplyrefund) {
                      delta = 2
                    }
                    wx.navigateBack({
                      delta: delta,
                    })
                    // var orderhref = self.domain + "a/shopping/" + getApp().globalData.mallId + "/Order/Detail?orderId=" + self.data.orderId;
                    // common.goRoutePage(orderhref,'redirectTo');
                    //self.getdata();
                  },
                  fail: function(res) {},
                  complete: function(res) {},
                })
                // dialog("取消成功", function () {
                // 	orderList.initData();
                // });
              } else {
                common.showToast(res.e)
                //dialog(res.e);
              }
            },
          }
        )
      }
    },

    //取消退款
    cancelReturnOrder: function(e) {
      var self = this
      self.setData({
        showCancel: true,
        title: '提示',
        content: '确定要取消退款申请吗？',
        confirmType: 1,
      })
    },
    //填写物流单号
    inputexpress: function(e) {
      var inputtext = e.detail.value
      this.setData({
        inputexpressinfor: inputtext,
      })
    },
    //提交物流信息
    submitExpress: function() {
      var self = this
      var expressCompan = self.data.currentExpress.CompanyName
      if (common.isNullOrEmpty(expressCompan)) {
        common.showToast('请选择物流公司')
        return
      }
      var inputexpressNum = self.data.inputexpressinfor
      if (common.isNullOrEmpty(inputexpressNum)) {
        common.showToast('请选填写物流单号')
        return
      }

      self.setData({
        showCancel: true,
        title: '提示',
        content: '确认已经发货了吗？',
        confirmType: 2,
      })
    },
    // 打开电话弹窗
    openPhoneModal: function() {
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
    // 显示弹框
    showfillinbox() {
      this.setData({
        showfillinbox: true,
      })
    },
    // 隐藏弹框
    hidefillinbox() {
      this.setData({
        showfillinbox: false,
      })
    },
    catchtapfuc() {},
    bindPickerChange() {},

    showExpress() {
      this.setData({
        isshowExpress: true,
      })
    },
    // 隐藏弹框
    hideExpress() {
      this.setData({
        isshowExpress: false,
      })
    },
    changeExpress(e) {
      this.setData({
        expressValue: e.detail.value,
      })
    },
    expressConfirm() {
      this.setData({
        currentExpress: this.data.expressArr[this.data.expressValue],
        isshowExpress: false,
      })
    },
    //获取 “总计描述”
    getPriceDesc: function(payType, memberPay, price, bonus) {
      price = parseFloat(price).toFixed(2)
      // bonus = parseFloat(bonus).toFixed(2)
      var priceDesc = ''
      //积分支付
      if (bonus > 0) {
        priceDesc += bonus + getApp().globalData.jifen
      }
      //xx元+xx积分 混合支付
      if (bonus > 0 && price > 0) {
        priceDesc += '+'
      }
      //金额支付
      if ((bonus > 0 && price > 0) || (bonus <= 0 && price >= 0)) {
        priceDesc += price + '元'
      }
      return priceDesc
    },
  })
)
