const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderInfo: '',
      domain: `${getApp().globalData.domain}a/custom/`,
      orderListUrl: `${getApp().globalData.domain}a/custom/${
        getApp().globalData.mallId
      }/Lease/LeaseOrdersList`,
      h: '',
      m: '',
      s: '',
      hasEnd: false,
      isSuccess: false,
      errMsg: '',
      result: {},
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      const isSuccess = this.options.isSuccess
      const message = this.options.message
      this.setData({
        errMsg: message,
        isSuccess,
      })
      this.getLeaseOrderDetail()
    },
    makePhoneCall () {
      wx.makePhoneCall({
        phoneNumber: this.data.orderInfo.ServiceTel,
      })
    },

    goBack () {
      wx.navigateBack({
        delta: 1,
      })
    },
    goLeaseHome () {
      const url = `${getApp().globalData.domain}a/custom/${
        getApp().globalData.mallId
      }/rent/index`
      common.goRoutePage(url)
    },
    getLeaseOrderDetail () {
      const postData = {
        MallID: getApp().globalData.mallId, //商场ID
        OrderNo: this.options.orderNo,
      }
      common.invokeAPI(
        `${getApp().globalData.domain}api/custom/Lease/LeaseResult`,
        postData,
        {
          successCallback: res => {
            const orderInfo = res.d
            this.setData({
              orderInfo,
            })
            if (res.d.Status == 6) {
              this.countdown(res.d.TakeTime)
            } else {
              const url = `${getApp().globalData.domain}a/custom/${
                getApp().globalData.mallId
              }/Lease/LeaseOrdersList`
              common.goRoutePage(url)
            }
          },
        }
      )
    },
    countdown (end) {
      var _this = this
      end = end.replace(/-/g, '/')
      var now = +new Date()
      var endTime = +new Date(end)
      var leftTime = parseInt((endTime - now) / 1000)
      var s = leftTime % 60
      var m = parseInt((leftTime / 60) % 60)
      var h = parseInt((leftTime / 3600) % 24)

      if (h <= 0 && m <= 0 && s <= 0) {
        _this.setData({
          h: 0,
          m: 0,
          s: 0,
        })
        return
      }
      _this.setData({
        h,
        m,
        s,
      })
      setTimeout(function () {
        _this.countdown(end)
      }, 1000)
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {},
  })
)
