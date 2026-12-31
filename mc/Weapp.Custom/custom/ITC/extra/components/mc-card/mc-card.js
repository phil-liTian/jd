// components/mc-canlender_xtd/mc-canlender_xtd.js
const common = require('../../../utils/common.js')
Component({
  /**
   * 组件的属性列表
   */
  properties: {
    
  },
  options: {
    styleIsolation: 'apply-shared'
  },
  /**
   * 组件的初始数据
   */
  data: {
    url: '',
    userInfo: {},
    userCard: false,
  },

  /**
   * 组件的方法列表
   */
  methods: {
    //获取数据
    getUserInfo() {
      var that = this
      let postData = {
        MallID: getApp().globalData.mallId
      };
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
        successCallback: function (res) {
          if(res.d){
            var userInfo = res.d
            if (!common.isNullOrEmpty(userInfo.QrCode)) {
              var qrCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateQrCode?code=" + userInfo.QrCode + "&w=440&h=440";
              var barCodeUrl = getApp().globalData.domain + "a/home/" + getApp().globalData.mallId + "/service/CreateBarCode?code=" + userInfo.BarCode + "&w=710&h=140";
            }
            userInfo.qrCodeUrl = qrCodeUrl
            userInfo.barCodeUrl = barCodeUrl
            console.log(userInfo)
            debugger
            that.setData({
              userInfo: userInfo
            }, function() {
              that.getCard()
            })
          }
        },
        errorCallback: function (res) { }
      },1);
    },
    //获取卡片
    getCard() {
      var that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        Code: 'ITC_CardPhotos'
      };
      common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetIconList', postData, {
        successCallback: function (res) {
          if(res.d){
            var img = common.formatImgUrl(res.d[that.data.userInfo.CardLevel - 1].Icon)
          }
          that.setData({
            url: img
          })
        },
        errorCallback: function (res) { }
      },1);
    },
    changeCodeStatus() {
      console.log(111)
      this.triggerEvent('show')
    }
  },
  ready() {
    this.getUserInfo()
  }
})
