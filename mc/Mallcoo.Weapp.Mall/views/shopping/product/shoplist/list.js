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
      scrollHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      isIphoneX: getApp().globalData.isIphoneX || false,
      // hiddenShopWrap: false, //是否隐藏内容主体
      // hiddenHispanel: true, //是否隐藏搜索
      hiddenSeachRecording: true, //是否隐藏查询记录
      parentID: 0,
      categoryID: 0, //分类编号
      parentName: '',
      loadmsg: '加载中',
      dataNone: 'none',
      _loadTuan: true, //是否加载团购，如果团购列表已到达尾部，不需要再加载
      pageindex: 1,
      pagesize: 50,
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
      cancleName: '取消',
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),

      top: '',
      shopID: 0,
      isfixedsearch: false, //固定搜索头
      searchHeight: 0,
      SearchDefault: '搜索好物、旺铺', //搜索默认文案
    },
    handleRefresh() {
      this.setData({
        pageindex: 1,
        shopList: [],
      })
      this.getShops()
    },

    handleLoadMore() {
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
      this.setData({
        parentID: common.isNullOrEmpty(options.parentID) ? 0 : options.parentID,
        categoryID: common.isNullOrEmpty(options.cateID) ? 0 : options.cateID,
        parentName:
          common.isNullOrEmpty(options.parentName) || options.parentName == 'null' || options.parentName == 'undefined' ? '商户列表' : options.parentName,
      })
      // this.getCategory()
      this.getShops(true)

      this.getSearchHeight()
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
      if (e.detail >= this.data.searchHeight - 8 && !this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: true,
          topheight: topheight,
        })
      } else if (e.detail < this.data.searchHeight - 8 && this.data.isfixedsearch) {
        this.setData({
          isfixedsearch: false,
          topheight: '',
        })
      }
    },

    // 商户列表
    getShops: function() {
      let self = this
      self.pullDownComponent.loadingStatus(1)
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      //iCan bool 默认false ;myBonus 我的积分
      var url =
        api.ApiRootUrl_Shopping +
        'shop/getshowshopList?_mid=' +
        getApp().globalData.mallId +
        '&pi=' +
        self.data.pageindex +
        '&ps=' +
        self.data.pagesize +
        '&shopName=' +
        self.data.txtInput
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            wx.hideLoading()
            if (res.m == 1 && res.d != null && res.d.ShowShopConfigModelList != null && res.d.ShowShopConfigModelList.length > 0) {
              var list = self.data.shopList
              var urlold = 'i1.mallcoo.cn/'
              for (var i = 0; i < res.d.ShowShopConfigModelList.length; i++) {
                var dataitem = res.d.ShowShopConfigModelList[i]
                dataitem.ShopName = common.isNullOrEmpty(dataitem.ShopName) ? '' : dataitem.ShopName
                var gourl =
                  self.domain +
                  'a/shopping/' +
                  getApp().globalData.mallId +
                  '/product/list?cateID=""' +
                  '&parentName=' +
                  dataitem.ShopName +
                  '&shopID=' +
                  dataitem.ShopID
                if (common.isNullOrEmpty(dataitem.ShopLogo)) {
                  dataitem.ShopLogo = 'https://i1.mallcoo.cn/sp_mall/7dhaba30-8b21-485b-89d9-9cbd27817eba.png'
                } else {
                  var url = dataitem.ShopLogo
                  if (url.indexOf(urlold) != -1) {
                    url = url.substring(url.indexOf(urlold) + urlold.length)
                  }
                  dataitem.ShopLogo = common.formatImgUrl(url, 200, 100, 0, 80, 'jpg', 1)
                }
                if (dataitem.LinkType == 1) {
                  gourl = `${this.domain}a/custom/${getApp().globalData.mallId}/foodorder/index?id=${dataitem.ShopID}`
                }
                dataitem.pageurl = gourl
                list.push(dataitem)
              }
              var pageIndex = ++self.data.pageindex
              self.setData({
                shopList: list,
                pageindex: pageIndex,
              })
              self.pullDownComponent.loadingStatus(2, res.d.ShowShopConfigModelList.length === self.data.pagesize)
              //self.tabChange();
            } else {
              if (self.data.pageindex === 1) {
                self.setData({
                  shopList: [],
                  dataNone: 'block',
                })
              }
              self.pullDownComponent.loadingStatus(0, self.data.pageindex === 1)
            }
          },
          errorCallback: function(res) {
            wx.hideLoading()
            wx.showToast({
              icon: 'none',
              image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
              title: '加载超时',
            })
            self.pullDownComponent.loadingStatus(-1)
          },
        }
      )

      // this.setData({
      //   shopList: shopList.data.slice(0, 4),
      //   shopList2: shopList.data,
      // })
    },
    /**
     * 加载更多
     */
    loadMore: function() {
      if (this.data.loading) {
        this.getShops(false)
      }
    },
    onReachBottom(e) {
      this.loadMore()
    },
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
        _loadTuan: true, //是否加载团购，如果团购列表已到达尾部，不需要再加载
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
    //选项卡
    checkviolation: function(e) {
      var that = this
      var index = e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      let categorie = this.data.categories[index].ID
      that.setData({
        indexNum: index,
        categoryID: categorie,
        loadmsg: '加载中',
        dataNone: 'none',
        _loadTuan: true, //是否加载团购，如果团购列表已到达尾部，不需要再加载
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
        loadmsg: '加载中',
        dataNone: 'none',
        _loadTuan: true, //是否加载团购，如果团购列表已到达尾部，不需要再加载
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
      return {
        title: this.data.parentName,
        path: this.shareUrl,
      }
    },
  })
)
