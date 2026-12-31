var util = require("../../utils/util.js");
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pid: -1,//车场id
    headTitle: '停车场',
    parkIndex: 0,
    parklist: [],
    IsHideVacancy: true,
    RemainCount: 0,
    showSureBtn: false,
    hasBarcode:false,
    barcode: "",

    
    isMove: true,
    //埋点信息
    _st_data: {
      _cp: "ParkGarage/getGarageCode",
      _tit: "机械车库扫码页",
      _signid:0
    },
    shareData: {
      ShareTitle: '停车场'
    },

    GarageNo:"", //车库号码
    isShowConfirm:false, //是否显示下单呼叫车辆管理弹框
    handleinfoUrl:""//操作说明

  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    const curHandle = this;
    let GarageNo = options.NO;
    if(GarageNo){
      curHandle.setData({     
        GarageNo,
        isShowConfirm:true
      })
    }
    curHandle.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || 0,
      topValueCalc: (parseFloat(curHandle.data.topPx || 0) + 12),
      oMCOpendID: options.MCOpendID || ""
    });
    this._getData();
    this.getconfigValue();
    this.getUserParkingOrder();
  },
  //跳转去开卡
  gotoOBC: function(message) {
    let curhandle = this;
    let localurl = curhandle.domain + 'a/user/' + getApp().globalData.mallId + '/selfintegral';
		var url = curhandle.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(localurl);
    common.goRoutePage(url, "reLaunch");
  },
  //获取缴费说明
  getconfigValue: function () {
    var that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: 'HL_ParkingSpace_AgreementUrl',
    }
    common.invokeAPI(that.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
      successCallback: (res) => {
        if (res.d) {
          let handleinfoUrl = res.d.ConfigValue;
          this.setData({
            handleinfoUrl
          })
        }
      },
      errorCallback: (res) => { },
    })
  },
  gotoGarageOrder:function(){
       this.callToOrderByGarageNo();
  },
  callToOrderByGarageNo:function(){
    const curhandle = this;
    let data = {
      GarageNo:curhandle.data.GarageNo,
      MallID:curhandle.data.mallID,
      UID:common.getUid()
    }
    util.invokeAPI_Util(app.globalData.domain+'api/custom/HL/CallToOrderByGarageNo', data).then((res) => {
      //console.log(res);
      if (res != null && res.d != null && res.m == 1) {
        let orderID = res.d;
        let url = app.globalData.domain + "a/custom/" + curhandle.data.mallID + "/HL/garageOrderState?orderID="+orderID+"&garageNo="+curhandle.data.GarageNo;
        common.goRoutePage(url);
      }else{
        curhandle.GetMemberProfile();
      }
    }).catch((res) => {
      // if (res.m == 403) {
      //   curhandle.gotoOBC();
      // } else {
      //   common.showToast(common.errMsg(res.e));
      //   //ui_ctrl.showError(errMsg(res.e));
      // }
      console.log('res2', res);
    });
  },
  getUserParkingOrder:function(){
    const curhandle = this;
    let data = {
      MallID:curhandle.data.mallID,
      UID:common.getUid()
    }
    util.invokeAPI_Util(app.globalData.domain+'api/custom/HL/GetUserParkingOrder', data).then((res) => {
      //console.log(res);
      if (res != null && res.d != null && res.m == 1) {
        let orderID = res.d.OrderNo;
        let GarageNo = res.d.GarageNo;
        let url = app.globalData.domain + "a/custom/" + curhandle.data.mallID + "/HL/garageOrderState?orderID="+orderID+"&garageNo="+GarageNo;
        common.goRoutePage(url,"redirectTo");
      }
    }).catch((res) => {
      // if (res.m == 403) {
      //   curhandle.gotoOBC();
      // } else {
      //   common.showToast(common.errMsg(res.e));
      //   //ui_ctrl.showError(errMsg(res.e));
      // }
      console.log('res2', res);
    });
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
  _getMCOpenid(){
    const curHandle = this;
    let mCOpendID = common.getCookie(curHandle.data.mFwsName) || curHandle.data.oMCOpendID || "";
    if(mCOpendID != ""){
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
          curHandle.data.mFWS = `${curHandle.data.mDomain}/${getApp().globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`;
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

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },
  addUuidInfo() {
    const postData = {
      MallID: getApp().globalData.mallId,
      UUID: common.getLigthUID()
    }
    util.invokeAPI_Util(util.apiPrefix('/UUIDInfo/AddUuidInfo'), postData, {
      successCallback: function(res) {},
      errorCallback: function(res) {}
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
  onShow: function() {
    this.getUUID()
    const curhandle = this;
    
    wx.getSystemInfo({
      success: function(res) {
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
  onHide: function() {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function() {

  },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function() {
    this._pullRefresh();
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function() {

  },

  /*
   * 用户点击右上角分享
   */
  onShareAppMessage: function() {
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl
    }
  },
  onShareTimeline: function () {
   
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
    if(this.data.GarageNo == ""){
      wx.showToast({
        title: "请输入机械车库编码",
        icon: 'none',
        duration: 2000
      })
      return;
    }
    // this.setData({
    //   showSureBtn: false
    // });
    wx.hideKeyboard()
    this.setData({
      isShowConfirm:true
    })
  },
  enterBarcode(e){
    if(e.detail.value!=""){
      this.setData({
        hasBarcode: true,
        GarageNo: e.detail.value
      });
    }else{
      this.setData({
        hasBarcode: false,
        GarageNo: ""
      });
    }
  },
  barcodeInputBlur(e){
    if (e.detail.value != "") {
      this.setData({
        hasBarcode: true,
        showSureBtn:true,
        isMove: true
      });
    } else {
      this.setData({
        hasBarcode: false,
        showSureBtn:false,
        isMove: true
      });
    }
  },
  //扫描车库二维码
  scanGarageCode:function(){
    wx.scanCode({
      // onlyFromCamera: true,
      success: (res) => {
        let result = res.result.split("=")[1];
        this.setData({
          GarageNo : result,
          isShowConfirm:true
        })
      },
      error:(res)=>{
        common.showToast("获取失败"+res.d);
        console.log("获取失败:"+res)
      }
    })
  },
  GetMemberProfile: function () {
    var self = this
    let mobile = common.getCookie('_mobile')

    if (common.isNullOrEmpty(mobile)) {
      let url = this.data.pageUrl
      common.goAuthPage(url)
      return false
    }

    let data = {
      MallID: getApp().globalData.mallId,
      CheckMemberKey: mobile,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/HL/GetMemberProfileV3', data, {
      successCallback(res) {
        if (res.d && res.d.MemberProfile) {
          if (res.d.MemberProfile.TierCode != "000000000" && (res.d.mallcard == null || res.d.mallcard.ID == 0)) {
            //线下有会员，正式会有，线上无卡，直接绑卡
            common.goRoutePage(getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/changecard?redirectUrl=" + encodeURIComponent(self.data.redirectUrl), "reLaunch");
            return
          } else if (res.d.MemberType == 1 && res.d.mallcard && res.d.mallcard.ID != 0) {
            //线下有会员，线上有卡 //回首页
            common.goRoutePage(getApp().globalData.domain + "a/home/" + getApp().globalData.mallId, "reLaunch");
            return
          } else {
            //common.showToast(res.d);
          }

        } else {
         // common.showToast(res.d);
        }

      },
      errorCallback: function (err) {
        if (err.m == 10050001) {
          common.showToast(res.d);
        } else if (err.m == -1) {
          common.showToast('接口响应超时，请稍后再试')
        }
      }
    })

  }
}))