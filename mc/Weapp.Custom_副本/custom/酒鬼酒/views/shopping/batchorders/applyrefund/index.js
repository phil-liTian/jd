const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      BCOrderID: '',
      goods: {},
      refundInput: '',
      refundReason: '',
      refundCount: 1,
      showrefund: false,
      disabled: true,
      seclectindex: -1,
      refundarray: [
        {
          ApplyReasonName: '七天无理由退换货',
          ApplyReasonId: 0,
        },
        {
          ApplyReasonName: '商品有破损',
          ApplyReasonId: 0,
        },
        {
          ApplyReasonName: '款式颜色不对',
          ApplyReasonId: 0,
        },
        {
          ApplyReasonName: '买多了/买错了',
          ApplyReasonId: 0,
        },
        {
          ApplyReasonName: '空包裹/少货',
          ApplyReasonId: 0,
        },
        {
          ApplyReasonName: '认为是假货',
          ApplyReasonId: 0,
        },
        {
          ApplyReasonName: '其他(请在下方退款说明中写明)',
          ApplyReasonId: 0,
        },
      ],
      holderval: '如需特殊说明可在此处填写',
      subscribeMessageConfig: [
        {
          msgkey: 404, // key值根据msg.js中的来
          template: null,
        },
      ],
    },
    //获取退款原因数据
    getRefundReason() {
      let self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        BCOrderID: self.data.BCOrderID,
      }
      let url = `${api.ApiRootUrl_Shopping}BatchCustomOrder/GetApplyReason`
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res?.d?.ApplyReasonList) {
            self.setData({
              refundarray: res.d.ApplyReasonList,
            })
          }
        },
      })
    },
    //获取详情数据
    getdata() {
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var postData = {
        MallID: getApp().globalData.mallId,
        BCOrderID: this.data.BCOrderID,
      }
      var url = api.ApiRootUrl_Shopping + 'BatchCustomOrder/GetApplyOrderReturnDetail'
      common.invokeAPI(url, postData, {
        successCallback: res => {
          wx.hideLoading()
          if (res.m == 1 && res.d != null) {
            var result = res.d
            result.Items.map(item => {
              item.TotalPriceShow = common.numSeparateFormat(parseFloat(item.Price).toFixed(2)).split('.')
              item.ProductPhoto = common.formatImgUrl(item.ProductPhoto, 160, 160, 0, 100, 'jpg')
            })
            result.TotalPrice = parseFloat(result.TotalPrice).toFixed(2)
            result.TotalBonus = parseFloat(result.TotalBonus).toFixed(2)
            this.setData({
              goods: result,
            })
          }
        },
        errorCallback: err => {
          wx.hideLoading()
          common.showToast(err.e)
        },
      })
    },
    //提交
    async submit(e) {
      var self = this
      var reason = self.data.refundReason
      if (common.isNullOrEmpty(reason)) {
        common.showToast('请选择退款原因')
        return
      }
      var postData = {
        MallID: getApp().globalData.mallId,
        BCOrderID: self.data.BCOrderID,
        ReturnNote: self.data.refundInput,
        ReturnReason: self.data.refundReason,
      }
      const applyId = await this.requestSubscribeMessageByMsgkey(404)
      var url = api.ApiRootUrl_Shopping + 'BatchCustomOrder/ApplyReturnOrder'
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.showToast({
            title: '退款成功',
            icon: '',
            image: '',
            duration: 0,
            mask: true,
            success: function(res1) {
              var urlApplyRefundDetail =
                self.domain +
                'a/custom/' +
                getApp().globalData.mallId +
                '/shopping/batchorders/refundDetail?BCOrderID=' +
                self.data.BCOrderID
              common.goRoutePage(urlApplyRefundDetail)
            },
          })
          self.setData({
            disabled: true,
          })
        },
        errorCallback: function(err) {
          common.showToast(err.e)
        },
      })
    },

    //退款原因输入
    inforinput: function(e) {
      var text = e.detail.value
      this.setData({
        refundInput: text,
      })
      this.veribtn()
    },

    //监测按钮状态
    veribtn() {
      let disabled = this.data.disabled
      disabled = this.data.refundReason ? false : true
      this.setData({
        disabled,
      })
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        BCOrderID: options.BCOrderID,
      })
      this.getdata()
      this.getRefundReason()
    },

    showrefund() {
      this.setData({
        showrefund: true,
        holderval: '',
      })
    },
    //隐藏弹框
    hiderefund() {
      this.setData({
        showrefund: false,
        holderval: '如需特殊说明可在此处填写',
      })
    },
    //选择退款原因
    selectrefund(e) {
      console.log(e)
      var reason = e.currentTarget.dataset.selectreason
      var seclectindex = e.currentTarget.dataset.secletcindex
      this.setData({
        seclectindex: seclectindex,
        refundReason: reason,
        showrefund: false,
        holderval: common.isNullOrEmpty(this.data.refundInput) ? '如需特殊说明可在此处填写' : '',
      })
      this.veribtn()
    },
  }),
)
