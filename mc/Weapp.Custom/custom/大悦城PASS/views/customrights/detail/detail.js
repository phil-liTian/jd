const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: getApp().globalData.windowHeight,
    detailData:{},
  },

  //获取详情
  getDetail() {
    common.invokeAPI(getApp().globalData.domain + 'api/content/Article/GetDetail', {
      MallID: getApp().globalData.mallId,
      ID: this.id,
    }, {
      successCallback: (res)=>{
        let result = res.d
        result.ps = common.formatImgUrl(result.ps, 176, 176, 1, 100, '_raw')
        this.setData({
          detailData:result,
        })
      },
      errorCallback: (res)=> {
      }
    })
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.id = options?.id||''
    this.setData({
      headtit:options?.t||'',
    })
    this.getDetail()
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

}))