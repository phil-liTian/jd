// views/mallcoopay/OrderList/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const util = require('../utils/util.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      searchStyle: 'top:' + (getApp().globalData.statusBarHeight + 44) + 'px',
      windowScrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      isPayShow: false,
      searchData: '',
      searchVal: '',
      list: [],
      // loading: true,
      // isOver: false,
      LastID: 0,
      Count: 10,
      mcConfirmName: '',
      isShow: false,
      mcConfirmTitle: '提示',
      mcConfirmContent: '',
      selectOrderID: 0,
      selectOrderIndex: 0,
      showClearBtn: false,
      interval: 1000,
      localStartTime: 0,
      count: 0,
      showLoginBtn: false,
      currentPageUrl: '',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.popPay = this.selectComponent('#popPay')
      this.pullDownComponent = this.selectComponent('#pulldown')
      if (!getApp().globalData.windowHeight || !getApp().globalData.statusBarHeight) {
        this.getSystemInfo()
      }
      this.setData({
        currentPageUrl: decodeURIComponent(options.pageUrl),
        showLoginBtn: !common.isLogin(),
      })
    },

    getSystemInfo() {
      try {
        const res = wx.getSystemInfoSync()
        this.setData({
          searchStyle: 'top:' + (res.statusBarHeight + 44) + 'px',
          windowScrollHeight: res.windowHeight - res.statusBarHeight - 44,
        })
      } catch (e) {
        // Do something when catch error
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.pullDownComponent.pullDownScrollTop()
      common.getLigthUID(() => {
        this.setData({
          LastID: 0,
        })
        this.addUuidInfo()
        this.getOrderList()
      })
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {
      this.destoryCountDown()
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this.destoryCountDown()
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
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {},

    addUuidInfo() {
      const postData = {
        MallID: getApp().globalData.mallId,
        UUID: common.getLigthUID(),
        UID: common.isLogin() ? common.getCookie('_uid') : 0,
      }
      common.invokeAPI(api.ApiRoutUrl_MallcooPay + 'MallPay/AddUuidInfo', postData, {
        successCallback: res => {},
      })
    },

    gotoLogin() {
      common.goAuthPage(this.data.currentPageUrl)
    },

    confirmCallBack(e) {
      let name = e.currentTarget.dataset.name
      if (name == 'orderCancel') {
        const { selectOrderID, selectOrderIndex } = this.data

        wx.showLoading({
          mask: true,
          title: '正在取消订单...',
        })

        common.getLigthUID(() => {
          const postData = {
            OrderID: selectOrderID,
            UUID: common.getLigthUID(),
          }

          common.invokeAPI(api.ApiRoutUrl_MallcooPay + 'MallPay/CancelOrder', postData, {
            successCallback: res => {
              wx.hideLoading()
              if (res.m == 1) {
                this.setData(
                  {
                    ['list[' + selectOrderIndex + '].isShow']: false,
                  },
                  () => {
                    setTimeout(() => {
                      this.setData({
                        LastID: 0,
                      })
                      this.getOrderList()
                    }, 300)
                  }
                )
              }
            },
            errorCallback: res => {
              wx.hideLoading()
              if (res.m == 1132) {
                wx.showToast({
                  icon: 'none',
                  duration: 2000,
                  mask: true,
                  title: '操作异常，该订单已取消，请勿重复操作！',
                })
                setTimeout(() => {
                  this.setData({
                    LastID: 0,
                  })
                  this.getOrderList()
                }, 2000)
              } else if (res.m == 1135) {
                this.setData({
                  isShow: true,
                  mcConfirmName: 'cancelOrderErrorTip',
                  mcConfirmTitle: '提订单取消失败示',
                  mcConfirmContent: '订单中选用的权益可能未被退回，请重试或联系商场服务人员',
                  btnType: 1,
                })
              }
            },
          })
        })
      } else if (name == 'cancelOrderErrorTip') {
      }
    },

    handleCancelOrder(e) {
      let { orderid, index } = e.currentTarget.dataset
      this.setData({
        isShow: true,
        selectOrderID: orderid,
        selectOrderIndex: index,
        mcConfirmName: 'orderCancel',
        mcConfirmTitle: '提示',
        mcConfirmContent: '是否确认取消订单？',
      })
    },

    handleLoadMore() {
      this.getOrderList()
    },

    getOrderList() {
      this.pullDownComponent.loadingStatus(1)
      let { LastID, Count, searchData } = this.data

      const postData = {
        MallID: getApp().globalData.mallId,
        LastID,
        Count,
        UUID: common.getLigthUID(),
        ShopName: searchData,
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      common.invokeAPI(api.ApiRoutUrl_MallcooPay + 'MallPay/GetOrderList', postData, {
        successCallback: res => {
          wx.hideLoading()

          if (!common.isNullOrEmpty(res.d)) {
            let result = res.d
            result.forEach(item => {
              if (item.PaymentOrderStatus === 1) {
                item.ItemUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderSnapshot?orderid=${item.OrderID}&sid=${item.ShopID}`
              } else {
                item.ItemUrl = `${this.domain}a/mallcoopay/${getApp().globalData.mallId}/check/orderDetail?orderid=${item.OrderID}&sid=${item.ShopID}`
              }
              item.isShow = true
              item.PaymentAmount = util.priceToYuan(item.PaymentAmount)
              item.RefundUserAmount = util.priceToYuan(item.RefundUserAmount)
              item.OrderPrice = util.priceToYuan(item.OrderPrice)
              item.CountTime = new Date(item.ExpireDate.replace(/\./g, '/')).getTime() - new Date(item.NowDate.replace(/\./g, '/')).getTime()
              if (common.isNullOrEmpty(item.ShopLogo)) {
                item.ShopLogo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              } else {
                item.ShopLogo = common.formatImgUrl(item.ShopLogo, 68, 68)
              }
              if (item.ShopName && item.ShopName.length > 12) {
                item.ShopName = item.ShopName.slice(0, 12) + '...'
              }
            })

            this.setData({
              list: LastID === 0 ? result : this.data.list.concat(result),
              LastID: result[result.length - 1].OrderID,
            })

            this.pullDownComponent.loadingStatus(2, result.length >= Count)

            if (LastID == 0) {
              this.setData({
                localStartTime: new Date().getTime(),
              })
              this.data.count = 0
              this.calcTime()
            }
          } else {
            if (LastID == 0) {
              this.setData({
                list: [],
              })
            }
            this.pullDownComponent.loadingStatus(0, LastID === 0)
          }
        },
        errorCallback: res => {
          wx.hideLoading()
          this.pullDownComponent.loadingStatus(-1)
        },
      })
    },

    handleSearch() {
      if (this.data.searchVal !== '') {
        this.setData({
          searchData: this.data.searchVal,
          LastID: 0,
        })
        this.getOrderList()
      }
    },

    handleInput(e) {
      this.setData({
        searchVal: e.detail.value,
        showClearBtn: e.detail.value !== '',
      })
    },

    handleBlur() {
      this.setData({
        showClearBtn: false,
      })
    },

    handleFocus() {
      if (this.data.searchVal !== '') {
        this.setData({
          showClearBtn: true,
        })
      }
    },

    handleClearInput() {
      let isReload = this.data.searchData === this.data.searchVal
      //解决input框中的值不更新问题
      wx.hideKeyboard()
      setTimeout(() => {
        this.setData({
          searchVal: '',
          searchData: '',
          showClearBtn: false,
        })
        if (isReload) {
          this.setData({
            LastID: 0,
          })
          this.getOrderList()
        }
      }, 80)
    },

    handleRefresh() {
      this.setData({
        LastID: 0,
      })
      this.getOrderList()
    },

    handlePay(e) {
      const { payorderid } = e.currentTarget.dataset
      this.setData({
        isPayShow: true,
      })
      this.popPay.accquireOrderInfo(payorderid)
    },

    closepay() {
      this.setData({
        isPayShow: false,
      })
    },

    startCountDown(i) {
      let { interval, list } = this.data
      const t = list[i].CountTime
      if (t < 0) {
        this.setData({
          ['list[' + i + '].CountDownText']: '',
          ['list[' + i + '].PaymentOrderStatus']: 4,
          ['list[' + i + '].RefundUserAmount']: list[i].OrderPrice,
        })
      } else {
        this.setData({
          ['list[' + i + '].CountDownText']: util.formatDuring(t),
          ['list[' + i + '].CountTime']: t - interval,
        })
      }
    },

    calcTime() {
      this.setCountTime()
      let { count, localStartTime, interval } = this.data
      let offset = new Date().getTime() - (localStartTime + count * interval)
      let nextTime = interval - offset
      if (nextTime < 0) {
        nextTime = 0
      }
      this.data.count += 1
      if (!this.data.list.some(item => item.PaymentOrderStatus === 1)) {
        this.destoryCountDown()
      } else {
        this.timer = setTimeout(() => {
          this.calcTime()
        }, nextTime)
      }
    },

    setCountTime() {
      this.data.list.forEach((item, index) => {
        if (item.PaymentOrderStatus === 1) {
          this.startCountDown(index)
        }
      })
    },

    destoryCountDown() {
      if (this.timer) {
        clearTimeout(this.timer)
        this.timer = null
        this.data.count = 0
      }
    },
  })
)
