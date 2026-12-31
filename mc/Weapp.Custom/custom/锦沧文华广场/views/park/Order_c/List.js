var util = require('../utils/util.js')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      pid: -1, //车场id
      headTitle: '缴费记录',
      navigationBarHeight: 64 + 40 + 49, //(getApp().globalData.statusBarHeight + 49+40),
      windowHeight: '',
      pageIndex: 1,
      pageSize: 10,
      hasData: false, //是否有数据
      loadData: true, //是否加载数据，如果已到达尾部，不需要再加载
      loading: false, //加载状态
      loadText: '加载中',
      showLoadText: true,
      orderList: [], //订单列表数据
      isNormal: false,
      invoiceType: 0,
      //埋点信息
      _st_data: {
        _cp: 'Order/List',
        _tit: '缴费记录',
      },
      shareData: {
        ShareTitle: '缴费记录',
      },
      menuBottom: 'bottom:49px;',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var self = this
      self.setData({
        mallID: getApp().globalData.mallId,
        pid: options.pid || 0,
      })
      self.getInvocieSet()
    },
    //查询列表
    getList: function() {
      let self = this
      if (!self.data.loadData) {
        return
      }
      var postData = {
        MallID: getApp().globalData.mallId,
        pageIndex: self.data.pageIndex,
        pageSize: self.data.pageSize,
        UUID: common.getLigthUID(),
      }

      self.setData({
        loading: true,
      })

      util
        .invokeAPI_Util(util.apiPrefix('/ParkFee/GetParkFeeOrderListNew'), postData)
        .then(res => {
          self.setData({
            loading: false,
          })

          let result = res.d
          //   result = [{
          //   Barcode: "",
          //   CreateTime: "2019-01-22 18:47:41",
          //   InvoiceStatus: false,
          //   Mobile: null,
          //   NeedPayAmount: 180.00,
          //   OrderID: 51711,
          //   OrderNo: "pko13413AA1000810012397",
          //   OrderPayStatus: 2,
          //   OrderStatus: true,
          //   OrderTradeNo: "tde_park0_13413AA1000810012397",
          //   ParkID: 5,
          //   ParkName: "猫酷测试车场",
          //   ParkOrderStatus: 3,
          //   ParkRefundStatus: 0,
          //   ParkingFee: 200.00,
          //   ParkingMinutes: 200,
          //   ParkingTotalFee: 1,
          //   PayChannel: 0,
          //   PayTime: "2019-01-22 18:47:41",
          //   PlateNo: "赣I88376"
          // }]
          var _pageIndex = self.data.pageIndex
          //没有数据
          if (result == null || result.length == 0) {
            self.setData({
              isNormal: true,
              loadData: false,
              loadText: '以上为全部',
              showLoadText: false,
            })
          } else {
            for (let i = 0; i < result.length; i++) {
              result[i].FreeAmount = parseFloat(util.priceToYuan(result[i].ParkingFee - result[i].NeedPayAmount))
              result[i].NeedPayAmount = util.priceToYuan(result[i].NeedPayAmount)
              if (result[i].PayTime) {
                result[i].PayTime = common.dateFormat(result[i].PayTime, 'yyyy-MM-dd HH:mm')
              }
            }
            console.log(result)
            var list = self.data.orderList.concat(result)
            if (result.length < self.data.pageSize) {
              self.setData({
                isNormal: true,
                hasData: true,
                orderList: list,
                loadData: false,
                loadText: '以上为全部',
              })
            } else {
              self.setData({
                isNormal: true,
                hasData: true,
                orderList: list,
                pageIndex: ++_pageIndex,
                //loadText: "点击查看18年9月-18年11月缴费记录",
              })
            }
          }
        })
        .catch(res => {
          wx.showToast({
            icon: 'none',
            title: '加载失败',
          })
          self.setData({
            loading: false,
          })
        })
    },
    getMore: function() {
      //wx.stopPullDownRefresh();
      if (!this.data.loading) {
        this.getList()
      }
    },
    //重置变量
    reset: function() {},
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {
      let that = this
      this.parkMenu = this.selectComponent('#parkMenu')
      setTimeout(() => {
        this.parkMenu
          .createSelectorQuery()
          .select('.global_nav')
          .boundingClientRect(rect => {
            console.log('rect', rect)
            if (rect != null && rect.height > 49) {
              that.setData({
                menuBottom: 'bottom:' + rect.height + 'px;',
              })
            }
          })
          .exec()
      }, 800)
      //this.getList();
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      // let token = common.getAuthToken();
      // this.data.IsLogin = !(token == undefined || token == null || String.prototype.trim.call(token) === "");
      // if (!this.data.IsLogin) {
      //   this.gotoLogin();
      //   return;
      // }
      this.getList()
    },
    getInvocieSet() {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
      }

      util
        .invokeAPI_Util(util.apiPrefix('/Invoice/InvoiceSet'), postData)
        .then(res => {
          if (res.m == 1 && res.d != null && res.d.InvoiceType != null) {
            self.setData({
              invoiceType: res.d.InvoiceType,
            })
          }
        })
        .catch(res => {})
    },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      this.getMore()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
  }),
)
