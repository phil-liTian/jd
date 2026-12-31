// views/tuan/order/list.js
const master = require("../../../../utils/app/master.js");
const common = require("../../../../utils/common.js");
const api = require('../../../../utils/config/api.js');

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    currentTab: 0,
    items: [{
      id: 0,
      name: '全部',
      isSelected: true
    },
    {
      id: 1,
      name: '待使用',
      isSelected: false
    },
    {
      id: -1,
      name: '已退货',
      isSelected: false
    },
    {
      id: 2,
      name: '待评价',
      isSelected: false
    }
      ,
    {
      id: 3,
      name: '已完成',
      isSelected: false
    }
    ],
    pageIndex: 1,
    pageSize: 10,
    listdata: [],//数据
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    dataNone: "none",
    windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44 * 2),
  },
  handleRefresh() {
    this.setData({
      pageIndex: 1,
      listdata: [],
    })
    this.getOrderList()
  },
  handleLoadMore() {
    this.getOrderList()
  },
  //tab切换
  selectedtab: function (e) {
    if (this.data.currentTab != e.currentTarget.dataset.index) {
      this.setData({
        currentTab: e.currentTarget.dataset.index,
        pageIndex: 1,
        listdata: [],
      })
      this.getOrderList(true)
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    let _this = this;
    _this.pullDownComponent = this.selectComponent('#pulldown')
    this.setData({ jifen: getApp().globalData.jifen })
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function (res) {
        _this.setData({
          windowHeight: res.windowHeight - _this.data.navigationBarHeight
        })
      },
    })

  },
  /**
  * 获取兑换列表
  */
  getOrderList: function () {
    let _this = this;
    _this.pullDownComponent?.loadingStatus(1)
    var postData = {
      Mallid: getApp().globalData.mallId,
      pageinfo: {
        PageIndex: _this.data.pageIndex,
        PageSize: _this.data.pageSize
      },
      Status: _this.data.currentTab
    };

    wx.showLoading({
      title: '加载中',
      mask: true
    })
    common.invokeAPI(`${api.ApiRootUrl_Custom}THGC/TrialOrderList`, postData, {
      successCallback: function (res) {
        wx.hideLoading();

        let list = _this.data.listdata;
        _this.data.dataNone = "none";
        if (res?.d?.length > 0) {
          var recordList = res.d;
          recordList.forEach((item) => {
            item.Sketch = item.Sketch = common.formatImgUrl(item.Sketch, 150, 150, 0, 100);
            item.PointsShow = common.numSeparateFormat(item.Points);
            item.ExchangeTime = common.dateFormat(item.ExchangeTime, "yyyy-MM-dd HH:mm:ss");
            let goURL = '';
            if (item.Status == 2) {//待评价
              goURL = `${_this.domain}a/custom/${getApp().globalData.mallId}/probation/report/add?id=${item.OnTrialProductId}&oid=${item.OrderId}&reportId=${item.TrialReportId}`;
            }
            if (item.Status == 3) {//已完成
              goURL = `${_this.domain}a/custom/${getApp().globalData.mallId}/probation/report/detail?id=${item.TrialReportId}`;
            }
            if (item.Status != 4) {
              item.detailURL = `${_this.domain}a/custom/${getApp().globalData.mallId}/probation/order/detail?rid=${item.OrderId}`;
            } else {
              item.detailURL = ''
            }
            item.goURL = goURL;
            list.push(item);
          });
          var pageIndex = ++_this.data.pageIndex;
          _this.setData({
            listdata: list,
            pageIndex: pageIndex
          })
          _this.pullDownComponent?.loadingStatus(2, recordList.length === _this.data.pageSize)

        } else {
          if (_this.data.pageIndex === 1) {
            _this.setData({
              listdata: [],
              dataNone: 'block'
            })
          }
          _this.pullDownComponent?.loadingStatus(0, _this.data.pageIndex === 1)
        }

      },
      errorCallback: function (res) {
        wx.hideLoading();
        _this.setData({
          loading: false,
          loadText: ""
        })
        if (res.Code == 320) {
          let pageUrl = _this.pageUrl;
          common.goAuthPage(pageUrl);
          return false;
        }
        common.showToast(typeof (res.e) == 'undefined' ? "网络异常,请重试" : res.e);
        _this.pullDownComponent.loadingStatus(-1)
      }
    }, 1);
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
    this.setData({
      pageIndex: 1,
      listdata: [],
      currentTab: 0,
      dataNone: "none",
    })
    this.getOrderList();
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


}))