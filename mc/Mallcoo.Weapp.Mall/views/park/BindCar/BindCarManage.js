var util = require("../utils/util.js");
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pid: -1,//车场id
    headTitle: '车辆管理',
    bindCarList:[
      // { "PlateNo": "赣L88376", "AuthChannel": 2},
      // { "PlateNo": "赣L88377", "AuthChannel": 1 },
      // { "PlateNo": "赣L88378", "AuthChannel": 0 }
    ],//绑定的车牌列表
    bindCarNumber: 1,//可绑车数量
    surplusTimesOfMonth:0,//当月剩余绑定次数
    numberLimited: 0,
    bindCarInfoLength: 0,
    isSupportNoPwdPay: false,
    isSupportRightsPay: false,
    isShow: false,
    //埋点信息
    _st_data: {
      _cp: "BindCar/BindCarManage",
      _tit: "车辆管理"
    },

    weixinPath:"",
    mCOpendID:""
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      mallID: getApp().globalData.mallId,
      pid: options.pid || 0,
      oMCOpendID: options.MCOpendID || ""
    });
    if (this.data.env) {
      this._getMCOpenid();
    }
  },
  setMcOpenid(mCOpendID){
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
          curHandle.data.mFWS = `${curHandle.data.mDomain}/${getApp().globalData.mallId}${curHandle.data.mFWS}${encodeURIComponent(curpage)}`;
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
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
    //console.log("onReady:"+this.data.openid)
   
  },
  //查询列表
  getBindCarList: function () {
    let self = this; 
    //self.data.openid = 'oMSSxt3djSzk0zH-akl7LmDx-cVY';
    var postData = {
      MallID: self.data.mallID,
      OpenID: self.data.mCOpendID,
      isWXApp: true,
      // isConvOpenId: true,
      // subOpenId: self.data.openid,
    };

    //self.setData({ loading: true })

    util.invokeAPI_Util(util.apiPrefix("/BindCar/GetBindCarManageInfoV3"), postData).then(res => {
      let result = res.d, bindCarSetting = result.BindCarSetting;
      self.setData({ 
        //loading: false,
        bindCarNumber: (bindCarSetting != null ? bindCarSetting.BindCarNumber : 0),
        surplusTimesOfMonth: (bindCarSetting != null ? bindCarSetting.SurplusTimesOfMonth : 0),
        numberLimited: (bindCarSetting != null ? bindCarSetting.NumberLimited : 0),  
        bindCarList: (result.BindCarInfo != null && result.BindCarInfo || []),
        bindCarInfoLength: (result.BindCarInfo != null ? result.BindCarInfo.length : 0),
        isSupportNoPwdPay: (result.IsSupportNoPwdPay || false),
        isSupportRightsPay: (result.IsSupportRightsPay || false),
        isShow: true,
        weixinPath: result.WeixinPath
      });
    }).catch(res => {
      wx.showToast({
        icon: 'none',
        title: '加载失败'
      })
    });
  }, 
  gotoPage_Park(e) {
    let url = e.currentTarget.dataset.url, routetype = e.currentTarget.dataset.routetype;
    util.newGoToPage(url, routetype)
    return;
  },
  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {
    let token = common.getAuthToken();
    this.data.IsLogin = !(token == undefined || token == null || String.prototype.trim.call(token) === "");
    if (!this.data.IsLogin) {
      this.gotoLogin();
      return;
    }
    const curHandle = this; 
    curHandle.getBindCarList();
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
  }
}))