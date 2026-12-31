// views/activity/record/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');

const app = getApp();

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    pageID: 0,//页数
    pageSize: 10,//数量
    over: false,//是否结束加载数据（正常）
    loading: false,//加载状态
    list: [],
    idList: [],
    hasLoadingText: false,
    hasNoDataText: false,
    loadText: "",
    isAllSelect: false,
    price: 0,
    invoiceList: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.setData({
      jifen: getApp().globalData.jifen,
      invoiceList: `${this.domain}a/invoicecenter/${getApp().globalData.mallId}/invoice/list/index`
    })
    this.getList();
  },

  getList: function () {
    let over = this.data.over;
    let loadText = this.data.loadText;
    let hasLoadingText = this.data.hasLoadingText;
    let hasNoDataText = this.data.hasNoDataText;
    let pageID = this.data.pageID;
    let list = this.data.list;
    let that = this;
    if (over) { return; }
    this.setData({
      loading: true,
      loadText: "正在加载中..",
      hasLoadingText: true
    })
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    var postData = {
      MallID: getApp().globalData.mallId,
      SearchType: 2,
      PageID: pageID,
      PageSize: this.data.pageSize,
    };
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + "GetBillingOrderList", postData, {
      successCallback: function (res) {
        if (res != null) {
          var result = res.d.BillingList;
          if (result.length < that.data.pageSize) {
            over = true;
            loadText = "以上为全部";
            hasLoadingText = true;
            that.setData({
              over: over,
              loadText: loadText,
              hasLoadingText: hasLoadingText,
              hasNoDataText: false
            })
            if (result.length == 0) {
              if (pageID == 0) {
                hasLoadingText = false;
                hasNoDataText = true;
                that.setData({
                  hasNoDataText: hasNoDataText,
                  hasLoadingText: hasLoadingText
                })
              }
              wx.hideLoading();
              return;
            }
          }
          pageID = res.d.PageID;

          if (result.length > 0) {
            for (var i = 0; i < result.length; i++) {
              result[i].Photo = common.formatImgUrl(result[i].Photo, 100, 100, 1, 80, "jpg");
              result[i].OperationTime = common.dateFormat(result[i].OperationTime, 'yyyy-MM-dd HH:mm:ss');
              result[i].selectCss = result[i].IsSupportBilling ? 'select' : 'select dis'
              list.push(result[i]);
            }
          }
          that.setData({
            list: list,
            pageID: pageID,
            loading: false
          })
        }
        wx.hideLoading();
      }, errorCallback: function (res) {
        wx.hideLoading();
        wx.showToast({ icon: 'none', duration: 2000, title: res.e ? res.e : res.errMsg });
      }
    });
  },

  doBilling: function () {
    if (this.data.idList.length == 0) { return }
    let postData = {
      MallID: getApp().globalData.mallId,
      OrderIDList: this.data.idList,
    }
    wx.showLoading({
      mask: true,
      title: '开票中...',
    })
    common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'DoBilling', postData, {
      successCallback: function (res) {
        if (res.d) {
          let url = res.d.ReturnUrl
          common.goRoutePage(url, "redirectTo");
        }
        wx.hideLoading();
      },
      errorCallback: function (res) {
        wx.hideLoading();
        common.showToast(res.e ? res.e : res.errMsg)
      }
    });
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

  select: function (e) {
    let idx = e.currentTarget.dataset.index
    let isSupportBilling = e.currentTarget.dataset.support
    if (!isSupportBilling) { return }
    let list = this.data.list
    let idList = this.data.idList
    let isAllSelect = true
    let price = 0
    list.forEach((element, index) => {
      if (index == idx) {
        element.isSelect = !element.isSelect
        element.selectCss = element.isSelect ? 'selected' : 'select'
        if (element.isSelect) {
          idList.push(element.OrderID)
        } else {
          for (var i in idList) {
            if (idList[i] == element.OrderID) {
              idList.splice(i, 1)
            }
          }
        }
      }
      if(element.isSelect) {
        price += element.PayAmount
      }
      if (element.IsSupportBilling && !element.isSelect) {
        isAllSelect = false
      }
    });
    const index = String(price).indexOf(".") + 1;//获取小数点的位置
    if (index > 0) {
      const count = String(price).length - index;//获取小数点后的个数
      price = price.toFixed(count >= 2 ? 2 : 1)
    }
    this.setData({
      list,
      idList,
      isAllSelect,
      price
    })
  },

  selectAll: function () {
    let list = this.data.list
    let idList = this.data.idList
    let isAllSelect = !this.data.isAllSelect
    let price = 0
    list.forEach((element, index) => {
      if (element.IsSupportBilling) {
        element.isSelect = isAllSelect
        element.selectCss = isAllSelect ? 'selected' : 'select'
        idList.push(element.OrderID)
        price += element.PayAmount
      }
    });
    if (!isAllSelect) {
      idList = []
      price = 0
    }
    const index = String(price).indexOf(".") + 1;//获取小数点的位置
    if (index > 0) {
      const count = String(price).length - index;//获取小数点后的个数
      price = price.toFixed(count >= 2 ? 2 : 1)
    }
    this.setData({
      isAllSelect,
      list,
      idList,
      price
    })
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  onReachBottom: function () {
    let loading = this.data.loading;
    if (loading) { return; }
    this.getList();
  },

}))