const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const msgtem = require('../../../../utils/page/msgTemplate.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _oid: '', //团购订单编号
      btndatahref: '', //底部按钮跳转链接
      btnTitle: '', //底部按钮名称
      payButtonStatus: '',
      orderData: {}, //订单信息
      time: {}, //倒计时消息
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      showCodeToast: false, //券码展示
      toastCodeData: {}, //券码展示内容
      isShow: false, //支付弹框是否显示
      customQuanData: {}, //券组件数据
      setPinInterval: '',
      timeDiff: 0,
      timer: 0,
      beginShare: false,
      shareData: {},
      isHiddenFriends: false,
      //canvas所需变量
      qrImg: '',
      goodsImg: '',
      logoImg: '',
      rightImg: '',
      posterCanShare: false,
      isQrShow: false,
      tuanName: '',
      cancelOrderShow: false,
      subscribeMessageConfig: [
        {
          msgkey: 102,
          template: null,
        },
      ],
      qrCodeConfig: {},
    },
    getdata: function() {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        OrderId: this.data._oid,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Order/Detail', postData, {
        successCallback: function(res) {
          //console.log(JSON.stringify(res.d))
          if (res != null && res.d != null) {
            let tuanName = res.d.Order.TuanName
            self.setData({
              tuanName: tuanName,
            })
            res.d.Order.bigImageShare = common.formatImgUrl(res.d.Order.TuanBigImage, 680, 380, 1, 80, 'jpg')

            let url = '/' + getApp().globalData.mallId + '/tu/de?id=' + res.d.Order.TuanId + '-' + res.d.Order.GroupId //跳转链接
            res.d.Order.qrShare =
              api.ApiRootUrl_LiteApp +
              'WxMiniAppCode/GetWxaShortCodeV2?appid=' +
              getApp().globalData.appId +
              '&path=' +
              encodeURIComponent(url) +
              '&mallId=' +
              getApp().globalData.mallId

            if (res.d.Order.OrderStatus == 0 || res.d.Order.OrderStatus == 10) {
              if (res.d.NewPay) {
                //显示底部去支付按钮
                if (res.d.Order.PayOrderCreated) {
                  var payUri = self.domain + 'a/pay/' + getApp().globalData.mallId + '/Pay/PayOrder?id=' + self.data._oid //支付页
                  self.setData({
                    btndatahref: payUri,
                    btnTitle: '去支付',
                  })
                } else {
                  // $('#paybtn').tapDelegate(detail.createPayOrder);
                  // $('#paydiv').show();
                  self.createPayOrder()
                }
              } else {
                //跳转到未付款状态页
                common.goRoutePage(self.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/Payment?oid=' + self.data._oid)
                return
              }
            }
            var order_status = ''
            switch (res.d.Order.OrderStatus) {
              case 0: //初始化
              case 10: //待支付
                order_status = '待支付'
                break
              case 20: //用户取消
                order_status = '订单关闭'
                res.d.Order.orderStateTextRe = '已取消'
                break
              case 40: //已支付
              case 60: //已完成
                order_status = '已支付'
                break
              case 70:
                order_status = '订单关闭'
                res.d.Order.orderStateTextRe = getApp().globalData.jifen + '扣减失败'
                break
              case 80:
                order_status = '订单关闭'
                res.d.Order.orderStateTextRe = '拼团过期'
                break
              default:
                order_status = '订单关闭'
                res.d.Order.orderStateTextRe = '支付超时'
                break
            }
            self.handel_item(res.d, order_status)
            self.handleQuanData(res.d, order_status)
            self.getTuanDetail(res.d.Order.TuanId)
            self.getTuanQrCodeConfig(res.d.Order.TuanId)
          }
        },
      })
    },
    getCouponStatus: function(status) {
      let statusStr = ''
      switch (status) {
        case 0: //空
          break
        case 10: //未发券
          statusStr = '未发券'
          break
        case 20: //发券失败
          statusStr = '发券失败'
          break
        case 30: //已发券
          statusStr = ''
          break
        case 40: //部分发券
          statusStr = '部分发券'
          break
        case 50: //发券中
          statusStr = '发券中'
          break
        default:
          statusStr = ''
          break
      }
      return statusStr
    },
    getTuanDetail: function(tuanId) {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: tuanId,
        DataSource: 10,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/Detail', postData, {
        successCallback: function(res) {
          //console.log("Tuan/Detail = " + JSON.stringify(res))
          if (res != null && res.d != null) {
            var dataResult = res.d.Tuan

            dataResult.GroupPrice = dataResult.GroupPrice.toFixed(2)
            dataResult.showPriceOnly = true
            if (dataResult.IsCompatFullScore) {
              if (dataResult.IsAllowScoreDeduct) {
                dataResult.showPriceOnly = false
                if (dataResult.Type == 2) {
                  dataResult.payScore = dataResult.GroupPayScore
                  dataResult.payAmount = dataResult.GroupPayAmount
                }
                if (dataResult.payAmount > 0) {
                  dataResult.payment = '￥' + dataResult.payAmount
                  if (dataResult.payScore > 0) {
                    dataResult.payment += ' +' + dataResult.payScore + self.data.jifen
                  }
                } else {
                  if (dataResult.payScore > 0) {
                    dataResult.payment = dataResult.payScore + self.data.jifen
                  }
                }
              }
            }
            dataResult.AllowShare ? wx.showShareMenu() : wx.hideShareMenu()
            self.setData({
              tuanDetailRes: dataResult,
            })
            if (self.data.orderData.Order.SendCouponStatus == 20) {
              self.handelDetailGoods(res.d.TuanGoods)
            }
          }
        },
        errorCallback: function(res) {},
      })
    },
    getUid: function() {
      return common.getCookie('_uid') || ''
    },
    getGroupDetail: function(groupId, tuanId) {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        TuanId: tuanId,
        GroupId: groupId,
        UserId: this.getUid(),
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/GetGroupDetail', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            let groupDetail = res.d.GroupInfo
            if (groupDetail) {
              if (common.isNullOrEmpty(groupDetail.LeaderAvatar)) {
                groupDetail.LeaderAvatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
              } else {
                if (groupDetail.LeaderAvatar.indexOf('http') == -1) {
                  groupDetail.LeaderAvatar = common.formatImgUrl(groupDetail.LeaderAvatar, 48, 48, 1, 80)
                }
              }
              let groupMemberInfos = groupDetail.GroupMemberInfos
              if (groupMemberInfos.length > 0) {
                for (var n in groupMemberInfos) {
                  if (common.isNullOrEmpty(groupMemberInfos[n].Avatar)) {
                    groupMemberInfos[n].Avatar = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  } else {
                    if (groupMemberInfos[n].Avatar.indexOf('http') == -1) {
                      groupMemberInfos[n].Avatar = common.formatImgUrl(groupMemberInfos[n].Avatar, 48, 48, 1, 80)
                    }
                  }
                }
              }
              let groupStatus = self.data.orderData.Order.GroupStatus
              if (groupStatus == 20) {
                if (!common.isNullOrEmpty(groupDetail.ExpireTime)) {
                  groupDetail.ExpireTime = groupDetail.ExpireTime * 1000
                }
                let serverTime = res.d.ServerTime * 1000
                let now = Date.now()
                let timeDiff = now - serverTime
                clearInterval(self.data.setPinInterval)
                let timer = 0
                self.setData({
                  serverTime: serverTime,
                  timeDiff: timeDiff,
                  timer: timer,
                })
                self.pinInterval()
                if (groupDetail.OfferedNumber < groupDetail.GroupPeopleNumber) {
                  self.setData({
                    canInvite: true,
                  })
                }
              } else if (groupStatus == 40) {
                groupDetail.formSuccessTime = common.dateFormat(new Date(groupDetail.FormSuccessTime * 1000), 'yyyy-MM-dd HH:mm:ss')
              }
            }
            self.setData({
              groupDetail: groupDetail,
            })
          }
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },

    //获取分享数据
    getShareData: function(tuanId) {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        TuanId: tuanId,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Tuan/Share', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var data = res.d
            data.Picture = common.formatImgUrl(data.Picture, 300, 240, 1, 80, 'jpg')
            self.setData({
              shareData: data,
            })
          }
        },
        errorCallback: function() {},
      })
    },

    pinInterval: function() {
      var self = this
      var setPinInterval = setInterval(function() {
        self.pinCountDown()
      }, 100)
      self.setData({
        setPinInterval: setPinInterval,
      })
    },
    pinCountDown: function() {
      let groupDetail = this.data.groupDetail
      if (groupDetail == null) {
        return
      }
      let timer = this.data.timer
      let serverTime = this.data.serverTime
      let expire = groupDetail.ExpireTime
      if (!common.isNullOrEmpty(expire)) {
        let timeDifference = expire - serverTime - timer //时间差的毫秒数
        if (timeDifference > 0) {
          var ms = Math.floor((timeDifference % 1000) / 100)
          var sec = Math.floor((timeDifference / 1000) % 60)
          var min = Math.floor((timeDifference / 1000 / 60) % 60)
          var hour = Math.floor((timeDifference / 1000 / 60 / 60) % 24)
          var days = Math.floor(timeDifference / 1000 / 60 / 60 / 24)
          if (sec < 10) {
            sec = '0' + sec
          }
          if (min < 10) {
            min = '0' + min
          }
          if (hour < 10) {
            hour = '0' + hour
          }
          var day = ''
          if (days > 0) {
            day = days + '天'
          }
          groupDetail.lastTime = '剩余' + day + hour + ':' + min + ':' + sec + '.' + ms
          //console.log("groupDetail.lastTime = " + groupDetail.lastTime)
        } else if (timeDifference == 0) {
          groupDetail = null
          this.getdata()
        }
      }
      timer += 100
      this.setData({
        timer: timer,
        groupDetail: groupDetail,
      })
    },
    handel_item: function(data, order_status) {
      //处理详单
      let self = this
      var order = data.Order
      var orders = data.GoodsInfos
      var imgSrc = '' //Logo
      if (!common.isNullOrEmpty(order.TuanSmallImage)) imgSrc = common.formatImgUrl(order.TuanSmallImage, 80, 80, 1, 80, 'jpg')
      else imgSrc = common.formatImgUrl(order.TuanBigImage, 80, 80, 1, 80, 'jpg')
      order.imgSrc = imgSrc
      var tuan_href = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/Tuan/Snap?tid=' + order.TuanId + '&v=' + order.TuanVersion
      order.TotalPrice = order.TotalPrice.toFixed(2)
      order.TuanPrice = order.TuanPrice.toFixed(2)
      order.GroupPrice = order.GroupPrice.toFixed(2)
      order.PayCash = order.PayCash.toFixed(2)
      order.ScorePrice = order.ScorePrice.toFixed(2)
      order.tuanTotalPrice = (order.TuanPrice * order.Count).toFixed(2)
      order.isVipCard = false
      if (order.PaidMemberDiscountPrice > 0) {
        order.isVipCard = true
        order.disPrice = (order.TuanPrice * order.Count - order.PaidMemberDiscountPrice * order.Count).toFixed(2)
      }
      if (!order.isVipCard && order.MemberDiscountPrice > 0) {
        order.disPrice = (order.TuanPrice * order.Count - order.MemberDiscountPrice * order.Count).toFixed(2)
      }
      if (order.IsGroupMaster) {
        order.discountTotalPrice = ((order.TuanPrice - order.GroupMasterPrice) * order.Count).toFixed(2)
      } else {
        order.discountTotalPrice = ((order.TuanPrice - order.GroupPrice) * order.Count).toFixed(2)
      }
      if (order.PayCash == 0) {
        order.payInfo = order.UsedScore + getApp().globalData.jifen
      } else {
        order.payInfo = '￥' + order.PayCash
        if (order.UsedScore > 0) {
          order.payInfo += '+' + order.UsedScore + getApp().globalData.jifen
        }
      }
      var order_status_class = ''
      var isPaid = false
      var order_status_text = order_status
      if (order_status == '已支付') {
        isPaid = true
        order_status_text = '已支付'
        order_status_class = 'f-green'
        order.couponStatus = self.getCouponStatus(order.SendCouponStatus)
      }
      if (order_status_text == '待支付') {
        order_status_class = 'fc_default'
      }
      if (order_status_text == '订单关闭') {
        order_status_class = ''
      }
      self.getShareData(order.TuanId)
      if (order.TuanType == 2 && order.GroupId > 0 && order_status_text != '订单关闭') {
        switch (order.GroupStatus) {
          case 0: //初始化
            self.getGroupDetail(order.GroupId, order.TuanId)
            break
          case 10: //待开团
            order_status_text = '待支付'
            order_status_class = 'fc_default'
            self.getGroupDetail(order.GroupId, order.TuanId)
            break
          case 20: //拼单中
            order_status_text = '已支付，待拼单'
            order_status_class = 'fc_default'
            self.getGroupDetail(order.GroupId, order.TuanId)
            break
          case 30: //拼单失败
            order_status_text = '拼单失败'
            order_status_class = 'f_tipcolor'
            break
          case 40: //拼单成功
            order_status_text = '拼单成功'
            order_status_class = 'f-green'
            self.getGroupDetail(order.GroupId, order.TuanId)
            order.couponStatus = self.getCouponStatus(order.SendCouponStatus)
            break
        }
      }
      order.orderStateText = order_status_text
      order.orderStateClass = order_status_class
      for (var i in orders) {
        var dataorder = orders[i]
        var useStr = ''
        if (order_status == '已支付') {
          dataorder.ImageUrl = self.domain + 'a/home/' + dataorder.ImageUrl
        }
        orders[i] = dataorder
      }
      var tuandetailurl = self.domain + 'a/tuan/' + getApp().globalData.mallId + '/order/TuanDetail?oid=' + self.data._oid
      // if (order_status == '待支付') {
      //   self.handleInterval();
      //   //self.countdown(+new Date(order.ExpireTimestamp * 1000));
      // }
      if (order_status == '已支付') {
        var paydetailhref = self.domain + 'a/pay/' + getApp().globalData.mallId + '/Pay/PayOrder?id=' + self.data._oid
        // GetNewPayUri(_oid);
        order.payDetail = paydetailhref
        order.tuanOrderDetail = tuandetailurl
      }
      if (order.PayOrderCreated && order.OrderStatus != 0 && (order.OrderStatus != 10) & (order_status != '订单关闭')) {
        //显示支付明细链接
        order.ispaysuccess = true
      }
      if (order.OrderStatus == 70) {
        order.ispaysuccess = true
        order.payDetail = self.domain + 'a/pay/' + getApp().globalData.mallId + '/Pay/PayOrder?id=' + self.data._oid
      }
      if (order.OrderStatus == 80 && !common.isNullOrEmpty(order.SystemRefundOrderId)) {
        order.ispaysuccess = true
        order.payDetail = self.domain + 'a/pay/' + getApp().globalData.mallId + '/Pay/PayOrder?id=' + self.data._oid
      }
      if (!common.isNullOrEmpty(order.SystemRefundOrderId)) {
        order.payEx = '(有退款)'
      }
      var tuan_type = order.TuanType == 2 ? '拼团' : order.TuanType == 1 ? '团购' : '秒杀'
      order.tuanTypeName = tuan_type
      order.createTime = common.dateFormat(new Date(order.CreateTimestamp * 1000), 'yyyy-MM-dd HH:mm:ss') //商场电话
      if (!common.isNullOrEmpty(data.Phone) && order.OrderStatus != 10) {
        data.phone = data.Phone
      }
      for (var i in orders) {
        var icontext, cardtype
        switch (orders[i].CardVoucherTypeShort) {
          case '代':
            cardtype = 1
            icontext = '代金券'
            break
          case '折':
            cardtype = 2
            icontext = '折扣券'
            break
          case '兑':
            cardtype = 3
            icontext = '兑换券'
            break
          case '惠':
            cardtype = 4
            icontext = '优惠券'
            break
          case '停':
            cardtype = 5
            icontext = '停车券'
            break
          case '团':
            cardtype = 7
            icontext = '团购券'
            break
          case '入':
            cardtype = 7
            icontext = '入场券'
            break
        }
        orders[i].icontext = icontext
        orders[i].cardtype = cardtype
      }
      self.setData({
        orderData: {
          IsOpenBuyerMsg: data.IsOpenBuyerMsg,
          Order: order,
          GoodsInfos: orders,
          phone: data.phone,
        },
      })
      //self.getCanvasImg();
      if (order_status == '待支付') {
        self.handleInterval()
        //self.countdown(+new Date(order.ExpireTimestamp * 1000));
      }
    },
    //处理券组件数据
    handleQuanData(data, order_status) {
      var GoodsInfos = data.GoodsInfos
      console.log('order_status = ' + order_status)
      if (order_status == '已支付') {
        if (this.data.orderData.Order.TuanType == 2 && this.data.orderData.Order.GroupId > 0 && this.data.orderData.Order.GroupStatus != 40) {
          let quanList = GoodsInfos.map(item => {
            return {
              ID: item.CouponPutId,
              showCustomText: true,
              quanText: `X${data.Order.Count || 1}`,
            }
          })
          this.setData({
            customQuanData: {
              maxDisplay: 2, //最大展示条数
              quanList,
            },
          })
        } else {
          let quanList = GoodsInfos.map(item => {
            return {
              ID: item.CouponPutId,
              showCustomText: true,
              quanText: `X${data.Order.Count || 1}`,
            }
          })
          this.setData({
            customQuanData: {
              BusinessIDList: (GoodsInfos && GoodsInfos.length > 0 && GoodsInfos[0].BusinessIDList) || [],
              showCustomCode: true,
              pageRef: this,
              pageUrl: this.pageUrl,
              maxDisplay: 2,
              longTouch: true,
              quanList,
            },
          })
        }
        console.log(JSON.stringify(this.data.customQuanData))
      } else {
        let quanList = GoodsInfos.map(item => {
          return {
            ID: item.CouponPutId,
            showCustomText: true,
            quanText: `X${data.Order.Count || 1}`,
          }
        })
        this.setData({
          customQuanData: {
            maxDisplay: 2, //最大展示条数
            quanList,
          },
        })
        console.log(JSON.stringify(this.data.customQuanData))
      }
    },
    handelDetailGoods: function(data) {
      if (data != null && data.length > 0) {
        let quanList = data.map(item => {
          return {
            ID: item.CouponPutId,
            showCustomText: true,
            quanText: 'X1',
          }
        })
        this.setData({
          customQuanData: {
            maxDisplay: 2, //最大展示条数
            quanList,
          },
        })
      }
    },
    createPayOrder: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        SSL: true,
        Id: self.data._oid,
      }
      // var paybtn = $('#paybtn');
      // if (paybtn[0].committing) return false;
      // paybtn[0].committing = true;
      // paybtn.css("background-color", "#cccccc !important");
      self.setData({
        payButtonStatus: false,
        //payBtnClass:'"background-color", "#cccccc !important"',
      })
      common.invokeAPI(self.domain + 'Order/CreatePayOrder', postData, {
        successCallback: function(res) {
          if (res != null && res.m == 1) {
            var payUrl = self.domain + 'a/pay/' + getApp().globalData.mallId + '/Pay/PayOrder?id=' + self.data._oid //支付页
            common.goRoutePage(payurl)
          } else {
            self.setData({
              btnTitle: '去支付',
            })
            // paybtn[0].committing = false;
            // paybtn.removeAttr("style");
          }
        },
        errorCallback: function(res) {
          self.setData({
            btnTitle: '去支付',
          })
          // paybtn[0].committing = false;
          // paybtn.removeAttr("style");
        },
      })
    },
    //打电话
    callPhone: function(e) {
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.tel,
      })
    },
    //券码展示
    codeBtnClicked: function(e) {
      let self = this
      self.setData({
        showCodeToast: true,
        toastCodeData: e.currentTarget.dataset,
      })
    },
    confirm: function() {
      let self = this
      self.setData({
        showCodeToast: false,
        toastCodeData: '',
      })
      self.getdata()
    },

    //倒计时处理
    countdown: function() {
      //obj:dom对象 end:过期时间
      let self = this
      var end = +new Date(self.data.orderData.Order.ExpireTimestamp * 1000)
      var now = +new Date()
      if (now < end) {
        var leftTime = parseInt((end - now) / 1000)
        var s = leftTime % 60 //秒
        var m = parseInt(leftTime / 60) //分
        self.setData({
          time: {
            m: m,
            s: s,
          },
        })
      } else {
        clearInterval(self.data.setTimeInterval)
        wx.showModal({
          title: '订单已经取消，请重新下单',
          showCancel: false,
          // cancelText:"取消",
          confirmText: '确定',
          success: function(res) {
            wx.navigateBack({})
            //self.getdata();
          },
        })
      }
    },
    //处理定时器
    handleInterval: function() {
      if (this.data.orderData.Order == null || this.data.orderData.Order.OrderStatus != 10) {
        return
      }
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
    async paytabHandle() {
      if (this.data.orderData.Order.TuanType == 2) {
        await this.requestSubscribeMessageByMsgkey(102)
        this.paytab()
      } else {
        this.paytab()
      }
    },
    //弹框
    paytab: function() {
      let self = this
      if (self.data.orderData.Order.TuanType == 2 && self.data.orderData.Order.GroupId > 0) {
        let now = Date.now()
        console.log(JSON.stringify(this.data.groupDetail))
        let expireTime = this.data.groupDetail.ExpireTime * 1000
        let isMaster = this.data.groupDetail.IsMaster
        console.log(now)
        console.log(expireTime)
        if (now >= expireTime && !isMaster) {
          common.showToast('拼单已过期，请重新下单')
          return
        }
      }
      console.log('ishow = ' + this.data.isShow)
      self.popPay.accquireOrderInfo(this.data.orderData.Order.PayOrderId)
      this.setData({
        isShow: true,
      })
    },
    closepal: function() {
      this.setData({
        isShow: false,
      })
    },

    cancelOrderShow: function() {
      this.setData({
        cancelOrderShow: true,
      })
    },

    cancelOrder: function() {
      let self = this
      var postData = {
        MallId: getApp().globalData.mallId,
        OrderId: this.data._oid,
      }
      common.invokeAPI(api.ApiRootUrl_Tuan + 'Order/CancelOrder', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            if (res.d.OrderCanceled == true) {
              self.setData({
                btnTitle: '',
              })
              self.getdata()
            }
          }
        },
        errorCallback: function(res) {
          common.showToast(res.e)
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(option) {
      console.log('onLoadonLoadonLoadonLoad', this)
      this.setData({
        _oid: option.oid,
        jifen: getApp().globalData.jifen,
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      //this.getdata();
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.getdata()
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
        timer: 0,
      })
      clearInterval(this.data.setPinInterval)
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.setData({
        intervalStarted: false,
        timer: 0,
      })
      clearInterval(this.data.setPinInterval)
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
    canvasT() {
      if (!this.data.posterCanShare) {
        return
      }
      var that = this
      var context = wx.createCanvasContext('myCanvas')
      wx.canvasToTempFilePath({
        x: 0,
        y: 0,
        width: 320,
        height: 360,
        destWidth: 300 * 3,
        fileType: 'jpg',
        destHeight: 337.5 * 3,
        canvasId: 'myCanvas',
        success(res) {
          that.setData({
            imgUrl: res.tempFilePath,
          })
          //判断用户是否授权"保存到相册"
          wx.getSetting({
            success(res) {
              //没有权限，发起授权
              if (!res.authSetting['scope.writePhotosAlbum']) {
                wx.authorize({
                  scope: 'scope.writePhotosAlbum',
                  success() {
                    //用户允许授权，保存图片到相册
                    that.saveFile()
                  },
                  fail() {
                    //用户点击拒绝授权，跳转到设置页，引导用户授权
                    common.showToast('图片保存失败，请开启图片保存权限')

                    wx.openSetting({
                      success() {
                        wx.authorize({
                          scope: 'scope.writePhotosAlbum',
                          success() {
                            that.saveFile()
                          },
                        })
                      },
                    })
                  },
                })
              } else {
                //用户已授权，保存到相册
                that.saveFile()
              }
            },
          })
          //that.saveFile()
        },
        complete(res) {
          console.log(res)
        },
        fail(err) {
          console.log('')
        },
      })
    },
    //保存文件
    saveFile() {
      var that = this
      // console.log(that.data.imgUrl);
      wx.getImageInfo({
        src: that.data.imgUrl,
        fail(err) {
          console.log(err)
        },
        success(res) {
          console.log(res)
          wx.saveImageToPhotosAlbum({
            filePath: res.path,
            success: function(data) {
              wx.showToast({
                title: '保存成功',
                icon: 'success',
                duration: 2000,
              })
            },
            fail: function(err) {
              console.log(err)
              if (err.errMsg === 'saveImageToPhotosAlbum:fail auth deny') {
                console.log('当初用户拒绝，再次发起授权')
                common.showToast('图片保存失败，请开启图片保存权限')

                wx.openSetting({
                  success(settingdata) {
                    console.log(settingdata)
                    if (settingdata.authSetting['scope.writePhotosAlbum']) {
                      console.log('获取权限成功，给出再次点击图片保存到相册的提示。')
                    } else {
                      console.log('获取权限失败，给出不给权限就无法正常使用的提示')
                    }
                  },
                })
              }
            },
            complete(res) {
              console.log(res)
            },
          })
        },
      })
    },
    canvasIdErrorCallback: function(e) {
      console.error(e.detail.errMsg)
    },
    getCanvasImg: function() {
      var that = this
      let tuanDetail = this.data.orderData.Order
      console.log(tuanDetail.qrShare)
      // 使用 wx.createContext 获取绘图上下文 context
      // 先下载文件
      let qr = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: tuanDetail.qrShare,
          success(res) {
            that.setData({
              qrImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      let img = new Promise(function(resolve, reject) {
        wx.downloadFile({
          url: tuanDetail.bigImageShare,
          success(res) {
            that.setData({
              goodsImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      }).catch(err => {
        console.log(err)
      })

      let logo = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall/7awb17e8-67d8-48f0-a914-d814eb01104e.png',
          success(res) {
            that.setData({
              logoImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      })

      let rightImg = new Promise((resolve, reject) => {
        wx.downloadFile({
          url: 'https://i1.mallcoo.cn/sp_mall//61e2h58b-9ce1-499a-9866-79caf45ef2a7.png',
          success(res) {
            console.log('------')
            console.log(res)
            that.setData({
              rightImg: res.tempFilePath,
            })
            //现在可以画图了
            // that.drawImg();
            resolve()
          },
        })
      })
      Promise.all([qr, img, logo]).then(function(res) {
        that.drawImg()
      })
    },
    closepop: function() {
      this.setData({
        isShow: false,
      })
    },
    drawImg() {
      var ctx = wx.createCanvasContext('myCanvas')
      // ctx.setFillStyle('green')
      // ctx.fillRect(200, 0, 100, 20)
      ctx.setFillStyle('#FFFFFF')
      ctx.fillRect(0, 0, 320, 360)
      var that = this
      let tuanDetail = this.data.orderData.Order
      let tuanDetailRes = this.data.tuanDetailRes
      ctx.setFontSize(16)
      ctx.setFillStyle('#000')
      var { str1, str2 } = that.handleStr(tuanDetail.TuanName) //字符串处理
      ctx.fillText(str1, 10, 245)
      ctx.setFontSize(16)
      ctx.fillText(str2, 10, 270)
      ctx.setFontSize(14)
      ctx.setFillStyle('#aaa')
      ctx.fillText('拼单价格', 10, 305)
      ctx.setFontSize(16)
      ctx.setFillStyle('#ff8512')
      if (tuanDetailRes.showPriceOnly) {
        ctx.fillText('￥' + tuanDetailRes.GroupPrice, 67, 304) //价格传入
      } else {
        ctx.fillText(tuanDetailRes.payment, 67, 304) //价格传入
      }

      ctx.setFontSize(13)
      ctx.setFillStyle('#020202')
      ctx.fillText('长按识别右侧二维码', 10, 330)
      // //绘制右侧二维码
      ctx.drawImage(that.data.qrImg, 210, 255, 80, 80) //二维码
      ctx.drawImage(that.data.goodsImg, 10, 45, 300, 166) //商品图片
      ctx.drawImage(that.data.logoImg, 10, 5, 72, 30) //logo
      ctx.drawImage(that.data.rightImg, 100, 7, 210, 26) //右边图片
      // that.roundRectColor(ctx, 90, 5, 220, 30, 30)
      // ctx.setFontSize(14)
      // ctx.setFillStyle('#fff')
      // ctx.fillText('就等你了，赶快来参加拼单吧！', 105, 25)
      ctx.draw(true, function(e) {
        that.setData({
          posterCanShare: true,
        })
      })
    },
    handleStr(str) {
      let len = str.length
      let str1 = '',
        str2 = ''
      str1 = str.slice(0, 15)
      if (len > 25) {
        str2 = str.slice(16, 24) + '...'
      } else {
        str2 = str.slice(16)
      }
      return {
        str1,
        str2,
      }
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.closepal()
      let url = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + this.data.orderData.Order.TuanId //跳转链接;
      let canInvite = this.data.canInvite
      if (canInvite) {
        url += '&gid=' + this.data.orderData.Order.GroupId
      }
      return {
        title: this.data.shareData.Title,
        path: common.getShareUrl(url),
        imageUrl: this.data.shareData.Picture,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.Title,
        query: 'oid=' + this.data._oid + '&changeMid=' + getApp().globalData.mallId,
      }
    },

    //点击分享操作
    shareThis: function() {
      this.getCanvasImg()
      this.setData({
        beginShare: true,
      })
    },
    sharePoster: function() {
      this.setData({
        beginShare: false,
        isQrShow: true,
      })
    },
    closeQrSharePop: function() {
      this.setData({
        isQrShow: false,
      })
    },
    closeShare: function() {
      this.setData({
        beginShare: false,
      })
    },
    getTuanQrCodeConfig(tuanId) {
      common.invokeAPI(
        api.ApiRootUrl_Tuan + 'Enterprise/QueryEnterpriseConfig',
        {
          MallId: getApp().globalData.mallId,
          TuanId: tuanId,
          Channel: 1,
          DataSource: 10,
          PageLocation: 1, // 1：订单详情页
        },
        {
          successCallback: res => {
            if (res.m === 1 && res.d) {
              if (res.d.BusinessConfigId) {
                this.setData({
                  qrCodeConfig: {
                    businessConfigId: res.d.BusinessConfigId,
                    extend: {
                      codeType: 3,
                      codeTitle: res.d.Extend.MainTitle,
                      codeDesc: res.d.Extend.SubTitle,
                    },
                  },
                })
              }
            }
          },
        }
      )
    },
    handleOpenQrCode() {
      this.selectComponent('#mcQyCode').init(this.data.qrCodeConfig)
    },
    gotoDetail() {
      let url = this.domain + 'a/tuan/' + getApp().globalData.mallId + '/tuan/detail?tid=' + this.data.orderData.Order.TuanId //跳转链接;
      common.goRoutePage(url)
    },
  })
)
