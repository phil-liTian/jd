// views/integralMall/order/index.js
const master = require("../../../../utils/app/master.js")
const common = require("../../../../utils/common.js")
const api = require("../../../../utils/config/api.js")
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      loading: true, // 加载状态
      pi: 1,
      pc: 1,
      ps: 10,
      // currentorderType: 0,//全部0:全部，1：待付款，2：待发货，3：待收货，4：已收货，5：待评价)
      airline: "", // 客服
      mallconfigdata: 0,
      orderStatus: 0,
      loadmsg: "加载中",
      dataNone: "none",
      _loadlist: true, // 是否加载列表，如果列表已到达尾部，不需要再加载
      listdata: [], // 列表数据
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight:
        getApp().globalData.windowHeight -
        (getApp().globalData.statusBarHeight + 44 * 3),
      expriemData: "",
      time: {}, // 倒计时时间
      dateNow: 0, // 服务器当前时间
      timeDiff: 0, // 服务器当前时间与手机当前时间差
      intervalStarted: false, // 定时器是否开启
      setTimeInterval: "",
      statusText: "", // 订单状态
      statusClass: "", // 订单状态颜色
      categories: [
        {
          Id: 0,
          Name: "全部",
        },
        {
          Id: "1",
          Name: "待付款",
        },
        {
          Id: "3",
          Name: "待收货",
        },
        {
          Id: "6",
          Name: "售后",
        },
        {
          Id: "4",
          Name: "已收货",
        },
        {
          Id: "5",
          Name: "待评价",
        },
      ],
      indexNum: 0,
      title: "",
      content: "",
      showCancel: false,
      alertOrderid: "", // 取消订单确认收货时候用到的orderid
      confirmType: 0, // 弹框类型 1 取消订单 2.确认收货，
      toastCodeData: {}, // 提货码数据
      showCodeToast: false, // 提货码弹框
      mnot: 0, // 其他页面跳转到订单列表的参数 分别对应categories的分类
      posterdata: {}, // 邀请好友信息
      isShowCoupoonCode: false,
      couponList: [],
      toastData: {},
      quanCode: {},
      codeJson: { codeHide: true }, // 享库存核销码
      xiangkucunCodeList: [],
      errorTipsShow: false,
      errorTips: {},
      bottomMenu: {
        ItemList: [
          {
            FontColor: "#666",
            PhotoWidth: "40",
            PhotoHeight: "40",
            Url: "",
            Name: "首页",
            Photo:
              "https://i1-crm-t.joycity.mobi/sp_mall/68t9sf47-3000-4b9b-b577-6b242d1ee159_40x40_1_0_80.png",
          },
          {
            PhotoWidth: "40",
            PhotoHeight: "40",
            Url: "",
            Name: "我的订单",
            Photo:
              "https://i1-crm-t.joycity.mobi/sp_mall/69t4se53-6e6e-4e95-89f7-06089b372264_40x40_1_0_80.png",
          },
          {
            FontColor: "#666666",
            PhotoWidth: "40",
            PhotoHeight: "40",
            Url: "",
            Name: "个人中心",
            Photo:
              "https://i1-crm-t.joycity.mobi/sp_mall/61tas470-eaae-498c-9cf8-54553dc66d2e_40x40_1_0_80.png",
          },
        ],
        BgColor: "",
        FontColor: "",
      },
    },
    handleRefresh() {
      this.setData({
        listdata: [],
        pi: 1,
      })
      this.getList()
    },

    handleLoadMore() {
      this.getList()
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.pullDownComponent = this.selectComponent("#pulldown")
      this.setData({
        mnot: common.isNullOrEmpty(options._mnot) ? 0 : options._mnot,
      })
      this.setData({
        jifen: getApp().globalData.jifen,
        windowHeight:
          getApp().globalData.windowHeight -
          (getApp().globalData.statusBarHeight + 44 * 3) -
          (getApp().globalData.isIos ? 44 : 0),
      })
    },
    goOrderdetail(e) {
      //去订单详情页
      let itemdata = e.currentTarget.dataset.itemlist
      let mallID = itemdata.MallID
      let type = e.currentTarget.dataset.type || ""
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      if (type == "express") {
        common.goRoutePage(itemdata.urlExpressList)
      } else if (type === "comment") {
        common.goRoutePage(itemdata.commenturl)
      } else {
        common.goRoutePage(itemdata.orderhref)
      }
    },

    goshopURL: function(e) {
      let shopId = e.currentTarget.dataset.shopid
      let itemdata = e.currentTarget.dataset.itemdata
      let ordertype = itemdata.Ordertype
      let mallID = itemdata.MallID
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      let url = `${this.domain}a/shopping/${
        getApp().globalData.mallId
      }/product/list?cateID=""&shopID=${shopId}`
      if (ordertype == 3) {
        // 外卖订单
        url = `${this.domain}a/custom/${
          getApp().globalData.mallId
        }/foodorder/index?id=${shopId}`
      }

      common.goRoutePage(url)
    },
    getList: function() {
      // first:是否初次加载
      let self = this
      self.pullDownComponent.loadingStatus(1)
      var postData = {
        _mid: getApp().globalData.mallId,
        pi: self.data.pi,
        ps: self.data.ps,
        orderType: self.data.orderStatus,
      }
      self.setData({
        loading: true,
      })
      wx.showLoading({
        mask: true,
        title: "加载中...",
      })
      var url = `${api.ApiRootUrl_Shopping}order/GetList?_mid=${
        getApp().globalData.mallId
      }&pi=${self.data.pi}&ps=${self.data.ps}&orderType=${
        self.data.orderStatus
      }&PageType=1`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()

            if (!common.isNullOrEmpty(res.d)) {
              let result = res.d
              self.handel(result)
              self.data.pi += 1
              self.pullDownComponent.loadingStatus(
                2,
                result.length === self.data.ps,
              )
            } else {
              if (self.data.pi === 1) {
                self.setData({
                  list: [],
                })
              }
              self.pullDownComponent.loadingStatus(0, self.data.pi === 1)
            }
            self.setData({
              pi: self.data.pi,
              loading: false,
            })
          },
          errorCallback: function(err) {
            wx.hideLoading()
            common.showToast(err.e)
            self.pullDownComponent.loadingStatus(-1)
          },
        },
      )
    },
    handel: function(data) {
      let self = this
      // var bindButton = false;
      var list = self.data.listdata
      var itemlist = data
      let dateServer = +new Date(itemlist[0].ServerTime)
      let timeDiff = Date.now() - dateServer
      // console.log(JSON.stringify(result));
      self.setData({
        timeDiff: timeDiff,
        dateNow: Date.now() - timeDiff,
      })
      for (var i in itemlist) {
        var orderhref = ""
        var remaintime = +new Date(itemlist[i].PayRemainTime)
        if (itemlist[i].OrderStatus == 1) {
          orderhref = `${self.domain}a/shopping/${
            getApp().globalData.mallId
          }/Order/Detail?orderTradeId=${itemlist[i].OrderTradeID}`
        } else {
          orderhref = `${self.domain}a/shopping/${itemlist[i].MallID}/Order/Detail?orderId=${itemlist[i].ID}`
        }

        itemlist[i].orderhref = orderhref
        // 聚合售后内容
        // var urlApplyRefund ='';
        // var refundBtnDesc ='';
        // var urlApplyRefundDetail ='';
        for (var j in itemlist[i].ShopIDList) {
          var ShopID = itemlist[i].ShopIDList[j]
          var couponlist = []
          var couponlength = 0
          itemlist[i].isShowNewCoponCode = false
          for (var m in itemlist[i].ShopOrderDetailDic[ShopID]) {
            var orderDetail = itemlist[i].ShopOrderDetailDic[ShopID][m]
            var urlold = "i1.mallcoo.cn/"
            var url = orderDetail.Photo
            url = common.isNullOrEmpty(url) ? "" : url
            if (url.indexOf(urlold) != -1) {
              url = url.substring(url.indexOf(urlold) + urlold.length)
            }
            orderDetail.ShopName = common.isNullOrEmpty(orderDetail.ShopName)
              ? ""
              : orderDetail.ShopName
            orderDetail.img = common.formatImgUrl(
              url,
              71 * 2,
              65 * 2,
              1,
              80,
              "jpg",
            )
            orderDetail.Price = parseFloat(orderDetail.Price).toFixed(2)
            orderDetail.Bonus = orderDetail.Bonus
            orderDetail.PropertyValueNamesNew =
              orderDetail.PropertyValueNames.indexOf(",") > -1
                ? orderDetail.PropertyValueNames.replace(",", " ; ")
                : orderDetail.PropertyValueNames
            if (
              itemlist[i].IsCouponOrder &&
              !itemlist[i].IsAllRefund &&
              orderDetail?.BusinessIDList?.length
            ) {
              itemlist[i].isShowNewCoponCode = true
              couponlength += orderDetail.BusinessIDList.length
              couponlist.push({
                title: orderDetail.PropertyValueNames,
                coupon: {
                  BusinessIDList: orderDetail.BusinessIDList,
                  showCustomCode: true,
                  pageRef: self,
                  pageUrl: self.pageUrl,
                  maxDisplay: "",
                  isOnlyQuanToast: false,
                  // quanList
                },
              })
            } else {
              itemlist[i].isShowNewCoponCode = false
            }
          }
          couponlist.forEach(item => {
            item.coupon.isOnlyQuanToast = couponlength > 1 ? false : true
          })
          itemlist[i].couponList = couponlist
        }
        itemlist[i].TotalPrice = parseFloat(itemlist[i].TotalPrice).toFixed(2)
        itemlist[i].TotalPoints = itemlist[i].TotalPoints
        itemlist[i].PostFee = parseFloat(itemlist[i].PostFee).toFixed(2)
        if (
          itemlist[i].ExpressComCode != null &&
          itemlist[i].ExpressComCode != "" &&
          itemlist[i].ExpressNumber != null &&
          itemlist[i].ExpressNumber != ""
        ) {
          var urlExpressList = `${self.domain}a/shopping/${itemlist[i].MallID}/Express/ExpressList?orderId=${itemlist[i].ID}`
          itemlist[i].urlExpressList = urlExpressList
        }
        var commenturl = ""
        if (itemlist[i].OrderStatus == 8 && !itemlist[i].IsComment) {
          commenturl = `${self.domain}a/shopping/${itemlist[i].MallID}/Product/CommentAdd?orderId=${itemlist[i].ID}`
        }
        itemlist[i].commenturl = commenturl
        var dealStatusClass = ""
        switch (itemlist[i].OrderStatus) {
          case 1: // 待支付
            dealStatusClass = "waitpay"
            break
          case 2: // 2已经支付 4已经发货
          case 4:
            dealStatusClass = "waitreceiv"
            break
          case 5: // 5退款申请中 退款审核失败
            dealStatusClass = "aftersale"
            break
        }
        if (
          (itemlist[i].OrderStatus == 2 ||
            itemlist[i].OrderStatus == 3 ||
            itemlist[i].OrderStatus == 4) &&
          itemlist[i].GroupOrderStatus == 3
        ) {
          dealStatusClass = "haspayed"
        }
        if (itemlist[i].OrderType == 2) {
          if (
            itemlist[i].OrderStatus == 2 &&
            itemlist[i].GroupOrderStatus == 2
          ) {
            // 黄色
            dealStatusClass = "waitreceiv"
          } else if (
            itemlist[i].GroupOrderStatus == 4 &&
            (itemlist[i].OrderStatus == 3 || itemlist[i].OrderStatus == 2) &&
            (itemlist[i].IsRefunding == true ||
              (itemlist[i].IsAllRefund == true &&
                itemlist[i].IsRefunding == false))
          ) {
            // 红色
            dealStatusClass = "aftersale"
          } else if (
            itemlist[i].GroupOrderStatus == 3 &&
            (((itemlist[i].orderStatus == 2 || itemlist[i].orderStatus == 3) &&
              itemlist[i].IsRefund == false &&
              itemlist[i].IsRefunding == false) ||
              itemlist[i].orderStatus == 4)
          ) {
            // 绿色
            dealStatusClass = "haspayed"
          }
        }
        itemlist[i].dealStatusClass = dealStatusClass

        // 再次购买跳转到
        // itemlist[i].buyagainurl = '';
        list.push(itemlist[i])
      }
      let isHandeltime = list.some(item => {
        return item.OrderStatus == 1
      })
      if (isHandeltime) {
        self.handleInterval()
      }

      self.setData({
        listdata: list,
      })
    },
    onlyShowQuanCodeToast: function(e) {
      var quandata = e.detail
      this.setData({
        isOnlyQuanToast: quandata.isRealyOnlyShowQuanToast,
      })
      this.showToastCopon({
        detail: quandata,
      })
    },
    isShowOringalToast: function(e) {
      this.setData({
        isOnlyQuanToast: e.detail,
      })
      if (!e.detail) {
        this.setData({
          isShowCoupoonCode: true,
        })
      }
    },
    showToastCopon: function(e) {
      this.setData({
        toastData: e.detail,
      })
    },
    // 享库存兑换码
    xiangkucunCouponCode(e) {
      let itemdata = e.currentTarget.dataset.item
      if (!common.isNullOrEmpty(itemdata)) {
        // 多个券码弹框点击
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
              item.barCodeUrl = `${getApp().globalData.domain}a/home/${
                getApp().globalData.mallId
              }/service/CreateBarCode?code=${item.Code}&w=710&h=140`
              item.qrCodeUrl = `${getApp().globalData.domain}a/home/${
                getApp().globalData.mallId
              }/service/CreateQrCode?code=${item.Code}&w=440&h=440`
              let statusname = ""
              item.codeDisable = true
              if (item.Status == 1) {
                statusname = "已核销"
              } else if (item.Status == 2) {
                statusname = "已退款"
              } else {
                item.codeDisable = false
              }
              item.statusname = statusname
              item.Photo = common.formatImgUrl(
                item.Photo,
                160,
                160,
                1,
                80,
                "jpg",
              )
              item.timeS = `${common.dateFormat(
                item.StartTime,
                "MM-dd HH:ss",
              )}-${common.dateFormat(item.EndTime, "MM-dd HH:ss")}`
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
    codeClose() {
      this.setData({
        "codeJson.codeHide": true,
      })
    },

    // 兑换码
    couponCode: function(e) {
      let self = this
      let itemdata = e.currentTarget.dataset.itemdata
      let mallID = itemdata.MallID
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      var couponlist = itemdata.couponList
      this.setData({
        couponList: couponlist,
      })
      if (!couponlist[0].coupon.isOnlyQuanToast) {
        this.setData({
          isShowCoupoonCode: true,
        })
      }
    },
    // 提货券
    pickUpCode: function(e) {
      let self = this
      let itemdata = e.currentTarget.dataset.itemdata
      let mallID = itemdata.MallID
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      var oid = itemdata.ID
      self.setData({
        showCodeToast: true,
      })
      var url = `${api.ApiRootUrl_Shopping}Coupon/GetCoupon?_mid=${
        getApp().globalData.mallId
      }&oid=${oid}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d && res.d.Coupon) {
              var data = res.d.Coupon
              // self.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + qrCode + "&w=440&h=440"
              data.VCode_href = `${self.domain}a/home/${
                getApp().globalData.mallId
              }/service/CreateQrCode?code=${data.VCode}&w=440&h=440`
              self.setData({
                toastCodeData: data,
              })
            }
          },
        },
      )
    },
    // 获取商场客服配置
    getMallConfig: function() {
      let self = this
      // var postData = { id: self.data.id, _mid: getApp().globalData.mallId };
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}Config/GetMallConfigByMallID?_mid=${
          getApp().globalData.mallId
        }`,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              if (
                !common.isNullOrEmpty(res.d.CustServiceStatus) &&
                res.d.CustServiceStatus == 1
              ) {
                self.setData({
                  airline: `${self.domain}a/shopping/${
                    getApp().globalData.mallId
                  }/CustomerService`,
                  mallconfigdata: res.d.CustServiceStatus,
                })
              }
            }
          },
        },
      )
    },
    // 取消订单跟确认收货弹框
    hideRefuseConModal: function(e) {
      let self = this
      if (e.type == "cancelCallBack") {
        self.setData({
          showCancel: false,
        })
        return
      }
      if (self.data.confirmType == 2) {
        // 确认收货
        var orderTradeId = self.data.alertOrderid
        var url = `${api.ApiRootUrl_Shopping}Order/ConfirmReceive?_mid=${
          getApp().globalData.mallId
        }&orderId=${orderTradeId}`
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function(res) {
              if (res.m == 1) {
                wx.showToast({
                  title: "确认收货成功",
                  icon: "",
                  image: "",
                  duration: 10,
                  mask: true,
                  success: function(res) {
                    self.setData({
                      _loadlist: true,
                      dataNone: "none",
                      pi: 1,
                      ps: 10,
                      loadmsg: "",
                      listdata: [], // 清空列表
                      confirmType: 0,
                      showCancel: false,
                    })
                    self.getList(true)
                  },
                  fail: function(res) {},
                  complete: function(res) {},
                })
                // dialog("取消成功", function () {
                // 	orderList.initData();
                // });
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
        var url = `${api.ApiRootUrl_Shopping}Order/CancelOrder?_mid=${
          getApp().globalData.mallId
        }&orderTradeId=${orderTradeId}`
        common.invokeAPI(
          url,
          {},
          {
            successCallback: function(res) {
              if (res.m == 1) {
                wx.showToast({
                  title: "取消成功",
                  icon: "",
                  image: "",
                  duration: 10,
                  mask: true,
                  success: function(res) {
                    self.setData({
                      _loadlist: true,
                      dataNone: "none",
                      pi: 1,
                      ps: 10,
                      loadmsg: "",
                      listdata: [], // 清空列表
                      confirmType: 0,
                      showCancel: false,
                    })

                    self.getList(true)
                  },
                  fail: function(res) {},
                  complete: function(res) {},
                })
                // dialog("取消成功", function () {
                // 	orderList.initData();
                // });
              } else {
                common.showToast(res.e)
                // dialog(res.e);
              }
            },
          },
        )
      }
    },
    // 确认收货
    confirmReceive: function(e) {
      var self = this
      let itemdata = e.currentTarget.dataset.itemdata
      let mallID = itemdata.MallID
      var orderTradeId = itemdata.ID
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      self.setData({
        showCancel: true,
        title: "提示",
        content: "确认已收货？",
        confirmType: 2,
        alertOrderid: orderTradeId,
      })
    },
    // 取消订单
    btnCanleOrder: function(e) {
      var self = this
      var itemlist = e.currentTarget.dataset.itemlist
      var orderTradeId = itemlist.OrderTradeID
      var mallID = itemlist.MallID
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      self.setData({
        showCancel: true,
        title: "提示",
        content: "确认取消订单？",
        confirmType: 1,
        alertOrderid: orderTradeId,
      })
    },
    // 再次购买
    buyagain: function(e) {
      let self = this
      let itemdata = e.currentTarget.dataset.itemdata
      let ordertype = itemdata.Ordertype
      var shopOderDetailList = e.currentTarget.dataset.shopitem
      var oderShoplist = []
      let mallID = itemdata.MallID
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      for (var i in shopOderDetailList) {
        var data = shopOderDetailList[i]
        var listdata = {
          propertyValueIds: data.PropertyValueIds,
          productId: data.ProductID,
          quantity: data.Quantity,
        }
        oderShoplist.push(listdata)
      }

      var url = `${api.ApiRootUrl_Shopping}Userinfo/AddShoppingCartBatch?_mid=${
        getApp().globalData.mallId
      }&sid=${shopOderDetailList[0].ShopID}&itemsStr=${JSON.stringify(
        oderShoplist,
      )}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(result) {
            if (result.m == 1) {
              if (ordertype == 3) {
                // 外卖订单需要跳转到外卖平台
                common.goRoutePage(
                  `${self.domain}a/custom/${
                    getApp().globalData.mallId
                  }/foodorder/index?id=${shopOderDetailList[0].ShopID}`,
                )
                return
              }
              common.goRoutePage(
                `${self.domain}a/shopping/${
                  getApp().globalData.mallId
                }/user/shoppingcart`,
              )
            } else {
              let content = common.isNullOrEmpty(result?.e)
                ? "购买失败请重试"
                : result.e
              let title = ""
              if (result.m == 50004) {
                title = "本商品仅限以下会员卡等级购买"
              }
              self.setData({
                errorTipsShow: true,
                errorTips: { content: content, title: title },
              })
            }
          },
          errorCallback: function(res) {
            let content = common.isNullOrEmpty(res?.e)
              ? "购买失败请重试"
              : res.e
            let title = ""
            if (res.m == 50004) {
              title = "本商品仅限以下会员卡等级购买"
            }
            self.setData({
              errorTipsShow: true,
              errorTips: { content: content, title: title },
            })
          },
        },
      )
    },
    errconfirmFuc() {
      this.setData({
        errorTipsShow: false,
      })
    },
    // 处理定时器
    handleInterval: function() {
      if (this.data.listdata == null || this.data.listdata.length == 0) {
        return
      }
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
    countdown: function() {
      let list = this.data.listdata
      let self = this
      // var now = +new Date();
      let dateNow = +new Date() - self.data.timeDiff // +new Date();// +new Date(order.ServiceTimestamp * 1000);//ServiceTimestamp +new Date();
      if (list.length == 0) return
      for (var i in list) {
        var order = list[i]
        switch (order.OrderStatus) {
          case 1: // 待支付
            var exprietime = +new Date(order.PayRemainTime)
            var severtime = +new Date(order.ServerTime)
            console.log(`剩余时间${(exprietime - dateNow) / 1000}`)
            if (dateNow < exprietime) {
              order.statusText = "待支付"
              order.statusClass = "cor-blue"
              var leftTime = (exprietime - dateNow) / 1000
              var s = parseInt(leftTime % 60) // 秒
              var m = parseInt((leftTime / 60) % 60) // 分
              let time = {
                minute: m,
                second: s,
              }
              order.time = time
              // dateNow += 1000;
            } else {
              // self.getList();
              // clearInterval(self.data.setTimeInterval)
              // list.splice(i,1);
              ;(order.OrderStatus = 12),
                (order.OrderStatusName = "交易关闭"),
                (order.dealStatusClass = "")
            }

            break
        }
        list[i] = order
      }

      if (list.length > 0) {
        this.setData({
          listdata: list,
          dateNow: dateNow,
        })
      } else {
        this.setData({
          loadmsg: "",
          dataNone: "display",
        })
      }
    },

    // 订单状态按钮点击
    orderstateBtnClicked: common.throttle(function(e) {
      var self = this
      var navigitionIndex =
        e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      var status = self.data.categories[navigitionIndex].Id
      this.setData({
        indexNum: navigitionIndex,
        orderStatus: status,
        _loadlist: true,
        dataNone: "none",
        pi: 1,
        ps: 10,
        loadmsg: "",
        listdata: [], // 清空列表
      })
      if (e != undefined) {
        this.getList(true)
      }
    }, 300),
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      console.log("onShow")
      this.pullDownComponent.pullDownScrollTop()
      this.getMallConfig()
      this.setData({
        indexNum: this.data.mnot,
        orderStatus: this.data.categories[this.data.mnot].Id,
        _loadlist: true,
        dataNone: "none",
        pi: 1,
        ps: 10,
        loadmsg: "",
        listdata: [], // 清空列表
      })
      this.getList(true)
      if (this.data.listdata != null && this.data.listdata.length > 0) {
        let timeDiff = this.data.timeDiff
        let dateNow = Date.now() - timeDiff
        this.setData({
          dateNow: dateNow,
        })
        this.handleInterval()
      }
      // this.getList(true);
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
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

    // 关闭
    closepal: function() {
      this.setData({
        isShowpop: false,
      })
    },
    // 邀请好友
    sharepop: function(e) {
      let itemdata = e.currentTarget.dataset.item
      let mallID = itemdata.MallID
      // 切换商场id
      if (mallID != getApp().globalData.mallId) {
        getApp().setMallId(mallID)
        common.switchMall()
        common.setCookie("selectMallId", mallID)
      }
      self.setData({
        posterdata: {
          Bonus: itemdata.InvitePoint,
          SkuPrice: itemdata.InvitePrice,
          MarketPrice: itemdata.InviteMarketPrice,
          Name: itemdata.OrderDetailSModelList[j].ProductName, // 商品名称
          goodsImg: common.formatImgUrl(url, 750, 750, 4, 80, "jpg"), // 商品图片
          miniQrcode: `${
            api.ApiRootUrl_LiteApp
          }WxMiniAppCode/GetWxaShortCodeV2?appId=${
            getApp().globalData.appId
          }&path=${encodeURIComponent(miniurl)}&mallId=${
            getApp().globalData.mallId
          }`,
          bImg:
            "https://i1.mallcoo.cn/sp_mall/6fnc1aad-454f-40ff-8462-5a962b4a222e.png", // 爆款图标
          shopID: itemdata.OrderDetailSModelList[j].ShopID, // 商户id
        },
      })
    },
    onShareTimeline: function() {
      return {
        title: this.data.resultData.GProductDetail.ProductName,
      }
    },
  }),
)
