const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    pageData: '',//页面数据
    shopID: '',
  },

  getdata() {
    let self = this;
    let url = `${api.ApiRootUrl_Shopping}Config/Mall/Qualify`
    if (!common.isNullOrEmpty(self.data.shopID)) {
      url = `${api.ApiRootUrl_Shopping}Config/Shop/Qualify`
    }
    common.invokeAPI(url, { MallID: getApp().globalData.mallId, shopId: self.data.shopID }, {
      successCallback: function (res) {
        var pageData = '';
        if (res.m == 1) {
          pageData = res.d.Desc == null ? '' : res.d.Desc;
        }
        self.setData({
          pageData: pageData
        })

      }
    })

  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let shopid = common.isNullOrEmpty(options.shopid) ? '' : options.shopid
    this.setData({
      shopID: shopid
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
    this.getdata();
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

}))