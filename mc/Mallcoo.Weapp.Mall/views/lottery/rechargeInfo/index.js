// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    _WinRecordID:"",
    rechargeInfo:{
     
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {
    let that = this;
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function(res) {
        that.setData({
          windowHeight: res.windowHeight - that.data.navigationBarHeight
        })
      },
    })
    this.setData({
      _WinRecordID: options.WinRecordID
    })

    this.getRechargeInfo();
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },
  getRechargeInfo: function () {
    let _this = this;
    let postData = {
      WinRecordID:_this.data._WinRecordID,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/fun/Lottery/V1/Record/GetRechargeInfo', postData, {
      successCallback: function (res) {
        if (res.d) {
          let resData = res.d;
          _this.setData({
            rechargeInfo:resData
          });
        }
      },
      errorCallback: function (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg||"获取信息失败",
        })
      },
    })
  }
  
}))