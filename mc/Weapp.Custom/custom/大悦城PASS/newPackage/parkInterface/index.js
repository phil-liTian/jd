const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
import { getMallCard } from '../../extra/apis/user.js'
Page(
  master.build({
    data: {},
    onLoad: function () {
      getMallCard().then(res => {
        const {CardLevel} = res.d
        if (CardLevel >= 4) {
          const {domain, mallId} = getApp().globalData
          const params = encodeURIComponent(JSON.stringify({ carparkparams: '28,4' }))
          wx.navigateToMiniProgram({
            appId: 'wx5452cae53494bc87',
            path: '/pages/index/index',
            extraData: {
              carparkparams: '28,4',
            },
            fail: function (res) {
              if(res.errMsg === 'navigateToMiniProgram:fail cancel') {
                wx.navigateBack()
              }else {
                common.goRoutePage(`${domain}a/liteapp/${mallId}/navigateToMiniProgram?appId=wx5452cae53494bc87&path=${encodeURIComponent('/pages/index/index')}&params=${params}`)
              }
            },
            success: function () {
              console.log('跳转小程序成功！')
              wx.navigateBack()
            },
          })
         
        } else {
          common.showToast('抱歉，您不是至尊会员，无法预约停车位哦~', 'none', 3000)
          setTimeout(() => {
            wx.navigateBack()
          }, 2000)
        }
      })
    
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {},

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {
    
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
)
