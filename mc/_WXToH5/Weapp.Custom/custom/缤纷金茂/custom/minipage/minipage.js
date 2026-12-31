// pages/mall.js
const master = require('../../utils/app/master.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      this.setData({
        optionObj: options,
      })
      if (options.path) {
        this.setData({
          isonLoad: true,
        })
        const { appId: ownerAppId } = wx.getAccountInfoSync().miniProgram
        const pages = getCurrentPages()
        const currentPage = pages[pages.length - 1].options.path
        const pathObj = JSON.parse(`${currentPage}`)
        const { url, appId, appName, params } = pathObj
        const paramsStr = Object.keys(params)
          .map(key => `${key}=${params[key]}`)
          .join('&')
        if (appId !== ownerAppId) {
          wx.navigateToMiniProgram({
            appId: appId,
            path: `${url}?${paramsStr}`,
            fail (res) {
              // 这里要判断用户点击取消的情况
              if (res.errMsg && res.errMsg.indexOf('cancel') > -1) {
                wx.navigateBack()
                return
              }
              // 微信官方文档提示：从 2.3.0 版本开始，若用户未点击小程序页面任意位置，
              // 则开发者将无法调用此接口自动跳转至其他小程序，
              // 所以提供了一个可点击的弹窗
              wx.showModal({
                title: `即将打开“${appName}”小程序`,
                confirmText: '允许',
                success (res) {
                  // modal 点击取消
                  if (res.cancel) {
                    wx.navigateBack()
                    return
                  }
                  wx.navigateToMiniProgram({
                    appId: appId,
                    path: `${url}?${paramsStr}`,
                    complete () {
                      wx.navigateBack()
                    },
                  })
                },
              })
            },

            success () {
              wx.navigateBack()
            },
          })
        }
      } else {
        wx.navigateBack()
      }
    },
    onShow () {
      // A -> 空白页 ->详情  -> 空白页 -> A
      if (this.data.isonLoad) {
        this.setData({
          isonLoad: false,
        })
      } else {
        wx.navigateBack({
          delta: 1,
        })
      }
    },
  })
)
