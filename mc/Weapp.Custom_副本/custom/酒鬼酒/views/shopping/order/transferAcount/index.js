const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      detailData: {},
      btnName: '确认提交',
      OrderTradeID: 0,
      type: '', //batch 批量下单
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad(options) {
      this.setData({
        OrderTradeID: options?.orderTradeID,
        type: options?.type || '',
      })
      this.getdata()
    },

    handleCopy(e) {
      var text = e.currentTarget.dataset.textcopy
      wx.setClipboardData({
        data: text,
        showToast: false,
        success: function (res) {
          common.showToast('复制成功')
        },
        fail: function (res) {
          common.showToast("复制失败，请重试！")
        }
      })
    },
    getdata() {
      var url = `${api.ApiRootUrl_Shopping}PayConfig/GetInfo`
      common.invokeAPI(
        url,
        { mallId: getApp().globalData.mallId, OrderTradeID: this.data.OrderTradeID, IsBatchOrder: this.data.type == 'batch' },
        {
          successCallback: res => {
            let result = res.d
            result.CopyWriter = common.formatRichText(result.CopyWriter)
            result.infoArr = [
              { tit: '收款户名', cont: result.AccountName },
              { tit: '收款账号', cont: result.AccountNbr },
              { tit: '收款银行', cont: result.Bank },
              { tit: '收款网点', cont: result.BankAddr },
              { tit: '转入金额', cont: result?.TotalAmount },
              { tit: '平台订单号', cont: result?.OrderNo },
            ]
            let btnName = ''
            if (result.RemitStatus == 1) {
              btnName = '确认已完成转账'
            } else if (result.RemitStatus == 100) {
              btnName = '支付待审核'
            }
            result.btnName = btnName
            this.setData({
              detailData: result,
            })
          },
          // errorCallback: (){},
        },
      )
    },
    submit() {
      //0| 无意义 1| 待汇款 100|待审核 110|确认打款
      if (this.data.detailData.RemitStatus == 100) return

      var url = (url =
        this.data.type == 'batch'
          ? `${api.ApiRootUrl_Shopping}BatchCustom/Order/ConfirmRemit?_mid=${getApp().globalData.mallId}`
          : `${api.ApiRootUrl_Shopping}/PayConfig/ConfirmPay`)
      common.invokeAPI(
        url,
        { mallId: getApp().globalData.mallId, OrderTradeID: this.data.OrderTradeID },
        {
          successCallback: res => {
            if (res?.m == 1) {
              common.showToast('确认成功')
              this.getdata()
            } else {
              common.showToast('确认失败，请重试')
            }
          },
          errorCallback: err => {
            common.showToast(err?.e || '确认失败，请重试')
          },
        },
      )
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady() { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow() { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide() { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload() { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh() { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom() { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage() { },
  }),
)
