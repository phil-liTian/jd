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
    navigationBarHeight: (app.globalData.statusBarHeight + 44),
    expiredBounsTips: "",
    totalBonus: "0",
    phoneNumber: "",
    bonusHistoryList: [],
    pageIndex: 1,
    pageSize: 12,
    over: false,
    loading: false,
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: "",
    FocusPhotos: [],
    expiredBounsTipsUrl: "",
    showPopup: false,
    expireDetail: {},
    moreExpire: [],
    showExpire: false,
    RecentActivityClearTime: '',
    YearEndClearTime: ''
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.checkOBC();
    this.setData({ jifen: getApp().globalData.jifen })
    this.getFocusPhotos();
    this._getUserInfo()

  },
  checkMore() {
    this.setData({
      showPopup: true
    })
  },
  closePopup() {
    this.setData({
      showPopup: false
    })
  },

  _getUserInfo() {
    var postData = {
      MallId: getApp().globalData.mallId,
    }
    common.invokeAPI(getApp().globalData.domain + 'api/user/user/GetUserAndMallCard', postData, {
      successCallback: (res) => {
        console.log('个人信息', res)
        const CardNo = res.d.CardNo;
        this._getExpireDetail(CardNo)
      }
    })
  },
  _getExpireDetail(CardNo) {
    const postData = {
      UID: common.getUid(),
      Mallid: getApp().globalData.mallId,
      CardNo
    }
    common.invokeAPI(`${getApp().globalData.domain}api/custom/XTD/ExpiredBounsRecord`, postData, {
      successCallback: (res) => {
        console.log('过期积分', res)
        if (res.d) {
          if (res.d.RecentActivityClearTime) {
            const RecentActivityClearTime = res.d.RecentActivityClearTime.split(' ')[0]
            this.setData({
              RecentActivityClearTime
            })
          }
          if (res.d.YearEndClearTime) {
            const YearEndClearTime = res.d.YearEndClearTime.split(' ')[0]
            this.setData({
              YearEndClearTime
            })
          }
          this.setData({
            showExpire: true,
            expireDetail: res.d,
            moreExpire: res.d.Plans
          })
        }

      },
      errorCallback: (err) => {
        this.setData({
          showExpire: false
        })
      }
    })
  },
  getFocusPhotos: function () {
    var self = this
    var postData = {
      MallID: getApp().globalData.mallId,
      Code: "XTD_PointList_Recommend",
    }
    common.invokeAPI(getApp().globalData.domain + 'api/custom/YDYun/GetFocusPhotos', postData, {
      successCallback: function (res) {
        if (res.d.length > 0) {
          var focusList = []
          for (var item in res.d) {
            var focus = res.d[item]
            var focusImageUrl = common.formatImgUrl(focus.Photo, 355 * 2, 60 * 2, 1, 100, '_raw')
            var focusUrl = focus.Url
            var focusModel = {
              imgUrl: focusImageUrl,
              url: focusUrl,
            }
            focusList.push(focusModel)
          }
          self.setData({
            FocusPhotos: focusList,
          })
        }
      },
    })
  },
  checkOBC: function () {
    var requestData = { MallID: app.globalData.mallId };
    let that = this;
    common.invokeAPI(api.ApiRootUrl_User + "user/GetMallCard", requestData, {
      successCallback: function (res) {
        that.getBonusTips();
        that.getBonusHistoryList();
      }, errorCallback: function (res) {
        var redirect = that.domain + "a/user/" + app.globalData.mallId + "/Point/List";
        var obcUrl = that.domain + "a/user/" + app.globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
        common.goRoutePage(obcUrl, "redirectTo");
      }
    });
  },

  getBonusTips: function () {
    var requestData = {
      MallID: app.globalData.mallId,
      Source: 4,//表示积分明细页
    };
    let that = this;
    common.invokeAPI(getApp().globalData.domain + "api/custom/xtd/GetUserExpiredBonus", requestData, {
      successCallback: function (res) {
        if (res != null && res != "" && res.d != null && res.d != "" && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
          that.setData({
            expiredBounsTips: res.d.ExpiredBounsTips,
            expiredBounsTipsUrl: res.d.ExpiredBounsTipsUrl
          })
        }
      }
    });
  },

  getBonusHistoryList: function () {
    let over = this.data.over;
    if (over) { return }
    this.setData({ loading: true });
    let pageIndex = this.data.pageIndex;
    let pageSize = this.data.pageSize;
    let bonusHistoryList = this.data.bonusHistoryList;
    let loadText = this.data.loadText;
    let hasLoadingText = this.data.hasLoadingText;
    let hasNoDataText = this.data.hasNoDataText;
    let that = this;
    var requestData = { MallID: app.globalData.mallId, PageIndex: pageIndex, PageSize: pageSize };
    common.invokeAPI(api.ApiRootUrl_User + "Bonus/GetBonusHistoryList", requestData, {
      successCallback: function (res) {
        var result = res.d;
        that.setData({
          phoneNumber: result.TelPhone,
          totalBonus: result.TotalBonus,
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
        for (var i in result.GetBonusHistoryList) {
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
            + "&TotalAmount=" + TotalAmount
            + "&PromotionAmount=" + PromotionAmount
            + "&ConsumeSkuList=" + ConsumeSkuList;
          result.GetBonusHistoryList[i].url = that.domain + "a/user/" + app.globalData.mallId + '/point/listDetails?' + data;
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

  call: function () {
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