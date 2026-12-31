const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const app = getApp()

// 兼容async
// eslint-disable-next-line no-unused-vars
const regeneratorRuntime = getApp().globalData.regeneratorRuntime

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      currentSwiper: 0,
      pageindex: 1,
      pagesize: 10,
      txtInput: '', //搜索框內容
      sortArr: [
        {
          id: 0,
          name: '默认',
        },
        {
          id: 1,
          name: '最新',
        },
        {
          id: 2,
          name: getApp().globalData.jifen,
        },
        {
          id: 3,
          name: '销量',
        },
      ],
      currentSort: 0,
      sorttype: 1,
      shopList: [],
      productList: [],
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      dataNone: 'none',
      inputData: { placeholder: '', showCancle: false, type: 'goSearch' },
      jifen: getApp().globalData.jifen,
      searchtype: '0', //区分正常商铺还是外卖商铺1表示外卖
    },
    inputResult(e) {
      this.setData({
        txtInput: e.detail,
      })
      this.handleRefresh()
    },
    handleRefresh() {
      this.setData({
        pageindex: 1,
        productList: [],
        shopList: [],
      })
      this.getShops()
    },
    handleLoadMore() {
      this.getShops()
    },
    onLoad: function(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      this.setData({
        txtInput: options?.txtInput || '',
        searchtype: options?.searchtype || '0',
        jumpType: options?.jumpType || '',
        ['inputData.txtInput']: options?.txtInput || '',
      })
      this.getShops()
    },

    swiperChange(e) {
      this.setData({
        currentSwiper: e.detail.current,
      })
    },
    // 商户列表
    getShops: function() {
      let self = this
      self.pullDownComponent?.loadingStatus(1)
      //iCan bool 默认false ;myBonus 我的积分
      var url = api.ApiRootUrl_Shopping + 'Product/Search'
      common.invokeAPI(
        url,
        {
          MallID: getApp().globalData.mallId,
          PageIndex: this.data.pageindex,
          PageSize: this.data.pagesize,
          KeyWord: this.data.txtInput,
          SortType: this.data.sorttype,
          sourceType: this.data.jumpType ? 4 : this.data.searchtype,
        },
        {
          successCallback: function(res) {
            if (res.m == 1 && (res.d?.Products?.length || res?.d?.Shops?.length)) {
              var productList = self.data.productList
              let goodsIds = []
              let shopGoodsIds = []
              let prodata = res.d.Products
              let shopdata = res.d.Shops
              prodata.forEach(item => {
                goodsIds.push(item.ID)
                item.ProductId = item.ID
                item.PhotoDefault = common.isNullOrEmpty(item.PhotoDefault) ? '' : item.PhotoDefault
                item.img = common.formatImgUrl(item.PhotoDefault.replace('//i1.mallcoo.cn', ''), 165 * 2, 165 * 2, 0, 80, 'jpg')
                item.url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + item.ID + '&sid=' + item.ShopID
                productList.push(item)
              })
              shopdata.forEach(item => {
                item.ShopName = common.isNullOrEmpty(item.ShopName) ? '' : item.ShopName
                if (common.isNullOrEmpty(item.Logo)) {
                  item.img = 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png'
                } else {
                  item.img = common.formatImgUrl(item.Logo.replace('//i1.mallcoo.cn', ''), 200, 100, 0, 80, 'jpg', 1)
                }
                item.DoorNo = common.isNullOrEmpty(item.DoorNo) ? '' : item.DoorNo
                item.FloorName = common.isNullOrEmpty(item.FloorName) ? '' : item.FloorName
                item.url =
                  self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&parentName=' + item.Name + '&shopID=' + item.ID
                item.Products.forEach(items => {
                  shopGoodsIds.push(items.ID)
                  items.ProductId = items.ID
                  items.PhotoDefault = common.isNullOrEmpty(items.PhotoDefault) ? '' : items.PhotoDefault
                  items.PhotoDefault = common.formatImgUrl(items.PhotoDefault.replace('//i1.mallcoo.cn', ''), 192 * 2, 192 * 2, 0, 80, 'jpg')
                  items.detailurl = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + items.ID + '&sid=' + items.ShopID
                })
                if (item.Products.length) {
                  common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: shopGoodsIds, dataType: '' }, item.Products).then(resp => {
                    resp.forEach(item2 => {
                      item2.PromotionTypeList = item2.PromotionTypeList?.length > 4 ? item2.PromotionTypeList.splice(0, 4) : item2.PromotionTypeList
                    })
                    item.Products = resp
                    self.setData({
                      shopList: shopdata,
                    })
                  })
                }
              })
              var pageIndex = ++self.data.pageindex
              self.setData({
                shopList: shopdata,
                pageindex: pageIndex,
              })
              if (productList.length) {
                common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.Products).then(res => {
                  self.setData({
                    productList: productList,
                    pageindex: pageIndex,
                  })
                })
              }
              self.pullDownComponent?.loadingStatus(2, res.d.Products.length === self.data.pagesize)
              //self.tabChange();
            } else {
              if (self.data.pageindex === 1) {
                self.setData({
                  productList: [],
                  shopList: [],
                  dataNone: 'block',
                })
              }
              self.pullDownComponent?.loadingStatus(0, self.data.pageindex === 1)
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            wx.showToast({
              icon: 'none',
              image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
              title: '加载超时',
            })
            self.pullDownComponent?.loadingStatus(-1)
          },
        }
      )
    },

    sorttype: function(item) {
      var sorttype = 1
      if (item.status) {
        //status= true 为升序否则为降序
        switch (item.id) {
          case 1:
            sorttype = 102
            break
          case 2:
            sorttype = 302
            break
          case 3:
            sorttype = 402
            break
        }
      } else {
        switch (item.id) {
          case 1:
            sorttype = 101
            break
          case 2:
            sorttype = 301
            break
          case 3:
            sorttype = 401
            break
        }
      }
      return sorttype
    },
    // 排序
    checksort: function(event) {
      let self = this
      var sortType = 1 //1默认全部
      var cur = event.currentTarget.dataset.current
      self.data.sortArr.forEach(function(item, index) {
        if (item.id == cur) {
          if (item.status) {
            item.status = false
          } else {
            item.status = true
          }
          sortType = self.sorttype(item)
        }
      })

      this.setData({
        currentSort: cur,
        sortArr: self.data.sortArr,
        sorttype: sortType,
        dataNone: 'none',
        pageindex: 1,
        pagesize: 10,
        productList: [], //清空列表
        shopList: [],
      })
      this.getShops()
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
