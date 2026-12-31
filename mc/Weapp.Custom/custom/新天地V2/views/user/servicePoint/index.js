const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
Page(master.build({
  data:{
    mallId:getApp().globalData.mallId,
    bgUrl:'https://i1.mallcoo.cn/sp_mall/7axfue55-5b77-44a8-82f9-a38c39cc5c32.png',
  },
  onLoad: function () {
    this.getUserInfo()
  },
  getUserInfo () {
    
    var _this = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(`${getApp().globalData.domain}api/user/user/GetMallCardInfo`, postData, {
      successCallback: function (res) {
        res.d.Avatar = common.formatImgUrl(res.d.Avatar, 164, 164, 1, 100, '_raw')
        _this.setData({
          userdef: `${getApp().globalData.mallId}-${res.d.UID}`,
        })
      },
      errorCallback: function (res) {
        console.log('GetMallCardInfo----获取用户信息失败')
      },
      tokenInvalid: function () {
        console.log('GetMallCardInfo----tokenInvalid获取用户信息失败')
      },
    })

    let data = {
      MallID: getApp().globalData.mallId,
    }
    let that = this
    common.invokeAPI(`${getApp().globalData.domain}api/custom/xtd/GetHeaderComponentUser`, data, {
      successCallback (res) {
        res.d.Avatar = common.formatImgUrl(res.d.Avatar, 164, 164, 1, 100, '_raw')
        that.setData({
          userInfo: res.d,
        })
      },
      errorCallback (res) {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },
}))
