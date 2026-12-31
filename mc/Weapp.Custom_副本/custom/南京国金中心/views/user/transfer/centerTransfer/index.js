// newPackage/user/centerTransfer/index.js
const master = require("../../../../utils/app/master.js");
const api = require('../../../../utils/config/api.js')
const common = require("../../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    isactive:true, //默认同意协议
    serviceUrl:'',//协议地址
    mallName:'', //商场名称
  },
  
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var self=this
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    self.getMall(); //获取商场
    self.GetArticle(); //获取协议
  },

  /**
   * 获取商场信息（商场名称、Logo等）
   */
  getMall: function () {
    var that = this
    common.invokeAPI(
      api.LiteAppGetMall,
      {
        ID: getApp().globalData.mallId,
      },
      {
        successCallback: function (res) {
          that.setData({
            mallName: !common.isNullOrEmpty(res.d.Name) ? res.d.Name : that.data.mallName,
          })
        },
        errorCallback: function (err) {
          console.log(err)
        },
      }
    )
  },

  //是否同意
  checktap:function(){
    this.setData({
      isactive:!this.data.isactive
    })
  },
  //协议 获取文章
  GetArticle:function(){
    var _this=this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ConfigKey: "XHJ_MallConfig"
    }
    common.invokeAPI(getApp().globalData.domain+"api/custom/MallExtentionConfig/GetMallExtentionConfig", postData, {
        successCallback: function (res) {
            var ConfigValue = JSON.parse(res.d.ConfigValue);
            _this.setData({
              serviceUrl:ConfigValue.TranslateClauseURL,
            })
        },
        errorCallback: function (res) {
        }
    });
  },
  //授权开通会员
  goTransfer:function(){
    var cardinfoUrl=`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/XHJ/checkTransfer` //登记页
    if (this.data.isactive){
      common.goRoutePage(cardinfoUrl);
    }else{
      common.showToast('请先同意协议');
    }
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
}))