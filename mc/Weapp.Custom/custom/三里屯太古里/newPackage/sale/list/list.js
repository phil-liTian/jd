const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const app = getApp()
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      href: 'https://m-t.mallcoo.cn/a/custom/10008/TGL/saledetail',
      list: [],
      pageIndex: 1,
      over: false,
      loading: false,
      hasLoadingText: false,
      hasNoDataText: false,
      loadText: '',
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      refreshLoading: false, //下拉刷新页面的loading
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.getList()
    },

    initList: function () {
      this.setData({
        refreshLoading: true,
      })
      this.onPullDownRefresh()
      setTimeout(() => {
        this.setData({
          refreshLoading: false,
        })
      }, 1000)
    },

    getList: function (callback) {
      let over = this.data.over
      if (over) {
        return
      }
      this.setData({ loading: true })
      let pageIndex = this.data.pageIndex
      let loadText = this.data.loadText
      let hasLoadingText = this.data.hasLoadingText
      let hasNoDataText = this.data.hasNoDataText
      let list = this.data.list
      let that = this,
        param = {}
      param.MallID = app.globalData.mallId
      param.PageIndex = pageIndex
      param.PageSize = 10
      common.invokeAPI(api.ApiRootUrl_Custom + `/TGL/GetSalesList`, param, {
        successCallback: res => {
          if (callback) {
            callback.callback()
          }
          if (res.m == 1) {
            let salesList = res.d.SalesList
            if (salesList.length < 10) {
              over = true
              loadText = '以上为全部'
              hasLoadingText = true
              that.setData({
                over: over,
                loadText: loadText,
                hasLoadingText: hasLoadingText,
                hasNoDataText: false,
              })
              if (salesList.length == 0) {
                if (pageIndex == 1) {
                  hasLoadingText = false
                  hasNoDataText = true
                  that.setData({
                    hasNoDataText: hasNoDataText,
                    hasLoadingText: hasLoadingText,
                  })
                }
                return
              }
            }
            pageIndex += 1
            for (var i in salesList) {
              let url = `${app.globalData.domain}a/custom/${app.globalData.mallId}/TGL/saledetail?docno=${salesList[i].docno}&storecode=${salesList[i].storecode}&txtype=${salesList[i].txtype}`;
              salesList[i].url = url
              list.push(salesList[i])
            }
            that.setData({
              list: list,
              loading: false,
              pageIndex: pageIndex,
            })
            //console.log("list = ", that.data.list)
          }
        },
        errorCallback: function (res) {
          common.showToast(res.e)
          if (callback) {
            callback.callback()
          }
        },
      })
    },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () {
      this.setData({
        list: [],
        pageIndex: 1,
        over: false,
        loading: false,
        hasLoadingText: false,
        hasNoDataText: false,
        loadText: '',
      })
      this.getList({
        callback: function () {
          wx.stopPullDownRefresh()
        },
      })
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function () {
      if (!this.data.loading) {
        this.getList()
      }
    },

    // /**
    //  * 用户点击右上角分享
    //  */
    // onShareAppMessage: function () {

    // }
  }))
