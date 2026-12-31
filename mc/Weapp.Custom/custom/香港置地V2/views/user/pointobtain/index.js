const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight,
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    pointData:{},
    pointDialog:{},
    showPointDialog:false
  },

  getPointDialogConfig: function (state) {
    const jifen = getApp().globalData.jifen
    switch (state) {
      case 3:
      case 4:
        return {
          type: 'invalid',
          title: '二维码有误',
          desc: `请到服务台进行人工${jifen}！`,
          buttonText: '知道了',
          action: 'back'
        }
      case 5:
      case 6:
        return {
          type: 'claimed',
          title: '该小票已被领取',
          desc: `该小票消费${jifen}已被领过了哦~\n关注微信，享受更多优惠~`,
          buttonText: '知道了',
          action: 'back'
        }
      case 7:
        return {
          type: 'success',
          title: `${jifen}领取成功`,
          desc: `可在${jifen}明细中查看`,
          buttonText: `查看${jifen}明细`,
          action: 'points'
        }
      case 8:
        return {
          type: 'failed',
          title: `${jifen}领取失败`,
          desc: '很抱歉，服务器开小差了，请稍后再试！',
          buttonText: '立即重试',
          action: 'retry'
        }
      case 9:
        return {
          type: 'expired',
          title: `${jifen}已过期`,
          desc: `该小票已过有效期，暂时无法领取${jifen}`,
          buttonText: '知道了',
          action: 'back'
        }
      case 10:
        return {
          type: 'processing',
          title: `${jifen}申请已提交`,
          desc: `系统正在处理中，您可以稍后在${jifen}详情中查看结果。请保留您的二维码小票直至确认${jifen}成功`,
          buttonText: `查看${jifen}详情`,
          action: 'points'
        }
      default:
        return null
    }
  },

  openPointDialog: function (state, pointData) {
    const pointDialog = this.getPointDialogConfig(state)
    if (!pointDialog) {
      return false
    }
    this.setData({
      pointData: pointData,
      pointDialog: pointDialog,
      showPointDialog: true
    })
    return true
  },

  openErrorPointDialog: function (msg) {
    this.setData({
      pointDialog: {
        type: 'error',
        title: '提示',
        desc: msg || '网络异常，请稍后再试！',
        buttonText: '知道了',
        action: 'back'
      },
      showPointDialog: true
    })
  },

  closePointDialog: function () {
    this.setData({
      showPointDialog: false
    })
  },

  confirmPointDialog: function () {
    const pointDialog = this.data.pointDialog
    this.setData({
      showPointDialog: false
    })
    if (pointDialog.action === 'points') {
      common.goRoutePage(`${this.domain}a/user/${getApp().globalData.mallId}/Point/List`)
      return
    }
    if (pointDialog.action === 'retry') {
      this.getBonus()
      return
    }
    if (getCurrentPages().length > 1) {
      wx.navigateBack()
      return
    }
    common.goRoutePage(`${this.domain}a/home/${getApp().globalData.mallId}`)
  },

  consumeVerify: function () {
    let self = this;
    common.invokeAPI(self.domain + "a/p/api/Consume/Verify", this.data.postData, {
      successCallback: function (res) {
        let data = res.d;
        let state = data.State;
        var fixurl = data.JumpUrl;
        if (!common.isNullOrEmpty(fixurl)) {
          if (fixurl.indexOf('callbackUrl') > -1) {
            fixurl = fixurl.replace('callbackUrl', 'redirectUrl');
          }
          var options = {};
          var parametsArr = [];
          if (fixurl.indexOf('?') > 0) {
            parametsArr = fixurl.substring(fixurl.indexOf('?') + 1).split('&');
            if (parametsArr.length > 0) {
              for (var i in parametsArr) {
                options[parametsArr[i].split('=')[0]] = parametsArr[i].split('=')[1];
              }
            }
          }
          options.redirectUrl = decodeURIComponent(options.redirectUrl) + "&opsdata=" + options._ops_data;
          fixurl = fixurl.substring(0, fixurl.indexOf('?') + 1) + "redirectUrl=" + encodeURIComponent(options.redirectUrl);
          data.JumpUrl = fixurl;
        }
        
        if (state != 1 && state != 2) {
          self.openPointDialog(state, data)
          return
        }
        //let jumpUrl = data.JumpUrl;
        self.setData({
          pointData: data
        })
      },
      errorCallback: function (res) {
        self.openErrorPointDialog(res.e ? res.e : res.errMsg)
      }
    });
  },

  getBonus: function () {
    let self = this;
    let postdata = {
      MallID: getApp().globalData.mallId,
      PprID: this.data.pointData.ID
    }
    wx.showLoading({
      title: '加载中',
      mask: true
    })
    common.invokeAPI(self.domain + "a/p/api/Consume/GetBonus", postdata, {
      successCallback: function (res) {
        wx.hideLoading();
        let state = res.d.State;
        let pointData = Object.assign({}, self.data.pointData, res.d)
        if (self.openPointDialog(state, pointData)) {
          return
        }
        self.openErrorPointDialog('领取结果返回异常，请稍后再试！')
      },
      errorCallback: function (res) {
        wx.hideLoading();
        self.openErrorPointDialog(res.e ? res.e : res.errMsg)
      }
    });
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let postData = {};
    for (var key in options){
      if (key != "pageUrl"){
        postData[key] = options[key];
      }
    }
    this.setData({
      postData: postData,
      jifen: getApp().globalData.jifen
    })
    this.consumeVerify();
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

}))
