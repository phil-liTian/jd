// views/shop/list/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const app = getApp()

var $mid = 0 //10008;
var $Domain_Home_API = ''
var $Domain_Home_API1 = ''
var $Domain_Home_WebSite = '' //'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = '' //'https://m-t.mallcoo.cn/a/map/';
const displayType = 2
//顶部切换数据（第二行：排序、服务、楼层）
const defaultNavData = [
  {
    type: 'sort',
    title: '排序',
    defaultTitle: '排序',
    iconName: 'Siconv2-sort',
    eventName: 'getSortData',
    selected: false,
  },
  {
    type: 'floor',
    title: '商场',
    defaultTitle: '商场',
    iconName: 'Siconv2-floor',
    eventName: 'getFloorData',
    selected: false,
  },
]

//默认数据类型
const dataAttrObj = {
  title: '商户列表',
  windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
  navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  shopmenuHeight: getApp().globalData.statusBarHeight + 44 + 30,
  hiddenShopWrap: false, //是否隐藏内容主体
  hiddenHispanel: true, //是否隐藏搜索
  hiddenSeachRecording: true, //是否隐藏查询记录
  hiddenFloorBox: true, //是否隐藏楼层弹窗框
  hiddenCateBox: true, //是否隐藏分类弹窗框
  hiddenSortBox: true, //是否隐藏排序弹窗框
  hiddenMask: true, //是否隐藏遮罩层
  hasMapShow: false,
  mapbarStyle: '',
  mapUrl: '',
  focus: false, //搜索框是否获取焦点
  key: '', // 默认搜索值
  blockID: null, // 初始街区
  floorID: null, // 初始楼层
  categoryID: 0, // 初始业态
  orderField: '', // 初始排序
  searchHistoryData: [], //历史记录数据
  searchListData: [], //搜索结果数据
  onlyFloorData: [], //无街区数据
  firColData: [], // 楼层左侧数据
  secColData: [], // 楼层右侧数据
  cateData: [], // 分类数据
  sortData: [], // 默认排序数据
  shopList: [],
  pageIndex: 1,
  pageSize: 10,
  navBarData: JSON.parse(JSON.stringify(defaultNavData)), //顶部NavBar数据
  loadText: '', //加载提醒文案
  loading: true, //是否开启加载
  hasLoadingText: true, //显示加载提示文案
  hasNoDataText: false, //显示无数据文案
  scrollTop: 0, //滚动条置顶,
  recommendData: {}, //推荐位图片
  index: 0,
  // cateData1: [
  //   { index: 0, Name: '全部分类' },
  //   { index: 1, Name: '美食' },
  //   { index: 2, Name: '餐饮' },
  //   { index: 3, Name: '服饰' },
  //   { index: 4, Name: '娱乐' },
  //   { index: 5, Name: '服饰' },
  //   { index: 6, Name: '娱乐' },
  // ], //全部分类
  isCur: false,
  isopen: false,
  ctitle: '分类',
  // floorData: [
  //   { index: 0, floor: '全部' },
  //   { index: 1, floor: 'B2' },
  //   { index: 2, floor: 'B1' },
  //   { index: 3, floor: '1F' },
  //   { index: 4, floor: '2F' },
  //   { index: 5, floor: '3F' },
  //   { index: 6, floor: '4F' },
  //   { index: 7, floor: '5F' },
  //   { index: 8, floor: '6F' },
  // ],
  isfloor: true,
  hotitemObj: {},
  shopListDisplayType: 0,
  NavtopHeight: 240,
  categoryTabList: [], // 第一行分类tab列表（含数量）
  activeCategoryCode: 0, // 当前选中的分类code
  subCategoryList: [], // 当前分类下的子分类列表
  activeSubCategoryCode: '', // 当前选中的子分类code
  hiddenServiceBox: true, // 是否隐藏服务弹窗
  serviceData: [], // 服务筛选数据（来自ValueServices）
  activeServiceName: '', // 当前选中的服务名称（中文）
  activeServiceIsFood: null, // 当前服务筛选所属组：true=餐饮, false=非餐饮, null=未选
  pendingCname: '', // 待匹配的分类名称（URL cname 参数，用于按名称定位分类）
}

//Page Build
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: JSON.parse(JSON.stringify(dataAttrObj)),

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      //重置数据
      var that = this
      //MallID
      //$mid = this.mallId
      $mid = getApp().globalData.mallId
      //WebSite
      $Domain_Home_WebSite = `${getApp().globalData.domain}a/home/` //home_website;
      $Domain_Map_WebSite = `${getApp().globalData.domain}a/map/` //map_website;
      $Domain_Home_API = api.ApiRootUrl_Home
      $Domain_Home_API1 = `${getApp().globalData.domain}api/customv3/`

      //初始数据为空
      this.setData({
        mapUrl: $Domain_Map_WebSite + $mid,
      })

      //设置默认分类
      if (this.options.cid) {
        this.setData({
          categoryID: this.options.cid,
        })
      }
      //设置待匹配分类名称（按名称定位分类，如「餐饮」）
      if (this.options.cname) {
        this.setData({
          pendingCname: decodeURIComponent(this.options.cname),
        })
      }
      //设置默认街区
      if (this.options.bid) {
        this.setData({
          blockID: this.options.bid,
        })
      }
      //设置默认搜索值
      if (this.options.key) {
        this.setData({
          key: decodeURI(that.options.key),
        })
      }
      //获取推荐位数据
      Promise.all([this.getSortData(), this.getRecommend()]).then(() => {
        setTimeout(() => {
          wx.createSelectorQuery()
            .select('.shop-sticky-header')
            .boundingClientRect(res => {
              console.log('res', res)
              if (res && res.height) {
                // boundingClientRect 返回 px，弹层用 rpx，需换算
                var { windowWidth } = wx.getSystemInfoSync()
                var navTopRpx = Math.ceil(res.height * (750 / windowWidth))
                this.setData({
                  NavtopHeight: navTopRpx,
                })
              }
            })
            .exec()
        }, 800)
      })
    },

    //关闭窗口,重置数据
    onHide: function () {
      // setTimeout(() => {
      //   this.setData({
      //     ...JSON.parse(JSON.stringify(dataAttrObj))
      //   });
      // }, 150)
    },

    onShow: function () {},

    /**
     * 加载更多
     */
    loadMore: function () {
      if (this.data.loading) {
        this.getData()
      }
    },

    //获取商场推荐位
    getRecommend: function () {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 1,
        RefID: '',
        SubModuleID: 12,
        photoWidth: 750,
        photoHeight: 200,
        AppId: getApp().globalData.appId,
      }
      common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var imgUrl = common.formatImgUrl(res.d.Photo, 750, 200, 1, 100, '_raw')
            res.d.Photo = imgUrl
            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      })
    },

    /**
     * 加载商户数据
     */
    getData: function () {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      var that = this

      const { orderField } = this.data
      var postData = {
        MallID: $mid,
        BlockID: this.data.blockID,
        floorID: this.data.floorID,
        commercialTypeID: this.data.categoryID || '',
        subCommercialTypeID: this.data.activeSubCategoryCode || null,
        Key: this.data.key,
        sortType: orderField,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
        // queryModel: {
        //   sortType: 1,
        // },
      }

      // if ( orderField ) {
      //   postData.queryModel.sortType = orderField
      // }

      // 服务筛选：直接传中文名称
      if (this.data.activeServiceName && this.data.activeServiceName !== '全部') {
        postData.tagList = [this.data.activeServiceName]
      }

      this.setData({
        loading: false,
      })

      common.invokeAPI(`${$Domain_Home_API1}XTD/Shop/GetShopExtraFieldList`, postData, {
        successCallback: function (res) {
          var hasMap = res.d.HasMap

          if (hasMap) {
            that.setData({
              hasMapShow: true,
              mapbarStyle: 'margin-right: 32rpx',
            })
          } else {
            that.setData({
              mapbarStyle: 'margin-right: 32rpx',
            })
          }

          var result = res.d.data.data //商户数据

          if (result != null && result.length > 0) {
            if (result.length < that.data.pageSize) {
              var flag = false,
                tips = '以上为全部'
            } else {
              var flag = true,
                tips = '正在加载中...'
            }

            for (var i = 0; i < result.length; i++) {
              if (hasMap) {
                result[i].iconAddress = 'Siconv2-address'
                var floorID = result[i].FloorID == null ? 0 : result[i].FloorID
                result[i].mapURL = `${$Domain_Map_WebSite + $mid}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${result[i].ID}`
              }
              if (result[i].ShopMode == 2) {
                result[i].iconAddress = ''
              }
              result[i].Name = result[i].ShopName
              result[i].dataHref = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${result[i].ShopID}`
              if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                result[i].pInfo = result[i].PromotionInfo.split('<br />')
              }
              if (result[i].Logo) {
                result[i].logoURL = common.formatImgUrl(result[i].Logo, 240, 240)
              } else {
                result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              }
              // 映射 shop-card 组件所需字段
              result[i].image = result[i].logoURL
              result[i].title = result[i].Name
              result[i].shopId = result[i].ShopID
              if (result[i].ResvDes && result[i].ResvDes.length > 0) {
                result[i].ResvDesInfo = result[i].ResvDes.split('<br />')
              }
            }

            var list = that.data.shopList.concat(result)
            var pageIndex = ++that.data.pageIndex

            that.setData({
              shopList: list,
              pageIndex: pageIndex,
              loading: flag,
              loadText: tips,
            })
            wx.hideLoading()
          } else {
            that.setData({
              hasLoadingText: false,
              hasNoDataText: true,
              loading: false,
            })
            wx.hideLoading()
          }
        },
        errorCallback: function (res) {
          that.setData({
            hasNoDataText: true,
            loading: false,
          })
          wx.hideLoading()
          wx.showToast({
            icon: 'none',
            image: 'https://i1.mallcoo.cn/sp_mall/7cwa15ef-bed1-400e-aef5-6ce8f7fce7a9.png',
            title: '加载超时',
          })
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    /**
     * 显示搜索内容
     */
    showHispanel: function () {
      this.setData({
        hiddenShopWrap: true,
        hiddenHispanel: false,
        focus: true,
      })
      this.searchHistoryList()
    },

    /**
     * 显示主体内容
     */
    showShopWrap: function () {
      this.setData({
        hiddenShopWrap: false,
        hiddenHispanel: true,
      })
    },

    /**
     * 查询搜索记录
     */
    searchHistoryList: function () {
      var that = this
      try {
        const value = wx.getStorageSync(`shopSearch${$mid}`)
        if (value) {
          that.setData({
            searchHistoryData: JSON.parse(`[${value}]`),
          })
        } else {
          that.setData({
            searchHistoryData: [],
          })
        }
      } catch (e) {
        console.log(e)
      }
    },

    /**
     * 删除搜索记录
     */
    removeLocalShop: function () {
      var that = this
      wx.showModal({
        title: '提示',
        content: '确认要删除全部搜索记录么？',
        success (res) {
          if (res.confirm) {
            wx.removeStorage({
              key: `shopSearch${$mid}`,
              success: function (res) {
                that.searchHistoryList()
              },
            })
          } else if (res.cancel) {
            console.log('用户点击取消')
          }
        },
      })
    },
    inputSearch: function (e) {
      this.setData({
        key: e.detail.value,
      })
      this.suggestJS()
    },

    /**
     * 查询搜索结果
     */
    suggestJS: function (str) {
      var that = this

      if (typeof str !== undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
      } else {
        var v = this.data.key
      }

      if (v != '') {
        this.setData({
          hiddenSeachRecording: false,
        })
      } else {
        this.setData({
          hiddenSeachRecording: true,
        })
        this.searchHistoryList()
        return
      }

      var postData = {
        MallID: $mid,
        Key: v,
        pageIndex: 1,
        pageSize: 10,
      }

      common.invokeAPI(`${$Domain_Home_API}shop/GetListSearch`, postData, {
        successCallback: function (res) {
          that.setData({
            hiddenShopWrap: true, //是否隐藏内容主体
            hiddenHispanel: false, //是否隐藏搜索
          })

          if (res != null && res.d != null && res.d.length > 0) {
            var result = res.d
            for (var i = 0; i < result.length; i++) {
              result[i].Address =
                `${(!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') +
                (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '') 
                } ${ 
                  !common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : ''}`
              result[i].dataURL = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${result[i].ID}`
            }
            that.setData({
              searchListData: result,
            })
          } else {
            that.setData({
              searchListData: [],
            })
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function (e) {
      try {
        let listOld = []
        const value = wx.getStorageSync(`shopSearch${$mid}`)
        if (value) {
          listOld = JSON.parse(`[${value}]`)
        }

        const { id, name, subcategory, address } = e.currentTarget.dataset
        const isHas = listOld.find(item => item.id == id)
        let url = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${id}`
        let itemStr = `{"id":"${id}","name":"${name}","subCategory":"${subcategory}","address":"${address}","url": "${url}"}`

        if (!isHas) {
          if (listOld.length > 9) {
            listOld.pop()
          }
          listOld.unshift(JSON.parse(itemStr))
          var str = JSON.stringify(listOld)
          var targetStr = str.substr(1).substr(0, str.length - 2)
          wx.setStorage({
            key: `shopSearch${$mid}`,
            data: targetStr,
          })
        }
      } catch (e) {
        console.log(e)
      }
    },

    //搜索按钮查询含关键字的所有商户
    searstap () {
      setTimeout(() => {
        this.setData({
          hiddenShopWrap: false,
          hiddenHispanel: true,
        })
        this.resetDataStatus()
        this.getData()
      }, 500)
    },

    /**
     * 初始数据状态
     */
    resetDataStatus: function () {
      this.setData({
        pageIndex: 1,
        loadText: '',
        loading: true,
        shopList: [],
        hasLoadingText: true,
        hasNoDataText: false,
      })
    },

    /**
     * 切换顶部选项卡（二次点击关闭）
     */
    selectedNavMenu: function (e) {
      var type = e.currentTarget.dataset.type
      var that = this

      // 判断当前类型对应的弹出层是否已打开
      var isCurrentOpen = false
      if (type === 'sort') {
        isCurrentOpen = !this.data.hiddenSortBox
      } else if (type === 'floor') {
        isCurrentOpen = !this.data.hiddenFloorBox
      } else if (type === 'service') {
        isCurrentOpen = !this.data.hiddenServiceBox
      }

      // 二次点击同一按钮：关闭弹出层
      if (isCurrentOpen) {
        this.data.navBarData.forEach(function (item) {
          if (item.type === type && item.title === item.defaultTitle) {
            item.selected = false
          }
        })
        this.setData({
          navBarData: this.data.navBarData,
          hiddenFloorBox: true,
          hiddenCateBox: true,
          hiddenSortBox: true,
          hiddenServiceBox: true,
          hiddenMask: true,
        })
        return
      }

      // 首次点击：设置选中态，并先关闭所有弹出层（避免多个弹出层同时显示）
      this.data.navBarData.forEach(function (item) {
        if (item.type === type) {
          item.selected = true
        } else if (item.title === item.defaultTitle) {
          item.selected = false
        }
      })
      // 统一关闭所有弹出层与遮罩，由下方各分支按需开启当前 type 对应的弹出层
      this.setData({
        navBarData: this.data.navBarData,
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenServiceBox: true,
        hiddenMask: true,
      })

      // 调用对应的数据获取方法打开弹出层
      if (type === 'sort') {
        this.getSortData(true)
      } else if (type === 'floor') {
        this.getFloorData()
      } else if (type === 'service') {
        this.setData({
          hiddenFloorBox: true,
          hiddenCateBox: true,
          hiddenSortBox: true,
          hiddenServiceBox: false,
          hiddenMask: false,
        })
      }
    },

    /**
     * 有街区时，切换左侧街区事件
     */
    selectedBlockMenu: function (e) {
      var that = this
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var data = [],
        data1 = []

      this.data.firColData.forEach(function (item, index) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
          //显示对应的2级菜单
          that.data.secColData.forEach(function (itemF, indexF) {
            if (index == indexF) {
              itemF.hasShow = true
            } else {
              itemF.hasShow = false
            }
          })
        } else {
          item.selected = false
        }
      })

      data = this.data.firColData
      data1 = this.data.secColData

      this.setData({
        firColData: data,
        secColData: data1,
      })
    },

    /**
     * 有街区时,选择右侧楼层事件
     */
    selectedFloorMenu: function (e) {
      var that = this
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var blockid = e.currentTarget.dataset.blockid

      var data = [],
        data1 = []

      this.data.secColData.forEach(function (item) {
        item.data.forEach(function (item2) {
          if (item2.ID === key && item2.Name === name && item2.blockID === blockid) {
            item2.selected = true
          } else {
            item2.selected = false
          }
        })
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'floor') {
          item.selected = true
          if (key === '') {
            var fitem = that.data.firColData.filter(function (d) {
              return d.selected == true
            })[0]

            if (fitem.ID != '') {
              name = fitem.Name
            } else {
              name = item.defaultTitle
              item.selected = false
            }
          }
          item.title = name
        }
      })

      data = this.data.secColData
      data1 = this.data.navBarData

      this.setData({
        floorID: key,
        blockID: blockid,
        secColData: data,
        navBarData: data1,
        hiddenFloorBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 无街区,有楼层时,选择楼层事件
     */
    selectedOnlyFloorMenu: function (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name

      var data = [],
        data1 = []

      this.data.onlyFloorData.forEach(function (item) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'floor') {
          item.selected = true
          if (key === '') {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      data = this.data.onlyFloorData
      data1 = this.data.navBarData

      this.setData({
        floorID: key,
        onlyFloorData: data,
        navBarData: data1,
        hiddenFloorBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 选择分类-子项
     */
    selectedCateMenu: function (e) {
      var key = e.currentTarget.dataset.key
      this.filterCatekey(key)
    },
    filterCatekey: function (key) {
      var data = [],
        data1 = []
      var name

      this.data.cateData.forEach(function (item) {
        if (item.Code == key) {
          item.selected = true
          name = item.Name
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'cate') {
          item.selected = true
          if (key === 0) {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      data = this.data.cateData
      data1 = this.data.navBarData

      this.setData({
        categoryID: key,
        cateData: data,
        navBarData: data1,
        hiddenCateBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 选择排序-子项
     */
    selectedSortMenu: function (e) {
      var key = e.currentTarget.dataset.key
      var name

      var data = [],
        data1 = []

      this.data.sortData.forEach(function (item) {
        if (item.ShopSort === key) {
          item.selected = true
          name = item.Name
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == 'sort') {
          item.selected = true
          if (key === 1) {
            item.selected = false
            name = item.defaultTitle
          }
          item.title = name
        }
      })

      data = this.data.sortData
      data1 = this.data.navBarData

      this.setData({
        orderField: key,
        sortData: data,
        navBarData: data1,
        hiddenSortBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 选择服务筛选项
     */
    selectedServiceMenu: function (e) {
      var name = e.currentTarget.dataset.name
      var serviceData = this.data.serviceData

      for (var i = 0; i < serviceData.length; i++) {
        serviceData[i].selected = serviceData[i].Name === name
      }

      var navBarData = this.data.navBarData
      navBarData.forEach(function (item) {
        if (item.type === 'service') {
          item.selected = name !== '全部'
          item.title = name === '全部' ? item.defaultTitle : name
        }
      })

      this.setData({
        serviceData: serviceData,
        activeServiceName: name === '全部' ? '' : name,
        navBarData: navBarData,
        hiddenServiceBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 获取楼层数据
     */
    getFloorData: function () {
      var that = this
      if (!this.data.firColData.length && !this.data.onlyFloorData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI(`${$Domain_Home_API}shop/GetBlockAndFloor`, postData, {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              var blockList = res.d.BlockList //街区数据
              var floorList = res.d.FloorList //楼层数据
              var allBFoorList = res.d.AllBFloorList //全部楼层数据

              var blockData = []
              var floorData = []
              var hasAll = true

              //全部街区选项（默认）
              var defaultBlockData = {
                ID: '',
                Name: '全部',
                Description: '',
                FloorList: [],
                selected: that.data.blockID == null,
              }

              //全部楼层选项（默认）
              var defaultFloorData = {
                ID: '',
                Name: '全部',
                Tag: null,
              }

              if (blockList != null && blockList.length > 0) {
                //有街区数据
                //处理全部楼层数据
                if (allBFoorList != null && allBFoorList.length > 0) {
                  if (hasAll) {
                    allBFoorList.unshift(defaultFloorData)
                  }
                  for (var item of allBFoorList) {
                    item.blockID = ''
                  }
                  floorData.push({ data: allBFoorList })
                }

                for (var item of blockList) {
                  blockData.push(item)
                  if (hasAll) {
                    item.FloorList.unshift({ ID: '', Name: '全部', Tag: null, blockID: item.ID })
                  }
                  for (var item2 of item.FloorList) {
                    item2.blockID = item.ID
                  }

                  floorData.push({ data: item.FloorList })
                }

                // 处理街区数据
                blockData.forEach(function (item) {
                  if (that.data.blockID != null && item.ID == that.data.blockID) {
                    item.selected = true
                  } else {
                    item.selected = false
                  }
                })

                blockData.unshift(defaultBlockData)

                //判断左侧算中了哪项，对应显示该项对应的2级楼层
                blockData.forEach(function (item, index) {
                  if (item.selected == true) {
                    floorData.forEach(function (itemF, indexF) {
                      if (index == indexF) {
                        itemF.hasShow = true
                      } else {
                        itemF.hasShow = false
                      }
                    })
                  }
                })

                that.setData({
                  firColData: blockData,
                  secColData: floorData,
                })
              } else if (floorList != null && floorList.length > 0) {
                //无街区数据,有楼层数据
                var arr = []
                for (var item of floorList) {
                  arr.push(item)
                }
                arr.unshift(defaultFloorData)
                that.setData({
                  onlyFloorData: arr,
                })
              } else {
                //无街区和楼层数据
                blockData.push(defaultBlockData)
                that.setData({
                  firColData: blockData,
                })
              }
            }

            that.setData({
              hiddenFloorBox: false,
              hiddenSortBox: true,
              hiddenCateBox: true,
              hiddenMask: false,
              scrollTop: 0,
            })
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } else {
        that.setData({
          hiddenFloorBox: false,
          hiddenSortBox: true,
          hiddenCateBox: true,
          hiddenMask: false,
          scrollTop: 0,
        })
      }
    },

    /**
     * 获取分类数据
     */
    getCateData: function (callback) {
      var that = this
      if (!this.data.cateData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI(`${$Domain_Home_API}shop/GetListMallCategory`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var defCateUrl = 'https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
            if (!common.isNullOrEmpty(res.d.Icon)) {
              defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2, 100, '_raw')
            }
            var result = res.d.List

            for (var i = 0; i < result.length; i++) {
              result[i].imgURL = common.formatImgUrl(result[i].Icon, 64, 64, 2, 100, '_raw')
            }

            var defaultObj = {
              Code: 0,
              Name: '全部',
              imgURL: defCateUrl,
            }

            result.unshift(defaultObj)

            for (var j = 0; j < result.length; j++) {
              result[j].selected = false
              if (result[j].Code == that.data.categoryID) {
                result[j].selected = true
              }
            }

            if (typeof callback === 'function') {
              that.setData({
                cateData: result,
              })
              that.getShopCountByCategory()
              callback()
            } else {
              that.setData({
                cateData: result,
              })
              that.getShopCountByCategory()
            }
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } else {
        that.setData({
          hiddenFloorBox: true,
          hiddenSortBox: true,
          hiddenCateBox: false,
          hiddenMask: false,
          scrollTop: 0,
        })
      }
    },

    /**
     * 获取排序数据
     */
    getSortData: function (openPopup) {
      var that = this

      if (!this.data.sortData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI(`${$Domain_Home_API}MallConfig/GetByMallID`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            // var result = res.d.ShopCollateList
            var result = [
              { Name: '默认排序', ShopSort: '' },
              { Name: '新店开业', ShopSort: '3' },
              { Name: '限时优惠', ShopSort: '4' },
              { Name: '名称A-Z', ShopSort: '1' },
              { Name: '名称Z-A', ShopSort: '2' },
            ]
            for (var i = 0; i < result.length; i++) {
              result[i].selected = false
              if (result[i].ShopSort == that.data.orderField) {
                result[i].selected = true
              }
            }
            let shopConfigExt = res.d.ShopConfigExt
            let hotitemObj = that.data.hotitemObj
            hotitemObj.IsBranWallEnable = shopConfigExt.IsBranWallEnable
            if (shopConfigExt.IsBranWallEnable) {
              if (shopConfigExt.BranWallPhoto) {
                hotitemObj.hotpic = common.formatImgUrl(shopConfigExt.BranWallPhoto)
              } else {
                hotitemObj.hotpic = 'https://i1.mallcoo.cn/sp_mall/64gae204-4a1f-438c-b9cf-764df583c2ed.png'
              }
              hotitemObj.hotitem = []
              for (var i in shopConfigExt.RecommendShopList) {
                let item = {}
                item.imgUrl = common.formatImgUrl(shopConfigExt.RecommendShopList[i].Photo, 160, 160, 2)
                item.name = shopConfigExt.RecommendShopList[i].Name
                item.url = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${shopConfigExt.RecommendShopList[i].ID}`
                hotitemObj.hotitem.push(item)
              }
            }

            that.setData({
              sortData: result,
              hotitemObj: hotitemObj,
              pageSize:(displayType || shopConfigExt.ShopListDisplayType) == 1 ? 10 : 28,
              shopListDisplayType: displayType || shopConfigExt.ShopListDisplayType,
              hiddenFloorBox: true,
              hiddenCateBox: true,
              hiddenSortBox: openPopup ? false : true,
              hiddenMask: openPopup ? false : true,
              scrollTop: 0,
            })
            //加载分类列表和数据
            //优先处理 cname：按分类名称匹配 Code 后选中（如美食 tab 跳转定位「餐饮」）
            if (that.data.pendingCname) {
              that.getCateData(() => {
                var cateData = that.data.cateData
                var matchedCode = 0
                for (var m = 0; m < cateData.length; m++) {
                  if (cateData[m].Name === that.data.pendingCname) {
                    matchedCode = cateData[m].Code
                    break
                  }
                }
                that.setData({ pendingCname: '' })
                if (matchedCode !== 0) {
                  // 复用 selectCategoryTab 逻辑选中匹配的分类
                  that.selectCategoryTab({ currentTarget: { dataset: { code: matchedCode } } })
                } else {
                  // 未匹配到分类，加载全部数据
                  that.getData()
                }
              })
            } else if (that.data.categoryID == 0) {
              that.getCateData()
              that.getData()
            } else {
              that.getCateData(() => {
                //加载指定分类数据
                that.filterCatekey(that.data.categoryID)
              })
            }
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } else {
        that.setData({
          hiddenFloorBox: true,
          hiddenCateBox: true,
          hiddenSortBox: false,
          hiddenMask: false,
          scrollTop: 0,
        })
      }
    },
    /**
     * 模式一选择分类
     */
    // showclassify: function() {
    //   this.setData({
    //     //selected: true,
    //     isopen: !this.data.isopen,
    //     //isopen: true,
    //   })
    // },
    // selectsort: function(e) {
    //   var name = e.currentTarget.dataset.name
    //   var cateData1 = this.data.cateData1
    //   if (e.currentTarget.dataset.index == 0) {
    //     this.setData({
    //       selectcur: false,
    //       ctitle: '分类',
    //     })
    //   } else {
    //     this.setData({
    //       selectcur: true,
    //       ctitle: name,
    //     })
    //   }
    //   cateData1.forEach(function(item, index) {
    //     if (e.currentTarget.dataset.index == index) {
    //       item.isCur = true
    //     } else {
    //       item.isCur = false
    //     }
    //   })
    //   this.setData({
    //     hiddenSortBox: true,
    //     hiddenMask: true,
    //     isopen: false,
    //     cateData1: cateData1,
    //   })
    // },

    /*模式一选择楼层*/
    // selectfloor: function(e) {
    //   var floorData = this.data.floorData
    //   floorData.forEach(function(item, index) {
    //     console.log(e.currentTarget.dataset.index)
    //     if (e.currentTarget.dataset.index == index) {
    //       item.isfloor = true
    //     } else {
    //       item.isfloor = false
    //     }
    //   })
    //   this.setData({
    //     floorData: floorData,
    //   })
    // },

    /**
     * 点击遮罩层时,重置显示状态
     */
    resetBoxStatus: function () {
      this.setData({
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenServiceBox: true,
        hiddenMask: true,
      })
    },

    /**
     * 获取商户分类数量，合并到cateData中
     */
    getShopCountByCategory: function () {
      var that = this
      var postData = {
        MallID: $mid,
      }
      common.invokeAPI(`${$Domain_Home_API1}XTD/Shop/GetShopCategoryList`, postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var list = res.d?.data || []
            // 构建Code -> Count映射
            var countMap = {}
            for (var j = 0; j < list.length; j++) {
              var code = list[j].Code || list[j].CategoryID
              var count = list[j].Count || 0
              countMap[code] = { count: count, ValueServices: list[j].ValueServices }
            }

            // 合并Count到cateData，只累计cateData中存在的子分类，确保"全部"=各子分类之和
            var cateData = that.data.cateData
            // 聚合可见分类的服务并去重，供"全部"分类使用
            var allServicesSet = {}
            var allServices = []
            var visibleTotal = 0
            for (var i = 0; i < cateData.length; i++) {
              if (cateData[i].Code != 0) {
                var matched = countMap[cateData[i].Code]
                cateData[i].Count = matched ? matched.count : 0
                cateData[i].ValueServices = matched ? matched.ValueServices : null
                visibleTotal += cateData[i].Count
                // 聚合该可见分类的服务
                var vs = cateData[i].ValueServices || []
                for (var t = 0; t < vs.length; t++) {
                  if (!allServicesSet[vs[t]]) {
                    allServicesSet[vs[t]] = true
                    allServices.push(vs[t])
                  }
                }
              }
            }
            // "全部"数量 = 各可见子分类之和
            for (var i = 0; i < cateData.length; i++) {
              if (cateData[i].Code == 0) {
                cateData[i].Count = visibleTotal
                cateData[i].ValueServices = allServices
                break
              }
            }

            // 处理ValueServices：接口返回时展示服务筛选
            // var valueServices = res.d?.ValueServices || []
            // var serviceData = []
            // if (valueServices.length > 0) {
            //   serviceData = valueServices.map(function (item) {
            //     return {
            //       Name: item,
            //       selected: false,
            //     }
            //   })
            // }

            // 根据是否有服务数据动态控制navBarData中service项的显示
            // var navBarData = that.data.navBarData
            // var hasServiceNav = navBarData.some(function (item) {
            //   return item.type === 'service'
            // })

            // if (serviceData.length > 0 && that.data.activeCategoryCode != 0) {
            //   // 有服务数据且不是"全部"分类，显示服务选项
            //   if (!hasServiceNav) {
            //     // 在排序后面插入服务选项
            //     var sortIndex = -1
            //     for (var k = 0; k < navBarData.length; k++) {
            //       if (navBarData[k].type === 'sort') {
            //         sortIndex = k
            //         break
            //       }
            //     }
            //     navBarData.splice(sortIndex + 1, 0, {
            //       type: 'service',
            //       title: '服务',
            //       defaultTitle: '服务',
            //       iconName: 'Siconv2-allpos',
            //       eventName: '',
            //       selected: false,
            //     })
            //   }
            // } else {
            //   // 无服务数据或分类为"全部"，移除服务选项
            //   navBarData = navBarData.filter(function (item) {
            //     return item.type !== 'service'
            //   })
            // }

            that.setData({
              cateData: cateData,
              activeServiceName: '',
            })

            // 服务数据就绪后，为当前选中分类同步服务下拉与筛选按钮
            that.syncServiceByCategory(that.data.activeCategoryCode)
          }
        },
        errorCallback: function (res) {
          console.log('GetShopCountByCategory error:', JSON.stringify(res))
        },
      })
    },

    /**
     * 选择第一行分类Tab
     */
    selectCategoryTab: function (e) {
      var code = e.currentTarget.dataset.code
      var cateData = this.data.cateData

      for (var i = 0; i < cateData.length; i++) {
        if (cateData[i].Code === code) {
          cateData[i].selected = true
        } else {
          cateData[i].selected = false
        }
      }

      this.setData({
        cateData: cateData,
        categoryID: code,
        activeCategoryCode: code,
        subCategoryList: [],
        activeSubCategoryCode: '',
        hiddenServiceBox: true,
        hiddenMask: true,
        hiddenSortBox: true,
        hiddenFloorBox: true,
      })

      // 通过 shop/GetListMallSubCategory 接口拉取子分类（除"全部"外）
      if (code === 0) {
        this.fetchSubCategoryList('', '')
      } else {
        var currentCate = null
        for (var m = 0; m < cateData.length; m++) {
          if (cateData[m].Code === code) {
            currentCate = cateData[m]
            break
          }
        }
        this.fetchSubCategoryList(code, currentCate ? currentCate.Name : '')
      }

      // 同步服务下拉与筛选按钮（"全部"也会展示聚合去重后的服务）
      this.syncServiceByCategory(code, currentCate ? currentCate.Name : '')

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 根据分类 code 同步 serviceData 与 navBarData 中的服务项
     * "全部"(Code:0) 展示聚合去重后的所有分类服务
     */
    syncServiceByCategory: function (code, cateName) {
      var cateData = this.data.cateData
      // 根据分类名称区分餐饮/非餐饮服务筛选值（对比 Figma UI）
      if (!cateName) {
        for (var c = 0; c < cateData.length; c++) {
          if (cateData[c].Code == code) {
            cateName = cateData[c].Name || ''
            break
          }
        }
      }
      cateName = cateName || ''
      var isFood = /餐|美食|食/i.test(cateName)
      console.log('[syncServiceByCategory] code=', code, 'cateName=', cateName, 'isFood=', isFood)
      var foodServices = ['宴请聚餐', '好友欢聚', '健康饮食', '亲子友好', '景观餐厅', '米其林/黑钻', '游客必打卡']
      var nonFoodServices = ['新天地限定', '旅游必打卡', '亲子友好', '解压疗愈', '夜猫出动']
      var fixedServices = isFood ? foodServices : nonFoodServices

      // 跨组切换（餐饮<->非餐饮）时清空已选服务；同组切换保留
      var prevIsFood = this.data.activeServiceIsFood
      var crossGroup = prevIsFood !== null && prevIsFood !== isFood
      var keepSelection = !crossGroup && this.data.activeServiceName
      var activeServiceName = keepSelection ? this.data.activeServiceName : ''

      var serviceData = [{ Name: '全部', selected: !keepSelection }]
      for (var s = 0; s < fixedServices.length; s++) {
        serviceData.push({ Name: fixedServices[s], selected: keepSelection === fixedServices[s] })
      }

      // 始终在排序和商场之间显示服务筛选按钮（"全部"分类用非餐饮值）
      var navBarData = this.data.navBarData
      var hasServiceNav = navBarData.some(function (item) {
        return item.type === 'service'
      })
      if (!hasServiceNav) {
        var sortIndex = -1
        for (var j = 0; j < navBarData.length; j++) {
          if (navBarData[j].type === 'sort') {
            sortIndex = j
            break
          }
        }
        navBarData.splice(sortIndex + 1, 0, {
          type: 'service',
          title: '服务',
          defaultTitle: '服务',
          selected: false,
        })
      }

      // 跨组切换时恢复服务按钮为默认状态
      if (crossGroup) {
        navBarData.forEach(function (item) {
          if (item.type === 'service') {
            item.title = item.defaultTitle
            item.selected = false
          }
        })
      }

      this.setData({
        serviceData: serviceData,
        navBarData: navBarData,
        activeServiceName: activeServiceName,
        activeServiceIsFood: isFood,
      })
    },

    /**
     * 通过 shop/GetListMallSubCategory 拉取子分类列表
     * @param {number|string} code 一级分类 Code（全部时传 ''）
     * @param {string} name 一级分类 Name（用于拼接"全部{name}"）
     */
    fetchSubCategoryList: function (code, name) {
      var that = this
      var postData = {
        MallID: $mid,
        Code: code,
      }
      common.invokeAPI(`${$Domain_Home_API}shop/GetListMallSubCategory`, postData, {
        successCallback: function (res) {
          if (res === null || res.d === null) {
            that.setData({
              subCategoryList: [],
              activeSubCategoryCode: '',
            })
            return
          }
          var list = res.d || []
          var subCategoryList = []
          if (list.length > 0) {
            var allName = name ? `全部${name}` : '全部'
            subCategoryList = [{ Code: '', Name: allName, selected: true }]
            for (var i = 0; i < list.length; i++) {
              subCategoryList.push({
                Code: list[i].Code || list[i].SubCategoryID,
                Name: list[i].Name || list[i].SubCategoryName,
                selected: false,
              })
            }
          }
          that.setData({
            subCategoryList: subCategoryList,
            activeSubCategoryCode: '',
          })
        },
        errorCallback: function (res) {
          console.log('GetListMallSubCategory error:', JSON.stringify(res))
          that.setData({
            subCategoryList: [],
            activeSubCategoryCode: '',
          })
        },
      })
    },

    /**
     * 选择子分类标签
     */
    selectSubCategory: function (e) {
      var code = e.currentTarget.dataset.code
      var subCategoryList = this.data.subCategoryList

      for (var i = 0; i < subCategoryList.length; i++) {
        if (subCategoryList[i].Code == code) {
          subCategoryList[i].selected = true
        } else {
          subCategoryList[i].selected = false
        }
      }

      this.setData({
        subCategoryList: subCategoryList,
        activeSubCategoryCode: code,
      })

      this.resetDataStatus()
      this.getData()
    },
  })
)
