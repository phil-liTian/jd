const common = require('../../../../utils/common.js');
const master = require("../../../../utils/app/master.js");
const app = getApp();
const util = require("../../utils/util.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    secD: 10,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {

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
    console.log(this.options)
    let that = this;
    that.data.OID = that.options.OID || 0;
    that.getDetail();
  },
  getDetail(){
    let that = this, postData = {
      MallID: getApp().globalData.mallId,
      OID: that.data.OID,
    };
    common.invokeAPI(`${util.constObject().apiDomain}CinemaOrder/GetOrderDetail`, postData, {
      successCallback: function (res) {
        console.log('GetOrderDetail', res);
        let data = res.d, opt = {};
        that.data.orderno = data.OrderTradeNo;
        opt['info'] = data;
        opt['sec'] = that.data.secD; 
        console.log(opt);
        
        if (data.CinemaOrderStatus == 3 && (data.CinemaTicketStatus == 2 || data.CinemaTicketStatus == 3)){
          that.gotoDetail();
        }else{
          that.setData(opt);
          that.setRedirect();
        }
      },
      errorCallback: function (res) {

      }
    })
  },
  setRedirect(){
    let that = this;
    if (that.data.intervalStarted) {
      return;
    }
    that.data.intervalStarted = true;
    //todo 开启定时器
    that.data.setTimeInterval = setInterval(function () {
      that.count();
    }, 1000);
  },
  count(){
     let that = this;
     if(that.data.sec == 0){
       that.gotoDetail();
     }else{
       that.setData({
         sec: --that.data.sec
       })
     }
  },
  gotoDetail(){
    clearInterval(this.data.setTimeInterval)
    let url = `${util.constObject().mDomain}order/detail?orderTradeNo=${this.data.orderno}`;
    util.newGoToPage(url, 'redirectTo')
  },
  tapLook(e){
    this.gotoDetail();
  },
  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {
    console.log("hide payresult");
    this.data.intervalStarted = false;
    clearInterval(this.data.setTimeInterval)
  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {
    this.data.intervalStarted = false;
    clearInterval(this.data.setTimeInterval)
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