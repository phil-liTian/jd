// views/identity/index/index.js
const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')

Page({
  /**
   * 页面的初始数据
   */
  data: {
    appId: '',
    path: '',
    extraData: {},
    isShow:false
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      appId: options.appId ? options.appId : '',
      path: options.path ? decodeURIComponent(options.path) : '',
      params: options.params ? decodeURIComponent(options.params) : ''
    })
    this.jump()
  },

  jump: function () {
    let jsonParams = {};
    try {
      jsonParams = JSON.parse(this.data.params);
    } catch (e) { }
    let _this=this
    Promise.all([this.getCardNo()]).then((res) => {
      var cardNo = res[0]
      var path = this.data.path
      if (path.indexOf("?") > -1) {
        path = path + "&memberCode=" + cardNo
      } else {
        path = path + "?memberCode=" + cardNo
      }
      wx.navigateToMiniProgram({
        appId: _this.data.appId,
        path: path,
        extraData: jsonParams,
        fail: function (res) {
          console.log("跳转小程序失败！");
          _this.setData({
            isShow:true
          })
        },
        success: function () {
          console.log("跳转小程序成功！");
          wx.navigateBack({
            delta: 1
          });
        }
      })
    }).catch(error => {
      console.log(error || "网络异常,请重试")
      console.log("地址：",_this.data.path)
      wx.navigateToMiniProgram({
        appId: _this.data.appId,
        path: _this.data.path,
        extraData: jsonParams,
        fail: function (res) {
          console.log("跳转小程序失败！");
          console.log(res);
          this.setData({
            isShow:true
          })
        },
        success: function () {
          console.log("跳转小程序成功！");
          wx.navigateBack({
            delta: 1
          });
        }
      })
    })

  },

  //获取登录人信息
  getCardNo: function () {
    let self = this
    let url = getApp().globalData.domain + 'api/user/user/GetUserAndMallCard'
    let data = {
      MallId: getApp().globalData.mallId,
    }
    return new Promise(function (resolve, reject) {
      if (!common.isLogin()) {
        resolve("")
      } else {
        common.invokeAPI(url, data, {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              resolve(res.d.CardNo)
            }
            resolve("")
          },
          errorCallback: function (res) {
            resolve("")
          },
          tokenInvalid:function(res){
            resolve("")
          }
        })
      }

    })
  },
  goback: function () {
    if (getCurrentPages().length > 1) {
      if (getCurrentPages()[getCurrentPages().length - 2].route == "pages/index/index") {
        common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
      } else {
        wx.navigateBack()
      }
    } else {
      common.goRoutePage(getApp().globalData.homePageUrl, "reLaunch");
    }
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () { },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () { },

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () { },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () { },
})