// views/activity/list/index.js
const master = require("../../../utils/app/master.js");
const common = require("../../../utils/common.js");
const api = require('../../../utils/config/api.js');


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    navBarData: [
      {
        type: 3,
        title: '团购',
        bgStyle: '',
      },
      {
        type: 1,
        title: '活动',
        bgStyle: '',
      },
      {
        type: 2,
        title: '优惠',
        bgStyle: '',
      }
    ],
    selectedData: {
      type: '',
      title: '',
      bgStyle: '',
    },
    list: {
      tuan: [],
      activity: [],
      promotion: [],
      hasData: false,
    },
    showMore: false,
    showNodata: false,
    shopid: '',
    totalStr: '',
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this;
    this.setData({
      shopid: options.shopid ? options.shopid : ''
    })
    this.declareHasMarket()
    //获取页面高度用于scroll分页加载
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight - that.data.navigationBarHeight - 100
        })
      },
    })
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 切换顶部选项卡
   */
  selectedNavMenu: function (e) {
    var selectedData = {}
    var type = e.currentTarget.dataset.type

    this.data.navBarData.forEach(function (item, index) {
      selectedData = item.type == type ? item : selectedData
    })
    this.setData({
      selectedData
    })
    this.getMarketList(type)
  },

  deleteTab(navBarData, type) {
    let index = navBarData.findIndex(f => f.type == type)
    navBarData.splice(index, 1)
    return navBarData
  },

  declareHasMarket: function () {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      shopIdList: this.data.shopid ? [this.data.shopid] : []
    }
    let navBarData = this.data.navBarData
    common.invokeAPI(getApp().globalData.domain + 'api/assistantcard/Market/declareHasMarket', postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let data = res.d.data
          if (!data.hasTuan) {
            navBarData = that.deleteTab(navBarData, 3)
          }
          if (!data.hasActivity) {
           navBarData = that.deleteTab(navBarData, 1)
          }
          if (!data.hasPromotion) {
           navBarData = that.deleteTab(navBarData, 2)
          }
          let len = navBarData.length
          let showNodata = false
          switch (len) {
            case 0:
              showNodata = true
              break
            case 1:
              navBarData[0].bgStyle = 'only'
              break
            case 2:
              navBarData[0].bgStyle = 'left_w'
              navBarData[1].bgStyle = 'right_w'
              break
            case 3:
              navBarData[0].bgStyle = ''
              navBarData[1].bgStyle = 'center'
              navBarData[2].bgStyle = 'right'
              break
          }
          let selectedData
          if (!showNodata) {
            selectedData = navBarData[0]
            that.getMarketList(navBarData[0].type)
          }
          that.setData({
            navBarData,
            showNodata,
            selectedData
          })

        }
      },
      errorCallback: function (res) {

      }
    });
  },

  getMarketList: function (type) {
    let that = this
    let postData = {
      MallID: getApp().globalData.mallId,
      shopIdList: this.data.shopid ? [this.data.shopid] : [],
      marketType: type,
      pageIndex: 1,
      pageSize: 100,
    }
    let list = this.data.list
    let showMore = this.data.showMore
    common.invokeAPI(getApp().globalData.domain + 'api/assistantcard/Market/getMarketList', postData, {
      successCallback: function (res) {
        if (res.d.bizCode == 1) {
          let data = res.d.data.data
          let totalStr
          switch (type) {
            case 1://活动
              data.forEach(ele => {
                ele.photo = common.formatImgUrl(ele.photo, 750, 340, 1, 80, 'jpg')
              })
              list.activity = data
              totalStr = `共${res.d.data.totalCount}个活动`
              break
            case 2://优惠
              data.forEach(ele => {
                ele.photo = common.formatImgUrl(ele.photo, 750, 340, 1, 80, 'jpg')
              })
              list.promotion = data
              totalStr = `共${res.d.data.totalCount}个优惠`
              break
            case 3://团购
              data.forEach(ele => {
                ele.photo = common.formatImgUrl(ele.photo, 738, 410, 1, 80, 'jpg')
                ele.pay = ele.amount > 0 ? ele.amount : ''
                ele.pay += ele.amount > 0 && ele.bonus > 0 ? '+' : ''
                ele.pay += ele.bonus > 0 ? ele.bonus : ''
              })
              list.tuan = data
              totalStr = `共${res.d.data.totalCount}个团购`
              break
          }
          showMore = data.length > 10
          list.hasData = true
          that.setData({
            list,
            totalStr,
            showMore,
          })
        }
      },
      errorCallback: function (res) {

      }
    });
  },

  checkMore: function () {
    switch (this.data.selectedData.type) {
      case 1:
        common.goRoutePage(`${this.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1&cateID=-1&subCateID=-1`);
        break
      case 2:
        common.goRoutePage(`${this.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2&subCateID=-1&cateID=-2`);
        break
      case 3:
        common.goRoutePage(`${this.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`);
        break
    }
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
    * 用户点击右上角分享
    */
  onShareAppMessage: function () {

    let shareUrl = this.shareUrl;
    return {
      title: "活动促销",
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: "活动促销",
    }
  },

}))