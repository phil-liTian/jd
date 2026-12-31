

const master = require("../../../utils/app/master.js");
const common = require('../../../utils/common.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    mobile:''
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

  },

  gotoShop() {
    if(!common.isNullOrEmpty(this.data.mobile)){
      let shopurl = getApp().globalData.domain + "a/shopping/11940?_login_user=" + this.data.mobile;
      var pathUrl = getApp().globalData.domain + 'a/liteapp/' + getApp().globalData.mallId + '/navigateToMiniProgram?appId=wxb85aab58160ce69b'
      let path = '/pages/index/index?q=' + encodeURIComponent(shopurl);
      if (!common.isNullOrEmpty(path)) {
        pathUrl = pathUrl + '&path=' + encodeURIComponent(path)
      }
      common.goRoutePage(pathUrl);
    }

  },
  gotoTicket() {
    if(!common.isNullOrEmpty(this.data.mobile)){
      let promotionURL = getApp().globalData.domain + "a/hui/11940/promotion/detail?id=68542&_login_user=" + this.data.mobile;
      var pathUrl = getApp().globalData.domain + 'a/liteapp/' + getApp().globalData.mallId + '/navigateToMiniProgram?appId=wxb85aab58160ce69b'
      let path = '/pages/index/index?q=' + encodeURIComponent(promotionURL);
      if (!common.isNullOrEmpty(path)) {
        pathUrl = pathUrl + '&path=' + encodeURIComponent(path)
      }
      common.goRoutePage(pathUrl);
    }

  },

  getMallCard: function () {
    let self = this;
    wx.showLoading({
      title: '',
    });
    common.invokeAPI(getApp().globalData.domain + "api/user/user/GetMallCardInfo", {
      MallID: getApp().globalData.mallId
    }, {
      successCallback: function (res) {
        wx.hideLoading();
        if(res.d != null && res.d.Mobile != null){
          self.setData({
            mobile: res.d.Mobile
          })
        }
      },
      errorCallback: function (res) {
        wx.hideLoading();
        //如果没有会员卡的话，就跳转到开卡页面
        if (res.m == 403) {
          self.gotoOBC();
        } else {
          common.showToast(common.errMsg(res.e));
          //ui_ctrl.showError(errMsg(res.e));
        }
      }
    })
  },

  gotoOBC: function () {
    let localurl = getApp().globalData.domain + 'a/custom/' + getApp().globalData.mallId + '/SBSHGC/DiscountAD';
    var url = getApp().globalData.domain + 'a/user/' + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(localurl);
    common.goRoutePage(url, "reLaunch");
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {
     this.getMallCard()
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
    let shareUrl = this.shareUrl;
    return {
      path: shareUrl,
    }
  }
}))
