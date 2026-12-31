const master = require('../../../utils/app/master.js')
const util = require('../utils/util.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      headTitle: '订单详情',
      infoItem: null,
      //埋点信息
      _st_data: {
        _cp: 'wsk_custom/hotelOrder/Details',
        _tit: '订单详情',
      },
      isShow_modal: false,
      content_modal: '',
      shareData: {
        ShareTitle: '订单详情',
      },
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      if (!this.options.parkType) {
        this.options.parkType = 1
      }
      this.setData({
        mallID: getApp().globalData.mallId,
        orderid: parseInt(options.orderid || 0),
        orderNo: options.orderNo,
      })
      this.getOrder()
    },
    getOrder() {
      const postData = {
        mallID: this.data.mallID,
        parkType: this.options.parkType,
        uuid: common.getLigthUID(),
        orderID: this.data.orderid,
        orderNo: this.data.orderNo,
      }
      const api = getApp().globalData.domain + 'api/taikooli/ParkOrder/ParkOrderResult'
      common.invokeAPI(api, postData, {
        successCallback: res => {
          if (res.d) {
            let className = '',
              resultMessage = ''
            switch (res.d.orderStatus) {
              case -1:
                className = 'f-red'
                resultMessage += `缴费失败(${res.d.payStatusStr})`
                break
              case 1:
                className = 'f-blue'
                resultMessage += '待支付'
                break
              case 2:
                className = 'f-green'
                resultMessage += '缴费成功'
                break
              default:
                break
            }

            this.setData({
              infoItem: res.d,
              className,
              resultMessage,
            })
          }
        },
        errorCallback: err => {
          common.showToast(err.e ? err.e : '网络异常,请重试')
        },
      })
    },
    modal_confirm(e) {
      this.setData({
        isShow_modal: false,
      })
    },
    openInvoice() {
      let self = this
      self.gotoInvoiceCenter()
      //this.getInvocieSet();
    },
    gotoInvoiceCenter: function() {
      const { domain, mallId } = getApp().globalData
      let self = this

      if (self.data.loading) {
        return
      }
      self.setData({
        loading: true,
      })

      let orderIds = []
      orderIds.push(self.data.orderid)
      if (orderIds.length == 0) {
        return
      }
      var postData = {
        UID: self.uid || 0,
        MallID: self.data.mallID,
        parkType: self.options.parkType,
        OrderIDs: orderIds,
        ReturnUrl: `${self.data.mDomain}/${self.data.mallID}/HotelOrder/List?parkType=${self.options.parkType}&pid=${self.data.pid}`,
        UUID: common.getLigthUID(),
      }

      util
        .invokeAPI_Util(util.apiPrefix('/Invoice/ApplyIC'), postData)
        .then(res => {
          self.setData({
            loading: false,
          })
          if (res != null && res.d != null) {
            let data = res.d
            if (res.m != 1) {
              self.setData({
                isShow_modal: true,
                content_modal: res.e || '',
              })
              return
            }
            if (!common.isNullOrEmpty(data.ReturnUrl)) {
              util.newGoToPage(data.ReturnUrl)
              return
            } else if (!common.isNullOrEmpty(data.InvoiceOrderNo)) {
              util.newGoToPage(`${domain}a/parking/${mallId}/HotelInvoice/ApplyInvoice?parkType=${self.options.parkType}&orderno=` + data.InvoiceOrderNo)
              return
            }
          }
        })
        .catch(res => {
          self.setData({
            loading: false,
            isShow_modal: true,
            content_modal: res.e || '开票失败',
          })
        })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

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

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() {
      let shareUrl = this.shareUrl
      return {
        path: `${shareUrl.includes('?') ? shareUrl + '&' : shareUrl + '?'}parkType=${this.options.parkType}`,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shareData.ShareTitle,
      }
    },
  }),
)
