var util = require("../utils/util.js");
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle: '缴费结果',
    carSpace: "",
    isSuccess: true,
    isShowPhone: false,
    infoItem: {},
    adv: {
      url: '',
      img: ''
    },
    placeInfo: {
      url: '',
      space: ''
    },
    statu: 0,
    failInfo: {
      reason: '',
      tip: '',
      hasBtn: true
    },
    orShow: false,
    minu: 0,
    orMove: false,
    isOper: false,
    orderTradeNo: '',

    payCenterCount_F: 5,
    payCenterInterval: null,
    payCenterCount: 5,
    isSuc: false,
    payCenterTime: 1200,

    isShow_modal: false,
    content_modal: '',
    bindCarGet: false,
    //埋点信息
    _st_data: {
      _cp: "Order/PayResult",
      _tit: "缴费结果"
    },
    isOpenInvoice: false,

    invoiceShow: false, //定制开票控制

    authChannels: [],
    shareData: {
      ShareTitle: '缴费结果'
    },
    recommendData: {},
    showAiBeeBtn: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      pid: parseInt(options.pid || 0),
      orderid: parseInt(options.orderid || 55485),//50925,51530
      invoiceShow: false
    });
    //console.log(this.data);
    this.getOrder();
    this.getAdv();
    this.getInvocieSet();
   
  },
  getAdv() {
    const curHandle = this;
    let postData = {
      RefID: 0,
      MallID: curHandle.data.mallID,
       AppId: getApp().globalData.appId,
      ModuleID: 2,    //车场
      SubModuleID: 21 //车场缴费详情
    };
    util.invokeAPI_Util(curHandle.data.park_content_api_url + "/Recommend/GetRecommend", postData).then(res => {
      if (res.d != null) {
        curHandle.setData({
          adv: {
            url: res.d.ResUrl,
            img: common.formatImgUrl(res.d.Photo, 750, 240, 3, 80, "_raw"),
          },
          recommendData: res.d
        });
      }
    });
  },
  getOrder() {
    const curHandle = this;
    curHandle.setData({
      orShow: true
    });
    let postData = {
      MallID: curHandle.data.mallID,
      OrderID: curHandle.data.orderid,
      UUID: common.getLigthUID()
    };
    util.invokeAPI_Util(util.apiPrefix("/ParkFee/GetParkFeeOrderDetailV3"), postData).then(res => {
      if (res != null && res.m != null && res.m == 1 && res.d != null) {
        let data = res.d;
        curHandle.setData({
          orShow: true,
          orMove: true,
          minu: data.DelayTime,
          pid: data.ParkID
        });
        curHandle.data.orderID = data.ID;
        curHandle.data.orderTradeNo = data.OrderTradeNo; //curHandle.getPayCenter();
        data.Deduction = util.priceToYuan(data.ParkingFee - data.OrderPrice + data.ChargeAmount);
        data.OrderPrice = parseFloat(util.priceToYuan(data.OrderPrice));
        let statu = data.OrderStatus ? 1 : 0;
        if ((data.PayChannel == "线上缴费" && (data.ParkOrderStatus == 4 || data.ParkOrderStatus == 3)) || ((data.PayChannel == '无感停车' || data.PayChannel == '线下缴费') && data.ParkOrderStatus == 3)) {
          if (data.ParkOrderStatus == 4) {
            let reasonStr = "抱歉，订单已超时关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台", tipStr = "如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉", hasBtnBool = true;
            if (data.ExternCallStatus == 0) {
              reasonStr = "抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
            } else if (data.ExternCallStatus == -1 && (data.PayOrderID == null || data.PayOrderID == "")) {
              reasonStr = "抱歉，支付下单失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台", tipStr = "", hasBtnBool = false;
            }
            statu = 2;
            curHandle.data.failInfo.reason = reasonStr;
            curHandle.data.failInfo.tip = tipStr;
            curHandle.data.failInfo.hasBtn = hasBtnBool;
          }

          curHandle.loadingMoveHide();
        } else {
          curHandle.openGetPay();
          //curHandle.handlePayCenter();
          //curHandle.getPayCenter();
        }

        curHandle.setData({
          infoItem: data,
          statu: statu,
          failInfo: curHandle.data.failInfo
        });
        if (data.OrderStatus) {
          curHandle.bindCarContent();
          util.getCustomized(curHandle);
        }
        curHandle.getCarLocation();
      }
      console.log('getOrder', res);
    });
  },
  bindCarContent() {
    const curHandle = this;
    if (curHandle.data.bindCarGet){
      return;
    }
    curHandle.data.bindCarGet = true;
    if (curHandle.data.infoItem.PlateNo != "") {
      var postData = {
        MallID: curHandle.data.mallID,
        UID: curHandle.uid,
      };
      util.invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarCondition"), postData).then(res => {
        if (res.d != null) {
          let data = res.d, isBind = false, BindCarInfoList = data.BindCarInfo, AuthChannels = data.AuthChannels, isSupportNoPwdPay = res.d.IsSupportNoPwdPay, isSupportRightsPay = res.d.IsSupportRightsPay;
          if (curHandle.uid > 0 && BindCarInfoList != null && BindCarInfoList.length > 0) {
            isBind = BindCarInfoList.filter(function (i) { return i.PlateNo == curHandle.data.infoItem.PlateNo }).length > 0;
          }
          let authChannels = []
          AuthChannels.forEach(item => {
            let temp = ''
            switch(item){
              case 1:
                temp = 'zfbicon'
                break
              case 2:
              case 7:
                temp = 'wxicon'
                break
              case 4:
                temp = 'zsicon'
                break
              case 5:
                temp = 'yhkicon'
                break
              case 6:
                temp = 'jdicon'
                break
            }
            authChannels.push(temp)
          })
          curHandle.setData({
            authChannels: authChannels,
            bindShow: (!isBind && (isSupportRightsPay || (isSupportNoPwdPay && AuthChannels.length > 0)) && curHandle.data.infoItem.CarInputType !== 1)
          })
        }
      });
    }
  },
  loadingMoveHide() {
    const curHandle = this;
    curHandle.setData({
      orShow: false,
      orMove: false,
    });
  },
  stateShow(statu, reasonStr, tipStr, hasBtnBool) {
    const curHandle = this;
    if (statu == 1){
      curHandle.bindCarContent();
      curHandle.data.infoItem.ParkOrderStatus = 3;//修改后用于定制环境信息
      util.getCustomized(curHandle);
    }
    let failInfo = {
      reason: reasonStr,
      tip: tipStr,
      hasBtn: hasBtnBool
    };
    curHandle.setData({
      statu: statu,
      failInfo: failInfo
    });
  },
  openGetPay(){
    const curHandle = this;
    clearInterval(curHandle.data.payCenterInterval);
    curHandle.data.payCenterInterval = setInterval(function () {
      if (!curHandle.data.isOper && curHandle.data.payCenterCount > 0 && !curHandle.data.isSuc) {
        curHandle.getPayCenter();
        return;
      }
      if (curHandle.data.payCenterCount < 1) {//失败
        clearInterval(curHandle.data.payCenterInterval);
        //payresult.HandleFail();
      }
    }, curHandle.data.payCenterTime);
  },
  handlePayCenter(){
    const curHandle = this;
    if (curHandle.data.isOper) {
      return;
    }
    curHandle.data.isOper = true;
    let postData = {
      OrderTradeNo: curHandle.data.orderTradeNo
    };
    util.invokeAPI_Util(util.apiPrefix('/ParkFee/HandlePayCenterOrderState'), postData).then(res => {
      if (res.d != null) {
        let data = res.d;
        if (res.m != 1) {
          if (data.ExternCallStatus != 2) {
            if (data.ExternCallStatus == 1) {
              curHandle.stateShow(1, "");
            } else {
              let reasonStr = "抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
              curHandle.stateShow(2, reasonStr, tipStr, true);
            }
            curHandle.loadingMoveHide();
          } else if (data.ParkOrderStatus != 1 && data.ParkOrderStatus != 0) {
            curHandle.loadingMoveHide();
            switch (data.ParkOrderStatus) {
              case 2:
              case 3:
                curHandle.stateShow(1, "");
                break;
              case 4:
                let reasonStr = "抱歉，订单已关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台", tipStr = "如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
                curHandle.stateShow(2, reasonStr, tipStr, true);
                break;
            }
          }
        } else {
          curHandle.loadingMoveHide();
          if (data.PayOrderState == 3 || data.PayOrderState == 5) {
            curHandle.stateShow(1, "");
          }else{
            let reasonStr = "抱歉，支付结果查询失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
            curHandle.stateShow(2, reasonStr, tipStr, true);
          }
        }
        curHandle.data.isOper = false;
      }
    }).catch(res => {
      if(res.m != undefined && res.m != null &&　res.m != 1) {
        let data = res.d;
        if (data.ExternCallStatus != 2) {
          if (data.ExternCallStatus == 1) {
            curHandle.stateShow(1, "");
          } else {
            let reasonStr = "抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
            curHandle.stateShow(2, reasonStr, tipStr, true);
          }
          curHandle.loadingMoveHide();
        } else if (data.ParkOrderStatus != 1 && data.ParkOrderStatus != 0) {
          curHandle.loadingMoveHide();
          switch (data.ParkOrderStatus) {
            case 2:
            case 3:
              curHandle.stateShow(1, "");
              break;
            case 4:
              let reasonStr = "抱歉，订单已关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台", tipStr = "如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
              curHandle.stateShow(2, reasonStr, tipStr, true);
              break;
          }
        }
      }
      curHandle.data.isOper = false;
    });
  },
  getPayCenter() {
    const curHandle = this;
    if (curHandle.data.isOper) {
      return;
    }
    curHandle.data.isOper = true;
    let postData = {
      OrderTradeNo: curHandle.data.orderTradeNo,
      Count: (curHandle.data.payCenterCount_F - curHandle.data.payCenterCount + 1)
    };
    //console.log(postData);
    util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetPayCenterOrderState_New'), postData).then(res => {
      if (res.d != null) {
        let data = res.d; 
        if (res.m != 1) {
          if (data.ExternCallStatus != 2) {
            curHandle.data.payCenterCount--;
            if (data.ExternCallStatus != -1) {
              clearInterval(curHandle.data.payCenterInterval);
              if (data.ExternCallStatus == 1) {
                curHandle.stateShow(1, "");
              } else {
                let reasonStr = "抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
                curHandle.stateShow(2, reasonStr, tipStr, true);
              }
              curHandle.data.isSuc = true;
              curHandle.loadingMoveHide();
            }
          } else if (data.ParkOrderStatus != 1 && data.ParkOrderStatus != 0) {
            clearInterval(curHandle.data.payCenterInterval);
            curHandle.loadingMoveHide();
            switch (data.ParkOrderStatus) {
              case 2:
              case 3:
                curHandle.stateShow(1, "");
                break;
              case 4:
                let reasonStr = "抱歉，订单已关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台", tipStr = "如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
                curHandle.stateShow(2, reasonStr, tipStr, true);
                break;
            }
            curHandle.data.isSuc = true;
          }
        } else {
          curHandle.loadingMoveHide();
          curHandle.data.payCenterCount--;
          curHandle.data.isSuc = true;
          clearInterval(curHandle.data.payCenterInterval);
          if (data.PayOrderState == 3 || data.PayOrderState == 5) {
            curHandle.stateShow(1, "");
          } else if (data.PayOrderState == 2){//支付中
            let reasonStr = "抱歉，支付结果查询失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
            curHandle.stateShow(2, reasonStr, tipStr, false);
          } else {
            let reasonStr = "抱歉，支付结果查询失败，请在线下查缴停车费，如有疑问请联系车场或商场服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
            curHandle.stateShow(2, reasonStr, tipStr, false);
          }
        }
       
        curHandle.data.isOper = false;
      }
    }).catch(res => {
      if(res.m != undefined && res.m != null &&　res.m != 1) {
        let data = res.d
        if (data.ExternCallStatus != 2) {
          curHandle.data.payCenterCount--;
          if (data.ExternCallStatus != -1) {
            clearInterval(curHandle.data.payCenterInterval);
            if (data.ExternCallStatus == 1) {
              curHandle.stateShow(1, "");
            } else {
              let reasonStr = "抱歉，通知停车场失败，请再次尝试缴费，如再次失败请线下查缴停车费或联系服务台", tipStr = "如本订单使用了优惠或已进行支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
              curHandle.stateShow(2, reasonStr, tipStr, true);
            }
            curHandle.data.isSuc = true;
            curHandle.loadingMoveHide();
          }
        } else if (data.ParkOrderStatus != 1 && data.ParkOrderStatus != 0) {
          clearInterval(curHandle.data.payCenterInterval);
          curHandle.loadingMoveHide();
          switch (data.ParkOrderStatus) {
            case 2:
            case 3:
              curHandle.stateShow(1, "");
              break;
            case 4:
              let reasonStr = "抱歉，订单已关闭，请重新缴费并尽快完成支付，如有疑问请联系车场或商场服务台", tipStr = "如您使用了会员权益或进行了支付，我们将在2小时内退回您的账户，给您带来的不便非常抱歉";
              curHandle.stateShow(2, reasonStr, tipStr, true);
              break;
          }
          curHandle.data.isSuc = true;
        }
      } else {
        curHandle.data.payCenterCount--;
      }
      curHandle.data.isOper = false;
    });
  },
  getCarLocation: function () {
    const curHandle = this;
    let postData = {
      ParkID: curHandle.data.pid
    }
    util.invokeAPI_Util(util.apiPrefix("/Park/ParkBaseInfoWithoutDesc"), postData).then(res => {
      if (res.d != null) {
        let parkdata = res.d;
        if (parkdata.IsShowParkLocation) {
          curHandle.data.placeInfo.url = parkdata.CarLocationUrl?parkdata.CarLocationUrl.replace("{0}", curHandle.data.infoItem.PlateNo):'';
          let postData = {
            MallID: curHandle.data.mallID,
            ParkID: curHandle.data.pid,
            PlateNo: curHandle.data.infoItem.PlateNo,
            pageIndex: 1,
            pageSize: 1
          };
          if (curHandle.data.placeInfo.url) {
            curHandle.setData({
              showAiBeeBtn: curHandle.data.placeInfo.url.includes('/v/park/aibee/findCar'),
              ['placeInfo.url']: curHandle.data.placeInfo.url
            })
          }
          util.invokeAPI_Util(util.apiPrefix("/Park/GetCarLocationNotCheck"), postData).then(res => {
            console.log(res);
            if (res.d != null && res.d.length > 0) {
              var data = res.d[0];
              if (data.SpaceNo != null) {
                curHandle.data.placeInfo.space = data.SpaceNo;
              }
              curHandle.setData({
                placeInfo: curHandle.data.placeInfo
              })
            }
          });
        }
      }
    });

  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {

  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  onShareTimeline: function () {
    return {
      title: this.data.shareData.ShareTitle,
    }
  },
  closePhoneBox(e) {
    this.setData({
      isShowPhone: false
    });
  },
  showPhoneBox(e) {
    this.setData({
      isShowPhone: true
    });
  },
  getInvocieSet() {
    let self = this;
    var postData = {
      MallID: self.data.mallID
    };

    util.invokeAPI_Util(util.apiPrefix("/Invoice/InvoiceSet"), postData).then(res => {
      console.log(res);
      if (res.m == 1 && res.d != null && res.d.InvoiceType != null) {
        if (res.d.InvoiceType != 1){
          //self.gotoInvoice();
        }else{
          var IsParkInvoice = res.d.IsParkInvoice || 0
          self.data.IsPark = IsParkInvoice
          self.setData({
            isOpenInvoice: true
          })
          //self.gotoInvoiceCenter();
        }
      }else{

      }
    });
  },
  openInvoice(){
    let self = this;
    self.gotoInvoiceCenter();
    //this.getInvocieSet();
  },
  gotoInvoice: function () {
    let self = this;

    if (self.data.loading) {
      return;
    }
    self.setData({
      loading: true,
    })

    let orderIds = [];
    orderIds.push(self.data.orderID);
    if (orderIds.length == 0) { return; }
    var postData = {
      MallID: self.data.mallID,
      OrderIDs: orderIds,
      ReturnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?pid=${self.data.pid}`,
      UUID: common.getLigthUID()
    };

    util.invokeAPI_Util(util.apiPrefix("/Invoice/Apply"), postData).then(res => {
      self.setData({
        loading: false,
      })
      if (res != null && res.d != null) {
        if (res.m != 1) {
          let url = util.createWholeUrl(`/${self.data.mallID}/Error/Error?msg=${res.e}`);
          util.newGoToPage(url);
          return;
        }else{
          let url = util.createWholeUrl(`/${self.data.mallID}/Invoice/Details?msg=${res.e}`);
          util.newGoToPage(url);
          return;
        }
      }
    }).catch(res => {
      if(res.m != undefined && res.m != null) {
        let url = util.createWholeUrl(`/${self.data.mallID}/Error/Error?msg=${res.e}`);
        util.newGoToPage(url);
        return;
      }
      wx.showToast({
        icon: 'none',
        title: '开票失败'
      })
      self.setData({
        loading: false,
      })
    });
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
    orderIds.push(self.data.orderID);
    if (orderIds.length == 0) { return; }
    var PkIds = []
    PkIds.push(self.data.pid)
    var postData = {
      UID: self.uid || 0,
      MallID: self.data.mallID,
      OrderIDs: orderIds,
      ReturnUrl: `${self.data.mDomain}/${self.data.mallID}/Order/List?pid=${self.data.pid}`,
      IsPark: self.data.IsPark,
      PkIds: PkIds,
      UUID: common.getLigthUID()
    };

    util.invokeAPI_Util(util.apiPrefix("/Invoice/ApplyIC"), postData, {
      successCallback: (res) => {
        self.setData({
          loading: false,
        })
        if (res.m === 1 && res.d) {
          let data = res.d
          if (!common.isNullOrEmpty(data.ReturnUrl)) {
            util.newGoToPage(data.ReturnUrl);
            return;
          }
          else if (!common.isNullOrEmpty(data.InvoiceOrderNo)) {
            util.newGoToPage(siteDomain_invoiceCenter + '/' + self.data.mallID + "/Invoice/Apply?orderno=" + data.InvoiceOrderNo);
            return;
          }
        } else {
          self.setData({
            isShow_modal: true,
            content_modal: res.e || ''
          })
        }
      },
      errorCallback: (res) => {
        self.setData({
          loading: false,
        })
        if (res.m != undefined && res.m != null) {
          self.setData({
            isShow_modal: true,
            content_modal: res.e || ''
          })
        }
      }
    })
  },
  modal_confirm(e) {
    this.setData({
      isShow_modal: false
    })
  }
}))