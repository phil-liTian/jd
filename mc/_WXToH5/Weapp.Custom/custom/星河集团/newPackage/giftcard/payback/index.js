const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')

const app = getApp()

Page(
  master.build({
    data: {
      RefreshTime:'',
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad (options) {
      this.data.tranid = options?.tranid
      this.getMallCard()
    },

    // 展示二维码、条形码
    getMallCard () {
      this.setData({
        ['detaildata.qrCodeShowLoading']: true,
      })
      var postData = {
        MallId: getApp().globalData.mallId,
      }
      common.invokeAPI(`${getApp().globalData.domain}api/user/MallCard/Get`, postData, {
        successCallback: res => {
          let result = res.d
          let detaildata = this.data.detaildata
          if (!common.isNullOrEmpty(result)) {
            detaildata.qrCodeShowLoading = false
            let qrCode = encodeURIComponent(this.data.tranid)
            detaildata.qrCodeUrl = `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}/service/CreateQrCode?code=${qrCode}&w=440&h=440`
          }
          this.setData({
            detaildata,
          })
        },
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
    onHide: function () {
    },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () {
    },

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
