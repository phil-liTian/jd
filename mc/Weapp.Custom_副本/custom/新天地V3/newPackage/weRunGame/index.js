const master = require('../../utils/app/master.js')
const common = require('../../utils/common')
import {bindWeChatData} from '../../extra/apis/user/index'
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {},

    /**
     * 生命周期函数--监听页面加载
     */
    onShow: function () {
      Promise.all([this.getWeRunData(), this.getLocationPromise()]).then(res => {
        console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', res)
        const [{encryptedData, iv, code},{longitude,latitude} ] = res
        const {appId, homePageUrl} = getApp().globalData
        bindWeChatData({
          Code: code,
          IV: iv,
          AppId: appId,
          EncryptedData: encryptedData,
          Latitude: latitude,
          Longitude: longitude,
        }).then(res => {
          if(res?.d?.bizCode === 1) {
            common.goRoutePage( decodeURIComponent(this.options.cUrl || homePageUrl), 'redirectTo')
          }
        })
      }).catch((error) => {
        console.log('%c ===>error', 'font-size:20px;color:#5c5c;',error )
        this.confirmAuth(error?.errMsg === 'getLocation:fail auth deny' ? 'location': 'werun')
      })
    },
    /* 拒绝授权弹窗引导，取消则返回上一页 */
    confirmAuth (type = 'werun') {
      console.log('%c ===>holmes', 'font-size:20px;color:#5c5c;', type)
      wx.showModal({
        title: '提示',
        content: type === 'werun' ? '您未开启微信运动的权限，请点击确定去开启权限.' : '您未开启地理位置的权限，请点击确定去开启权限.',
        success: res => {
          if (res.confirm) {
            // 用户点击确定，跳转到设置页，引导用户授权
            wx.openSetting({
              success: () => {
                wx.authorize({
                  scope: ['scope.werun', 'scope.userLocation'],
                  success () {
                  },
                })
              },
            })
          } else if (res.cancel) {
            // 用户点击取消，返回上一页
            wx.navigateBack({ delta: 1 })
          }
        },
      })
    },
    getWeRunData () {
      return new Promise((resolve,reject) => {
        wx.login({
          success: e => {
            const { code } = e
            wx.getWeRunData({
              success:  data => {
                const { encryptedData, iv } = data
                resolve({encryptedData, iv, code})
              },
              fail: (error) => {
                reject(error)
              },
            })
          },
          fail (error) {
            reject(error)
          },
        })

      })
    },
    getLocationPromise () {
      return new Promise((resolve, reject) => {
        wx.getLocation({
          type: 'wgs84',
          success (res) {
            resolve(res)
          },
          fail (error) {
            reject(error)
          },
        })
      })
    },
  })
)
