// newPackage/redpackets/sendpacket/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const app = getApp()
const $Domain_custom_WebSite = getApp().globalData.domain + 'a/custom/'
Page(
  master.build({

    /**
     * 页面的初始数据
     */
    data: {
      isdisabled: true,
      orderNo: '',//订单号 
      redId: '',  //接口返回的红包id
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function (res) {
      var self = this
      //取红包id
      if (!common.isNullOrEmpty(self.data.redId)) {
        return {
          title: "收到储值卡红包点击领取",
          path: common.getShareUrl(`${app.globalData.domain}a/custom/${app.globalData.mallId}/deposit/receivepacket?redEnvelopeID=${self.data.redId}`),
          imageUrl: common.formatImgUrl("http://i1.mallcoo.cn/sp_mall/8a34ec1f-e7fe-4fc4-acd3-4a3bd0ffd116_750x440_4_0_80.png", 300, 300, 3, 100, '_raw'),
        }
      } else {
        return {
          title: "回到储值卡首页",
          path: common.getShareUrl(`${app.globalData.domain}a/custom/${app.globalData.mallId}/deposit/mydeposit`),
          imageUrl: common.formatImgUrl("http://i1.mallcoo.cn/sp_mall/8a34ec1f-e7fe-4fc4-acd3-4a3bd0ffd116_750x440_4_0_80.png", 300, 300, 3, 100, '_raw'),
        }
      }
    },
    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl);
        return;
      }
      if (this.options.orderNo) {
        this.setData({
          orderNo: this.options.orderNo
        })
      }
    },

    getredid() {
      var self = this
      var postData = {
        MallID: app.globalData.mallId,
        OrderNo:self.data.orderNo,
      };

      common.invokeAPI(app.globalData.domain + 'api/custom/Deposit/HandOutRedEnvelope', postData, {
        successCallback: function (res) {
          var result = res.d
          //拿到红包id，拼到分享链接里
          if (!common.isNullOrEmpty(result)) {
            self.setData({
              redId: result
            })
          }
        },
        errorCallback: function (err) {
          wx.showModal({
            title: '提示',
            content: err.e,
            showCancel: false,
            success: function (res) {
              if (res.confirm) {
                var url = `${app.globalData.domain}a/custom/${app.globalData.mallId}/deposit/mydeposit`
                common.goRoutePage(url)
              } else if (res.cancel) {
                console.log('用户点击取消')
              }
            }
          })
        }
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () {
      this.getredid()
    },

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
    onPullDownRefresh: function () {

    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {

    },
  })
)