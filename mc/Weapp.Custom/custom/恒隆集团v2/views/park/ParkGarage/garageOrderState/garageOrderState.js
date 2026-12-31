// views/park/ParkFee/FeeDetails/FeeDetails.js
var util = require('../../utils/util.js')
const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      GarageNo: '',
      OrderID: '',
      OrderTime: '',
      OrderStatus: '',
      txtOrderStatus: '',
      waitTime: '',
      waitIntervalTimeId: '',
      requestIntervalId: '',
      //埋点信息
      _st_data: {
        _cp: 'ParkGarage/garageOrderState',
        _tit: '机械车库订单状态',
        _signid: 0,
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: async function(options) {
      clearInterval(this.data.waitIntervalTimeId)
      clearInterval(this.data.requestIntervalId)
      let GarageNo = options.garageNo
      let OrderID = options.orderID
      this.setData(
        {
          GarageNo,
          OrderID,
        },
        () => {
          this.getParkingSpaceOrderStatus()
        },
      )
      // let requestIntervalId = setInterval(() => {
      //   this.getParkingSpaceOrderStatus()
      // }, 30000)
      // this.setData({
      //   requestIntervalId
      // })
    },
    getParkingSpaceOrderStatus() {
      const curhandle = this
      let data = {
        GarageNo: curhandle.data.GarageNo,
        OrderNo: curhandle.data.OrderID,
        MallID: app.globalData.mallId,
        UID: common.getUid(),
      }
      //获取车库下单状态
      util
        .invokeAPI_Util(app.globalData.domain + 'api/custom/HL/GetParkingSpaceOrderStatus', data)
        .then(res => {
          if (res != null && res.d != null && res.m == 1) {
            let GarageNo = res.d.GarageNo
            let OrderTime = res.d.OrderTime
            let OrderStatus = res.d.OrderStatus
            let txtOrderStatus = res.d.txtOrderStatus
            this.setData({
              GarageNo,
              OrderTime,
              OrderStatus,
              txtOrderStatus,
            })
            wx.stopPullDownRefresh({})
            this.inntervalCountTime()
          }
        })
        .catch(res => {
          wx.stopPullDownRefresh({})
          console.log('GetParkingSpaceOrderStatus==error::::', res)
        })
    },
    inntervalCountTime: function() {
      let waitIntervalTimeId = setInterval(() => {
        this.countWaitTime()
      }, 1000)
      this.setData({
        waitIntervalTimeId,
      })
    },
    countWaitTime: function() {
      let startTime = new Date(this.data.OrderTime.replace('-', '/').replace('-', '/'))

      let nowTime = new Date()
      let ms = nowTime - startTime

      let waitTime = ''
      let ss = 1000
      let mi = ss * 60
      let hh = mi * 60
      let dd = hh * 24

      let day = parseInt(ms / dd)
      let hour = parseInt((ms - day * dd) / hh)
      let minute = parseInt((ms - day * dd - hour * hh) / mi)
      let second = parseInt(((ms - day * dd - hour * hh - minute * mi) * 1.0) / ss)
      // long milliSecond = ms - day * dd - hour * hh - minute * mi - second * ss;

      if (day > 0) {
        waitTime = day + '天' + hour + '小时' + minute + '分' + second + '秒'
      } else if (hour > 0) {
        waitTime = hour + '小时' + minute + '分' + second + '秒'
      } else if (minute > 0) {
        waitTime = minute + '分' + second + '秒'
      } else {
        waitTime = second + '秒'
      }
      this.setData({
        waitTime,
      })
    },
    gotoParking: function() {
      let url = app.globalData.domain + 'a/parking/' + app.globalData.mallId + '/Home'
      common.goRoutePage(url)
    },
    gotoContactOnline: function() {
      let url = app.globalData.domain + 'a/custom/' + app.globalData.mallId + '/HL/contactOnline?orderId=' + this.data.OrderID
      common.goRoutePage(url)
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: async function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      clearInterval(this.data.waitIntervalTimeId)
      clearInterval(this.data.requestIntervalId)
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      clearInterval(this.data.waitIntervalTimeId)
      clearInterval(this.data.requestIntervalId)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {
      this.getParkingSpaceOrderStatus()
    },
    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        path: shareUrl,
      }
    },
    onShareTimeline: function() {},
  }),
)
