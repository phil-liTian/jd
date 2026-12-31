const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
Page(
  master.build({
    data: {},
    onLoad: function() {
      const requestData = {
        MallID: getApp().globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetUserAndMallCard', requestData, {
        successCallback: res => {
          const CardLevel = res.d?.CardLevel
          if (CardLevel >= 4) {
            wx.navigateToMiniProgram({
              appId: 'wx5452cae53494bc87',
              path: '/pages/index/index',
              extraData: {
                carparkparams: '28,4',
              },
              fail: function(res) {
                console.log('跳转小程序失败！')
                console.log(res)
              },
              success: function() {
                console.log('跳转小程序成功！')
              },
            })
            // const params = encodeURIComponent(JSON.stringify({ carparkparams: '28,4' }))
            // const path = encodeURIComponent('/pages/index/index?carparkparams=28,4')
            // common.goRoutePage(
            //   `${getApp().globalData.domain}a/redirect/${
            //     getApp().globalData.mallId
            //   }/navigateToMiniProgram?appId=wx5452cae53494bc87&path=${path}&params=${params}`,
            // )
          } else {
            common.showToast('抱歉，您不是至尊会员，无法预约停车位哦~', 'none', 3000)
            setTimeout(() => {
              wx.navigateBack()
            }, 2000)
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
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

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
