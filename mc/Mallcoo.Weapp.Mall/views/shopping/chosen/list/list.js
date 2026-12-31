const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')

// 兼容async
// eslint-disable-next-line no-unused-vars
const regeneratorRuntime = getApp().globalData.regeneratorRuntime

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      parentName: '',
      cid: 0,
      shopList: [],
      dataNone: 'none',
      loadmsg: '',
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight - 44),
    },
    handleRefresh() {
      this.setData({
        shopList: [],
      })
      this.getShops()
      this.pullDownComponent.loadingStatus(2, false)
    },
    handleLoadMore() {
      this.getShops()
      this.pullDownComponent.loadingStatus(2, false)
    },

    onLoad: function(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      var cid = common.isNullOrEmpty(options.cID) ? '' : options.cID
      cid = common.isNullOrEmpty(cid) ? (common.isNullOrEmpty(options.cId) ? '' : options.cId) : cid
      cid = common.isNullOrEmpty(cid) ? (common.isNullOrEmpty(options.cid) ? '' : options.cid) : cid
      this.setData({
        cid: common.isNullOrEmpty(cid) ? 0 : cid,
        jifen: getApp().globalData.jifen,
      })
      // if (common.isNullOrEmpty(options.item) || options.item == 'null' || options.item == 'undefined'){
      //   this.setData({
      // 		dataNone:'display'
      // 	})
      // }else{
      //   this.dealdata(JSON.parse(JSON.parse(options.item)));
      // }

      this.getShops()
    },
    // 商品列表
    getShops: function() {
      let self = this
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var url = api.ApiRootUrl_Shopping + 'Chosen/GetList?_mid=' + getApp().globalData.mallId + '&cid=' + self.data.cid
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            var name = '分类列表'
            var Photo_Decorate = null
            if (res.d.ProductCategoryList != null && res.d.ProductCategoryList.length > 0 && !common.isNullOrEmpty(res.d.ProductCategoryList[0].Name)) {
              name = res.d.ProductCategoryList[0].Name
              Photo_Decorate = res.d.ProductCategoryList[0].Photo_Decorate
            }
            self.setData({
              parentName: name,
            })
            if (res.m == 1 && res.d.ProductList != null && res.d.ProductList.length > 0) {
              let goodsIds = []
              for (var i = 0; i < res.d.ProductList.length; i++) {
                var data = res.d.ProductList[i]
                goodsIds.push(data.ItemID)
                data.ProductId = data.ItemID
                data.img = common.formatImgUrl(data.Photo, 165 * 2, 165 * 2, 1, 80, 'jpg')
                if (!common.isNullOrEmpty(Photo_Decorate)) {
                  data.Photo_Decorate = common.formatImgUrl(Photo_Decorate, 165 * 2, 165 * 2, 1, 80, 'jpg')
                }
                data.url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ItemID
                if (!common.isNullOrEmpty(data.SysfunctionResUrl)) {
                  data.url = data.SysfunctionResUrl
                }
                res.d.ProductList[i] = data
              }
              common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProductList).then(res => {
                self.setData({
                  shopList: res,
                  loadmsg: '以上为全部',
                })
              })

              //self.tabChange();
            } else {
              self.setData({
                dataNone: 'display',
              })
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            wx.showToast({
              icon: 'none',
              image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
              title: '加载超时',
            })
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        }
      )
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      return {
        title: this.data.parentName,
        path: this.shareUrl,
      }
    },
  })
)
