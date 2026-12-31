var util = require("../../utils/util.js");
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pid: -1,//车场id
    headTitle: '扫码缴费',
    parkIndex: 0,
    parklist: [],
    IsHideVacancy: true,
    RemainCount: 0,
    showSureBtn: false,
    hasBarcode: false,
    barcode: "",

    //轮循
    lx_parkIndex: -1,//当前轮循车场列表索引
    curCount: 1,//当前轮循第几次
    hasFee: false,//是否查费成功
    isSeach: false,//是否正在查费
    firstMessage: '',//查询结果提示信息
    intervalTask: null,//当前轮询请求task对象
    cancel_Interval: 0,//定时判断接口调用是否超过5秒，用来终止释放request
    delayParkIndex: -1,//大于-1表示超时
    interval: 0,//用来取消定时调用查费的函数
    isShow_LX: false,//是否显示轮循弹窗
    lx_title: "",//当前轮循标题，轮循过程中更新展示
    nowNum: 0,//当前轮循第几次，轮循过程中更新展示
    totalNum: 0,//当前轮循总次数，轮循过程中更新展示
    pickIsShow: false,

    isMove: true,
    //埋点信息
    _st_data: {
      _cp: "ParkFee/PayByBarcode",
      _tit: "扫码缴费"
    },
    shareData: {
      ShareTitle: '扫码缴费'
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    const curHandle = this;
    curHandle.setData({
      mallID: app.globalData.mallId,
      pid: options.pid || 0,
      topValueCalc: (parseFloat(curHandle.data.topPx || 0) + 12),
      oMCOpendID: options.MCOpendID || ""
    });

    this._getData();

  },
  _getData() {
    const curhandle = this;
    //获取车场下拉
    util.invokeAPI_Util(util.apiPrefix('/Park/IndexList'), {
      mallID: curhandle.data.mallID
    }).then((res) => {
      //console.log(res);
      if (res != null && res.d != null && res.m == 1) {
        let pl = res.d;
        pl.forEach((item, index, array) => {
          if (curhandle.data.pid == 0) {
            curhandle.setData({
              pid: array[0].ID,
              parkIndex: 0,
              lx_parkIndex: 0,
              IsHideVacancy: array[0].IsHideVacancy,
              RemainCount: array[0].RemainCount,
              // headTitle: array[0].MallName
            });
            wx.setNavigationBarTitle({
              title: array[0].MallName
            });
          } else {
            if (item.ID == curhandle.data.pid) {
              curhandle.setData({
                parkIndex: index,
                lx_parkIndex: index,
                IsHideVacancy: item.IsHideVacancy,
                RemainCount: item.RemainCount,
                // headTitle: item.MallName
              });
              wx.setNavigationBarTitle({
                title: item.MallName
              });
            }
          }
          item.name = item.ParkName;
        });
        if (curhandle.data.pid == 0) {
          curhandle.setData({
            pid: pl[0].ID,
            parkIndex: 0,
            lx_parkIndex: 0,
            IsHideVacancy: pl[0].IsHideVacancy,
            RemainCount: pl[0].RemainCount,
            // headTitle: pl[0].MallName
          });
          wx.setNavigationBarTitle({
            title: pl[0].MallName
          });
        }
        curhandle.setData({
          parklist: pl
        });
        if (curhandle.data.env) {
          curhandle._getMCOpenid();
        }
      }
    }).catch((res) => {
      console.log('res2', res);
    });
  },
  _getMCOpenid() {
    const curHandle = this;
    let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || "";
    if (mCOpendID != "") {
      if (curHandle.data.oMCOpendID != "") {
        common.setCookie(curHandle.data.mFwsName, curHandle.data.oMCOpendID, curHandle.data.mFwsExp);
      }
      return;
    }
    //获取车场配置信息
    util.invokeAPI_Util(util.apiPrefix('/BindCar/GetParkAuthConfig'), { MallID: curHandle.data.mallID, ParkID: curHandle.data.pid }).then((res) => {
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
          }
        }
      }
    }
  },
  //切换车场
  bindPickerChange(e) {

    this.setData({
      pid: this.data.parklist[e.detail.value].ID,
      parkIndex: e.detail.value,
      lx_parkIndex: e.detail.value,
      RemainCount: this.data.parklist[e.detail.value].RemainCount,
      IsHideVacancy: this.data.parklist[e.detail.value].IsHideVacancy
    });
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },
  addUuidInfo() {
    const postData = {
      MallID: app.globalData.mallId,
      UUID: common.getLigthUID()
    }
    util.invokeAPI_Util(util.apiPrefix('/UUIDInfo/AddUuidInfo'), postData, {
      successCallback: function (res) { },
      errorCallback: function (res) { }
    })
  },
  getUUID() {
    return new Promise((resolve, reject) => {
      common.getLigthUID(() => {
        this.addUuidInfo()
        resolve()
      })
    })
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    this.getUUID()
    const curhandle = this;
    let token = common.getAuthToken();
    curhandle.setData({
      IsLogin: !(token == undefined || token == null || String.prototype.trim.call(token) === "")
    })
    wx.getSystemInfo({
      success: function (res) {
        console.log(res.model);
        if (res.model.includes('iPhone X')) {
          curhandle.setData({
            isIphoneX: true
          });
        }
      }
    });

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

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {

  },

  /*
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
  _pullRefresh() {
    wx.stopPullDownRefresh();
    this.setData({
      parkIndex: 0,
      RemainCount: 0,
      pid: 0
    });
  },
  // gotoPage(e) {
  //   console.log(JSON.stringify(e.currentTarget));
  //   let url = util.createWholeUrl(`/${curhandle.data.mallID}${e.currentTarget.dataset.url}`);
  //   util.newGoToPage(url);
  // },
  focusBtn(e) {
    this.setData({
      showSureBtn: true,
      isMove: false
    });
  },
  confirmBarcode(e) {
    if (this.data.barcode == "") {
      wx.showToast({
        title: "请输入小票号",
        icon: 'none',
        duration: 2000
      })
      return;
    }
    // this.setData({
    //   showSureBtn: false
    // });
    wx.hideKeyboard()
    this.GoToFee(this.data.barcode);
  },
  enterBarcode(e) {
    if (e.detail.value != "") {
      this.setData({
        hasBarcode: true,
        barcode: e.detail.value
      });
    } else {
      this.setData({
        hasBarcode: false,
        barcode: ""
      });
    }
  },
  barcodeInputBlur(e) {
    if (e.detail.value != "") {
      this.setData({
        hasBarcode: true,
        showSureBtn: true,
        isMove: true
      });
    } else {
      this.setData({
        hasBarcode: false,
        showSureBtn: false,
        isMove: true
      });
    }
  },
  //扫一扫
  scanGetParkFee() {
    // 只允许从相机扫码
    wx.scanCode({
      // onlyFromCamera: true,
      success: (res) => {
        this.getTradeIdByQrCodeUrl(res.result);
      },
      error: (res) => {
        console.log("err:" + res)
      }
    })
  },
  
  getTradeIdByQrCodeUrl: function(codeUrl) {
    let self = this
    let postData = {
      MallID: getApp().globalData.mallId,
      QrCodeUrl: codeUrl,
    }
    common.invokeAPI(api.ApiRootUrl_Custom + 'BJBlueHarbor/GetTradeIdByQrCodeUrl', postData, {
      successCallback: function(res) {
        self.GoToFee(res.d);
      },
      errorCallback: function(res) {
        wx.showToast({
          title: res.e,
          icon: 'none',
          duration: 2000
        })
      },
    })
  },
  GoToFee(barcode) {
    const curhandle = this;
    if (curhandle.data.parklist.length == 1) {
      let url = util.createWholeUrl('/' + curhandle.data.mallID + ("/ParkFee/FeeDetails?pid=" + curhandle.data.parklist[0].ID + "&plate=&barcode=" + barcode));
      util.newGoToPage(url);
      return;
    } else {
      //curhandle._LXHandle(barcode);
      curhandle._LX_GetParkFee(barcode);//开启轮询
      curhandle._cancelTask();//轮询结果检测
    }
  },
  //轮询查费
  _LX_GetParkFee(barcode) {
    const curhandle = this;
    curhandle.data.interval = setInterval(function () {
      console.log(1);
      let option = {
        hasFee: false,
        isSeach: false,
        interval: 0,
        lx_parkIndex: curhandle.data.parkIndex,
        isShow_LX: false,
        nowNum: 0,
        totalNum: 0,
        curCount: 1,
        delayParkIndex: -1
      };
      if (!curhandle.data.hasFee && !curhandle.data.isSeach) {
        //console.log("_LX_GetParkFee 1:" + barcode);
        if (curhandle.data.curCount > curhandle.data.parklist.length) {
          clearInterval(curhandle.data.interval);
          //有超时的去超时车场，没有超时的去错误页
          console.log("有超时的去超时车场，没有超时的去错误页");

          if (curhandle.data.delayParkIndex > -1) {//有超时的park时候
            let url = curhandle.data.mDomain + '/' + curhandle.data.mallID + ("/ParkFee/FeeDetails?pid=" + curhandle.data.parklist[curhandle.data.delayParkIndex].ID + "&plate=&barcode=" + barcode);
            curhandle.setData(option);
            util.newGoToPage(url);
            return true;
          }

          let curParkName = curhandle.data.parklist[curhandle.data.lx_parkIndex].ParkName || "";
          curhandle.setData(option);

          clearInterval(curhandle.data.cancel_Interval);
          let url = util.createWholeUrl('/' + curhandle.data.mallID + ("/Error/Error?pid=" + curhandle.data.parklist[curhandle.data.parkIndex].ID + "&msg=") + encodeURIComponent(curParkName + "查询结果：" + (curhandle.data.firstMessage == "" ? "未查询到该车牌的停车信息" : curhandle.data.firstMessage)));
          util.newGoToPage(url);
          return
        }
        //console.log("_LX_GetParkFee 2:" + barcode);
        curhandle._LXHandle(barcode);
      }

      if (curhandle.data.hasFee) {
        //console.log("_LX_GetParkFee end succ:" + barcode);
        //clearInterval(curhandle.data.interval);
        let parkID = curhandle.data.parklist[curhandle.data.lx_parkIndex].ID;

        //curhandle.setData(option);
        curhandle.lx_Cancel();

        //clearInterval(curhandle.data.cancel_Interval);
        let url = util.createWholeUrl('/' + curhandle.data.mallID + ("/ParkFee/FeeDetails?pid=" + parkID + "&plate=&barcode=" + barcode));
        util.newGoToPage(url);
        return;
      }
    }, 100);
  },
  _LXHandle(barcode) {
    const curhandle = this;
    let item = curhandle.data.parklist[curhandle.data.lx_parkIndex];
    // console.log(item);
    curhandle.setData({
      isShow_LX: true,
      lx_title: item.ParkName,
      nowNum: this.data.curCount,
      totalNum: curhandle.data.parklist.length
    });
    curhandle.GetParkFee(barcode);
  },
  GetParkFee(barcode) {
    console.log(2);
    //console.log("GetParkFee:" + barcode);
    const curhandle = this;
    curhandle.data.isSeach = true;
    let parkid = curhandle.data.parklist[curhandle.data.lx_parkIndex].ID;
    //车辆车费信息
    curhandle.data.intervalTask = util.invokeAPI_Task(util.apiPrefix('/ParkFee/GetParkFeeV3'), {
      MallID: curhandle.data.mallID,
      ParkID: parkid,
      PlateNo: "",
      Barcode: barcode
    }, {
      successCallback: function (res) {
        if (res != null && res.data != null && res.data.d != null) {
          if (res.data.m == 1) {
            curhandle.data.hasFee = true;
          } else {
            curhandle.data.hasFee = false;
            curhandle.data.lx_parkIndex = (curhandle.data.lx_parkIndex + 1) % curhandle.data.parklist.length;
          }
          curhandle.data.curCount++;
          curhandle.data.isSeach = false;
        } else {
          curhandle.data.hasFee = false;
          curhandle.data.curCount++;
          curhandle.data.isSeach = false;
          curhandle.data.lx_parkIndex = (curhandle.data.lx_parkIndex + 1) % curhandle.data.parklist.length;
        }
        //console.log("GetParkFee successCallback:" + barcode);
      },
      errorCallback: function (res) {
        //console.log("err", res);
        if (res.errMsg.indexOf('abort') > -1) {
          curhandle.data.delayParkIndex = curhandle.data.lx_parkIndex;
        }
        curhandle.data.hasFee = false;
        curhandle.data.curCount++;
        curhandle.data.isSeach = false;
        curhandle.data.lx_parkIndex = (curhandle.data.lx_parkIndex + 1) % curhandle.data.parklist.length;
        //console.log("GetParkFee errorCallback:" + barcode);
      }
    });
  },
  _cancelTask() {
    const curhandle = this;
    curhandle.data.cancel_Interval = setInterval(function () {
      if (curhandle.data.isSeach) {
        //console.log("_cancelTask:" + curhandle.data.cancel_Interval);
        curhandle._taskAbort();
        clearInterval(curhandle.data.cancel_Interval);
        curhandle._cancelTask();
      }
    }, 5000);
  },
  lx_Cancel(e) {
    const curhandle = this;
    clearInterval(curhandle.data.interval);
    clearInterval(curhandle.data.cancel_Interval);
    curhandle.setData({
      hasFee: false,
      isSeach: false,
      interval: 0,
      lx_parkIndex: curhandle.data.parkIndex,
      isShow_LX: false,
      nowNum: 0,
      totalNum: 0,
      curCount: 1,
      delayParkIndex: -1
    });
  },
  _taskAbort() {
    let task = this.data.intervalTask;
    if (task != null) {
      //console.log("_taskAbort:1");
      task.abort();
    }
  },
  pickTap(e) {
    const curHandle = this;
    curHandle.changePickView(!curHandle.data.pickIsShow);
  },
  changePickView(isShow) {
    if (this.data.isPickNow) {
      return;
    }
    console.log(3, isShow);
    this.data.isPickNow = true;
    this.setData({
      pickIsShow: isShow,
      isMove: !isShow
    })
    this.data.isPickNow = false;
  },
  clCB(e) {
    console.log(2);
    this.changePickView(false);
  },
  cfCB(e) {
    const pickItem = e.detail.pickItem, indexVal = e.detail.indexVal;
    this.changePickView(false);
    console.log('pickItem', pickItem);

    this.setData({
      pid: pickItem.ID,
      parkIndex: indexVal,
      lx_parkIndex: indexVal,
      RemainCount: pickItem.RemainCount,
      IsHideVacancy: pickItem.IsHideVacancy
    });
    this._switchPark();
  }
}))