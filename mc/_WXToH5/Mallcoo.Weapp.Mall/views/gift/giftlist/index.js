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
      var postData = {
        MallID: getApp().globalData.mallId,
        OrderId: this.data.orderId,
        QueryType: self.data.couponfilterstatus,
      }
      common.invokeAPI(api.ApiRootUrl_Gift + 'giftmanager/GetOrderItem', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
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
              ele.href = `${self.domain}a/gift/${getApp().globalData.mallId}/refund/detail?id=${ele.RefundId}`
            })
            self.setData({
              giftData,
              bottonUrl: `${self.domain}a/gift/${getApp().globalData.mallId}/refund/apply?id=${res.OrderId}`,
            })
          }
        },
      })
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
      this.getdata()
      this.giftOrderDetail()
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
    onReachBottom: function() {},
  })
)
