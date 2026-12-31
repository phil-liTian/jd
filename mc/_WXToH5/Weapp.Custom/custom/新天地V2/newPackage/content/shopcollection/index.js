const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: '',
      pageIndex: 1,
      pageSize: 10,
      hasLoadingText: true,
      hasNoDataText: false,
      loadText: '',
      loading: false,
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      shopList: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var that = this
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
      that.getShopList()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},
    getShopList: function() {
      var that = this
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      let postData = {
        MallID: app.globalData.mallId,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
      }
      that.setData({
        loading: false,
      })
      var flag = false
      var loadTips = ''

      common.invokeAPI(app.globalData.domain + 'api/home/shop/GetFavouriteList', postData, {
        successCallback(res) {
          if (res.d) {
            let resList = res.d.ShopList
            let pi = 1
            if (resList && resList.length > 0) {
              for (var i in resList) {
                if (!common.isNullOrEmpty(resList[i].Logo)) {
                  resList[i].Logo = common.formatImgUrl(resList[i].Logo, 300, 300, 1, 100, '_raw')
                } else {
                  resList[i].Logo = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
                }
                resList[i].dataHref = app.globalData.domain + 'a/home/' + app.globalData.mallId + '/shop/detail?id=' + resList[i].ID
              }
              if (resList.length < that.data.pageSize) {
                flag = false
                loadTips = '以上为全部'
                pi = 1
              } else {
                flag = true
                loadTips = '正在加载中'
                pi = ++that.data.pageIndex
              }
              let list = that.data.shopList.concat(resList)

              that.setData({
                loading: flag,
                shopList: list,
                pageIndex: pi,
                loadText: loadTips,
              })
            } else {
              if (that.data.shopList.length < 1) {
                that.setData({
                  hasLoadingText: false,
                  hasNoDataText: true,
                  loading: false,
                })
              } else {
                that.setData({
                  loading: false,
                  pageIndex: 1,
                  loadText: '以上为全部',
                })
              }
            }
          } else {
            if (that.data.shopList.length < 1) {
              that.setData({
                hasLoadingText: false,
                hasNoDataText: true,
                loading: false,
              })
            }
          }
          wx.hideLoading()
        },
        errorCallback(err) {
          that.setData({
            hasNoDataText: true,
            loading: false,
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
        },
      })
    },
    loadMore: function() {
      if (this.data.loading) {
        this.getShopList()
      }
    },
  })
)
