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
      speed: ['申请', '审核', '退货', '退款'],
      speedIdx: '',
      refunddata: {},
      refundinfo: [
        {
          name: '订单编号',
          value: '',
        },
        {
          name: '店铺名称',
          value: '',
        },
        {
          name: '申请时间',
          value: '',
        },
        {
          name: '退款原因',
          value: '',
        },
        {
          name: '退款说明',
          value: '',
        },
      ],

      title: '',
      content: '',
      showCancel: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        BCOrderID: options.BCOrderID,
      })
      this.getdata()
    },

    getdata: function() {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      var url = api.ApiRootUrl_Shopping + 'BatchCustomOrder/GetOrderRefundDetail'
      var postData = {
        MallID: getApp().globalData.mallId,
        BCOrderID: self.data.BCOrderID,
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          wx.hideLoading()
          if (res.m == 1 && res.d != null) {
            var data = res.d
            data.ReturnTime = common.isNullOrEmpty(data.ReturnTime) ? '' : common.dateFormat(data.ReturnTime, 'yyyy-MM-dd HH:mm:ss')
            data.priceAndPointDesc = self.getPriceDesc(data.ReturnAmount, data.ReturnBonus)
            var refundinfo = self.data.refundinfo
            refundinfo[0].value = data.BCOrderNo
            refundinfo[1].value = data.ShopName
            refundinfo[2].value = data.ReturnTime
            refundinfo[3].value = data.ReturnReason
            refundinfo[4].value = common.isNullOrEmpty(data.ReturnNote) ? '--' : data.ReturnNote
            var speedIdx = 1
            var titleTips = ''
            var tipsinfor = ''
            if (data.ReturnStatus == 1) {
              //申请中
              titleTips = '提交退款申请'
              speedIdx = 1
              tipsinfor = '我们将在3个工作日（少量商品需要额外3个工作日）内，审核您的退款申请。'
            } else if (data.ReturnStatus == 2) {
              //审核通过
              speedIdx = 2
              titleTips = '商家处理退款申请'
              tipsinfor = '审核成功后系统将会为您处理退款'
            } else if (data.ReturnStatus == 3) {
              //打款中
              titleTips = '退款中'
              speedIdx = 4
              tipsinfor = '正在退款中'
            } else if (data.ReturnStatus == 4) {
              //驳回
              titleTips = '退款审核失败'
              speedIdx = 2
              tipsinfor = `审核说明：${data.RejectReason}`
              data.urlApplyRefund = `${self.domain}a/custom/${getApp().globalData.mallId}/shopping/batchorders/applyrefund?BCOrderID=${data.BCOrderID}`
            } else if (data.ReturnStatus == 5) {
              //退款完成
              titleTips = '已经退款'
              speedIdx = 4
              tipsinfor = '退款已退至您的账户, 请注意查收, 若还未收到该笔款, 请联系您的原支付平台进行审核'
            }

            data.titleTips = titleTips
            data.tipsinfor = tipsinfor

            self.setData({
              refundinfo: refundinfo,
              speedIdx: speedIdx,
              refunddata: data,
            })
          }
        },
        errorCallback: function(err) {
          wx.hideLoading()
          common.showToast(err.e)
        },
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
        BCOrderRefundID: self.data.refunddata.BCOrderRefundID,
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
                setTimeout(() => {
                  wx.navigateBack({
                    delta: 1,
                  })
                },1500)
              },
            })
          } else {
            common.showToast(res.e)
          }
        },
      })
    },

    //显示取消退款弹框
    cancelReturnOrder: function(e) {
      var self = this
      self.setData({
        showCancel: true,
        title: '提示',
        content: '确定要取消退款申请吗？',
      })
    },

    //获取 “总计描述”
    getPriceDesc: function(price, bonus) {
      price = parseFloat(price).toFixed(2)
      bonus = parseFloat(bonus).toFixed(2)
      var priceDesc = ''
      //积分支付
      if (bonus > 0) {
        priceDesc += bonus + '酒币'
      }
      //xx元+xx积分 混合支付
      if (bonus > 0 && price > 0) {
        priceDesc += '+'
      }
      //金额支付
      if ((bonus > 0 && price > 0) || (bonus <= 0 && price >= 0)) {
        priceDesc += price + '元'
      }
      return priceDesc
    },
  }),
)
