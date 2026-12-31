const master = require('../../utils/app/master.js')
const common = require('../../utils/common.js')
const api = require('../../utils/config/api.js')
const app = getApp()
import { getChosenProductList, getChoseCategory } from '../../extra/apis/common.js';

// 兼容async
// eslint-disable-next-line no-unused-vars
const regeneratorRuntime = getApp().globalData.regeneratorRuntime

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      isIphoneX: getApp().globalData.isIphoneX || false,
      // hiddenShopWrap: false, //是否隐藏内容主体
      // hiddenHispanel: true, //是否隐藏搜索
      hiddenSeachRecording: true, //是否隐藏查询记录
      parentID: 0,
      categoryID: 0, //分类编号
      shopID: 0,
      parentName: '',
      loadmsg: '加载中',
      dataNone: 'none',
      _loadTuan: false, //是否加载中，如果列表已到达尾部，不需要再加载
      pageindex: 1,
      pagesize: 10,
      showPlaceholder: true, //是否显示placeholder
      txtInput: '', //搜索框內容
      isfocus: false, //是否聚焦
      showSearchPage: false, //显示搜索页面
      searchHistoryData: [], //搜索历史
      searchList: [], //搜索列表内容
      searchEnd: true, //搜索结果是否有商品
      categories: [],
      indexNum: 0,
      isShow: true,
      nosearchdata: false, //搜索时候无数据展示
      scrollIntoId: '',
      storageKey: 'shoppingproductlistSearch', //保存到本地的key，有商户id的时候保存为shoppingproductlistShopIDSearch 没有商户id 的时候保存为 shoppingproductlistSearch
      sortArr: [
        {
          id: 0,
          name: '默认',
        },
        {
          id: 1,
          name: '最新',
          flag: 0,
          status: true,
          dstatus: true,
        },
        {
          id: 2,
          name: '价格',
          flag: 0,
          status: true,
          dstatus: true,
        },
        {
          id: 3,
          name: '销量',
          flag: 0,
          status: false,
          dstatus: false,
        },
      ],
      currentSort: 0,
      sorttype: 1,
      shopList: [],
      cancleName: '取消',
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      top: '',
      sheight: '',
      isFixed: false,
      isfixedsearch: false, //固定搜索头
      searchHeight: 0,
      refids: [], //满减的id数组
      placeHolder: '',
      refType: '', //用于区分满减类型1还是勋章类型10
      listHeight: '500',
      itemHeight: 0,
      tapCheck: false, //
      SearchDefault: '搜索好物、旺铺', //搜索默认文案
    },
    handleRefresh() {
      this.setData({
        pageindex: 1,
        shopList: [],
        _loadTuan: false,
      })
      this.loadfun()
    },
    handleLoadMore() {
      this.setData({
        _loadTuan: false,
      })
      this.getShops()
    },

    //搜索
    bindlinkto() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search'
      if (this.data.shopID > 0) {
        url = url + '?shopID=' + this.data.shopID
      }
      common.goRoutePage(url)
    },

    onLoad: function(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      var cateid = common.isNullOrEmpty(options.cateID) ? '' : options.cateID
      cateid = common.isNullOrEmpty(cateid) ? (common.isNullOrEmpty(options.cateId) ? '' : options.cateId) : cateid
      cateid = common.isNullOrEmpty(cateid) ? (common.isNullOrEmpty(options.cateid) ? '' : options.cateid) : cateid
      if (!common.isNullOrEmpty(options.refids)) {
        this.setData({
          refids: JSON.parse(options.refids),
        })
      }
      this.setData({
        jifen: getApp().globalData.jifen,
        parentID: common.isNullOrEmpty(options.parentID) ? 0 : options.parentID,
        categoryID: common.isNullOrEmpty(cateid) ? 0 : cateid,
        shopID: common.isNullOrEmpty(options.shopID) ? 0 : options.shopID,
        parentName: common.isNullOrEmpty(options.parentName) ? '商品列表' : decodeURIComponent(options.parentName),
        refType: options.refType || 0,
      })
      if (this.data.shopID > 0) {
        this.setData({
          placeHolder: '搜索好物',
        })
      } else {
        this.setData({
          placeHolder: '搜索好物、旺铺',
        })
      }
      this.loadfun()
      this.getSeachConfig() //获取搜索placeholder 默认文案
    },
    getSeachConfig() {
      const that = this
      var url = api.ApiRootUrl_Shopping + 'Config/GetMallConfigByMallID?_mid=' + getApp().globalData.mallId
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (!common.isNullOrEmpty(res?.d?.SearchDefault)) {
              that.setData({
                SearchDefault: res.d.SearchDefault,
              })
            }
          },
        }
      )
    },
    loadfun() {
      if (this.data.parentID > 0) {
        this.getCategory()
      } else {
        this.getShops(true)
        this.getCategory() // 新分类接口
      }
      this.getTopHeight()
      this.getSearchHeight()
      if (this.data.shopID > 0) {
        this.getShop()
        this.setData({
          storageKey: 'shoppingproductlistShopIDSearch' + this.data.shopID,
        })
      }
    },
    //获取tab菜单距离头部高度
    getTopHeight() {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#tabsort')
        .boundingClientRect(function(res) {
          that.setData({
            top: res.top,
          })
        })
        .exec()
    },
    getListheight() {
      let that = this
      if (that.data.itemHeight === 0) {
        wx.createSelectorQuery()
          .select('#shopItem')
          .boundingClientRect(function(res) {
            that.setData({
              itemHeight: res?.height + (wx.getSystemInfoSync().windowWidth / 750) * 40,
            })
            that.handleListheigth()
          })
          .exec()
      } else {
        that.handleListheigth()
      }
    },
    handleListheigth() {
      let that = this
      let pagecount = Math.floor(that.data.shopList.length / 2)
      pagecount = that.data.shopList.length % 2 > 0 ? pagecount + 1 : pagecount
      console.log(pagecount + 'dddddd')
      console.log(that.data.shopList)
      let height = parseFloat(that.data.itemHeight * pagecount)
      // height += that.data.top
      that.setData({
        listHeight: `${parseFloat(height).toFixed(2)}`,
      })
    },
    getSearchHeight() {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#searchbox')
        .boundingClientRect(function(res) {
          that.setData({
            searchHeight: res.height,
          })
        })
        .exec()
    },
    pageScroll(e) {
      var topheight = 'top:' + getApp().globalData.statusBarHeight + 'px'
      var barheight = getApp().globalData.statusBarHeight + 44
      if (e.detail > this.data.top - barheight && !this.data.isFixed) {
        this.setData({
          isFixed: true,
          sheight: barheight,
        })
      } else if (e.detail <= this.data.top - barheight && this.data.isFixed) {
        this.setData({
          isFixed: false,
          sheight: '',
        })
      }

      if (e.detail >= this.data.searchHeight && !this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: true,
          topheight: topheight,
        })
      } else if (e.detail < this.data.searchHeight && this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: false,
          topheight: '',
        })
      }
    },
    // 获取分类数据
    getCategory: async function() {
      const params = {
        MallId: getApp().globalData.mallId,
      }
      getChoseCategory(params).then(res => {
        console.log('------分类res', res)
      }).catch(err => {
        console.error('------分类err', err)
      })


      let self = this
      let apiUrl = `${api.ApiRootUrl_Shopping}Category/GetChildrenCategoryList?_mid=${getApp().globalData.mallId}&parentID=${self.data.parentID}`
      common.invokeAPI(
        apiUrl,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d != null && res.d.length > 0) {
              let indexNum = 0
              let categories = res.d
              let cateforyId = self.data.categoryID
              for (let i = 0; i < res.d.length; i++) {
                // categories.push(res.d[i]);
                if (cateforyId == res.d[i].ID) {
                  indexNum = i
                }
              }
              self.setData({
                categories: categories,
                indexNum: indexNum,
                categoryID: cateforyId > 0 ? cateforyId : common.isNullOrEmpty(self.data.parentID) || self.data.parentID == 0 ? 0 : categories[0].ID,
              })
              self.getShops(true)
            }
          },
        }
      )
    },

    // 商品列表
    getShops: function(first) {
      let self = this
      wx.showLoading({
        title: '加载中',
        mask: true,
      })
      self.pullDownComponent.loadingStatus(1)
      if (self.data._loadTuan) {
        return
      }
      // var url =
      //   api.ApiRootUrl_Shopping +
      //   'Product/GetProductList?_mid=' +
      //   getApp().globalData.mallId +
      //   '&categoryId=' +
      //   self.data.categoryID +
      //   '&typeId=' +
      //   self.data.sorttype +
      //   '&pi=' +
      //   self.data.pageindex +
      //   '&ps=' +
      //   self.data.pagesize +
      //   '&pNameLike=' +
      //   self.data.txtInput

      // var postData = {
      //   categoryId: self.data.categoryID,
      //   typeId: self.data.sorttype,
      //   pi: self.data.pageindex,
      //   ps: self.data.pagesize,
      //   pNameLike: self.data.txtInput,
      //   refids: self.data.refids,
      //   refType: self.data.refType,
      // }
      // if (self.data.refids != null && self.data.refids.length > 0) {
      //   postData.includeCommon = false //是否包含公共商品库
      // }

      // if (this.data.shopID != 0) {
      //   postData._sid = this.data.shopID
      // }
      const url = `api/shopping/Chosen/GetChosenProductList`;
      const postData = {
        MallId: getApp().globalData.mallId,
        PageIndex: 1,
        PageSize: 10
      }
      getChosenProductList(postData).then(res => {
        console.log('---------走了没2', res)
        wx.hideLoading()
          self.setData({
            tapCheck: false,
          })
          if (res.d != null && res.d.length > 0) {
            var list = self.data.shopList
            let goodsIds = []
            for (var i = 0; i < res.d.length; i++) {
              var data = res.d[i]
              var urlold = 'i1.mallcoo.cn/'
              var url = data.PhotoDefault
              goodsIds.push(data.ID)
              data.ProductId = data.ID
              if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length)
              }
              data.img = common.formatImgUrl(url, 165 * 2, 165 * 2, 1, 80, 'jpg')
              data.url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID
              list.push(data)
            }

            var pageIndex = ++self.data.pageindex

            common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d).then(res => {
              self.setData({
                shopList: list,
                pageindex: pageIndex,
              })
            })
            self.pullDownComponent.loadingStatus(2, res.d.length === self.data.pagesize)
          } else {
            if (self.data.pageindex === 1) {
              self.setData({
                shopList: [],
                dataNone: 'block',
              })
            }
            self.pullDownComponent.loadingStatus(0, self.data.pageindex === 1)
          }

      }).catch(err => {
        console.log('---------走了没3', err)
        wx.hideLoading()
          self.setData({
            tapCheck: false,
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
            title: '加载超时',
          })
          console.log('errorCallback = ' + JSON.stringify(res))
          self.pullDownComponent.loadingStatus(-1)
      })

      // common.invokeAPI(url, postData, {
      //   successCallback: function(res) {
      //     wx.hideLoading()
      //     self.setData({
      //       tapCheck: false,
      //     })
      //     if (res.m == 1 && res.d.ProducList != null && res.d.ProducList.length > 0) {
      //       var list = self.data.shopList
      //       let goodsIds = []
      //       for (var i = 0; i < res.d.ProducList.length; i++) {
      //         var data = res.d.ProducList[i]
      //         var urlold = 'i1.mallcoo.cn/'
      //         var url = data.PhotoDefault
      //         goodsIds.push(data.ID)
      //         data.ProductId = data.ID
      //         if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
      //           url = url.substring(url.indexOf(urlold) + urlold.length)
      //         }
      //         data.img = common.formatImgUrl(url, 165 * 2, 165 * 2, 1, 80, 'jpg')
      //         data.url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID
      //         list.push(data)
      //       }

      //       var pageIndex = ++self.data.pageindex

      //       common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProducList).then(res => {
      //         self.setData({
      //           shopList: list,
      //           pageindex: pageIndex,
      //         })
      //         console.log(list)
      //         // setTimeout(() => {
      //         //   wx.nextTick(() => {
      //         //     self.getListheight()
      //         //   })
      //         // }, 1000)
      //       })
      //       self.pullDownComponent.loadingStatus(2, res.d.ProducList.length === self.data.pagesize)
      //     } else {
      //       if (self.data.pageindex === 1) {
      //         self.setData({
      //           shopList: [],
      //           dataNone: 'block',
      //         })
      //       }
      //       self.pullDownComponent.loadingStatus(0, self.data.pageindex === 1)
      //     }
      //   },
      //   errorCallback: function(res) {
      //     // self.setData({
      //     // 	hasNoDataText: true,
      //     // 	loading: false,
      //     // })
      //     wx.hideLoading()
      //     self.setData({
      //       tapCheck: false,
      //     })
      //     wx.hideLoading()
      //     wx.showToast({
      //       icon: 'none',
      //       image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
      //       title: '加载超时',
      //     })
      //     console.log('errorCallback = ' + JSON.stringify(res))
      //     self.pullDownComponent.loadingStatus(-1)
      //   },
      // })

      // this.setData({
      //   shopList: shopList.data.slice(0, 4),
      //   shopList2: shopList.data,
      // })
    },

    //获取商户信息
    getShop: function() {
      let self = this
      let sid = this.data.shopID

      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'shop/GetShop?_mid=' + getApp().globalData.mallId + '&sid=' + sid,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              if (common.isNullOrEmpty(res.d.Logo)) {
                res.d.Logo = 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png'
              } else {
                var urlold = 'i1.mallcoo.cn/'
                var url = res.d.Logo
                if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                  url = url.substring(url.indexOf(urlold) + urlold.length)
                }
                res.d.Logo = common.formatImgUrl(url, 165, 165, 0, 80, 'jpg')
              }
              let floor = ''
              if (res.d.ShopFloorList != null && res.d.ShopFloorList.length > 0) {
                floor = `${res.d.ShopFloorList[0].FloorName || ''} ${res.d.ShopFloorList[0].DoorNo || ''}`
              }

              res.d.floor = floor.trim()
              res.d.detailUrl = `${self.domain}a/home/${getApp().globalData.mallId}/shop/detail?id=${res.d.ID}`
              res.d.qutificationURL = `${self.domain}a/shopping/${getApp().globalData.mallId}/shopqulification/index?shopid=${sid}`
              let shopStatusDesc = ''
              if (res.d.CloseType == 1) {
                shopStatusDesc = `店铺已打烊 营业时间${res.d.OpenTime}`
              } else if (res.d.CloseType == 2) {
                shopStatusDesc = '暂不营业'
              }
              res.d.shopStatusDesc = shopStatusDesc
              self.setData({
                shopDetail: res.d,
                parentName: res.d.Name,
              })
            }
          },
        }
      )
    },

    //打电话
    callPhone: function(e) {
      wx.makePhoneCall({
        phoneNumber: e.currentTarget.dataset.tel,
      })
    },

    /**
     * 显示主体内容
     */
    showShopWrap: function() {
      this.setData({
        txtInput: '',
        isfocus: false,
        showPlaceholder: true,
        showSearchPage: false,
        canclename: '取消',
      })
    },
    /**
     * 加载更多
     */
    // loadMore: function() {
    //   if (this.data.loading) {
    //     this.getShops(false)
    //   }
    // },
    // onReachBottom(e) {
    //   this.loadMore()
    // },
    //导航栏点击事件
    tabChange: function(e) {
      var that = this
      var index = e != undefined ? e.currentTarget.dataset.index : that.data.indexNum
      let categorie = this.data.categories[index].ID
      that.setData({
        indexNum: index,
        categoryID: categorie,
        loadmsg: '加载中',
        dataNone: 'none',
        _loadTuan: false, //是否加载中，如果列表已到达尾部，不需要再加载
        pageindex: 1,
        pagesize: 10,
        shopList: [], //清空列表
      })
      if (e != undefined) {
        this.getShops(true)
      }
      if (index >= 1) {
        this.setData({
          scrollIntoId: 'scrollid' + (index - 1),
        })
      } else {
        this.setData({
          scrollIntoId: 'scrollid0',
        })
      }
    },
    //展开导航菜单
    toggletab: function() {
      this.setData({
        isShow: !this.data.isShow,
      })
    },
    handleListSwiper(e) {
      let index = e.detail.current
      if (!this.data.tapCheck) {
        this.handleCategoreScroll(index)
      }
    },
    //选项卡
    checkviolation: function(e) {
      this.setData({
        tapCheck: true,
      })
      var index = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      this.handleCategoreScroll(index)
    },
    handleCategoreScroll(index) {
      let categorie = this.data.categories[index].ID
      this.setData({
        indexNum: index,
        categoryID: categorie,
        loadmsg: '加载中',
        dataNone: 'none',
        _loadTuan: false, //是否加载中，如果列表已到达尾部，不需要再加载
        pageindex: 1,
        pagesize: 10,
        shopList: [], //清空列表
      })
      this.getShops(true)
      if (index >= 1) {
        this.setData({
          scrollIntoId: 'scrollid' + (index - 1),
        })
      } else {
        this.setData({
          scrollIntoId: 'scrollid0',
        })
      }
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
            sorttype = 202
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
            sorttype = 201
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
          if (item.flag == 0) {
            item.status = item.dstatus
          } else {
            item.status = !item.status
          }
          item.flag = item.flag + 1
          sortType = self.sorttype(item)
        } else {
          item.flag = 0
        }
      })

      this.setData({
        currentSort: cur,
        sortArr: self.data.sortArr,
        sorttype: sortType,
        loadmsg: '加载中',
        dataNone: 'none',
        _loadTuan: false, //是否加载中，如果列表已到达尾部，不需要再加载
        pageindex: 1,
        pagesize: 10,
        shopList: [], //清空列表
      })
      this.getShops(true)
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      var self = this
      return {
        title: self.data.shopDetail.Name,
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.shopDetail.Name,
      }
    },
  })
)
