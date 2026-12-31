// newPackage/user/centerTransfer/index.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    CardTitle:'',
    userdata:{},
    homeUrl: getApp().globalData.domain + 'a/home/' + getApp().globalData.mallId, 
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    this.getCenterInfo() //获取用户卡级
    this.getextrapoint() //获取到期积分列表
  },
  getCenterInfo() {
    var self = this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/Common/GetUserAndMallCard', postData, {
      isShowLoading: true,
      successCallback(res) {
        if (res.d) {
          let result = res.d
          self.data.CardTitle=result.CardTitle.replace(/\s+/g,"")
          self.setData({
            CardTitle:self.data.CardTitle
          })
        }
      }
    })
  },
  getDay :function(num, str,today){
    if(!today){
      today = new Date();
    }
    today=new Date(today)
    var nowTime = today.getTime();
    var ms = 24 * 3600 * 1000 * num;
    today.setTime(parseInt(nowTime + ms));
    var oYear = today.getFullYear();
    var oMoth = (today.getMonth() + 1).toString();
    if (oMoth.length <= 1) oMoth = '0' + oMoth;
    var oDay = today.getDate().toString();
    if (oDay.length <= 1) oDay = '0' + oDay;
    return oYear + str + oMoth + str + oDay;
  },
  //获取到期积分列表
  getextrapoint(){
    let self=this
    let postData = {
      MallID: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/common/GetClearBonusDetail ', postData, {
      successCallback(res) {
        if (res.d) { 
          var result=res.d
          var userdata = self.data.userdata

          //处理数据
          result.TotalUsableBonus=common.formatNumber(result.TotalUsableBonus)
          result.ClearBonusList.forEach(item=>{
            item.DetailList.forEach(i=>{
              i.ClearTime=common.dateFormat(i.ClearTime,"yyyy-MM-dd")
              i.ClearTime= self.getDay(-1,"-",i.ClearTime)
              i.ClearTime = common.dateFormat(i.ClearTime , 'yyyy年MM月dd日');
            })
          })
          userdata=result

          self.setData({
            userdata:userdata
          })
        }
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
}))