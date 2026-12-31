// views/point/list/index.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    expiredBounsTips: "",
    totalBonus: "0",
    phoneNumber: "",
    bonusHistoryList: [],
    pageIndex: 1,
    pageSize: 20,
    over: false,
    loading: false,
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: "",
    totalgrowth:0,
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.checkOBC();
    this.setData({ jifen: getApp().globalData.jifen })
  },

  checkOBC: function () {
    var requestData = { MallID: getApp().globalData.mallId };
    let that = this;
    common.invokeAPI(api.ApiRootUrl_User + "user/GetMallCard", requestData, {
      successCallback: function (res) {
        that.getBonusTips();
        that.getBonusHistoryList();
      }, errorCallback: function (res) {
        var redirect = that.domain + "a/user/" + getApp().globalData.mallId + "/Point/List";
        var obcUrl = that.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
        common.goRoutePage(obcUrl, "redirectTo");
      }
    });
  },

  getBonusTips: function(){
    var requestData = { MallID: getApp().globalData.mallId };
    let that = this;
    common.invokeAPI(api.ApiRootUrl_User + "Bonus/GetUserExpiredBonus", requestData, {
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
    var requestData = { MallID: getApp().globalData.mallId, pageIndex: pageIndex, pageSize: pageSize };
    common.invokeAPI(`${getApp().globalData.domain}api/customv3/Shared/BonusList`, requestData, {
      successCallback: function (res) {
        console.log('积分列表',res)
        var result = res.d.data;
        that.setData({
          phoneNumber: result.telPhone,
          totalBonus: result.totalBonus,
          totalgrowth:result.extends.growth
        });
        if (result.getBonusHistoryList.length < pageSize) {
          over = true;
          loadText = "以上为全部";
          hasLoadingText = true;
          that.setData({
            over: over,
            loadText: loadText,
            hasLoadingText: hasLoadingText,
            hasNoDataText: false
          })
          if (result.getBonusHistoryList.length == 0) {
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
        for (var i in result.getBonusHistoryList){
          let desc = result.getBonusHistoryList[i].desc ? result.getBonusHistoryList[i].desc : result.getBonusHistoryList[i].bonusType;
					let TotalAmount = common.isNullOrEmpty(result.getBonusHistoryList[i].totalAmount) ? '' : encodeURIComponent(result.getBonusHistoryList[i].totalAmount);
					let PromotionAmount = common.isNullOrEmpty(result.getBonusHistoryList[i].promotionAmount) ? '' : encodeURIComponent(result.getBonusHistoryList[i].promotionAmount);
					let ConsumeSkuList = common.isNullOrEmpty(result.getBonusHistoryList[i].consumeSkuList) ? '' : JSON.stringify(result.getBonusHistoryList[i].consumeSkuList)
          let data = "BonusType=" + encodeURIComponent(result.getBonusHistoryList[i].bonusType)
            + "&BonusTime=" + encodeURIComponent(result.getBonusHistoryList[i].bonusTime)
            + "&Bonus=" + encodeURIComponent(result.getBonusHistoryList[i].bonus)
            + "&Desc=" + encodeURIComponent(desc)
            + "&Remark1=" + encodeURIComponent(result.getBonusHistoryList[i].remark1)
            + "&Remark2=" + encodeURIComponent(result.getBonusHistoryList[i].remark2)
            + "&Remark3=" + encodeURIComponent(result.getBonusHistoryList[i].remark3)
            + "&Remark4=" + encodeURIComponent(result.getBonusHistoryList[i].remark4)
						+ "&MallName=" + encodeURIComponent(result.getBonusHistoryList[i].mallName)
						+ "&TotalAmount=" +  TotalAmount
					+ "&PromotionAmount=" + PromotionAmount
						+ "&ConsumeSkuList=" + ConsumeSkuList;
            result.getBonusHistoryList[i].growth = JSON.parse( result.getBonusHistoryList[i].other).growth
            result.getBonusHistoryList[i].bonusTime = common.dateFormat(result.getBonusHistoryList[i].bonusTime.replace(/-/g,'/'),'yyyy-MM-dd HH:mm:ss')
          result.getBonusHistoryList[i].url = that.domain + "a/user/" + getApp().globalData.mallId + '/point/listDetails?' + data;
          bonusHistoryList.push(result.getBonusHistoryList[i]);
        }
        that.setData({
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

}))