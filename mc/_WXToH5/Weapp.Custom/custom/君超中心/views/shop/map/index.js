// views/identity/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page({
  /**
   * 页面的初始数据
   */
  data: {
    appId: 'wxff550753db950686',
    path: 'pages/index/index?pC=gzjczx&navDes=',
    extraData: {},
    shopId: '',
    type: 0,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      shopId: options.shopId,
      navDes:options.navDes,
    })
    let postData = {
      MallID: getApp().globalData.mallId,
      ShopID: this.data.shopId,
      ThirdType: 1,
      DevID: 1654,
    }
    let _this = this
    if(_this.data.appId){
      common.invokeAPI(
        `${getApp().globalData.domain}api/customv3/Common/GetThirdCodeByShopID`,
        postData,
        {
          successCallback: function (res) {
            if (res.m == 1 && res.d && res.d.data && res.d.data.length > 0) {
              var path = _this.data.path
              _this.setData({
                type: 0,
                path: `${path}id,${res.d.data[0].ShopCode}`,
              })
              _this.jump()
            } else {
              console.log('未配置')
              _this.setData({
                type: 2,
              })
            }
          },
          errorCallback: function (res) {
            _this.setData({
              type: 2,
            })
            console.log('获取第三方ID失败')
            console.log(res)
          },
        },
        1
      )
    }else{
      _this.setData({
        type: 0,
        path: `${_this.data.path}${_this.data.navDes}`,
      })
      _this.jump()
    }
   
  },

  jump: function () {
    let jsonParams = {}
    try {
      jsonParams = JSON.parse(this.data.params)
    } catch (e) {}
    let _this = this
    wx.navigateToMiniProgram({
      appId: this.data.appId,
      path: this.data.path,
      extraData: jsonParams,
      fail: function (res) {
        _this.setData({
          type: 1,
        })
        console.log('跳转小程序失败！')
        console.log(res)
      },
      success: function () {
        console.log('跳转小程序成功！')
      },
    })
  },

  goback: function () {
    if (getCurrentPages().length > 1) {
      if (
        getCurrentPages()[getCurrentPages().length - 2].route ==
        'pages/index/index'
      ) {
        common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
      } else {
        wx.navigateBack()
      }
    } else {
      common.goRoutePage(getApp().globalData.homePageUrl, 'reLaunch')
    }
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {},

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {},

  /**
   * 页面相关事件处理函数--监听用户下拉动作
   */
  onPullDownRefresh: function () {},

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {},
})
