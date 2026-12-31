const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    picList: [{ src: "https://i1.mallcoo.cn/sp_mall/68r7905e-80d7-4ab9-ba01-30887f7d853f_750x340_1_0_80.jpg" }, { src: "https://i1.mallcoo.cn/sp_mall/68r7905e-80d7-4ab9-ba01-30887f7d853f_750x340_1_0_80.jpg" }],
    showToast: false,
    id: '',//试用id,
    detailData: {},
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
  },
  HandleBtn() {
    let self = this;
    if (self.data.detailData.CanTrial) {
      debugger
      if (self.data.detailData.UserHasReport) {
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/probation/order/list`)
      } else {
        common.goRoutePage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/probation/order/confirm?id=${self.data.id}`)
      }
    }
  },
  getHeight() {
    let self = this;
    wx.createSelectorQuery()
      .in(self)
      .select("#bottom")
      .boundingClientRect(rect => {
        if (rect?.height) {
          self.setData({
            windowHeight: self.data.windowHeight - rect.height
          })
        }

      }).exec()
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      id: common.isNullOrEmpty(options.id) ? 0 : options.id
    });
    this.getDetailData();
    this.getHeight();
  },
  getDetailData() {
    let self = this;
    let postData = {
      OnTrialProductId: self.data.id,
      Mallid: getApp().globalData.mallId
    }
    let url = `${api.ApiRootUrl_Custom}THGC/GetOnTrialProductConfig`;
    common.invokeAPI(url, postData, {
      successCallback: function (res) {
        if (res?.d) {
          res.d.Img = common.formatImgUrl(res.d.Img, 750, 340, 0, 100, 'jpg', 1);
          res.d.Points = common.numSeparateFormat(res.d.Points);
          self.setData({
            detailData: res.d
          })
        }

      }, errorCallback: function (err) {

      }
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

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

  /**
   * 用户点击右上角分享
   */
  onShareAppMessage: function () {

  }
})
)