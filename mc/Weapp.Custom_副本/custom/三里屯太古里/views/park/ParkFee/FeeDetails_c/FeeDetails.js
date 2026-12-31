// views/park/ParkFee/FeeDetails/FeeDetails.js
var util = require("../../utils/util.js");
import WxCountUp from "../../utils/WxCountUp.js";
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    headTitle:'停车信息',
    showLoginBtn: false,
    wxpToken: '',
    fromAppLiteType: 0,
    plate: "",
    barcode: "",
    intervalTask: null,
    isOprate: false,
    infoItem: { Deduction: 0},
    isDialogShow_CC: false,
    waitOrder: {},
    RightsRuleModelList: [],
    discountData: {},
    needRefresh: false,
    needPay: 0,
    isNotU: true,

    isShow_modal: false,
    content_modal: '',
    isShowTitle_modal: false,
    title_modal: '',
    bttype_modal: 1,
    cancelText_modal: '取消',
    confirmText_modal: '确认',

    waitId:0,
    waitId_Pay: 0,

    isShowPhone: false,
    isBtnDisWrapShow: false,

    isShow_Pay: false,

    deductionCN: "",
    deductionCN_S: "show-info",
    deductionCN_h: "hide-info",
    isFirst: false,
    dfFirst: "pay-info-Ditem",

    //埋点信息
    _st_data: {
      _cp: "ParkFee/FeeDetails",
      _tit: "停车信息"
    },
    discountClick: false,//优惠提示控制
    isTip: false,

    mCOpendID:"",
    needPayAmount: 0,
    //查费任务
    intervalTaskGetFee: null,
    _btn_sadata_payOrder: {
      _btnEvent: 'parking_fee_confirm',
      payment_method: '',
      payment_discount: '',
      payment_cash: '',
      event_type: 'click'
    },
    extraData: {
    },
    dType: -1,
    refreshData: {},

    extraData1: {
    },
    refreshData1: {},
  },
  showDiscount: function () {
    const that = this;
    that.setData({
      isShow_modal: true,
      isShowTitle_modal: true,
      title_modal:"提示",
      content_modal: "当前选择的优惠内容已足够抵扣停车费，不必再选择额外的优惠",
      bttype_modal: 1,
      confirmText_modal: '确认',
      discountClick: true
    });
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
  first(){
    const curHandle = this;
    
    //初始判断，如果没有车牌也没有小票号，直接进入报错页
    if (util.toNullTrim(curHandle.data.plate) == "" && util.toNullTrim(curHandle.data.barcode) == "") {
      var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?pid=" + curHandle.data.pid + "&msg=") + ("请输入车牌或者小票号");
      util.newGoToPage(url, "redirectTo");
      return;
    }

    //初始化下单按钮
    curHandle.setData({
      isBtnDisWrapShow: false
    })
   

    if (curHandle.data.isOprate){
      return;
    }
    curHandle.data.isOprate = true;
    let postData = {
      UID: curHandle.uid,
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
      PlateNo: curHandle.data.plate,
      Barcode: curHandle.data.barcode,
      IsVerifyWaitPay: true
    };
    //车辆车费信息
    util.invokeAPI_Util(util.apiPrefix('/ParkFee/GetParkFeeInit'), postData, {
      successCallback: function (res) {
        console.log('车辆车费信息', res);
        curHandle.data.isOprate = false;
        if (res != null && res.d != null) {
          if (res.m == 1 || (res.m == -1 && res.d.MallName != null)) {
            //第一次加载数据标识
           // curHandle.data.isFirst = true;
            curHandle.setData({
              isFirst:true
            })
            //是否支持0元
            if (res.d.IsShowParkZeroPay || res.d.NeedPayAmount > 0) {
              //获取优惠信息
              let tempE = {
                PlateNo: curHandle.data.plate,
                Barcode: curHandle.data.barcode,
                FeeId: res.d.FeeId || '',
              }
              let tempData = {
                MallID: curHandle.data.mallID,
                BusiID: curHandle.data.pid,
                UID: curHandle.uid,
                PlateNo: curHandle.data.plate,
                Barcode: curHandle.data.barcode,
                NeedPayAmount: res.d.NeedPayAmount,
                ParkingMinutes: res.d.ParkingMinutes,
                _OfflineDeduction: res.d.OfflineDeduction || '',
                FeeId: res.d.FeeId || '',
                canUse: res.d.IsUseRights,
                mType: 0,
                ExtendFields: JSON.stringify(tempE),
                timetip: (new Date().valueOf())
              }
              curHandle.setData({
                extraData: tempData 
              })
            }
            
            // 初始化信息
            curHandle.init(res.d);
            
            //历史车牌添加
            curHandle.addHistorty();
          } else {
            if (res.m == 1129) {//有一笔待支付缴费订单
              let obj ={
                PlateNo: res.d.PlateNo || '',
                Barcode: res.d.Barcode || '',
                FreeAmount: util.priceToYuan(res.d.FreeAmount),
                ParkingFee: util.priceToYuan(res.d.ParkingFee)
              };
              curHandle.setData({
                isDialogShow_CC: true,
                waitOrder: obj,
                waitId: res.d.WaitPayOrderId
              });
            } else {
              var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + (res.e || "") + "&pid=" + curHandle.data.pid);
              util.newGoToPage(url, "redirectTo");
            }
          }
        }
      },
      errorCallback: function (res) {
        debugger
        if (res != undefined && res.m != undefined) {
          if (res.m == 1129) {//有一笔待支付缴费订单
            let obj ={
              PlateNo: res.d.PlateNo || '',
              Barcode: res.d.Barcode || '',
              FreeAmount: util.priceToYuan(res.d.FreeAmount),
              ParkingFee: util.priceToYuan(res.d.ParkingFee)
            };
            curHandle.setData({
              isDialogShow_CC: true,
              waitOrder: obj,
              waitId: res.d.WaitPayOrderId
            });
          } else {
            var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + (res.e || "") + "&pid=" + curHandle.data.pid);
            util.newGoToPage(url, "redirectTo");
          }
        }
        console.log('FeeDetails errorCallback', res)
        curHandle.data.isOprate = false;
        if (res != undefined) {
          if (res.errMsg != undefined && res.errMsg != null && res.errMsg != '' && res.errMsg.indexOf('abort') > -1) {
            var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?pid=" + curHandle.data.pid + "&msg=") + "查询结果：" + ("向停车场查询该车牌的停车信息无响应");
            util.newGoToPage(url, "redirectTo");
            return;
          }
          if (res.errMsg != undefined && res.errMsg != null && res.errMsg != '' && res.errMsg.indexOf('timeout') > -1) {
            var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?pid=" + curHandle.data.pid + "&msg=") + "查询结果：" + ("向停车场查询到该车牌的停车信息无响应");
            util.newGoToPage(url, "redirectTo");
            return;
          }
        } else {
          var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?pid=" + curHandle.data.pid + "&msg=") + "查询结果：" + ("向停车场查询该车牌的停车信息无响应");
          util.newGoToPage(url, "redirectTo");
          return;
        }
      }
    });
  },
  _taskAbortGetFee() {
    let task = this.data.intervalTaskGetFee;
    if (task != null) {
      task.abort();
    }
  },
  init(res, callback){
    console.log('init', res);
    const curHandle = this;

    if (res != null) {
      res.ParkingTotalFee = util.priceToYuan(res.ParkingTotalFee);// > 0? util.priceToYuan(res.ParkingTotalFee) : 0;
      res.ParkingFee = util.priceToYuan(res.ParkingFee);
      res.NeedPayAmount = util.priceToYuan(res.NeedPayAmount);//> 0 ? util.priceToYuan(res.NeedPayAmount) : 0;
      res.PaidAmount = util.priceToYuan(res.PaidAmount);
      res.Deduction = util.signFigures(res.ParkingFee - res.NeedPayAmount);
      //待付付金额
      res.NeedPayAmount_Wait = res.NeedPayAmount;
      
      res.isShow = true;
      res.IsShowParkZeroPay = res.IsShowParkZeroPay || false;
      var viewModel = {
        isShow: res.isShow,
        IsShowParkZeroPay: res.IsShowParkZeroPay,
        // NeedPayAmount: res.NeedPayAmount,
        NeedPayAmount_Wait: res.NeedPayAmount_Wait,
        IsUseRights: res.IsUseRights,
        PlateNo: res.PlateNo,
        Barcode: res.Barcode,
        MallName: res.MallName,
        Deduction: res.Deduction,
        PaidAmount: res.PaidAmount,
        ParkingTotalFee: res.ParkingTotalFee,
        OfflineDeduction: res.OfflineDeduction,
        EntryTime: res.EntryTime,
        ParkingMinutes: res.ParkingMinutes,
        ParkTel: res.ParkTel,
        DelayTime: res.DelayTime
      }
      curHandle.setData({
        needPay: res.NeedPayAmount,
        infoItem: viewModel,
        [`_btn_sadata_payOrder.payment_method`]: res.Deduction > 0 ? '优惠、现金' : '现金',
        [`_btn_sadata_payOrder.payment_discount`]: res.Deduction,
        [`_btn_sadata_payOrder.payment_cash`]: res.NeedPayAmount
      }, function () {
        curHandle.data.infoItem.NeedPayAmount = res.NeedPayAmount
        console.log("infoItem setData")
        if (app.globalData.isIos) {
          curHandle.countUp.update(res.NeedPayAmount);
          curHandle.setData({
            [`infoItem.NeedPayAmount`]: res.NeedPayAmount
          })
        } else {
          setTimeout(() => {
            console.log("setTimeout", curHandle.data.needRefresh)
            curHandle.countUp.update(res.NeedPayAmount);
            curHandle.setData({
              [`infoItem.NeedPayAmount`]: res.NeedPayAmount
            })
          }, 200)
        }
        return
        //初始化优惠规则
        let list = curHandle.initDiscount(res.RightsRuleModelList, res.IsUseRights);
        curHandle.setData({
          RightsRuleModelList1: list
        }, function() {
          console.log(app.globalData.isIos)
          if (app.globalData.isIos) {
            curHandle.countUp.update(res.NeedPayAmount);
            //有默认选中，需要重新查费
            if (curHandle.data.needRefresh) {
              curHandle.RefreshPrice();
            }else{
              curHandle.setData({
                [`infoItem.NeedPayAmount`]: res.NeedPayAmount
              })
            }
          } else {
            setTimeout(() => {
              console.log("setTimeout", curHandle.data.needRefresh)
              //有默认选中，需要重新查费
              if (curHandle.data.needRefresh) {
                curHandle.RefreshPrice();
              }else {
                curHandle.countUp.update(res.NeedPayAmount);
                curHandle.setData({
                  [`infoItem.NeedPayAmount`]: res.NeedPayAmount
                })
              }
            }, 200);
          }
        });
      });

      // curHandle.countUp.update(res.NeedPayAmount);
      // //有默认选中，需要重新查费
      // if (curHandle.data.needRefresh) {
      //   curHandle.RefreshPrice();
      // }

      if (callback) {
        callback();
      }
    }
  },
  RefreshPrice(){
    let data ={
      Minutes: 0,
      Amount: 0
    }
    //console.log(this.data.RightsRuleModelList);
    this.data.RightsRuleModelList.forEach(function(i, v){
      if (i.ShowType == 0){
        if (i.Checked){
          if (i.RightsList[0].RightsType == 0) {
            data.Amount += parseFloat(i.RightsList[0].Amount);
          } else {
            data.Minutes += parseFloat(i.RightsList[0].Minutes);
          }
        }
      }else{
         i.RightsList.forEach(function(item){
           if (item.Checked) {
             if (item.RightsType == 0) {
               data.Amount += parseFloat(item.Amount);
              } else {
               data.Minutes += parseFloat(item.Minutes);
              }
           }
         });
      }
    });
    //console.log(data);
    //this.GetParkFee(data);
    this.GetParkFeeTask(data);
  },
  //任务形式查询费用
  GetParkFeeTask(data, callback) {
    const curHandle = this;
    let postData = {
      UID: curHandle.uid,
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
      PlateNo: curHandle.data.plate,
      Barcode: curHandle.data.barcode,
      FreeMinutes: data.Minutes,
      FreeAmount: data.Amount,
      timetip: new Date().getTime()
    };
    curHandle._taskAbortGetFee();
    curHandle.data.intervalTaskGetFee = util.invokeAPI_Task(util.apiPrefix('/ParkFee/GetParkFeeV3'), postData, {
        successCallback: function (res) {
          if (res != null && res.data != null && res.data.d != null) {
            if (res.data.m == 1) {
              curHandle.RefreshPriceDom(res.data.d, callback);
            } else {
              let msg = (res.data.e || "请求失败");
              if (res.data.m == 1157) {//车场特殊错误弹窗处理
                curHandle.setData({
                  isShow_modal: true,
                  isShowTitle_modal: false,
                  content_modal: msg,
                  bttype_modal: 1,
                  confirmText_modal: '确认'
                });
              } else if (res.m == 1129) {//有一笔待支付缴费订单
                util.newGoToPage(util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeSnapShot?orderid=" + res.data.d.WaitPayOrderId + "&pid=" + curHandle.data.pid), 'redirectTo');
                curHandle.data.waitId = res.data.d.WaitPayOrderId;
              } else {
                var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + msg + "&pid=" + curHandle.data.pid);
                util.newGoToPage(url);
                return;
              }
            }
          }
        },
        errorCallback: function (res) {
          console.log('errorCallback', res)
          if (res != undefined && res.data != null) {
            let msg = (res.data.e || "请求失败");
            if (res.data.m == 1157) {//车场特殊错误弹窗处理
              curHandle.setData({
                isShow_modal: true,
                isShowTitle_modal: false,
                content_modal: msg,
                bttype_modal: 1,
                confirmText_modal: '确认'
              });
            } else if (res.m == 1129) {//有一笔待支付缴费订单
              util.newGoToPage(util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeSnapShot?orderid=" + res.data.d.WaitPayOrderId + "&pid=" + curHandle.data.pid), 'redirectTo');
              curHandle.data.waitId = res.data.d.WaitPayOrderId;
            } else {
              var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + msg + "&pid=" + curHandle.data.pid);
              util.newGoToPage(url);
              return;
            }
          } else {
            if (res && res.errMsg != '' && res.errMsg.indexOf('abort') > -1) {
              return
            }
            var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=请求失败&pid=" + curHandle.data.pid);
            util.newGoToPage(url);
            return;
          }
        }
      });
  },
  //根据优惠金额查询费用
  GetParkFee(data, callback) {
    const curHandle = this;
    // if (curHandle.data.isOprate) {
    //   console.log('new Date().getTime()', new Date().getTime())
    //   return;
    // }
    // curHandle.data.isOprate = true;
    let postData = {
      UID: curHandle.uid,
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
      PlateNo: curHandle.data.plate,
      Barcode: curHandle.data.barcode,
      FreeMinutes: data.Minutes,
      FreeAmount: data.Amount,
      timetip: new Date().getTime()
    };

    util.invokeAPI_Util(util.apiPrefix("/ParkFee/GetParkFeeV3"), postData).then(res =>{
      console.log("/ParkFee/GetParkFeeV3", res);
      //curHandle.data.isOprate = false;
    if (res != null && res.d != null) {
      if (res.m == 1) {
        curHandle.RefreshPriceDom(res.d, callback);
      } else {
        let msg = (res.e || "请求失败");
        if (res.m == 1157) {//车场特殊错误弹窗处理
          curHandle.setData({
            isShow_modal: true,
            isShowTitle_modal: false,
            content_modal: msg,
            bttype_modal: 1,
            confirmText_modal: '确认'
          });
        }else if (res.m == 1129) {//有一笔待支付缴费订单
          util.newGoToPage(util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeSnapShot?orderid=" + res.data.d.WaitPayOrderId + "&pid=" + curHandle.data.pid), 'redirectTo');
          curHandle.data.waitId = res.d.WaitPayOrderId;
        } else {
          var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + msg + "&pid=" + curHandle.data.pid);
          util.newGoToPage(url);
          return;
        }
      }
    }
  }).catch(res => {
    if (res != null) {
      if (res.m == 1) {
        curHandle.RefreshPriceDom(res.d, callback);
      } else {
        let msg = (res.e || "请求失败");
        if (res.m == 1157) {//车场特殊错误弹窗处理
          curHandle.setData({
            isShow_modal: true,
            isShowTitle_modal: false,
            content_modal: msg,
            bttype_modal: 1,
            confirmText_modal: '确认'
          });
        }else if (res.m == 1129 && res.d != null) {//有一笔待支付缴费订单
          util.newGoToPage(util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeSnapShot?orderid=" + res.data.d.WaitPayOrderId + "&pid=" + curHandle.data.pid), 'redirectTo');
          curHandle.data.waitId = res.d.WaitPayOrderId;
        } else {
          var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + msg + "&pid=" + curHandle.data.pid);
          util.newGoToPage(url);
          return;
        }
      }
    }
  });
  },
  RefreshPriceDom(res){
    //console.log(res);
    // debugger
    const curHandle = this;
    if (res != null) {
      let infoItem = curHandle.data.infoItem;

      infoItem.ParkingTotalFee = util.priceToYuan(res.ParkingTotalFee) > 0 ? util.priceToYuan(res.ParkingTotalFee) : 0;
      infoItem.ParkingFee = util.priceToYuan(res.ParkingFee);
      infoItem.NeedPayAmount = util.priceToYuan(res.NeedPayAmount) > 0 ? util.priceToYuan(res.NeedPayAmount) : 0;

      let refreshData = {
        needFresh: true,
        data: res.NeedPayAmount,
        timetip: (new Date().valueOf())
      }
      curHandle.setData({
        refreshData: refreshData
      })

      infoItem.PaidAmount = util.priceToYuan(res.PaidAmount);
      infoItem.Deduction = util.signFigures(infoItem.ParkingFee - infoItem.NeedPayAmount);
      //infoItem.Deduction = 0;
      console.log('infoItem', infoItem);
      
      // if (curHandle.data.isFirst){
      //   curHandle.setData({
      //     dfFirst: infoItem.Deduction > 0 ? "pay-info-Ditem-test" :"pay-info-Ditem"
      //   });
      // }
      //curHandle.data.isFirst = false;
      
      let option = {
        //isFirst: false,
        needPay: infoItem.NeedPayAmount,
        infoItem: infoItem,
        deductionCN: (infoItem.Deduction > 0 ? curHandle.data.deductionCN_S : curHandle.data.deductionCN_h),
        [`_btn_sadata_payOrder.payment_method`]: infoItem.Deduction > 0 ? '优惠、现金' : '现金',
        [`_btn_sadata_payOrder.payment_discount`]: infoItem.Deduction,
        [`_btn_sadata_payOrder.payment_cash`]: infoItem.NeedPayAmount
      };
      curHandle.setData(option);

      curHandle.countUp.update(infoItem.NeedPayAmount);

      //0元进入
      // if (parkingFee == 0) {
      //   location.reload();
      //   return;
      // }

      if (typeof (callback) == "function") {
        callback();
      }
    } else {

      // if (parkingFee == 0) {
      //   location.reload();
      //   return;
      // }
    }
  },
  modal_confirm(e){
    console.log(e);
    this.setData({
      isShow_modal: false
    });
    if (!e.currentTarget.dataset.istip) {
      this.first();
    }
  },
  modal_cancel(e){
    const curHandle = this;
    curHandle.setData({
      isShow_modal: false
    });
  },
  initDiscount(dataArray, isUseRights){
    const curHandle = this;
    let list = [];
    if (dataArray != null) {
      for (let i = 0, len = dataArray.length; i < len; i++) {
        if (dataArray[i] != null && dataArray[i].IsShow) {
          var count = Object.keys(curHandle.data.discountData).length + 1, key = "key_" + count;
          dataArray[i].BindID = key;
          dataArray[i].Checked = isUseRights && dataArray[i].Status && dataArray[i].Checked;     
          if (dataArray[i].ShowType == 0 && dataArray[i].Checked) {//仅支持”勾选“默认
            curHandle.data.needRefresh = true;
          }
          
          dataArray[i].SelectedMaxCountShow = dataArray[i].SelectedMaxCount || 0;
          dataArray[i].isNotU = true;
          dataArray[i].isShowModal = false;
          dataArray[i].isShowMove = false;
          dataArray[i].isShowModal_M = false;
          dataArray[i].isShowModal_M_S = false;
          curHandle.data.discountData[key] = dataArray[i];
          list.push(dataArray[i])
        }
      }
      return list;
      //console.log(list);
      // curHandle.setData({
      //   RightsRuleModelList: list
      // });
    }    
  },
  singleTap(e){
      //console.log(e);
    const curHandle = this;
    let type = e.currentTarget.dataset.showtype, disabled = e.currentTarget.dataset.disabled,
      itemindex = e.currentTarget.dataset.itemindex, itemindex_fir = e.currentTarget.dataset.itemindex_fir, curItem = curHandle.data.RightsRuleModelList[itemindex_fir];
    if (disabled){
      return;
    }

    if (itemindex == -1){
      curItem.RightsList.forEach(function (i, v) {
        i.Checked = false;
      });

      curItem.Checked = false;
      curItem.isNotU = true;
      curItem.isShowModal_M = false;
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList
      });
      curItem.isShowModal = false;
      setTimeout(function () {
        curHandle.setData({
          RightsRuleModelList: curHandle.data.RightsRuleModelList
        });
      }, 400);

      curHandle.RefreshPrice();
      return;
    }
    if (curItem.RightsList[itemindex].Checked){
      curItem.Checked = true;
      curItem.isShowModal_M = false;
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList
      });
      curItem.isShowModal = false;
      setTimeout(function () {
        curHandle.setData({
          RightsRuleModelList: curHandle.data.RightsRuleModelList
        });
      }, 400)
      return;
    }

    curItem.RightsList.forEach(function(i, v){
        i.Checked = false;
    });
    curItem.RightsList[itemindex].Checked = !curItem.RightsList[itemindex].Checked;
    curItem.Checked = curItem.RightsList[itemindex].Checked;
    curItem.isNotU = false;
    curItem.isShowModal_M = false;
    curHandle.setData({
      RightsRuleModelList: curHandle.data.RightsRuleModelList
    });
    curItem.isShowModal = false;
    setTimeout(function () {
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList
      });
    }, 400)
    curHandle.RefreshPrice();
  },
  multiTap(e){
    //console.log(e);
    const curHandle = this;
    let type = e.currentTarget.dataset.showtype, disabled = e.currentTarget.dataset.disabled,
      itemindex = e.currentTarget.dataset.itemindex, itemindex_fir = e.currentTarget.dataset.itemindex_fir, curItem = curHandle.data.RightsRuleModelList[itemindex_fir];
    if (disabled) {
      return;
    }
    
    if (!curItem.RightsList[itemindex].CheckedM && curItem.SelectedMaxCount > 0 && curItem.SelectedMaxCountShow == 0){
      return;
    }
    curItem.RightsList[itemindex].CheckedM = !curItem.RightsList[itemindex].CheckedM;
    let filterRes = curItem.RightsList.filter(function (i) { return i.CheckedM });
    //console.log(filterRes);
    //curItem.isNotU = !filterRes.length;
    if (curItem.SelectedMaxCount > 0){//设置限制时，进行选项更新
      curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterRes.length;
      if (curItem.SelectedMaxCountShow == 0) {
        curItem.RightsList.forEach((i) => {
          i.Disabled = !i.CheckedM;
        });
      } else if (curItem.SelectedMaxCountShow == 1) {
        curItem.RightsList.forEach((i) => {
          i.Disabled = false;
        });
      }
    }

    curHandle.setData({
      RightsRuleModelList: curHandle.data.RightsRuleModelList
    });
    //curHandle.RefreshPrice();
  },
  addHistorty(){
    const curHandle = this;
    if (curHandle.data.plate == ''){
      return;
    }
    let postData = {
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
      PlateNo: curHandle.data.plate,
      OpenId: curHandle.data.openid,
      UID: curHandle.uid
    };
    util.invokeAPI_Util(util.apiPrefix("/ParkFee/AddCommonPlateNo"), postData).then(res =>{});
  },
  tapCancel(e){
    const curHandle = this;
    // curHandle.setData({
    //   isDialogShow_CC: false
    // });
    curHandle.cancelOrder();
  },
  tapConfirm(e){
    const curHandle = this;
    curHandle.setData({
      isDialogShow_CC: false
    })
    //跳去快照页
    util.newGoToPage(util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeSnapShot?orderid=" + curHandle.data.waitId + "&pid=" + curHandle.data.pid), 'redirectTo')
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

    this.countUp = new WxCountUp('needPayAmount', 0, { decimalPlaces: 2, duration: 0.5 }, this);

    console.log("options", options)
    this.setData({
      wxpToken: decodeURIComponent(options.wxp_token || ''),
      fromAppLiteType: options.from === 'vehicle_parking_order' ? 1 : 0,
      mallID: app.globalData.mallId,
      pid: parseInt(options.pid || 0),
      plate: decodeURIComponent(options.plate || ""),
      barcode: decodeURIComponent(options.barcode || ""),
      oMCOpendID: options.MCOpendID || ""
    });
    console.log('util.getCurentPageUrlWithArgs()', util.getCurentPageUrlWithArgs())
    //console.log(this.data);
    if (this.data.env) {
      this._getMCOpenid();
    }
    if(!this.data.isShow_Pay){
      this.first();
    }
  },
  setMcOpenid(mCOpendID) {
    const curHandle = this;
    curHandle.setData({
      mCOpendID: mCOpendID
    })
  },
  _getMCOpenid() {
    const curHandle = this;
    let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || "";
    if (mCOpendID != "") {
      if (curHandle.data.oMCOpendID != "") {
        common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp);
      }
      curHandle.setMcOpenid(mCOpendID);
      return;
    }
    //获取车场配置信息
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), { MallID: curHandle.data.mallID, ParkID: curHandle.data.pid }).then(res => {
      curHandle._GetParkAuthConfig_Suc_Handle(res);
    });
  },
  _GetParkAuthConfig_Suc_Handle(res) {
    const curHandle = this;
    if (res.m == 1) {
      let data = res.d;

      if (data.IsSupportNoPwdPay && (data.AuthChannels != null && data.AuthChannels.length > 0 && (util.inArray(data.AuthChannels, 2) || util.inArray(data.AuthChannels, 7)))) {
        let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || "";
        if (mCOpendID == "") {
          let curpage = util.getCurentPageUrlWithArgs()
          curHandle.data.mFWS = `${curHandle.data.mDomain}/${app.globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`;
          wx["redirectTo"]({
            url: '/pages/index/index?url=' + encodeURIComponent(curHandle.data.mFWS) + "&__direct=true",
          });
          return;
        } else {
          if (curHandle.data.oMCOpendID != "") {
            common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp);
            curHandle.setMcOpenid(curHandle.data.oMCOpendID);
          }
        }
      }
    }
  },
  changeData:function(){
     this.first();
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
      // console.log(this.data.minHeghit)
    this.popPay = this.selectComponent("#popPay");
    this.discountModal = this.selectComponent('#discountModal')
  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    if (this.options.from === 'vehicle_parking_order') {
      this.setData({ showLoginBtn: !common.isLogin() })
    }
    let that = this;
    that.setData({
      mallID: app.globalData.mallId,
      pid: parseInt(that.options.pid || 0),
      plate: decodeURIComponent(that.options.plate || ""),
      barcode: decodeURIComponent(that.options.barcode || ""),
      oMCOpendID: that.options.MCOpendID || ""
    });
    // if(!this.data.isShow_Pay){
    //   this.first();
    // }
    util.getCustomized(that);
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
    this._pullRefresh();
  },
  _pullRefresh() {
    this.setData({
      isShow_Pay: false,
      discountClick: false,
    });
    wx.stopPullDownRefresh();
    this.first();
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
  moveStop(e){
  },
  tapHandle(e){
    const curHandle = this;
    let itemindex = e.currentTarget.dataset.itemindex, curItem = curHandle.data.RightsRuleModelList[itemindex];
    curItem.isShowModal_M = false;
    curItem.isShowMove = false;
    curHandle.setData({
      RightsRuleModelList: curHandle.data.RightsRuleModelList
    });
    curItem.isShowModal = false;
    curItem.isShowModal_M_S = false;
    setTimeout(function () {
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList
      });
    }, 400);
  },
  tapHandle_m(e) {
    //多选,中间状态页面调整
    const curHandle = this;
    let itemindex = e.currentTarget.dataset.itemindex, curItem = curHandle.data.RightsRuleModelList[itemindex], filterRes = curItem.RightsList.filter(function (i) { return i.Checked });
    curItem.isNotU = !filterRes.length; 
    curItem.Checked = filterRes.length;

    curItem.RightsList.forEach(function (i) {
          i.CheckedM = (i.Checked || false);
     });
    let filterResM = curItem.RightsList.filter(function (i) { return i.CheckedM });
    if (curItem.SelectedMaxCount > 0) {//设置限制时，进行选项更新
      if (curItem.SelectedMaxCountShow == 0) {
        curItem.RightsList.forEach((i) => {
          i.Disabled = false;
        });
      }
      curItem.SelectedMaxCountShow = curItem.SelectedMaxCount - filterResM.length;
    }

    curItem.isShowModal_M = false;
    curItem.isShowMove = false;
    curHandle.setData({
      RightsRuleModelList: curHandle.data.RightsRuleModelList
    });
    curItem.isShowModal = false;
    curItem.isShowModal_M_S = false;
    setTimeout(function () {
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList
      });
    }, 400);
    curHandle.RefreshPrice();
  },
  tapHandle_m_prevant(e){

  },
  itemtap(e) {
    const curHandle = this;
    //console.log(e);
    let type = e.currentTarget.dataset.showtype, disabled = e.currentTarget.dataset.disabled,
      itemindex = e.currentTarget.dataset.itemindex, curItem = curHandle.data.RightsRuleModelList[itemindex];
    //console.log(itemindex);
    if (disabled){
      return;
    }
  
    if(type == 0){
      if (!curItem.Checked && curHandle.data.needPay == 0 && !curHandle.data.discountClick){
        curHandle.showDiscount();
        return;
      }
      curItem.Checked = !curItem.Checked;
      curHandle.setData({
        RightsRuleModelList:curHandle.data.RightsRuleModelList
      });
      curHandle.RefreshPrice();
    } else if (type == 1 || type == 2){
      if (curHandle.data.needPay == 0 && !curItem.Checked && !curHandle.data.discountClick){
        curHandle.showDiscount();
        return;
      }

      curItem.isShowMove = true;
      curItem.isShowModal = true;
      curItem.isShowModal_M = true;
      curItem.isShowModal_M_S = true;
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList
      });
    }
  },
  _clearTaskInterval(){
    const curHandle = this;
    clearInterval(curHandle.data.cancel_Interval);
  },
  _cancelTask() {
    const curHandle = this;
    curHandle.data.cancel_Interval = setInterval(function () {
      if (curHandle.data.isOprate) {
        curHandle._taskAbort();
        clearInterval(curHandle.data.cancel_Interval);
      }
    }, 6000);
  },
  _taskAbort() {
    let task = this.data.intervalTask;
    if (task != null) {
      task.abort();
    }
  },
  multiConfirm(e){
    const curHandle = this;
    let itemindex_fir = e.currentTarget.dataset.itemindex_fir, curItem = curHandle.data.RightsRuleModelList[itemindex_fir], filterRes = curItem.RightsList.filter(function (i) { return i.CheckedM });
    // if (curItem.isNotU){
    //   return;
    // }
    curItem.isNotU = !filterRes.length;
    curItem.Checked = filterRes.length; 

    curItem.RightsList.forEach(function (i) { 
      i.Checked =  i.CheckedM 
    });

    curItem.isShowModal_M = false;
    curItem.isShowMove = false;
    curHandle.setData({
      RightsRuleModelList: curHandle.data.RightsRuleModelList
    });
    curItem.isShowModal = false;
    setTimeout(function () {
      curHandle.setData({
        RightsRuleModelList: curHandle.data.RightsRuleModelList
      });
    }, 400);
    curHandle.RefreshPrice();
  },
  payOrder(e) {
    const curHandle = this;

    // let dType = curHandle.data.dType == 1 ? 2 : 1
    // let resList = curHandle.discountModal.getRightsModelList()
    // curHandle.setData({
    //   dType : dType,
    //   [`extraData.BusinessID`]: '57771'
    // })
    // return
    if (curHandle.data.isOprate) {
      return;
    }
    curHandle.data.isOprate = true;

    curHandle.setData({
      isBtnDisWrapShow: true
    })

    // curHandle._cancelTask();

    // let result = curHandle.getRightsModelList()
    let result = curHandle.discountModal.getRightsModelList()
    let OrderPrice = util.signFigures(parseFloat(curHandle.data.infoItem.NeedPayAmount) * 100.0)
    const extraParams = {}
    if (curHandle.data.wxpToken) {
      extraParams.WxpToken = curHandle.data.wxpToken
    }
    if (curHandle.data.fromAppLiteType) {
      extraParams.FromAppLiteType = curHandle.data.fromAppLiteType
    }
    let postData = {
      ...extraParams,
      MallID: curHandle.data.mallID,
      ParkID: curHandle.data.pid,
      UID: curHandle.uid,
      OpenId: curHandle.data.openid,
      MCOpenId: curHandle.data.mCOpendID,
      PlateNo: curHandle.data.infoItem.PlateNo,
      Barcode: curHandle.data.infoItem.Barcode,
      OrderID: curHandle.data.orderid,
      FreeMinutes: result.freeData.Minutes,
      FreeAmount: result.freeData.Amount,
      OrderPrice: OrderPrice,
      RightsModelList: result.list,
      ReturnUrl: `${curHandle.data.mDomain}/${curHandle.data.mallID}/Order/PayResult?orderid=`
    };
    console.log(postData);
    debugger
    //车辆车费信息
    curHandle.data.intervalTask = util.invokeAPI_Task(util.apiPrefix('/ParkFee/PayFeeV31'), postData, {
      successCallback: function (res) {
        //console.log(res); 
        curHandle.data.isOprate = false;
        curHandle._clearTaskInterval();
        if (res != null && res.data != null) {
          if (res.data.m == 1 && res.data.d != null) {
            if (util.toNullTrim(res.data.d.PayOrderId) == '') {
              var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Order/PayResult?orderid=" + res.data.d.OrderID + "&pid=" + curHandle.data.pid);
              util.newGoToPage(url, 'redirectTo');
              return;
            }
            else {
              //跳转支付中心
              //let payUrl = curHandle.data.siteDomain_pay_url + '/' + curHandle.data.mallID + (curHandle.uid > 0 ? "/Pay/PayOrder?id=" : "/Pay/PayOrderNoLogin?id=") + res.data.d.PayOrderId;
              //var url = util.createWholeUrl("/ParkFee/FeeTemp?url=" + encodeURIComponent(payUrl));
              //util.newGoToPage(payUrl);
              curHandle.popPay.accquireOrderInfo(res.data.d.PayOrderId);
              curHandle.paytab(res.data.d.OrderID);

              return;
            }
          } else {
            if (res.data.m == 1125) {//支付价格已过期请取消订单重新下单
              curHandle.setData({
                isShow_modal: true,
                isShowTitle_modal: true,
                title_modal: '停车费已变动',
                content_modal: "抱歉，停车费已变动，请重新确认订单后尽快付款",
                bttype_modal: 1,
                confirmText_modal: '确认',
                ywtype_modal: 3
              });
            } else if (res.data.m == 1134) {//支付预下单失败
              var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Order/PayResult?orderid=" + res.data.d.OrderID + "&pid=" + curHandle.data.pid);
              util.newGoToPage(url, 'redirectTo');
              return;
            }
            else if (res.data.m == 1166) {//0元停车费
              curHandle.first();
              return;
            }else {
              var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + (res.data.e || "") + "&pid=" + curHandle.data.pid);
              util.newGoToPage(url);
            }
          }
        }
        curHandle.setData({
          isBtnDisWrapShow: false
        })
      },
      errorCallback: function (res) {
        curHandle.data.isOprate = false;
        if (res.errMsg.indexOf('abort') > -1 || res.errMsg.indexOf('fail timeout') > -1) {
          curHandle.setData({
            isShow_modal: true,
            isShowTitle_modal: true,
            title_modal: '核对停车费用失败',
            content_modal: "向停车场核对停车费用无响应，请重试",
            bttype_modal: 1,
            confirmText_modal: '确认',
            ywtype_modal: 2,
            isBtnDisWrapShow: false
          });
        } else if(res.m != undefined) {
          if (res.data.m == 1125) {//支付价格已过期请取消订单重新下单
            curHandle.setData({
              isShow_modal: true,
              isShowTitle_modal: true,
              title_modal: '停车费已变动',
              content_modal: "抱歉，停车费已变动，请重新确认订单后尽快付款",
              bttype_modal: 1,
              confirmText_modal: '确认',
              ywtype_modal: 3
            });
          } else if (res.data.m == 1134) {//支付预下单失败
            var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Order/PayResult?orderid=" + res.data.d.OrderID + "&pid=" + curHandle.data.pid);
            util.newGoToPage(url, 'redirectTo');
            return;
          }
          else if (res.data.m == 1166) {//0元停车费
            curHandle.first();
            return;
          }else {
            var url = util.createWholeUrl("/" + curHandle.data.mallID + "/Error/Error?msg=" + (res.data.e || "") + "&pid=" + curHandle.data.pid);
            util.newGoToPage(url);
          }
        }
      }
    });
  },
  getRightsModelList(){
    const curHandle = this;
    let result = {}, list = [], resData = { Minutes: 0, Amount: 0}, temp = {};
    curHandle.data.RightsRuleModelList.forEach(function(i){
      temp = {};
      if (i.Checked){
        temp.RightsName = i.RuleName;
        if (i.ShowType == 0){
          temp.OrderRecord = i.RightsList[0].OrderRecord;
          temp.Minutes = i.RightsList[0].Minutes;
          temp.Amount = i.RightsList[0].Amount;
          temp.RightsID = i.RightsList[0].RightsID;
          temp.RightsType = i.RightsList[0].RightsType;
          if (temp.RightsType == 0) {
            resData.Amount += parseFloat(temp.Amount);
          } else {
            resData.Minutes += parseFloat(temp.Minutes);
          }
        } else if (i.ShowType == 1 || i.ShowType == 2){
          let data = {
            Minutes: 0,
            Amount: 0
          },ids =[];
          i.RightsList.filter((item)=>{return item.Checked}).forEach((item)=>{
            temp.OrderRecord = item.OrderRecord;
            temp.RightsType = item.RightsType;
            ids.push(item.RightsID);
            if (item.RightsType == 0) {
              data.Amount += parseFloat(item.Amount);
              resData.Amount += parseFloat(item.Amount);
            } else {
              data.Minutes += parseFloat(item.Minutes);
              resData.Minutes += parseFloat(item.Minutes);
            }
          }); 
          temp.Minutes = data.Minutes;
          temp.Amount = data.Amount;
          temp.RightsID = ids.join(',');
        }
        
        list.push(temp);
      }
    });
    result.list = list;
    result.freeData = resData;
    return result;
  },
  cancelOrder: function () {
    const curHandle = this;
    let postData = {
      MallID: curHandle.data.mallID,
      OrderID: curHandle.data.waitId,
      UID: curHandle.uid
    };
    util.invokeAPI_Util(util.apiPrefix("/ParkFee/CancelOrderV3"), postData).then(res => {
      //console.log(res);
      if (res != null && res.m != null) {
        let url = "", content_modal = "";
        if (res.m == 1) {
          content_modal ="订单取消成功，请重新下单";
          url = util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeDetails?pid=" + curHandle.data.pid + "&plate=" + curHandle.data.plate + "&barcode=" + curHandle.data.barcode);
        }else{
          content_modal = (res.e || "请求失败") + "，请重新下单";
          url = util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeDetails?pid=" + curHandle.data.pid + "&plate=" + curHandle.data.plate + "&barcode=" + curHandle.data.barcode);
        }
        curHandle.setData({
          isShow_modal: true,
          isShowTitle_modal: false,
          title_modal: '',
          content_modal: content_modal,
          bttype_modal: 1,
          confirmText_modal: '确认',
          ywtype_modal: 0,
          url_modal: url
        });
      }
      curHandle.setData({
        isDialogShow_CC: false
      });
    }).catch(res => {
      if (res != null && res.m != null) {
        let url = "", content_modal = "";
        content_modal = (res.e || "请求失败") + "，请重新下单";
        url = util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeDetails?pid=" + curHandle.data.pid + "&plate=" + curHandle.data.plate + "&barcode=" + curHandle.data.barcode);
        curHandle.setData({
          isShow_modal: true,
          isShowTitle_modal: false,
          title_modal: '',
          content_modal: content_modal,
          bttype_modal: 1,
          confirmText_modal: '确认',
          ywtype_modal: 0,
          url_modal: url
        });
      }
      curHandle.setData({
        isDialogShow_CC: false
      });
    });
  },
  //弹框
  paytab: function (waitId) {
    let self = this;
    this.setData({
      isBtnDisWrapShow: false,
      isShow_Pay: true,
      waitId_Pay: waitId
    });
  },
  closepal: function (e) {
    const curHandle = this;
    curHandle.setData({
      isShow_Pay: false,
    });
    curHandle.first();
    // if (!common.isNullOrEmpty(curHandle.data.waitId)) {
    //   //跳去快照页
    //   util.newGoToPage(util.createWholeUrl("/" + curHandle.data.mallID + "/ParkFee/FeeSnapShot?orderid=" + curHandle.data.waitId + "&pid=" + curHandle.data.pid), 'redirectTo');
    // }
  },
  discountRefresh (e) { 
    const that = this
    let data = e.detail.data
    let type = e.detail.type
    console.log(e.detail)
    if (type == 0) {
      that.GetParkFeeTask(data)
    } else if (type == 1) {
      // m：1调用成功，IsSuc：true，核销成功，DeductResultList核销详情（包括IsSuc，OrderRecord，RightsID）
      if(data.m == 1){
        if (data.d.IsSuc){

        }else {

        }
      } else {

      }
    } else if (type == 2) {
      // m：1调用成功，IsSuc：true，回滚成功，RollBackResultList回滚详情（包括IsSuc，RightsID）
      if(data.m == 1){
        if (data.d.IsSuc){

        }else {

        }
      } else {
        
      }
    }
  },
  discountRefresh1 (e) { 
    const that = this
    let data = e.detail.data
    let type = e.detail.type
    console.log(e.detail)
    if (type == 0) {
      that.GetParkFeeTask(data)
    } else if (type == 1) {
      // m：1调用成功，IsSuc：true，核销成功，DeductResultList核销详情（包括IsSuc，OrderRecord，RightsID）
      if(data.m == 1){
        if (data.d.IsSuc){

        }else {

        }
      } else {

      }
    } else if (type == 2) {
      // m：1调用成功，IsSuc：true，回滚成功，RollBackResultList回滚详情（包括IsSuc，RightsID）
      if(data.m == 1){
        if (data.d.IsSuc){

        }else {

        }
      } else {
        
      }
    }
  }
}))
