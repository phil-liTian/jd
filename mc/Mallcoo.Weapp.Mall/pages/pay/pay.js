Page({
  data: {
    //支付相关参数请求url
    payurl: "",
    resulturl: ""
  },

  //获取加载参数
  onLoad: function(option) {
    console.log(option);
    if (!option) {
      wx.showModal({
        title: '提示',
        content: '支付参数有问题',
        showCancel: false,
        complete: function() {
          wx.navigateBack({});
        }
      })
      return false;
    }

    let self = this;
    self.data.payurl = decodeURIComponent(option.payurl);
    self.data.resulturl = decodeURIComponent(option.resulturl);
    this.getUserOpenCode(function(code) {
      self.requestPayment(code);
    });
  },

  //点击支付
  requestPayment: function(code) {
    var self = this;
    self.setData({
      loading: true
    });
    var common = require("../../utils/common.js");
    //整理参数
    var payurl = self.data.payurl + "&code=" + code + "&LiteAppId=" + getApp().globalData.appId;
    var posturl = payurl.split("?")[0];
    var postData = common.queryStringToObj(payurl.split("?")[1]);
    wx.request({
      url: posturl,
      data: postData,
      method: 'POST',
      dataType: "json",
      success: function(res) {
        console.log(res);
        if (res.data.m != 1) {
          wx.showModal({
            title: '支付失败',
            content: res.data.e,
            showCancel: false,
            complete: function() {
              common.goRoutePage(postData.ResultUrl);
              // wx.navigateTo({
              //   url: '/index/index?callbackurl1=' + encodeURIComponent(postData.ResultUrl),
              // });
            }
          })
          return false;
        }
        var payargs = res.data.d;
        wx.requestPayment({
          timeStamp: payargs.timeStamp,
          nonceStr: payargs.nonceStr,
          package: payargs.packageValue,
          signType: payargs.signType,
          paySign: payargs.sign,
          success: function() {
            self.gotoPage(payargs.OrderResultUrl);
          },
          fail: function(res) {
            self.gotoPage(payargs.OrderResultUrl);
          }

        })
        self.setData({
          loading: false
        })
      }
    })

  },

  //跳转页面
  gotoPage: function(path) {
    var common = require("../../utils/common.js");
    common.goRoutePage(path);
    // wx.navigateTo({
    //   url: '../index/index?callbackurl1=' + encodeURIComponent(path),
    // });
  },

  // 获取code
  getUserOpenCode: function(callback) {
    wx.login({
      success: function(data) {
        callback(data.code);
      },
      fail: function(err) {
        console.log('wx.login 接口调用失败，将无法正常使用开放接口等服务', err)
        callback(err)
      }
    })

  }
})