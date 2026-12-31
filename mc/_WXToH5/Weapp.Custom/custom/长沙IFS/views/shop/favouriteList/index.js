// views/home/Shop/FavouriteList.js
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
      scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      list: [],
      over: false,
      loading: false, //加载中
      pageIndex: 1,
      pageSize: 10,
    },

    getList: function() {
      //first:是否初次加载
      let self = this
      let list = this.data.list

      let pageIndex = this.data.pageIndex
      let pageSize = this.data.pageSize
      var postData = {
        mallid: getApp().globalData.mallId,
        pageIndex: pageIndex,
        pageSize: pageSize,
      }

      common.invokeAPI(api.ApiRootUrl_Home + 'shop/GetFavouriteList', postData, {
        successCallback: function(res) {
          var hasMap = res.d.HasMap
          var result = res.d.ShopList
          pageIndex += 1
          if (result != null && result.length > 0) {
            for (var i = 0; i < result.length; i++) {
              let shoptags = []
              if (result[i].HasGroupon) {
                shoptags.push('团购')
              }
              if (result[i].HasActivity) {
                shoptags.push('活动')
              }
              if (result[i].HasPromotion) {
                shoptags.push('优惠')
              }
              result[i].shoptags = shoptags
              var imgUrl = common.formatImgUrl(result[i].Logo, 160, 160, 1, 100, '_raw')
              result[i].imgUrl = imgUrl
              result[i].SubCommercialTypeName = common.isNullOrEmpty(result[i].SubCommercialTypeName) ? '' : result[i].SubCommercialTypeName
              result[i].AddressExt = common.isNullOrEmpty(result[i].AddressExt) ? '' : result[i].AddressExt
              if (hasMap && result[i].ShopMode != 2) {
                result[i].showMap = true
                var floorID = result[i].FloorID == null ? 0 : result[i].FloorID
                var mapURL =
                  self.domain + 'a/map/' + getApp().globalData.mallId + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + result[i].ID
                result[i].mapURL = mapURL
              }
              var dataHref = self.domain + 'a/home/' + getApp().globalData.mallId + '/shop/detail?id=' + result[i].ID
              result[i].dataHref = dataHref
              list.push(result[i])
            }
            self.setData({
              list: list,
              pageIndex: pageIndex,
            })
          } else {
            if (self.data.pageIndex === 1) {
              self.setData({
                list: [],
                hasNoData: true,
              })
            }
          }
        },
        errorCallback: function(res) {},
      })
    },

    /**
     * 页面上拉触底事件的处理函数
     */
    onReachBottom: function() {
      console.log('loadMore')
      if (!this.data.loading) {
        this.getList()
      }
    },
    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      this.setData({
        list: [],
        pageIndex: 1,
        pageSize: 10,
      })
      this.getList()
    },
  }),
)
