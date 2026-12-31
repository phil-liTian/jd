const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isloading: false,
      pageIndex: 1,
      pageSize: 10,
      oListData: [], // 订单列表数据
      oStatus: ['待付款', '待发货', '待收货', '已完成', '售后'], // 付款状态
      curtab: null, // 当前付款状态
      statusID: 1,
      reviewpics: {}, // 预览图片数据
      isShowCancleComfirm: false, // 取消订单弹框
      checkedOrderId: '', // 当前取消订单id
      intervalStarted: false, // 定时器是否开启
      setTimeInterval: '',
      dateNow: 0, // 服务器当前时间
      timeDiff: 0, // 服务器当前时间与手机当前时间差
      showTransferData: { isShow: false, shopID: '' },
      chooseorderid: 0, // 选中的订单id
      windowHeight: '',
      isshowPage: false,
      toView: '',
      ishasbatch: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      let sid = this.options.id ? this.options.id : 1
      let cidx = this.options.id ? this.options.id - 2 : null
      this.setData({
        curtab: cidx,
        statusID: sid,
      })
      this.getHasBatch()
    },
    handleRefresh () {
      this.setData({
        pageIndex: 1,
        oListData: [],
        isloading: false,
      })
      this.getOrderlist(this.data.statusID)
    },
    handleLoadMore () {
      // 判断是否为true
      if (this.data.isLoading) return
      this.getOrderlist(this.data.statusID)
    },
    allOrders () {
      this.setData({
        statusID: 1,
        curtab: null,
      })
      this.handleRefresh()
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow () {
      this.handleRefresh()
    },

    // 切换付款状态
    selectab (e) {
      const idx = e.currentTarget.dataset.index
      const cidx = idx + 2
      this.setData({
        curtab: idx,
        statusID: cidx,
      })
      // 筛选列表
      this.handleRefresh()
    },

    // 预览弹框
    reviewClick (e) {
      let id = e.currentTarget.dataset.id
      common.goRoutePage(`${getApp().globalData.domain}a/view/shopping/winebottle?mallId=${getApp().globalData.mallId}&id=${id}`)
    },
    // 选择配送方式
    handleConfirmTransferType (e) {
      this.setData({
        ['showTransferData.isShow']: false,
      })
      common.goRoutePage(
        `${this.domain
        }a/shopping/${getApp().globalData.mallId
        }/order/confirm?COrderID=${this.data.chooseorderid
        }&transfer=${e.detail.transfer
        }&uniqueID=${e.detail.UniqueID}`
      )
    },
    canleTransferType () {
      this.setData({
        ['showTransferData.isShow']: false,
      })
    },
    // 再来一单
    buyAgain (e) {
      let postData = {
        MallID: getApp().globalData.mallId,
        COrderID: e.currentTarget.dataset.id,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}//CustomOrder/GetOrderDistributCode`, postData, {
        successCallback: res => {
          if (res?.m == 1 && res?.d && res?.d.SelfBuy) {
            let type = (res.d.type = 3 ? 'supply' : 'ditributer')
            common.goRoutePage(
              `${this.domain
              }a/shopping/${getApp().globalData.mallId
              }/order/confirm?COrderID=${e.currentTarget.dataset.id
              }&transfer=transfer` +
              `&distributionCode=${type},${res.d.DistributCode}`
            )
          } else {
            this.setData({
              ['showTransferData.isShow']: true,
              chooseorderid: e.currentTarget.dataset.id,
            })
          }
        },
        errorCallback: res => {
          this.setData({
            ['showTransferData.isShow']: true,
            chooseorderid: e.currentTarget.dataset.id,
          })
        },
      })
    },

    // 确认收货
    confirmGoods (e) {
      let _this = this
      let mid = getApp().globalData.mallId
      let id = e.currentTarget.dataset.id
      let postData = {
        COrderID: id,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}/CustomOrder/OrderReceipt?_mid=${mid}`, postData, {
        successCallback: function (res) {
          setTimeout(() => {
            _this.handleRefresh()
          }, 500)
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e,
          })
        },
      })
    },

    // 取消订单
    cancelOrder (e) {
      let checkedOrderId = e.currentTarget.dataset.id
      this.setData({
        isShowCancleComfirm: true,
        checkedOrderId,
      })
    },

    // 确认取消订单
    hideDiscountMcConModel () {
      this.cancelevent()
    },

    // 取消
    cancelevent () {
      let _this = this
      let mid = getApp().globalData.mallId
      let orderTradeId = _this.data.checkedOrderId
      let postData = {
        orderTradeId: orderTradeId,
      }
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Order/CancelOrder?_mid=${mid}&orderTradeId=${orderTradeId}`, postData, {
        successCallback: function (res) {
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
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e,
          })
        },
      })
    },
    // 判断是否存在批量定制单
    getHasBatch () {
      let self = this
      let mid = getApp().globalData.mallId
      var postData = {
        MallID: mid,
      }
      var url = `${api.ApiRootUrl_Shopping}BatchCustom/User/HasBatchCustom?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          if (res.m == 1) {
            self.setData({
              ishasbatch: res.d,
            })

            let pgheight = getApp().globalData.windowHeight - getApp().globalData.statusBarHeight
            wx.createSelectorQuery()
              .in(self)
              .select('#olisthd')
              .boundingClientRect(rect => {
                let ht = rect.height
                let windowHeight = self.data.windowHeight
                windowHeight = pgheight - ht - 45
                self.setData({
                  windowHeight,
                })
              })
              .exec()
          }
        },
      })
    },

    // 获取订单数据
    getOrderlist () {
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
      var url = `${api.ApiRootUrl_Shopping}CustomOrder/GetList?_mid=${mid}`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res?.d?.length) {
            let oListData = res.d
            let olist = self.data.oListData
            let reviewpics = self.data.reviewpics
            pageIndex += 1
            oListData.map(item => {
              item.DeliverName = item.DeliverType && item.DeliverType === 1 ? '配送' : '储存'
              item.OrderTime = item.OrderTime.replace(/\//g, '.').slice(0, 10)
              let hurl =
                item.COrderStatus == 1
                  ? `${getApp().globalData.domain}a/shopping/${mid}/Order/Detail?ordertradeno=${item.OrderTradeNo}&_mid=${mid}`
                  : `${getApp().globalData.domain}a/shopping/${mid}/Order/Detail?ordertradeno=${item.OrderTradeID}&orderid=${item.ID}&_mid=${mid}`
              item.orderhref = hurl
              item?.OrderDetailList?.map(oitem => {
                reviewpics = oitem.Photo
                oitem.Photo = common.formatImgUrl(oitem.Photo, 750, 750, 0, 100, 'jpg')
              })
              item.commentURL = `${self.domain}a/shopping/${getApp().globalData.mallId}/Product/CommentAdd?orderId=${item.OrderID}`
              item.commentListURL = `${self.domain}a/shopping/${getApp().globalData.mallId}/Product/commentlist?productID=${item.ProductID}`
              item.underLinePayURL = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/order/transferAcount/index?orderTradeID=${item.OrderTradeID
                }`
                
              if (item.ActType === 3) {
                // 品鉴酒
                item.ActTypeClass = 'witem1'
              } else if (item.ActType === 4) {
                // 品鉴酒-押金
                item.ActTypeClass = 'witem2'
              } else if (item.ActType === 5) {
                // 品鉴酒-标准版
                item.ActTypeClass = 'witem3'
              }


              if (item?.OrderDetailList.length > 2) {
                item.isshowmore = true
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
              ['showTransferData.shopID']: olist[0].ShopID,
              isLoading: false,
            })
          } else {
            if (self.data.pageIndex === 1) {
              self.setData({
                oListData: [],
                isLoading: true,
              })
            }
          }
          // 倒计时
          self.setData({
            isshowPage: true,
          })
          self.handleInterval()
        },
        errorCallback: function (res) {
          self.setData({
            isshowPage: true,
          })
          wx.hideLoading()
          common.showToast(res?.e || '请求失败')
        },
      })
    },

    // 处理定时器
    handleInterval () {
      if (this.data.oListData == null || this.data.oListData.length == 0) {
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
    timeInterval () {
      var self = this
      var setTimeInterval = setInterval(function () {
        self.countdown()
      }, 1000)
      self.setData({
        setTimeInterval: setTimeInterval,
      })
    },

    // 倒计时
    countdown () {
      let self = this
      let list = self.data.oListData
      let dateNow = +new Date() - self.data.timeDiff
      if (list.length == 0) return

      list.forEach(item => {
        if (item.PayRemainTime) {
          var exprietime = +new Date(item.PayRemainTime)
          if (dateNow < exprietime) {
            var leftTime = (exprietime - dateNow) / 1000
            var s = parseInt(leftTime % 60) // 秒
            var m = parseInt((leftTime / 60) % 60) // 分
            let time = {
              minute: m,
              second: s,
            }
            item.ctime = time
            console.log('ctime', item.ctime)
          } else {
            item.COrderStatus = 98 || 99
            item.OrderStatusName = '订单已关闭'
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

    // 跳转我的酒窖页
    gowinelist () {
      // 我的酒窖地址
      let myWineUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/bodega/index`
      common.goRoutePage(myWineUrl, 'redirectTo')
    },

    // 查看更多
    moretoggle (e) {
      let idx = e.currentTarget.dataset.index
      let oListData = this.data.oListData
      oListData[idx].isshowmore = !oListData[idx].isshowmore
      this.setData(
        {
          oListData,
        },
        () => {
          this.setData({ toView: `witem${idx}` })
        }
      )
    },

    // 跳转批量列表记录页
    gobatchlist () {
      let url = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/batchlist`
      common.goRoutePage(url, 'redirectTo')
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () {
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
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      this.handleRefresh()
      setTimeout(function () {
        // 不加这个方法真机下拉会一直处于刷新状态，无法复位
        wx.stopPullDownRefresh()
      }, 1000)
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      this.handleLoadMore()
    },
  })
)
