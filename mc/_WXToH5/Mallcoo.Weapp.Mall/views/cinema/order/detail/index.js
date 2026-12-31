const common = require('../../../../utils/common.js');
const master = require("../../../../utils/app/master.js");
const app = getApp();
const util = require("../../utils/util.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    info:{},
    isShowPhoneModal: false,
    isTipShow: false,
    intervalStarted : false,
    isShow_Pay: false,

    needRefresh: false,
    isShow: false,
    isShowTitle: false,
    cTitle: '',
    content: '',
    cBtnCancel: '取消',
    cBtnCon: '确定',
    btnType: 1,
  },
  openPhoneModal(e){
    this.setData({
      isShowPhoneModal: true
    })
  },
  closePhoneModal(e){
    this.setData({
      isShowPhoneModal: false
    })
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    this.popPay = this.selectComponent("#popPay");
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let that = this;
    console.log('that.optionsthat.optionsthat.options', that.options);
    that.setData({
      orderTradeNo: that.options.orderTradeNo ||　'',
      OID: that.options.OID || 　'',
    })
    this.data.needRefresh = false;
    that.getDetail();

  },
  getDetail(){
    let that = this, postData = {
      MallID: getApp().globalData.mallId,
      OrderTradeNo: that.data.orderTradeNo,
      OID: that.data.OID,
    };
    common.invokeAPI(`${util.constObject().apiDomain}CinemaOrder/GetOrderDetail`, postData, {
      successCallback: function (res) {
        console.log('GetOrderDetail', res);
        if (res.m == 1) {
          let data = res.d, opt = {}, status = {
            sClass: '',
            sText: '',
          };
          opt['isTipShow'] = false;
          opt['isRefreshShow'] = false;
          if (data.CinemaOrderStatus == 1) {
            opt['isTipShow'] = true;
            status.sText ='待支付';
            status.sClass = 'waitpay';
          } else if (data.CinemaOrderStatus == 3){
            if (data.CinemaTicketStatus == 1){
              status.sText = '出票中';
              status.sClass = 'inticket';
              opt['isRefreshShow'] = true;
            } else if (data.CinemaTicketStatus == 2) {
              status.sText = '出票成功';
              status.sClass = 'success';
            } else if (data.CinemaTicketStatus == -2) {
              status.sText = '出票失败';
              status.sClass = 'closeorder';
            }
          } else if (data.CinemaOrderStatus == 4) {
            status.sText = '订单关闭';
            status.sClass = 'closeorder';
          }
          data.TicketList.forEach((item,i)=>{
            item.Value = util.formatVCode(item.Value);
          })
          opt['info'] = data;
          opt['status'] = status;
          console.log(opt);
          that.data.OID = data.ID;
          that.setData(opt);

          that.handleInterval();
          
        }
      },
      errorCallback: function (res) {

      }
    })
  },
  refreshStatus(){
    let that = this, status = {
      sClass: '',
      sText: '状态获取中...',
    };
    if (that.data.isOprate_ZT) {
      return;
    }
    that.data.isOprate_ZT = true;
    wx.showLoading({
      title: '状态刷新...',
    })
    that.setData({
      isRefreshOprate: true,
      status
    });
    let postData = {
      MallID: getApp().globalData.mallId,
      OrderTradeNo: that.data.orderTradeNo,
      OID: that.data.OID,
    };
    common.invokeAPI(`${util.constObject().apiDomain}CinemaOrder/GetOrderDetail`, postData, {
      successCallback: function (res) {
        //console.log(res); 
        wx.hideLoading();
        that.data.isOprate_ZT = false;
        let data = res.d, opt = {}, status = {
          sClass: '',
          sText: '',
        };
        opt['isRefreshShow'] = false;
        if (data.CinemaOrderStatus == 1) {
          status.sText = '待支付';
          status.sClass = 'waitpay';
        } else if (data.CinemaOrderStatus == 3) {
          if (data.CinemaTicketStatus == 1) {
            status.sText = '出票中';
            status.sClass = 'inticket';
            opt['isRefreshShow'] = true;
          } else if (data.CinemaTicketStatus != 4) {
            status.sText = '出票成功';
            status.sClass = 'success';
          }
        } else if (data.CinemaOrderStatus == 4) {
          status.sText = '订单关闭';
          status.sClass = 'closeorder';
        }
        opt['status'] = status;
        data.TicketList.forEach((item, i) => {
          item.Value = util.formatVCode(item.Value);
        })
        that.setData({
          ['status']: status,
          ['info.TicketList']: data.TicketList,
          ['isRefreshShow']: opt['isRefreshShow'],
          isRefreshOprate: false
        })
        //that.setData(opt);
      },
      errorCallback: function (res) {
        wx.hideLoading();
        that.data.isOprate_ZT = false;
        that.setData({
          isRefreshOprate: false
        })
      }
    });
  },
  tapPay(){
    let that = this;
    if (that.data.isOprate) {
      return;
    }
    that.setData({
      isOprate: true
    })
    
    let postData = {
      MallID: getApp().globalData.mallId,
      OrderID: that.data.OID,
      ReturnUrl: `${util.constObject().mDomain}home/payresult?orderid=`
    };
    common.invokeAPI(`${util.constObject().apiDomain}CinemaOrder/OrderPay`, postData, {
      successCallback: function (res) {
        //console.log(res); 
        that.setData({
          isOprate: false
        })
        
        that.data.OrderID = res.d.OrderID;
        if (common.isNullOrEmpty(res.d.PayOrderId)) {
          let url = `${util.constObject().mDomain}home/payresult?OID=${res.d.OrderID}`;
          util.newGoToPage(url, 'redirectTo');
          return;
        } else {
          that.popPay.accquireOrderInfo(res.d.PayOrderId);
          that.paytab(res.d.OrderID);
        }
      },
      errorCallback: function (res) {
        that.setData({
          isOprate: false
        })
        console.log('res, res', res);
        let opt = {
          isShow: true,
          isShowTitle: true,
          cTitle: `提示`,
          content: `${res.e || ''}`,
          bttype: 1,
          confirmText: `确认`,
        };
        that.setData(opt);
      }
    });
  },
  //处理定时器
  handleInterval: function () {
    if (this.data.info.CinemaOrderStatus != 1) {
      return
    }
    if (this.data.intervalStarted) {
      return;
    }
    this.data.intervalStarted = true;
    //todo 开启定时器
    this.timeInterval();
  },
  timeInterval: function () {
    var that = this;

    that.data.setTimeInterval = setInterval(function () {
      that.countDown();
    }, 1000);
  },
  countDown: function () {
    console.log("countDown")
    let that = this, info = that.data.info;
    if (info.CinemaOrderStatus == 1) {
      let time = this.wen(info.TimeDesc);
      if (time.leftTime <= 0) {
        info.TimeDesc_New = `订单超时,请重新下单`;
        info.CinemaOrderStatus = 0;

        let opt = {
          isShow: true,
          isShowTitle: false,
          cTitle: ``,
          content: `订单已关闭，请您重新下单`,
          bttype: 1,
          confirmText: `确认`,
          isShow_Pay: false,
        };
        this.data.needRefresh = true;
        that.setData(opt);

      } else {
        info.TimeDesc_New = `温馨提示：请您${time.minute}分${time.second}秒内去支付，逾时将取消订单`;
      }
      that.setData({
        [`info.TimeDesc_New`]: info.TimeDesc_New,
        [`info.CinemaOrderStatus`]: info.CinemaOrderStatus,
      })
    }else{
      clearInterval(that.data.setTimeInterval);
    }
  },
  zeroFill: function (str) {
    //补零方法，str为数字字符串 ，不够补零
    if (str < 10) {
      str = '0' + str
    }
    return str
  },
  wen: function (end) {
    const curHandle = this;
    if (typeof end === 'String' || typeof end === 'string') {
      end = end.replace(/-/g, '/');
    } else {
      return;
    }
    var endD = +new Date(end);
    var now = +new Date();
    var leftTime = parseInt((endD - now) / 1000);
    var time = {};
    if (leftTime <= 0) {
      time.minute = '00';
      time.second = '00';
    }
    else {
      var s = leftTime % 60;
      var m = parseInt(leftTime / 60 % 60);
      time.minute = this.zeroFill(m);
      time.second = this.zeroFill(s);
    }
    time.leftTime = leftTime;
    return time;
  },
  cancelOrder(){
    let that = this;
    if (that.data.isOprate_C) {
      return;
    }
    that.data.isOprate_C = true;

    let postData = {
      MallID: getApp().globalData.mallId,
      OrderID: that.data.OID,
      UID: that.uid,
    };
    common.invokeAPI(`${util.constObject().apiDomain}CinemaOrder/CancelOrder`, postData, {
      successCallback: function (res) {
        //console.log(res); 
        that.data.isOprate_C = false;

        that.data.OrderID = res.d.OrderID;
        
      },
      errorCallback: function (res) {
        that.data.isOprate_C = false;

        console.log('res, res', res);
        let opt = {
          isShow: true,
          isShowTitle: true,
          cTitle: `提示`,
          content: `${res.e || ''}`,
          bttype: 1,
          confirmText: `确认`,
        };
        that.setData(opt);
      }
    });
  },
  confirmCallBack(e) {
    this.setData({
      isShow: false
    })
    if(this.data.needRefresh){
      let status = {
        sClass: 'closeorder',
        sText: '订单关闭',
      };
      this.setData({
        ['status']: status
      });

      let url = e.currentTarget.dataset.url || `${util.constObject().mDomain}Order/List`;
      console.log(url);
      util.newGoToPage(url, 'redirectTo');
      return;
    }
  },
  cancelCallBack(e) {
    this.setData({
      isShow: false
    })
  },
  //弹框
  paytab: function (waitId) {
    let that = this;
    that.setData({
      isShow_Pay: true,
      waitId_Pay: waitId
    });
  },
  //
  closepal: function (e) {
    let that = this;
    that.setData({
      isShow_Pay: false,
    });
    return;
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    this.data.intervalStarted = false;
    clearInterval(this.data.setTimeInterval);
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.data.intervalStarted = false;
    clearInterval(this.data.setTimeInterval);
  },



}))