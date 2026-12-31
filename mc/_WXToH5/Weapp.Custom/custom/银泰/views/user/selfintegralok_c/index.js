const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    scanType:'',
    isSuccess: '1',
    recommendData: {},
  },
  //继续积分
  continuepoint: function () {
    let self = this;
    var url = self.domain + 'a/user/' + getApp().globalData.mallId + "/selfIntegral";// + self.data.scanType;
    common.goRoutePage(url, "reLaunch");

  },
  //查看申请记录
  seerecord:function(){
    let self = this;
    common.goRoutePage(self.domain + 'a/user/' + getApp().globalData.mallId + "/ApplyRecord")
  },
  //获取商场推荐位
  getrecommend: function () {
    var self = this;
    common.invokeAPI(self.domain + "api/content/Recommend/GetRecommend", { "MallID": getApp().globalData.mallId, ModuleID: 6, RefID: '', SubModuleID: 62 }, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var imgUrl = common.formatImgUrl(res.d.Photo);
          res.d.Photo = imgUrl;
          if (!common.isNullOrEmpty(res.d.ResUrl)) {
            // var dataHref = res.d.ResUrl.replace("{PPRID}", res.d.ID);
            // res.d.ResUrl = dataHref;
          } else {
            res.d.ResUrl = '';
          }
          self.setData({
            recommendData: res.d
          })
        }
      }
    })

  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (options && options.scanType) {
      this.setData({
        scanType:options.scanType
      })
      if(!common.isNullOrEmpty(options.isSuccess)){
        this.setData({
          isSuccess:options.isSuccess
        })
      }
    }
     this.getrecommend();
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

  // /**
  //  * 用户点击右上角分享
  //  */
  // onShareAppMessage: function () {

  // }
}))