// views/shopping/productList/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      oListData: [],
    },

    getlist () {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var postData = {
        MallID: getApp().globalData.mallId,
      }
      let self = this
      var url = `${api.ApiRootUrl_Shopping}/CustomActivity/GetProductList?_mid=${getApp().globalData.mallId}`
      common.invokeAPI(url, postData, {
        successCallback: function (res) {
          wx.hideLoading()
          if (res?.d?.length) {
            let oListData = res.d
            let olist = []
            oListData.map(item => {
              item.Logo = item.Logo ? common.formatImgUrl(item.Logo, 55 * 2, 58 * 2, 0, 100, 'png') : ''
              item.Photo = common.formatImgUrl(item.Photo, 168 * 2, 168 * 2, 0, 100, 'png')
              item.detailURL = `${getApp().globalData.domain}a/custom/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ProductID}&ActType=${item.ActType}`
              item.Batch = common.isNullOrEmpty(item.Batch) ? '' : `(${item.Batch})`
              item.subtit = item.ActType === 5 ? item.SkuName : `${item.Degree} | ${item.Capacity} | ${item.Relich}`
              item.PriceShow = common.numSeparateFormat(parseFloat(item.Price).toFixed(2)).split('.')
              olist.push(item)
            })
            self.setData({
              oListData: olist,
            })
          } else {
            self.setData({
              oListData: [],
            })
          }
          // 倒计时
          self.setData({
            isshowPage: true,
          })
        },
        errorCallback: function (res) {
          self.setData({
            isshowPage: true,
          })
          wx.hideLoading()
          common.showToast(res?.e || '请求失败')
        },
      })
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad () {
      this.getlist()
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow () { },

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide () { },

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload () { },

    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh () { },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom () { },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage () { },
  })
)
