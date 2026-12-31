const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      _oid: '', // 订单id
      resultData: null, // 支付结果数据
      giftAPIDomain: api.ApiRootUrl_Gift, // api域名
      giftWebDomain: `${getApp().globalData.domain}a/gift/`, // web域名
      payOrder: null,
      isShow: false,
    },
    getdata: function () {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      if (this.data._exchanged) {
        let resultData = {
          statusText: '兑换成功',
          defaultBtnText: '继续兑换',
          primaryBtnText: '查看订单',
          binddefaultevent: 'returnIndex',
          bindprimaryevent: 'showOrder',
          iconType: 'success',
          iconColor: '#fafafa',
        }
        this.setData({
          resultData: resultData,
        })
        wx.hideLoading()
      } else {
        let _this = this
        var postData = {
          MallID: getApp().globalData.mallId,
          OrderID: _this.data._oid,
        }
        common.invokeAPI(
          `${_this.data.giftAPIDomain}giftmanager/GetGiftPayOrder`,
          postData,
          {
            successCallback: function (res) {
              wx.hideLoading()
              let payOrder = res.d
              let payStatus = payOrder.PayStatus
              let resultData = {}
              if (payStatus == 1) {
                resultData = {
                  statusText: '支付中',
                  defaultBtnText: '继续兑换',
                  primaryBtnText: '查看订单',
                  binddefaultevent: 'returnIndex',
                  bindprimaryevent: 'showOrder',
                  iconType: 'success',
                  iconColor: '#fafafa',
                }
              } else if (payStatus == 2 || payStatus == 5) {
                resultData = {
                  statusText: '支付成功',
                  defaultBtnText: '继续兑换',
                  primaryBtnText: '查看订单',
                  binddefaultevent: 'returnIndex',
                  bindprimaryevent: 'showOrder',
                  iconType: 'success',
                  iconColor: '#fafafa',
                }
              } else if (payStatus == 3 || payStatus == 4) {
                resultData = {
                  statusText: '交易失败',
                  defaultBtnText: '查看订单',
                  primaryBtnText: '继续兑换',
                  binddefaultevent: 'showOrder',
                  bindprimaryevent: 'returnIndex',
                  iconType: 'warn',
                  iconColor: '#402a9d',
                }
              } else {
                resultData = {
                  statusText: '支付失败',
                  defaultBtnText: '查看订单',
                  primaryBtnText: '重新支付',
                  binddefaultevent: 'showOrder',
                  bindprimaryevent: 'rePay',
                  iconType: 'warn',
                  iconColor: '#402a9d',
                }
              }
              _this.setData({
                resultData: resultData,
                payOrder: payOrder,
              })
            },
            errorCallback: function (res) {
              wx.hideLoading()
              if (res.m == 320) {
                let pageUrl = _this.pageUrl
                common.goAuthPage(pageUrl)
              } else {
                common.showToast(typeof res.e === 'undefined' ? '网络异常,请重试' : res.e)
              }
            },
          },
          1
        )
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      this.setData({
        _oid: options.oid,
        _exchanged: options.exchanged,
      })
    },
    /**
     *查看订单
     */
    showOrder: function () {
      common.goRoutePage(`${this.data.giftWebDomain + getApp().globalData.mallId}/recorddetail?rid=${this.data._oid}`)
    },
    /**
     * 返回积分换礼首页
     *
     */
    returnIndex: function () {
      common.goRoutePage(this.data.giftWebDomain + getApp().globalData.mallId)
    },
    /**
     * 重新支付
     */
    rePay: function () {
      if (this.data.payOrder) {
        this.popPay.accquireOrderInfo(this.data.payOrder.PayOrderId)
        this.setData({
          isShow: true,
        })
      } else {
        common.showToast('重新支付失败')
      }
    },
    // 关闭
    closepal: function () {
      this.setData({
        isShow: false,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.popPay = this.selectComponent('#popPay')
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.getdata()
    },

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
