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
    YearEndClearTime: '',
    filterType: '',          // '' 全部  'add' 增加  'minus' 减少
    allBonusHistoryList: [], // 接口原始完整数据，供前端筛选用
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
  onFilterTap(e) {
    const type = e.currentTarget.dataset.type;
    const current = this.data.filterType;
    // 再次点击同一按钮则取消筛选
    const filterType = current === type ? '' : type;
    this.setData({ filterType });
    this._applyFilter();
  },

  // 根据 filterType 从 allBonusHistoryList 过滤，更新展示列表
  _applyFilter() {
    const { allBonusHistoryList, filterType } = this.data;
    const bonusHistoryList = allBonusHistoryList.filter(item => {
      if (filterType === 'add') return item.Bonus >= 0;
      if (filterType === 'minus') return item.Bonus < 0;
      return true;
    });
    this.setData({ bonusHistoryList });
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
    common.invokeAPI(getApp().globalData.domain + "api/user/Bonus/GetUserExpiredBonus", requestData, {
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
    let allBonusHistoryList = this.data.allBonusHistoryList;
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
          let item = result.GetBonusHistoryList[i];
          let desc = item.Desc ? item.Desc : item.BonusType;
          let TotalAmount = common.isNullOrEmpty(item.TotalAmount) ? '' : encodeURIComponent(item.TotalAmount);
          let PromotionAmount = common.isNullOrEmpty(item.PromotionAmount) ? '' : encodeURIComponent(item.PromotionAmount);
          let ConsumeSkuList = common.isNullOrEmpty(item.ConsumeSkuList) ? '' : JSON.stringify(item.ConsumeSkuList)
          let data = "BonusType=" + encodeURIComponent(item.BonusType)
            + "&BonusTime=" + encodeURIComponent(item.BonusTime)
            + "&Bonus=" + encodeURIComponent(item.Bonus)
            + "&Desc=" + encodeURIComponent(desc)
            + "&Remark1=" + encodeURIComponent(item.Remark1)
            + "&Remark2=" + encodeURIComponent(item.Remark2)
            + "&Remark3=" + encodeURIComponent(item.Remark3)
            + "&Remark4=" + encodeURIComponent(item.Remark4)
            + "&MallName=" + encodeURIComponent(item.MallName)
            + "&TotalAmount=" + TotalAmount
            + "&PromotionAmount=" + PromotionAmount
            + "&ConsumeSkuList=" + ConsumeSkuList;
          item.url = that.domain + "a/user/" + app.globalData.mallId + '/point/listDetails?' + data;
          allBonusHistoryList.push(item);
        }
        that.setData({
          allBonusHistoryList,
          loading: false,
          pageIndex: pageIndex
        });
        that._applyFilter();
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