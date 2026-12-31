const master = require("../../../utils/app/master.js");
const util = require("../utils/util.js");
const common = require("../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle: '订单详情',
    infoItem: {},
    rightsModelList: [],
    //埋点信息
    _st_data: {
      _cp: "Order/Details",
      _tit: "订单详情"
    },

    invoiceShow: false,//定制开票
    isShow_modal: false,
    content_modal: '',
    shareData: {
      ShareTitle: '订单详情'
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      orderid: parseInt(options.orderid || 0),
      invoiceShow: false
    });
    this.getOrder();
  },
  getOrder() {
    const curHandle = this;
    let postData = {
      MallID: curHandle.data.mallID,
      OrderID: curHandle.data.orderid,
      UUID: common.getLigthUID()
    };
    util.invokeAPI_Util(util.apiPrefix("/ParkFee/GetParkFeeOrderDetailV3"), postData).then(resA => {
      if (resA != null && resA.m != null && resA.m == 1 && resA.d != null) {
        let res = resA.d
        res.Deduction = util.priceToYuan(res.ParkingFee - res.OrderPrice + res.ChargeAmount);
        res.OrderPrice = util.priceToYuan(res.OrderPrice);
        res.ParkingFee = util.priceToYuan(res.ParkingFee);
        res.PaidAmount = util.priceToYuan(res.PaidAmount);
        res.ChargeAmount = util.priceToYuan(res.ChargeAmount);
        if (!!res.ParkingTotalFeeOrigin) {
          res.ParkingTotalFee = util.priceToYuan(res.ParkingTotalFeeOrigin);
        }
        let className = '', resultMessage = '';
        switch (res.ParkOrderStatus) {
          case 1:
          case 2:
            className = 'f-blue';
            resultMessage += '待支付';
            break;
          case 3:
            className = 'f-green';
            resultMessage += '缴费成功';
            break;
          case 4://
            className = 'f-red';
            resultMessage += '缴费失败';
            switch (res.ParkRefundStatus) {
              case 0://无需退款
                break;
              case 1://退款中
                resultMessage += '(退款中)';
                break;
              case 2://已退款
                resultMessage += '(已退款)';
                break;
              case 3://退款失败
                resultMessage += '(退款失败)';
                break;
              case 5://退款失败
                resultMessage += '(已申请退款)';
                break;
              default:
                break;
            }
            break;
          default:
            break;
        }
        let rightsModelList = [];
        if (res.RightsModelList != null) {
          for (var i = 0, len = res.RightsModelList.length; i < len; i++) {
            let v = res.RightsModelList[i], name = v.RightsName, val = '';
            if (v.RuleShowType === 2) {
              val += '+' + util.priceToYuan(v.Amount) + "元";
            } else {
              if (v.Amount > 0) {
                val += '-' + util.priceToYuan(v.Amount) + "元";
              }
            }
            if (v.Minutes > 0) {
              val += (val == "" ? "" : ",") + "-" + util.revert(v.Minutes);
            }
            rightsModelList.push({ name: name, value: val });
          }
        }
        curHandle.setData({
          infoItem: res,
          rightsModelList: rightsModelList,
          resultMessage: resultMessage,
          className: className
        });
        util.getCustomized(curHandle);
      }
      console.log(resA);
    });
  },
  modal_confirm(e) {
    this.setData({
      isShow_modal: false
    })
  },
  openInvoice() {
    this.gotoInvoiceCenter();
  },
  gotoInvoiceCenter: function () {
    let self = this;

    if (self.data.loading) {
      return;
    }
    self.setData({
      loading: true,
    })

    let orderIds = [];
    orderIds.push(self.data.orderid);
    if (orderIds.length == 0) { return; }
    var postData = {
      UID: self.uid || 0,
      MallID: self.data.mallID,
      OrderIDs: orderIds,
      ReturnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?pid=${self.data.pid}`,
      UUID: common.getLigthUID()
    };

    util.invokeAPI_Util(util.apiPrefix("/Invoice/ApplyIC"), postData).then(res => {
      self.setData({
        loading: false,
      })
      if (res != null && res.d != null) {
        let data = res.d
        if (res.m != 1) {
          self.setData({
            isShow_modal: true,
            content_modal: res.e || ''
          })
          return;
        }
        if (!common.isNullOrEmpty(data.ReturnUrl)) {
          util.newGoToPage(data.ReturnUrl);
          return;
        }
        else if (!common.isNullOrEmpty(data.InvoiceOrderNo)) {
          util.newGoToPage(siteDomain_invoiceCenter + '/' + self.data.mallID + "/Invoice/Apply?orderno=" + data.InvoiceOrderNo);
          return;
        }
      }
    }).catch(res => {
      self.setData({
        loading: false,
        isShow_modal: true,
        content_modal: res.e || '开票失败'
      })
    });
  },
}))