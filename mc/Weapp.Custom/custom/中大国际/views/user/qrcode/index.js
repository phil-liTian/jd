const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');
const app = getApp();
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    detail:{}
  },

  //展示二维码、条形码
  getMallCard: function() {
    let that = this;
    var postData = {
      MallId: app.globalData.mallId,
    }
    common.invokeAPI(api.ApiRootUrl_User + 'MallCard/Get', postData, {
      successCallback: function(res) {
        let detail = res.d;
        if (detail != null) {
          let cardNo = detail.CardNo;
          if (!common.isNullOrEmpty(cardNo)) {
            detail.barCodeUrl = `${that.domain}a/home/${app.globalData.mallId}/service/CreateBarCode?code=${cardNo}&w=710&h=140`;
            detail.qrCodeUrl = `${that.domain}a/home/${app.globalData.mallId}/service/CreateQrCode?code=${cardNo}&w=440&h=440`;
          }
          that.setData({
            detail
          })
        }
      },
      errorCallback: function(res) {
        common.showToast(res.e ? res.e : res.errMsg)
      }
    });
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getMallCard();
  },

  onShow:function(){

  },


}))