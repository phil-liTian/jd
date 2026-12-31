const giftPageRefresh = require('../utils/pageRefresh')
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderId: '', //订单id
      giftAPIDomain: api.ApiRootUrl_Gift, //api域名
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      giftData: {},
      couponfilterstatus: '',
      currentTab: 0,
      items: [
        {
          id: '',
          name: '全部',
          isSelected: true,
        },
        {
          id: '1',
          name: '未使用',
          isSelected: false,
        },
        {
          id: '2',
          name: '已使用',
          isSelected: false,
        },
        {
          id: '3',
          name: '退款',
          isSelected: false,
        },
      ],
      exItems: [
        {
          id: '',
          name: '全部',
          isSelected: true,
        },
        {
          id: '3',
          name: '退款',
          isSelected: false,
        },
      ],
      quanData: {},
      quanListScroll: true,
      giftListLoading: false,
      giftListLoadFailed: false,
    },
    giftOrderDetail: function() {
      let _this = this
      var postData = {
        mid: getApp().globalData.mallId,
        id: this.data.orderId,
        m: common.getUid(),
      }
      common.invokeAPI(
        _this.data.giftAPIDomain + 'giftmanager/GiftOrderDetail',
        postData,
        {
          successCallback: function(res) {
            var recordInfo = res.d
            _this.setData({
              recordInfo
            })
          },
          errorCallback: function(res) {
          },
        })
    },
    getdata: function() {
      let self = this
      const request = this._giftListRequest = (this._giftListRequest || 0) + 1
      const queryType = this.data.couponfilterstatus
      this.setData({ giftListLoading: true, giftListLoadFailed: false })
      var postData = {
        MallID: getApp().globalData.mallId,
        OrderId: this.data.orderId,
        QueryType: queryType,
      }
      common.invokeAPI(api.ApiRootUrl_Gift + 'giftmanager/GetOrderItem', postData, {
        successCallback: function(res) {
          if (request !== self._giftListRequest) return
          if (res != null && Array.isArray(res.d)) {
            let giftData = res
            giftData.d.forEach(ele => {
              switch (ele.Status) {
                case 0:
                  //正常
                  break
                case 10:
                  //退款审核中
                  ele.refundStatusClass = 'blue'
                  ele.refundStatusText = '退款审核中'
                  break
                case 50:
                  //退款中
                  ele.refundStatusClass = 'blue'
                  ele.refundStatusText = '退款中'
                  break
                case 30:
                  //退款审核驳回
                  ele.refundStatusClass = 'red'
                  ele.refundStatusText = '退款审核驳回'
                  break
                case 60:
                  //已退款
                  ele.refundStatusClass = 'green'
                  ele.refundStatusText = '退款成功'
                  break
                case 70:
                  //退款失败
                  ele.refundStatusClass = 'red'
                  ele.refundStatusText = '退款失败'
                  break
              }
              ele.href = `${self.domain}a/gift/${getApp().globalData.mallId}/refund/detail?id=${ele.RefundId}&oid=${encodeURIComponent(self.data.orderId)}`
            })
            self.prepareGiftItemPresentation(giftData, queryType)
            self.setData({
              giftListLoading: false,
              giftData,
              bottonUrl: `${self.domain}a/gift/${getApp().globalData.mallId}/refund/apply?id=${res.OrderId}`,
            })
          } else {
            self.setData({ giftListLoading: false, giftListLoadFailed: true })
          }
        },
        errorCallback: function() {
          if (request === self._giftListRequest) self.setData({ giftListLoading: false, giftListLoadFailed: true })
        },
      })
    },
    // Presentation numbers come from the first full-list response and are cached by
    // OrderItemNo, never recalculated from a filtered tab's array index.
    prepareGiftItemPresentation(giftData, queryType) {
      this._giftItemNumbers = this._giftItemNumbers || Object.create(null)
      this._giftItemExpanded = this._giftItemExpanded || Object.create(null)
      this._nextGiftItemNumber = this._nextGiftItemNumber || 1
      giftData.d.forEach(item => {
        const key = item.OrderItemNo == null ? '' : String(item.OrderItemNo)
        if (queryType === '' && key && !this._giftItemNumbers[key]) this._giftItemNumbers[key] = this._nextGiftItemNumber++
        item.displayNumber = this._giftItemNumbers[key] || ''
        if (item.Status == 0 && giftData.ExpressType != 1 && key) {
          item.inlineExpanded = this._giftItemExpanded[key] !== false
          item.inlineQuanData = { BusinessIDList: [item.OrderItemNo], showCustomCode: true, pageUrl: this.pageUrl }
        }
      })
    },
    toggleGiftItem(e) {
      const index = Number(e.currentTarget.dataset.index)
      const item = (this.data.giftData.d || [])[index]
      if (!item || item.Status != 0 || this.data.giftData.ExpressType == 1 || !item.OrderItemNo) return
      const expanded = !item.inlineExpanded
      this._giftItemExpanded = this._giftItemExpanded || Object.create(null)
      this._giftItemExpanded[String(item.OrderItemNo)] = expanded
      this.setData({ [`giftData.d[${index}].inlineExpanded`]: expanded })
    },
    onInlineCouponClose() {
      this.quanModalClose()
      this.confirm()
      this.giftOrderDetail()
    },
    //券码展示
    codeBtnClicked: function(e) {
      let BusinessIDList = []
      BusinessIDList.push(e.currentTarget.dataset.id)
      this.setData({
        isShowCoupoonCode: true,
        quanData: {
          BusinessIDList,
          showCustomCode: true,
          pageRef: this,
          pageUrl: this.pageUrl,
        },
      })
    },
    confirm: function() {
      giftPageRefresh.markChanged()
      this.getdata() //确定后刷新界面
    },
    quanModalClose: function() {
      this.setData({
        quanListScroll: true,
      })
    },
    quanModalOpen: function() {
      this.setData({
        quanListScroll: false,
      })
    },

    //tab切换
    selectedtab: function(e) {
      if (this.data.currentTab != e.currentTarget.dataset.index) {
        var status = this.data.giftData.ExpressType==1? this.data.exItems[e.currentTarget.dataset.index].id : this.data.items[e.currentTarget.dataset.index].id
        this.setData({
          currentTab: e.currentTarget.dataset.index,
          couponfilterstatus: status,
          giftData: {}, //清空列表
        })

        this.getdata()
      }
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        orderId: options.oid,
      })
      let self = this
      wx.getSystemInfo({
        success: function(res) {
          self.setData({
            windowHeight: res.windowHeight - self.data.navigationBarHeight,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      if (giftPageRefresh.shouldRefresh(this)) {
        this.getdata()
        this.giftOrderDetail()
      }
    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {
      this._giftListRequest = (this._giftListRequest || 0) + 1
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  })
)
