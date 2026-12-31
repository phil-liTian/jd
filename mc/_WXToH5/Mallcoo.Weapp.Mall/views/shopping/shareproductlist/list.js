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
      dataNone: 'none',
      pageindex: 1,
      pagesize: 10,
      showPlaceholder: true, //是否显示placeholder
      txtInput: '', //搜索框內容
      isfocus: false, //是否聚焦
      sortArr: [
        {
          id: 0,
          name: '北京市',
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
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      top: '',
      sheight: '',
      isFixed: false,
      isfixedsearch: false, //固定搜索头
      searchHeight: 0,
      refids: [], //满减的id数组
      locationObj: {
        Prce: '北京',
        City: '北京市',
        Area: '',
        PrceId: 110000,
        CityId: 110100,
        AreaId: '',
      },
      showLocationPage: false,
    },
    cancleLoacationCallback() {
      this.setData({
        showLocationPage: false,
      })
    },
    locationCallback(e) {
      let catelocationStr = ''
      if (e.detail?.all) {
        catelocationStr = '全部城市'
      } else {
        catelocationStr = `${common.isNullOrEmpty(e.detail.Area) ? '' : e.detail.Area}${e.detail.City}${e.detail.Prce}`
      }
      catelocationStr = catelocationStr.length > 3 ? `${catelocationStr.substring(0, 3)}...` : catelocationStr
      this.setData({
        locationObj: e.detail,
        'sortArr[0].name': catelocationStr,
        showLocationPage: false,
      })
      this.setData({
        pageindex: 1,
        shopList: [],
        dataNone: 'none',
      })
      this.loadfun()
    },
    handleRefresh() {
      this.setData({
        pageindex: 1,
        shopList: [],
      })
      this.loadfun()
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
    onHide: function() {
      console.log('onhide')
    },
    onLoad: function(options) {
      this.pullDownComponent = this.selectComponent('#pulldown')
      if (!common.isNullOrEmpty(options.refids)) {
        this.setData({
          refids: JSON.parse(options.refids),
        })
      }
      this.setData({
        jifen: getApp().globalData.jifen,
      })
    },
    loadfun() {
      this.getShops(true)
      this.getTopHeight()
      this.getSearchHeight()
    },
    //获取tab菜单距离头部高度
    getTopHeight() {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#tabsort')
        .boundingClientRect(function(res) {
          that.setData({
            top: res?.top,
          })
        })
        .exec()
    },
    getSearchHeight() {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#searchbox')
        .boundingClientRect(function(res) {
          that.setData({
            searchHeight: res?.height,
          })
        })
        .exec()
    },
    pageScroll(e) {
      var topheight = 'top:' + getApp().globalData.statusBarHeight + 'px'
      var barheight = getApp().globalData.statusBarHeight + 44
      if (e.detail > this.data.top - barheight - 8 && !this.data.isFixed) {
        this.setData({
          isFixed: true,
          sheight: barheight,
        })
      } else if (e.detail <= this.data.top - barheight - 8 && this.data.isFixed) {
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

    // 商品列表
    getShops: function(first) {
      let self = this
      self.pullDownComponent.loadingStatus(1)
      var url = api.ApiRootUrl_Shopping + 'product/xkcun/getlist?_mid=' + getApp().globalData.mallId
      var postData = {
        MallId: getApp().globalData.mallId,
        SortType: self.data.sorttype,
        PageIndex: self.data.pageindex,
        PageSize: self.data.pagesize,
        refids: self.data.refids,
        PrceId: self.data.locationObj.PrceId,
        CityId: self.data.locationObj.CityId,
        AreaId: self.data.locationObj.AreaId,
      }
      if (self.data.refids != null && self.data.refids.length > 0) {
        postData.includeCommon = false //是否包含公共商品库
      }
      common.invokeAPI(url, postData, {
        successCallback: function(res) {
          if (res?.d?.length) {
            var list = self.data.shopList
            let goodsIds = []
            res.d.forEach((data, index) => {
              goodsIds.push(data.ID)
              data.ProductId = data.ID
              if (!common.isNullOrEmpty(data.PhotoDefault)) {
                data.img = common.formatImgUrl(data.PhotoDefault.replace('//i1.mallcoo.cn/', ''), 165 * 2, 165 * 2, 1, 80, 'jpg')
              }
              data.url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID
              list.push(data)
            })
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
        },
        errorCallback: function(res) {
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
            title: '加载超时',
          })
          console.log('errorCallback = ' + JSON.stringify(res))
          self.pullDownComponent.loadingStatus(-1)
        },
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
        canclename: '取消',
      })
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
    preventTouchMove: function() {},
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
      if (cur == 0) {
        this.setData({
          showLocationPage: true,
          currentSort: cur,
          sortArr: self.data.sortArr,
          sorttype: sortType,
        })
        this.selectComponent('#mcletters').handlelocationF({ ...this.data.locationObj, sortClick: true })
      } else {
        this.setData({
          currentSort: cur,
          sortArr: self.data.sortArr,
          sorttype: sortType,
          dataNone: 'none',
          pageindex: 1,
          pagesize: 10,
          shopList: [], //清空列表
        })
        this.getShops(true)
      }
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      var self = this
      return {
        title: '享库存',
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: '享库存',
      }
    },
  })
)
