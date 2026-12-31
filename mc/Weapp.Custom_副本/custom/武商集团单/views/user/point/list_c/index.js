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
    pageSize: 10,
    over: false,
    loading: false,
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: "",
    activeIndex: 0,
    tabs: [
      {
        name: '一年内',
        type: 'year',
      },

      {
        name: '自定义',
        type: 'custom',
      },
    ],
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    const beginTime = this.getBeforeDate(365, new Date())
    const endTime = common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
    const pickStartTime = this.getafterDate(12, false)
    const pickEndTime = common.dateFormat(new Date(), 'yyyy-MM-dd')
    this.setData({
      endTime,
      beginTime,
      pickStartTime,
      pickEndTime,
    })
    this.checkOBC();
    this.setData({ jifen: getApp().globalData.jifen })
  },
  getBeforeDate(n, bcsj) {
    var d = bcsj
    var year = d.getFullYear()
    var mon = d.getMonth() + 1
    var day = d.getDate()
    if (day <= n) {
      if (mon > 1) {
        mon = mon - 1
      } else {
        year = year - 1
        mon = 12
      }
    }
    d.setDate(d.getDate() - n)
    year = d.getFullYear()
    mon = d.getMonth() + 1
    day = d.getDate()

    let s = year + '-' + (mon < 10 ? '0' + mon : mon) + '-' + (day < 10 ? '0' + day : day) + ' ' + '00:00:00'
    return s
  },
  getafterDate(n, showTime = true) {
    let date = new Date()
    let mon = date.getMonth() + 1
    let year = date.getFullYear()
    let days = date.getDate()
    date.setMonth(date.getMonth() - n)
    year = date.getFullYear()
    mon = date.getMonth() + 1 > 10 ? date.getMonth() + 1 : '0' + (date.getMonth() + 1)
    days = date.getDate() > 10 ? date.getDate() : '0' + date.getDate()
    if (!showTime) {
      return year + '-' + mon + '-' + days
    } else {
      return year + '-' + mon + '-' + days + ' ' + '00:00:00'
    }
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
  changeTime(e) {
    const { type, index } = e.currentTarget.dataset
    this.data.pageIndex = 1
    this.setData({
      bonusHistoryList: [],
      over: false
    })
    if (type === 'year') {
      const beginTime = this.getBeforeDate(365, new Date())
      const endTime = common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
      this.setData({
        endTime,
        beginTime,
      })
      this.getBonusHistoryList()
    } else if (type === 'month') {
      const beginTime = this.getafterDate(3)
      const endTime = common.dateFormat(new Date(), 'yyyy-MM-dd HH:mm:ss')
      this.setData({
        endTime,
        beginTime,
      })
      this.getBonusHistoryList()
    } else {
      this.setData({
        showPopup: true,
      })
    }
    this.setData({
      activeIndex: index,
    })
  },
  bindstartTimeChange(e) {
    const value = e.detail.value
    this.setData({
      startTime: value,
    })
  },
  bindendTimeChange(e) {
    const value = e.detail.value
    this.setData({
      endingTime: value,
    })
  },
  hidePopup() {
    this.setData({
      showPopup: false,
    })
  },
  confirmTime() {
    const { startTime, endingTime } = this.data
    if (!startTime) {
      common.showToast('请选择开始时间')
      return
    }
    if (!endingTime) {
      common.showToast('请选择结束时间')
      return
    }
    this.setData({
      showPopup: false,
      beginTime: this.data.startTime + ' ' + '00:00:00',
      endTime: this.data.endingTime + ' ' + '23:59:59',
    })
    this.data.pageIndex = 1
    this.getBonusHistoryList()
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
    var requestData = {
      MallID: getApp().globalData.mallId,
      BonusStartTime: this.data.beginTime,
      BonusEndTime: this.data.endTime,
      PageIndex: pageIndex, PageSize: pageSize };
    common.invokeAPI(api.ApiRootUrl_User + "Bonus/GetBonusHistoryList", requestData, {
      successCallback: function (res) {
        var result = res.d;
        that.setData({
          phoneNumber: result.TelPhone,
          totalBonus: result.TotalBonusStr,
        });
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
					let TotalAmount = common.isNullOrEmpty(result.GetBonusHistoryList[i].TotalAmount) ? '' : encodeURIComponent(result.GetBonusHistoryList[i].TotalAmount);
					let PromotionAmount = common.isNullOrEmpty(result.GetBonusHistoryList[i].PromotionAmount) ? '' : encodeURIComponent(result.GetBonusHistoryList[i].PromotionAmount);
					let ConsumeSkuList = common.isNullOrEmpty(result.GetBonusHistoryList[i].ConsumeSkuList) ? '' : JSON.stringify(result.GetBonusHistoryList[i].ConsumeSkuList)
          let data = "BonusType=" + encodeURIComponent(result.GetBonusHistoryList[i].BonusType)
            + "&BonusTime=" + encodeURIComponent(result.GetBonusHistoryList[i].BonusTime)
            + "&Bonus=" + encodeURIComponent(result.GetBonusHistoryList[i].Bonus)
            + "&Desc=" + encodeURIComponent(desc)
            + "&Remark1=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark1)
            + "&Remark2=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark2)
            + "&Remark3=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark3)
            + "&Remark4=" + encodeURIComponent(result.GetBonusHistoryList[i].Remark4)
						+ "&MallName=" + encodeURIComponent(result.GetBonusHistoryList[i].MallName)
						+ "&TotalAmount=" +  TotalAmount
					+ "&PromotionAmount=" + PromotionAmount
						+ "&ConsumeSkuList=" + ConsumeSkuList;
          result.GetBonusHistoryList[i].url = that.domain + "a/user/" + getApp().globalData.mallId + '/point/listDetails?' + data;
          bonusHistoryList.push(result.GetBonusHistoryList[i]);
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
