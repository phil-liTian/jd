const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      userToken: "",
      title:"",
      showConfirm:false,
      isShowModelMessage:false,
      showModelMessage:"",
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
debugger;
      if (options && options.pageUrl) {
        var pUrl = decodeURIComponent(options.pageUrl)
        if(!common.isNullOrEmpty(pUrl)){
          this.setData({
            redirectUrl: pUrl,
          })
        }
      }

      if (options && options.timestamp) {
        let timestamp = options.timestamp;
        this.setData({
          timestamp: decodeURIComponent(timestamp),
        })
        this.getTicketActivityInfo()
      }

      // console.log("onLoad timestamp= " + this.data.timestamp + "===showConfirm = " + this.data.showConfirm);

    },
    modalConfirm: function () {
      let url = getApp().globalData.domain + "a/user/" + getApp().globalData.mallId + "/center";
      common.goRoutePage(url,"reLaunch");
    },
    confirmation: function(){
      var isLogin = common.isLogin()

      // console.log("confirmation = " + isLogin + "===pageUrl = " + this.pageUrl);
      // console.log("confirmation = " + isLogin + "===showConfirm = " + this.data.showConfirm);

      if(isLogin){
        this.confirmationTicket()
      }else{
        debugger
        common.goAuthPage(this.data.redirectUrl);
      }
    },
    confirmationTicket: function () {
      var self = this

      if(common.isNullOrEmpty(self.data.timestamp)){
        self.setData({
          isShowModelMessage: true,
          showModelMessage: "链接已失效"
        })
        return false;
      }

      let data = {
        MallID: getApp().globalData.mallId,
        Timestamp: self.data.timestamp
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/DYCFL/ConfirmationTicket', data, {
        isShowLoading:true,
        successCallback: (res) => {
          console.log("ConfirmationTicket = " + res.m);
          self.setData({
            isShowModelMessage: true,
            showModelMessage: "领取成功"
          })
        },
        errorCallback: (res) => {
          console.log("ConfirmationTicket = " + res.m + "===errorCallback = " + res.e);
         if(!common.isNullOrEmpty(res.e)){
          self.setData({
            isShowModelMessage: true,
            showModelMessage: res.e
          })
         }
        }
      });

    },
    getTicketActivityInfo: function () {
      var self = this
      if(common.isNullOrEmpty(self.data.timestamp)){
        self.setData({
          isShowModelMessage: true,
          showModelMessage: "链接已失效"
        })
        return false;
      }
      let data = {
        MallID: getApp().globalData.mallId,
        Timestamp: self.data.timestamp
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/DYCFL/GetTicketActivityInfo', data, {
        isShowLoading:true,
        successCallback: (res) => {
          self.setData({
            showConfirm: true,
          })
        },
        errorCallback: (res) => {
          if(res.m == 2 || res.m == 0){
            self.setData({
              isShowModelMessage: true,
              showModelMessage: res.e
            })
          }else{
            wx.showToast({
              icon: 'none',
              duration: 3000,
              title: res.e ? res.e : ""
            });
          }
        }
      });
     
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () {

    },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function () {

    },
  })
)
