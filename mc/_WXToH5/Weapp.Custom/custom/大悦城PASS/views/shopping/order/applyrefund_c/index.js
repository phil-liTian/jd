const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const msgtem = require('../../../../utils/page/msgTemplate.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      orderId: '',
      orderDetailId: '',
      goods: {},
      maxLimit: 20,
      minLimit: 1,
      allPrice: 0,
      allPoints: 0,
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
      switchCheced: true, //是否添加到购物车
      refundType: '', //1表示申请售后
      holderval: '如需特殊说明可在此处填写',
      orderStatus: 0,
      subscribeMessageConfig: [
        {
          msgkey: 404, // key值根据msg.js中的来
          template: null,
        },
      ],
      showTipsBox: false,
      getdataOverFlag: false, //获取数据是否已经完成
    },
    switchBtn(e) {
      let self = this
      self.setData({
        switchCheced: !self.data.switchCheced,
      })
    },
    getRefundReason() {
      let self = this
      let url = `${api.ApiRootUrl_Shopping}Order/GetApplyReason?_mid=${getApp().globalData.mallId}&orderDetailId=${self.data.orderDetailId}`
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res?.d?.ApplyReasonList) {
              self.setData({
                refundarray: res.d.ApplyReasonList,
              })
            }
          },
        }
      )
    },
    getdata: function() {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
        success: function(res) {},
        fail: function(res) {},
        complete: function(res) {},
      })
      var url = api.ApiRootUrl_Shopping + 'Order/GetOrderDetailById?_mid=' + getApp().globalData.mallId + '&orderDetailId=' + self.data.orderDetailId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d != null) {
              var data = res.d
              var urlold = 'i1.mallcoo.cn/'
              var url = data.ProductPhoto
              if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              data.ProductPhoto = common.formatImgUrl(url, 80 * 2, 80 * 2, 1, 80, 'jpg')
              data.SalePrice = parseFloat(data.SalePrice).toFixed(2)
              // data.Points = parseFloat(data.Points).toFixed(2)
              var backQuantity = 0
              var qtyLimit = res.d.MaxRefundQuantity //res.d.Quantity - res.d.BackQuantity;
              var minLimit = qtyLimit > 0 ? (res.d.CanRefundSingle ? 1 : qtyLimit) : 0
              self.setData({
                getdataOverFlag: true,
                maxLimit: qtyLimit,
                disabled: qtyLimit > 0 ? false : true,
                minLimit: minLimit,
                goods: data,
                showTipsBox: !common.isNullOrEmpty(data.PointsCashTips),
              })
              // self.calculate(qtyLimit)
            }
            wx.hideLoading()
          },
          errorCallback: function(err) {
            wx.hideLoading()
            common.showToast(err.e)
          },
        }
      )
    },
    //提交
    async submit(e) {
      var self = this
      var reason = self.data.refundReason
      if (common.isNullOrEmpty(reason)) {
        common.showToast('请选择退款原因')
        return
      }
      const applyId = await this.requestSubscribeMessageByMsgkey(404)
      var url =
        api.ApiRootUrl_Shopping +
        'Order/ApplyReturnOrder?_mid=' +
        getApp().globalData.mallId +
        '&orderDetailId=' +
        self.data.orderDetailId +
        '&orderId=' +
        self.data.orderId +
        '&backQuantity=' +
        self.data.refundCount +
        '&returnNote=' +
        self.data.refundInput +
        '&returnReason=' +
        self.data.refundReason +
        '&returnReasonId=' +
        self.data.refundarray[self.data.seclectindex].ApplyReasonId +
        '&toShoppingCart=' +
        self.data.switchCheced +
        '&msgAuthApplyId=' +
        applyId
      common.invokeAPI(
        url,
        {},
        {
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
                  'a/shopping/' +
                  getApp().globalData.mallId +
                  '/Order/ApplyRefundDetail?returnOrderId=' +
                  res.d.ID +
                  '&orderId=' +
                  res.d.OrderID +
                  '&isapplyrefund=true' +
                  '&shopid=' +
                  self.data.goods.ShopID
                common.goRoutePage(urlApplyRefundDetail)
              },
              fail: function(res) {},
              complete: function(res) {},
            })
            self.setData({
              disabled: true,
            })
          },
          errorCallback: function(err) {
            common.showToast(err.e)
          },
        }
      )
    },

    //退款原因输入
    inforinput: function(e) {
      var text = e.detail.value
      this.setData({
        refundInput: text,
      })
    },
    //加减控件
    callbackA: function(e) {
      let self = this
      var count = e.detail.count
      if (self.data.getdataOverFlag) {
        self.calculate(count)
      }
    },
    calculate: function(count) {
      let self = this
      // if (!self.data.goods?.Points || !self.data.goods?.SalePrice) return
      // var price = self.data.goods.SalePrice;
      // var points = self.data.goods.Points;
      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}/Order/GetReturnPrice`,
        {
          MallId: getApp().globalData.mallId,
          OrderID: self.data.orderId,
          OrderDetailId: self.data.orderDetailId,
          BackQty: count,
        },
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res.m == 1 && res?.d) {
              const result = res.d
              self.setData({
                refundCount: count,
                allPrice: parseFloat(result.ReturnPrice).toFixed(2),
                allPoints: result.ReturnPoints,
                goods: self.data.goods,
              })
            } else {
              common.showToast(err?.e || '请求失败请重试')
            }
          },
          errorCallback: function(err) {
            common.showToast(err?.e || '请求失败请重试')
          },
        }
      )
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      this.setData({
        orderId: options.orderId,
        orderDetailId: options.orderDetailId,
        orderStatus: options.orderStatus,
        jifen: getApp().globalData.jifen,
        refundType: common.isNullOrEmpty(options.refundType) ? '0' : options.refundType,
      })
      if (this.data.refundType == '1') {
        this.setData({
          refundarray: ['商品损坏/包装脏污', '少/错商品', '发错货', '商品与页面描述不符', '价格变化', '不想要了', '质量问题', '其他'],
        })
      }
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
    catchtapfuc() {},
    selectrefund(e) {
      console.log(e)
      var reason = e.currentTarget.dataset.selectreason
      var seclectindex = e.currentTarget.dataset.secletcindex
      this.setData({
        seclectindex: seclectindex,
        refundReason: reason,
        showrefund: false,
        disabled: this.data.maxLimit > 0 ? false : true,
        holderval: common.isNullOrEmpty(this.data.refundInput) ? '如需特殊说明可在此处填写' : '',
      })
    },
    tipsClosehandler() {
      this.setData({
        showTipsBox: false,
      })
    },
  })
)
