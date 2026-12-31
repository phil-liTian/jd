// views/point/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    isShow: false,
    cleanupBonus:{
      BonusUrl: app.globalData.domain + 'a/gift/' + app.globalData.mallId
    },
    expiredBounsTips: "",
    totalBonus: "0",
    phoneNumber: "",
    bonusHistoryList: [],
    pageIndex: 1,
    pageSize: 10,
    over: false,
    loading: false,
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: "",
  },
  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.checkOBC();
  },

  checkOBC: function () {
    var requestData = { MallID: app.globalData.mallId };
    let that = this;
    common.invokeAPI(this.domain + "api/user/user/GetMallCard", requestData, {
      successCallback: function (res) {
        that.getBonusTips();
        that.getCleanupBonus();
        that.getBonusHistoryList();
      }, errorCallback: function (res) {
        var redirect = that.domain + "a/user/" + app.globalData.mallId + "/Point/List";
        var obcUrl = that.domain + "a/user/" + app.globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
        common.goRoutePage(obcUrl, "redirectTo");
      }
    });
  },
  getCleanupBonus: function(){
    let that = this;
    var requestData = { MallID: app.globalData.mallId };
    common.invokeAPI(this.domain + "api/custom/point/QueryCleanupBonus", requestData, {
      successCallback: function(res){
        if (res != null && res != "" && res.d != null && res.d != "") {
          res.d.BonusUrl = that.domain + 'a/gift/' + app.globalData.mallId
          that.setData({
            cleanupBonus: res.d
          })
        }
      }
    })
  },
  getBonusTips: function(){
    var requestData = { MallID: app.globalData.mallId };
    let that = this;
    common.invokeAPI(this.domain + "api/user/Bonus/GetUserExpiredBonus", requestData, {
      successCallback: function (res) {
        if (res != null && res != "" && res.d != null && res.d != "" && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
          that.setData({
            expiredBounsTips: res.d.ExpiredBounsTips
          })
        }
      }
    });
  },

  getBonusHistoryList: function(){
    let over = this.data.over;
    if(over){return}
    this.setData({loading: true});
    let pageIndex = this.data.pageIndex;
    let pageSize = this.data.pageSize;
    let bonusHistoryList = this.data.bonusHistoryList;
    let loadText = this.data.loadText;
    let hasLoadingText = this.data.hasLoadingText;
    let hasNoDataText = this.data.hasNoDataText;
    let that = this;
    var requestData = { MallID: app.globalData.mallId, PageIndex: pageIndex, PageSize: pageSize };
    common.invokeAPI(this.domain + "api/user/Bonus/GetBonusHistoryList", requestData, {
      successCallback: function (res) {
        var result = res.d;
        if (result.GetBonusHistoryList.length < pageSize) {
          over = true;
          loadText = "以上为全部";
          hasLoadingText = true;
          that.setData({
            over: over,
            loadText: loadText,
            hasLoadingText: hasLoadingText,
            hasNoDataText: false
          })
          if (result.GetBonusHistoryList.length == 0) {
            if (pageIndex == 1) {
              hasLoadingText = false;
              hasNoDataText = true;
              that.setData({
                hasNoDataText: hasNoDataText,
                hasLoadingText: hasLoadingText
              })
            }
            return;
          }
        }
        pageIndex += 1;
        for (var i in result.GetBonusHistoryList){
          let desc = result.GetBonusHistoryList[i].Desc ? result.GetBonusHistoryList[i].Desc : result.GetBonusHistoryList[i].BonusType;
          let data = "BonusType=" + encodeURIComponent(result.GetBonusHistoryList[i].BonusType)
            + "&BonusTime=" + encodeURIComponent(result.GetBonusHistoryList[i].BonusTime)
            + "&Bonus=" + encodeURIComponent(result.GetBonusHistoryList[i].Bonus)
            + "&Desc=" + encodeURIComponent(desc)
            + "&Remark1=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark1)
            + "&Remark2=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark2)
            + "&Remark3=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark3)
            + "&Remark4=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark4)
          result.GetBonusHistoryList[i].url = that.domain + "a/user/" + app.globalData.mallId + '/point/listDetails?' + data;
          bonusHistoryList.push(result.GetBonusHistoryList[i]);
        }
        that.setData({
          phoneNumber: result.TelPhone,
          totalBonus: result.TotalBonusStr,
          bonusHistoryList: bonusHistoryList,
          loading: false, 
          pageIndex: pageIndex
        })
      }, errorCallback: function (res) {
        wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg, });
      }
    });
  },

  call: function() {
    if (!this.data.phoneNumber) return;
    wx.makePhoneCall({
      phoneNumber: this.data.phoneNumber 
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
    let loading = this.data.loading;
    if (loading) { return; }
    this.getBonusHistoryList();
  },
  viewpop() {
    this.setData({ isShow: true })
  },
  hidemask() {
    this.setData({ isShow: false })
  },

  // /**
  //  * 用户点击右上角分享
  //  */
  // onShareAppMessage: function () {

  // }
}))