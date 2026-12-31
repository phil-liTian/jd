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
    // 当前激活的 tab: all-荟豆信息, expiry-即将过期荟豆
    activeTab: "all",
    // 即将过期荟豆（按过期时间聚合后的列表）
    expiryBonusList: [],
    // 即将过期明细是否已加载完成
    expiryLoaded: false,
    // 即将过期明细缓存（原始明细，切 tab 不重复请求）
    expiryRawList: [],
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
        // 默认展示荟豆信息 tab，主动请求一次
        that.getBonusTips();
        that.getBonusHistoryList();
      }, errorCallback: function (res) {
        var redirect = that.domain + "a/user/" + getApp().globalData.mallId + "/Point/List";
        var obcUrl = that.domain + "a/user/" + getApp().globalData.mallId + "/obc?redirectUrl=" + encodeURIComponent(redirect);
        common.goRoutePage(obcUrl, "redirectTo");
      }
    });
  },

  /**
   * 切换 tab，切到「即将过期荟豆」时实时拉取即将过期数据
   */
  switchTab: function (e) {
    const tab = e.currentTarget.dataset.tab;
    if (tab === this.data.activeTab) return;
    this.setData({ activeTab: tab });
    if (tab === 'expiry') {
      this.getExpiryBonusList();
    }
  },

  getBonusTips: function () {
    var requestData = { MallID: getApp().globalData.mallId };
    let that = this;
    common.invokeAPI(api.ApiRootUrl_User + "Bonus/GetUserExpiredBonus", requestData, {
      successCallback: function (res) {
        if (res != null && res != "" && res.d != null && res.d != "" && !common.isNullOrEmpty(res.d.ExpiredBounsTips)) {
          that.setData({
            expiredBounsTips: res.d.ExpiredBounsTips?.replace("积分", "荟豆")
          })
        }
      }
    });
  },

  /**
   * 获取即将过期荟豆明细
   * 实时调用，按过期时间聚合，只展示近一年内即将过期的数据
   */
  getExpiryBonusList: function () {
    var requestData = { MallID: getApp().globalData.mallId };
    let that = this;
    this.setData({ expiryLoaded: false });
    common.invokeAPI(api.ApiRootUrl_User + "Bonus/GetUserExpiredBonusList", requestData, {
      successCallback: function (res) {
        let list = Array.isArray(res && res.d) ? res.d : [];
        that.setData({
          expiryBonusList: that.groupExpiryList(list),
          expiryRawList: list,
          expiryLoaded: true,
        });
      }, errorCallback: function (res) {
        that.setData({ expiryBonusList: [], expiryLoaded: true });
        wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg, });
      }
    });
  },

  /**
   * 将明细按过期日期（yyyy-MM-dd）聚合，只保留近一年内的过期数据
   */
  groupExpiryList: function (list) {
    if (!Array.isArray(list) || list.length === 0) return [];
    let now = new Date();
    let oneYearLater = new Date(now.getFullYear() + 1, now.getMonth(), now.getDate(), 23, 59, 59);
    let map = {};
    let order = [];

    list.forEach(function (item) {
      if (!item) return;
      let bonus = Number(item.Bonus) || 0;
      let timeStr = item.ClearTime || '';
      if (!timeStr) return;
      let date = new Date(String(timeStr).replace(/-/g, '/').replace('T', ' '));
      if (isNaN(date.getTime())) return;
      // 只展示近一年内即将过期的
      if (date < now || date > oneYearLater) return;

      let key = common.dateFormat(date, 'yyyy-MM-dd');
      if (!map[key]) {
        map[key] = {
          ExpireKey: key,
          ExpireDateStr: common.dateFormat(date, 'yyyy年MM月dd日'),
          ExpireTimeStr: common.dateFormat(date, 'yyyy-MM-dd HH:mm:ss'),
          ClearBonus: 0,
        };
        order.push(key);
      }
      map[key].ClearBonus += bonus;
    });

    let result = order.map(function (key) {
      let row = map[key];
      row.ClearBonusStr = common.numSeparateFormat ? common.numSeparateFormat(row.ClearBonus) : String(row.ClearBonus);
      return row;
    });

    // 按过期时间正序，先过期的排前面
    result.sort(function (a, b) {
      return new Date(a.ExpireKey.replace(/-/g, '/')) - new Date(b.ExpireKey.replace(/-/g, '/'));
    });
    return result;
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
    var requestData = { MallID: getApp().globalData.mallId, PageIndex: pageIndex, PageSize: pageSize };
    common.invokeAPI(api.ApiRootUrl_User + "Bonus/ZsskGetHuiDouList", requestData, {
      successCallback: function (res) {
        var result = res.d;
        that.setData({
          phoneNumber: result.TelPhone,
          totalBonus: result.TotalBonus,
        });
        let list = result.List
        if (list.length < pageSize) {
          over = true;
          loadText = "以上为全部";
          hasLoadingText = true;
          that.setData({
            over: over,
            loadText: loadText,
            hasLoadingText: hasLoadingText,
            hasNoDataText: false
          })
          if (list.length == 0) {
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

        list.forEach(ele => {
          ele.url = `${that.domain}a/user/${getApp().globalData.mallId}/point/listDetails?transId=${ele.TransId}&transType=${ele.TransType}`
          bonusHistoryList.push(ele);
        });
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

  /**
   * 联系客服：先弹出电话弹窗确认，再拨号
   */
  call: function () {
    let phoneNumber = this.data.phoneNumber;
    if (!phoneNumber) {
      wx.showToast({ icon: 'none', duration: 2000, title: '暂未获取到客服电话' });
      return;
    }
    wx.showModal({
      title: '联系客服',
      content: phoneNumber,
      confirmText: '呼叫',
      confirmColor: '#5B7DEF',
      success: function (res) {
        if (res.confirm) {
          wx.makePhoneCall({ phoneNumber: phoneNumber });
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
    // 即将过期 tab 数据一次性返回，不做分页
    if (this.data.activeTab !== 'all') { return; }
    let loading = this.data.loading;
    if (loading) { return; }
    this.getBonusHistoryList();
  },

}))