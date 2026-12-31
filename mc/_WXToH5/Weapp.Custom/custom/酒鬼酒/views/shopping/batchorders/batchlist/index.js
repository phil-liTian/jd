const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      hasLoadingText: false,
      isloading: false,
      pageIndex: 1,
      pageSize: 10,
      oListData: [], //订单列表数据
      oStatus: ['全部', '待支付', '已支付', '已生成订单', '售后'], //付款状态
      curtab: 0, //当前付款状态
      statusID: 0,
      reviewpics: {}, //预览图片数据
      isShowCancleComfirm: false, //取消订单弹框
      checkedOrderId: '', //当前取消订单id
      intervalStarted: false, //定时器是否开启
      setTimeInterval: '',
      dateNow: 0, //服务器当前时间
      timeDiff: 0, //服务器当前时间与手机当前时间差
      chooseorderid: 0, //选中的订单id
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 100,
      isshowPage: 1, //1不显示页面 2 显示列表 3显示无数据
      toView: '',
      BCOrderRefundID: '', //当前退款的id
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad() {
      let sid = this.options.id ? this.options.id : 0
      this.setData({
        statusID: sid,
      })
    },

    //点击悬浮客服
    handleFloatBtn(e) {
      //展示客服
      this.modal.showModal({
        isShowWxQR: true,
      })
    },

    handleRefresh() {
      this.setData({
        pageIndex: 1,
        oListData: [],
        isloading: false,
      })
      this.getOrderlist(this.data.statusID)
    },
    handleLoadMore() {
      //判断是否为true
      if (this.data.isLoading) return
      this.getOrderlist(this.data.statusID)
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow() {
      this.modal = this.selectComponent('#showImage')
      this.handleRefresh()
    },

    //切换付款状态
    selectab(e) {
      const idx = e.currentTarget.dataset.index
      let curindex = ''

      switch (idx) {
        case 1:
          //待支付
          curindex = 1
          break
        case 2:
          //已支付
          curindex = 2
          break
        case 3:
          //已生成订单
          curindex = 5
          break
        case 4:
          //售后
          curindex = 6
          break
      }
      this.setData({
        curtab: idx,
        statusID: curindex,
      })
      //筛选列表
      this.handleRefresh()
    },

    //取消订单
    cancelOrder(e) {
      let checkedOrderId = e.currentTarget.dataset.id
      this.setData({
        isShowCancleComfirm: true,
        checkedOrderId,
      })
    },

    //确认取消订单
    hideDiscountMcConModel() {
      this.cancelevent()
    },

    //取消
    cancelevent() {
      let _this = this
      let mid = getApp().globalData.mallId
      let orderTradeId = _this.data.checkedOrderId
      let postData = {
        orderTradeId: orderTradeId,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}BatchCustom/Order/Cancel?_mid=${mid}&orderTradeId=${orderTradeId}`, postData, {
        successCallback: function(res) {
          if (res.m == 1) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: '取消成功',
            })
          }
          setTimeout(() => {
            _this.handleRefresh()
          }, 500)
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e,
          })
        },
      })
    },

    //获取订单数据
    getOrderlist() {
      let self = this
      let mid = getApp().globalData.mallId
      let pageIndex = self.data.pageIndex
      let pageSize = self.data.pageSize
      self.setData({
        isLoading: true,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var postData = {
        pageIndex: pageIndex,
        PageSize: pageSize,
        OrderStatus: self.data.statusID,
      }
      var url = `${api.ApiRootUrl_Shopping}BatchCustom/Order/GetList?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res?.d?.length) {
            let oListData = res.d
            let olist = self.data.oListData
            let reviewpics = self.data.reviewpics
            pageIndex += 1
            oListData.map(item => {
              item.DeliverName = item.DeliverType && item.DeliverType === 1 ? '配送' : '储存'
              item.OrderTime = item.OrderTime.replace(/\//g, '.').slice(0, 10)
              let hurl = `${getApp().globalData.domain}a/custom/${mid}/shopping/batchorders/batchdetail?ordertradeno=${item.OrderTradeNo}&orderid=${
                item.ID
              }&_mid=${mid}`
              item.orderhref = hurl
              item?.OrderDetailList?.map(oitem => {
                reviewpics = oitem.Photo
                oitem.Photo = common.formatImgUrl(oitem.Photo, 750, 750, 0, 100, 'jpg')
              })
              item.gotoOrderurl = self.domain + 'a/custom/' + getApp().globalData.mallId + '/shopping/batchorders/olist?BCOrderID=' + item.ID
              item.underLinePayURL = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/order/transferAcount/index?orderTradeID=${
                item.OrderTradeID
              }&type=batch`

              item.urlApplyRefund = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/applyrefund?BCOrderID=${item.ID}`
              item.urlApplyRefundDetail = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/refundDetail?BCOrderID=${item.ID}`
              if (item?.OrderDetailList.length > 2) {
                item.isshowmore = true
              }
              item.ReturnStatusN = item.ReturnStatus

              if (item.BCOrderStatus == '97' || item.BCOrderStatus == '98' || item.BCOrderStatus == '99') {
                item.BCOrderTextGray = true
              }

              item.TotalPriceShow = common.numSeparateFormat(parseFloat(item.TotalPrice).toFixed(2)).split('.')
              olist.push(item)
            })

            let timeDiff = self.data.timeDiff
            let dateNow = Date.now() - timeDiff
            self.setData({
              reviewpics,
              dateNow,
              oListData: olist,
              pageIndex: pageIndex,
              isLoading: false,
              isshowPage: 2,
              hasLoadingText: res.d.length < 10,
            })
            console.log('oListData', self.data.oListData)
          } else {
            if (self.data.pageIndex === 1) {
              self.setData({
                oListData: [],
                isLoading: true,
                isshowPage: 3,
              })
            } else {
              self.setData({
                hasLoadingText: true,
              })
            }
          }
          //倒计时
          self.handleInterval()
        },
        errorCallback: function(res) {
          this.setData({
            isshowPage: 3,
          })
          wx.hideLoading()
          common.showToast(res?.e || '请求失败')
        },
      })
    },

    //取消退款
    cancelReturnOrder: function(e) {
      let id = e.currentTarget.dataset.id
      this.setData({
        showCancel: true,
        title: '提示',
        content: '确定要取消退款申请吗？',
        BCOrderRefundID: id,
      })
    },

    //取消退款
    hideRefuseConModal: function(e) {
      let self = this
      if (e.type == 'cancelCallBack') {
        self.setData({
          showCancel: false,
        })
        return
      }
      //取消退款
      var url = api.ApiRootUrl_Shopping + 'BatchCustomOrder/CancelOrderRefund'
      var postData = {
        MallID: getApp().globalData.mallId,
        BCOrderRefundID: self.data.BCOrderRefundID,
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res.m == 1) {
            wx.showToast({
              title: '取消成功',
              icon: '',
              image: '',
              duration: 10,
              mask: true,
              success: function(res) {
                self.setData({
                  showCancel: false,
                })
                self.handleRefresh()
              },
            })
          } else {
            common.showToast(res.e)
          }
        },
      })
    },

    //处理定时器
    handleInterval() {
      if (this.data.oListData == null || this.data.oListData.length == 0) {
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
    timeInterval() {
      var self = this
      var setTimeInterval = setInterval(function() {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    //倒计时
    countdown() {
      let self = this
      let list = self.data.oListData
      let dateNow = +new Date() - self.data.timeDiff
      if (list.length == 0) return

      list.forEach(item => {
        if (item.PayRemainTime) {
          var exprietime = +new Date(item.PayRemainTime)
          if (dateNow < exprietime) {
            var leftTime = (exprietime - dateNow) / 1000
            var s = parseInt(leftTime % 60) //秒
            var m = parseInt((leftTime / 60) % 60) //分
            let time = {
              minute: m,
              second: s,
            }
            item.ctime = time
          } else {
            item.BCOrderStatus = 98 || 99
            item.BCOrderStatusName = '订单已关闭'
            item.OrderCan.CanPay = false
          }
        }
      })
      if (list.length > 0) {
        self.setData({
          oListData: list,
          // dateNow: dateNow,
        })
      }
    },

    //查看更多
    moretoggle(e) {
      let idx = e.currentTarget.dataset.index
      let oListData = this.data.oListData
      oListData[idx].isshowmore = !oListData[idx].isshowmore
      this.setData(
        {
          oListData,
        },
        () => {
          this.setData({ toView: 'witem' + idx })
        },
      )
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() {},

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
    onUnload: function() {
      this.setData({
        intervalStarted: false,
      })
      clearInterval(this.data.setTimeInterval)
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {
      this.handleRefresh()
      setTimeout(function() {
        // 不加这个方法真机下拉会一直处于刷新状态，无法复位
        wx.stopPullDownRefresh()
      }, 3000)
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      this.handleLoadMore()
    },
  }),
)
