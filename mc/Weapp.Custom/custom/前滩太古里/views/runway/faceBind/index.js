// views/general/comingsoon.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const siteCommon = require('../../../utils/config/site.js')

const app = getApp()
let timer = null
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      backgroundValue: 'transparent',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      console.log('options', options)
      const faceid = options.faceid
      this._BetaUserBind(faceid)
    },
    _BetaUserBind(faceid) {
      const postData = {
        OpenID: common.getCookie(siteCommon.Cookie_MiniProgramOpenIDName),
        mallid: getApp().globalData.mallId,
        FaceID: faceid,
      }
      console.log('postData', postData)
      common.invokeAPI(`${getApp().globalData.domain}api/custom/tgl/BetaUserBind`, postData, {
        successCallback: res => {
          console.log('res', res)
          if (res.d) {
            const runUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/runway/runHome`
            const url = `${getApp().globalData.domain}a/user/${
              getApp().globalData.mallId
            }/obc?redirectUrl=encodeURIComponent(${runUrl})&_ops_id=20017&_ops_data=${faceid}`
            wx.setStorageSync('isBindFace', true)
            common.goRoutePage(url, 'redirectTo')
          }
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {},
  }),
)
