const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      paysetUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/setpassword`, // 设置支付密码地址,
      changepasUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/changepassword`, // 修改密码地址,
      fogetpasUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/retrievepassword`, // 找回密码地址,
      protolUrl: `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJT/useprotol`, // 用户使用协议地址,
      isSetpas: null,
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {

    },

    // 是否已设置支付密码
    HasPaymentPassword () {
      let postData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/customv3/XingHe/HasPaymentPassword`, postData, {
        successCallback: (res) => {
          if (res.d.bizCode == 1) {
            this.setData({
              isSetpas: true,
            })
          } else {
            this.setData({
              isSetpas: false,
            })
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
      this.HasPaymentPassword()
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

    /**
  * 用户点击右上角分享
  */
    onShareAppMessage: function () {
      let shareUrl = this.shareUrl;
      return {
        path: shareUrl
      }
    },
    onShareTimeline: function () {
      return {
        title: '支付设置',
      }
    },
  })
)
