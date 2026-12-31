// views/identity/index/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')

Page({
  /**
   * 页面的初始数据
   */
  data: {
    appId: '',
    path: '',
    extraData: {},
    isShow: false,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      appId: options.appId ? options.appId : (options.appid ? options.appid : ''),
      path: options.path ? decodeURIComponent(options.path) : '',
      params: options.params ? decodeURIComponent(options.params) : '',
      couponId: options.couponId ? options.couponId : '',
    })
    this.jump()
  },

  jump: function () {
    let jsonParams = {}
    try {
      jsonParams = JSON.parse(this.data.params)
    } catch (e) { }
    let _this = this
    var path = this.data.path

    if (path.includes('{token}') || path.includes('{Vcode}') || path.includes('{tokenv2}')) {
      Promise.all([this.GetEncryptCardNoV2(path.includes('{token}'))])
        .then(res => {
          var result = res[0]
          var path = this.data.path
          path = path.replace(/{token}/g, result.Token)
          path = path.replace(/{Vcode}/g, result.CouponCode)
          path = path.replace(/{tokenv2}/g, result.TokenV2)
          console.log('[navigateToMiniProgram] path:', path, 'appId:', _this.data.appId, 'jsonParams:', jsonParams)
          wx.navigateToMiniProgram({
            appId: _this.data.appId,
            path: path,
            extraData: jsonParams,
            fail: function (res) {
              console.log('跳转小程序失败！', res)
              _this.setData({
                isShow: true,
              })
            },
            success: function () {
              console.log('跳转小程序成功！')
              wx.navigateBack({
                delta: 1,
              })
            },
          })
        })
        .catch(() => { })
    } else {
      console.log('[navigateToMiniProgram] path:', _this.data.path, 'appId:', _this.data.appId, 'jsonParams:', jsonParams)
      wx.navigateToMiniProgram({
        appId: _this.data.appId,
        path: _this.data.path,
        extraData: jsonParams,
        fail: function (res) {
          console.log('跳转小程序失败！')
          console.log(res)
          _this.setData({
            isShow: true,
          })
        },
        success: function () {
          console.log('跳转小程序成功！')
          wx.navigateBack({
            delta: 1,
          })
        },
      })
    }

  },

  //获取登录人信息（含TokenV2/Token/CouponCode，供新跳转逻辑使用）
  GetEncryptCardNoV2: function (hasToken) {
    let self = this
    let url = `${getApp().globalData.domain}api/customv3/GH/GetEncryptCardNoV2`
    let data = {
      MallId: getApp().globalData.mallId,
      CouponId: this.data.couponId,
      HasToken: hasToken ? true : false,
    }
    return new Promise(function (resolve, reject) {
      common.invokeAPI(url, data, {
        successCallback: function (res) {
          if (res != null && res.m == 1) {
            if (res != null && res.d.data != null) {
              resolve(res.d.data)
            } else if (res.d.bizCode === 403) {
              let Obc = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${self.pageUrl}`
              common.goRoutePage(Obc)
            } else if (res.d.bizCode === 320 || res.d.bizCode === 311) {
              common.goAuthPage(self.pageUrl)
            } else {
              common.showToast(res.d.msg)
            }
          } else {
            common.showToast(res.e || '网络异常，请稍后重试')
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e || '网络异常，请稍后重试')
          reject()
        },
      })
    })
  },
  //获取登录人信息
  getEncryptCardNo: function () {
    let self = this
    let url = `${getApp().globalData.domain}api/customv3/GH/GetEncryptCardNo`
    let data = {
      MallId: getApp().globalData.mallId,
    }
    return new Promise(function (resolve, reject) {
      common.invokeAPI(url, data, {
        successCallback: function (res) {
          if (res != null && res.m == 1) {
            if (res != null && res.d.data != null) {
              resolve(res.d.data)
            } else if (res.d.bizCode === 403) {
              let Obc = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${self.pageUrl}`
              common.goRoutePage(Obc)
            } else if (res.d.bizCode === 320 || res.d.bizCode === 311) {
              common.goAuthPage(self.pageUrl)
            } else {
              common.showToast(res.d.msg)
            }
          } else {
            common.showToast(res.e || '网络异常，请稍后重试')
          }
          reject()
        },
        errorCallback: function (res) {
          common.showToast(res.e || '网络异常，请稍后重试')
          reject()
        },
      })
    })
  },
  //获取登录人信息
  GetEncryptCardNoAndCouponId: function () {
    let self = this
    let url = `${getApp().globalData.domain}api/customv3/GH/GetEncryptCardNoAndCouponId`
    let data = {
      MallId: getApp().globalData.mallId,
      CouponId: this.data.couponId,
    }
    return new Promise(function (resolve, reject) {
      common.invokeAPI(url, data, {
        successCallback: function (res) {
          if (res != null && res.m == 1) {
            if (res != null && res.d.data != null) {
              resolve(res.d.data)
            } else if (res.d.bizCode === 403) {
              let Obc = `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/obc?redirectUrl=${self.pageUrl}`
              common.goRoutePage(Obc)
            }
            else if (res.d.bizCode === 320 || res.d.bizCode === 311) {
              common.goAuthPage(self.pageUrl)
            } else {
              common.showToast(res.d.msg)
            }
          }else{
            common.showToast(res.e || '网络异常，请稍后重试')
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e || '网络异常，请稍后重试')
          reject()
        },
      })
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