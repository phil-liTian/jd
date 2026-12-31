// views/shop/list/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const app = getApp()

var $mid = 0 //10008;
var $Domain_Home_API = ''
var $Domain_Home_WebSite = '' //'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = '' //'https://m-t.mallcoo.cn/a/map/';

function formatShopLocation (item) {
  var blockName = String(item.BlockName || '').trim()
  var floorName = String(item.FloorNameExt || item.FloorName || '').trim()
  var defaultDoorNo = String(item.DoorNoExt || item.DoorNo || '').trim()
  var addressText = String(item.AddressExt || item.DoorNoExt || item.DoorNo || '').trim()
  if (!addressText) return [blockName, floorName].filter(Boolean).join('-')

  var locations = []
  addressText.split(/[,，]/).forEach(function (address, addressIndex) {
    var parts = address.trim().replace(/[\/／]/g, '-').replace(/\s+/g, '-').split('-').filter(Boolean)
    if (!parts.length) return

    if (addressIndex === 0 && parts.length >= 3) {
      locations.push({
        block: parts[0],
        floor: parts[1],
        door: parts[2]
      })
      for (var partIndex = 3; partIndex + 1 < parts.length; partIndex += 2) {
        locations.push({
          block: parts[0],
          floor: parts[partIndex],
          door: parts[partIndex + 1]
        })
      }
      return
    }

    var previousLocation = locations[locations.length - 1] || {}
    if (addressIndex === 0 && parts.length === 2 && blockName && parts[0] === blockName) {
      locations.push({
        block: blockName,
        floor: parts[1],
        door: defaultDoorNo
      })
      return
    }
    locations.push({
      block: previousLocation.block || blockName,
      floor: parts.length > 1 ? parts[0] : (previousLocation.floor || floorName),
      door: parts.length > 1 ? parts[1] : parts[0]
    })
  })

  return locations.map(function (location, index) {
    var previousLocation = locations[index - 1]
    if (index === 0 || !previousLocation || location.block !== previousLocation.block) {
      return [location.block, location.floor, location.door].filter(Boolean).join('-')
    }
    if (location.floor !== previousLocation.floor) {
      return [location.floor, location.door].filter(Boolean).join('-')
    }
    return location.door
  }).filter(Boolean).join(', ')
}

//顶部切换数据
const defaultNavData = [
  {
    type: 'floor',
    title: '楼层',
    defaultTitle: '楼层',
    iconName: 'Siconv2-floor',
    eventName: 'getFloorData',
    selected: false,
  },
  {
    type: 'cate',
    title: '分类',
    defaultTitle: '分类',
    iconName: 'Siconv2-allpos',
    eventName: 'getCateData',
    selected: false,
  },
  {
    type: 'sort',
    title: '默认排序',
    defaultTitle: '默认排序',
    iconName: 'Siconv2-sort',
    eventName: 'getSortData',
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
  hiddenFilterMenu: true, //是否隐藏聚合筛选入口
  hasMapShow: false,
  mapbarStyle: '',
  mapUrl: '',
  focus: false, //搜索框是否获取焦点
  key: '', // 默认搜索值
  blockID: null, // 初始街区
  floorID: null, // 初始楼层
  categoryID: 0, // 初始业态
  orderField: 1, // 初始排序
  searchHistoryData: [], //历史记录数据
  searchListData: [], //搜索结果数据
  onlyFloorData: [], //无街区数据
  firColData: [], // 楼层左侧数据
  secColData: [], // 楼层右侧数据
  filterFloorData: [], // 聚合筛选中不随区域切换的全部楼层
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
  NavtopHeight: 0,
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
    onLoad: function(options) {
      //重置数据
      var that = this
      //MallID
      //$mid = this.mallId
      $mid = getApp().globalData.mallId
      //WebSite
      $Domain_Home_WebSite = getApp().globalData.domain + 'a/home/' //home_website;
      $Domain_Map_WebSite = getApp().globalData.domain + 'a/map/' //map_website;
      $Domain_Home_API = api.ApiRootUrl_Home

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
            .select('#topheadId')
            .boundingClientRect(res => {
              this.setData({
                NavtopHeight: res.height,
              })
            })
            .exec()
        }, 800)
      })
    },

    //关闭窗口,重置数据
    onHide: function() {
      // setTimeout(() => {
      //   this.setData({
      //     ...JSON.parse(JSON.stringify(dataAttrObj))
      //   });
      // }, 150)
    },

    onShow: function() {},

    /**
     * 加载更多
     */
    loadMore: function() {
      if (this.data.loading) {
        this.getData()
      }
    },

    //获取商场推荐位
    getRecommend: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 1,
        RefID: '',
        SubModuleID: 12,
        photoWidth: 750,
        photoHeight: 200,
        AppId: getApp().globalData.appId
      }
      common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData, {
        successCallback: function(res) {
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
    getData: function() {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      var that = this

      var postData = {
        MallID: $mid,
        BlockID: this.data.blockID,
        FloorID: this.data.floorID,
        CategoryID: this.data.categoryID,
        Key: this.data.key,
        OrderField: this.data.orderField,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      }

      this.setData({
        loading: false,
      })

      common.invokeAPI($Domain_Home_API + 'shop/GetList', postData, {
        successCallback: function(res) {
          var hasMap = res.d.HasMap

          if (hasMap) {
            that.setData({
              hasMapShow: true,
              mapbarStyle: 'margin-right: 120rpx',
            })
          } else {
            that.setData({
              mapbarStyle: 'margin-right: 32rpx',
            })
          }

          var result = res.d.ShopList //商户数据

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
                result[i].mapURL = $Domain_Map_WebSite + $mid + '/shop/p0#p=p1&mode=shop&fid=' + floorID + '&searchType=3&searchVal=' + result[i].ID
              }
              if (result[i].ShopMode == 2) {
                result[i].iconAddress = ''
              }
              result[i].dataHref = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].ID
              if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                result[i].pInfo = result[i].PromotionInfo.split('<br />')
              }
              if (result[i].Logo) {
                result[i].logoURL = common.formatImgUrl(result[i].Logo, 160, 160)
              } else {
                result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              }
              if (result[i].ResvDes && result[i].ResvDes.length > 0) {
                result[i].ResvDesInfo = result[i].ResvDes.split('<br />')
              }
              var tags = Array.isArray(result[i].Tags) ? result[i].Tags : []
              var firstTag = tags.length > 0 ? tags[0] : ''
              var firstTagName = typeof firstTag === 'string' ? firstTag : (firstTag && firstTag.Name) || ''
              var displayTag = result[i].Corner || firstTagName
              if (!displayTag && result[i].HasPromotion) displayTag = '优惠'
              if (!displayTag && result[i].HasGroupon) displayTag = '团购'
              if (!displayTag && result[i].HasActivity) displayTag = '活动'
              if (!displayTag && result[i].HasResv) displayTag = '买单'
              result[i].locationText = formatShopLocation(result[i])
              result[i].displayTag = displayTag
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
        errorCallback: function(res) {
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
        },
      })
    },

    /**
     * 显示搜索内容
     */
    showHispanel: function() {
      this.setData({
        hiddenShopWrap: true,
        hiddenHispanel: false,
        hiddenFilterMenu: true,
        focus: true,
      })
      this.searchHistoryList()
    },

    toggleFilterMenu: function() {
      var willShow = this.data.hiddenFilterMenu

      this.setData({
        hiddenFilterMenu: !willShow,
      })

      if (willShow) {
        this.getCateData(function() {})
        this.getFloorData(function() {})
      }
    },

    confirmShopFilters: function() {
      this.setData({
        hiddenFilterMenu: true,
      })
    },

    resetShopFilters: function() {
      var navBarData = JSON.parse(JSON.stringify(defaultNavData))
      var cateData = this.data.cateData
      var firColData = this.data.firColData
      var secColData = this.data.secColData
      var onlyFloorData = this.data.onlyFloorData
      var filterFloorData = this.data.filterFloorData
      var sortData = this.data.sortData

      cateData.forEach(function(item) {
        item.selected = item.Code == 0
      })
      firColData.forEach(function(item, index) {
        item.selected = index == 0
      })
      secColData.forEach(function(group, index) {
        group.hasShow = index == 0
        group.data.forEach(function(item) {
          item.selected = item.ID === ''
        })
      })
      onlyFloorData.forEach(function(item) {
        item.selected = item.ID === ''
      })
      filterFloorData.forEach(function(item) {
        item.selected = item.ID === ''
      })
      sortData.forEach(function(item) {
        item.selected = item.ShopSort == 1
      })

      this.setData({
        blockID: null,
        floorID: null,
        categoryID: 0,
        orderField: 1,
        navBarData: navBarData,
        cateData: cateData,
        firColData: firColData,
        secColData: secColData,
        onlyFloorData: onlyFloorData,
        filterFloorData: filterFloorData,
        sortData: sortData,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 显示主体内容
     */
    showShopWrap: function() {
      this.setData({
        hiddenShopWrap: false,
        hiddenHispanel: true,
        hiddenFilterMenu: true,
      })
    },

    /**
     * 查询搜索记录
     */
    searchHistoryList: function() {
      var that = this
      try {
        const value = wx.getStorageSync('shopSearch' + $mid)
        if (value) {
          that.setData({
            searchHistoryData: JSON.parse('[' + value + ']'),
          })
        } else {
          that.setData({
            searchHistoryData: [],
          })
        }
      } catch {
        // 忽略此处异常，继续后续流程
      }
    },

    /**
     * 删除搜索记录
     */
    removeLocalShop: function() {
      var that = this
      wx.showModal({
        title: '提示',
        content: '确认要删除全部搜索记录么？',
        success(res) {
          if (res.confirm) {
            wx.removeStorage({
              key: 'shopSearch' + $mid,
              success: function(res) {
                that.searchHistoryList()
              },
            })
          }
        },
      })
    },
    inputSearch: function(e) {
      this.setData({
        key: e.detail.value,
      })
      this.suggestJS()
    },

    /**
     * 查询搜索结果
     */
    suggestJS: function(str) {
      var that = this

      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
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

      common.invokeAPI($Domain_Home_API + 'shop/GetListSearch', postData, {
        successCallback: function(res) {
          that.setData({
            hiddenShopWrap: true, //是否隐藏内容主体
            hiddenHispanel: false, //是否隐藏搜索
          })

          if (res != null && res.d != null && res.d.length > 0) {
            var result = res.d
            for (var i = 0; i < result.length; i++) {
              result[i].Address =
                (!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') +
                (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '') +
                ' ' +
                (!common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : '')
              result[i].dataURL = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].ID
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
        errorCallback: function(res) {
        },
      })
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function(e) {
      try {
        let listOld = []
        const value = wx.getStorageSync('shopSearch' + $mid)
        if (value) {
          listOld = JSON.parse('[' + value + ']')
        }

        const { id, name, subcategory, address } = e.currentTarget.dataset
        const isHas = listOld.find(item => item.id == id)
        let url = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + id
        let itemStr = `{"id":"${id}","name":"${name}","subCategory":"${subcategory}","address":"${address}","url": "${url}"}`

        if (!isHas) {
          if (listOld.length > 9) {
            listOld.pop()
          }
          listOld.unshift(JSON.parse(itemStr))
          var str = JSON.stringify(listOld)
          var targetStr = str.substr(1).substr(0, str.length - 2)
          wx.setStorage({
            key: 'shopSearch' + $mid,
            data: targetStr,
          })
        }
      } catch {
        // 忽略此处异常，继续后续流程
      }
    },

    //搜索按钮查询含关键字的所有商户
    searstap() {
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
    resetDataStatus: function() {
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
     * 切换顶部选项卡
     */
    selectedNavMenu: function(e) {
      var data = []
      var type = e.currentTarget.dataset.type

      this.data.navBarData.forEach(function(item, index) {
        if (item.type == type) {
          item.selected = true
        } else if (item.title == item.defaultTitle) {
          item.selected = false
        }
      })
      data = this.data.navBarData
      this.setData({
        navBarData: data,
        hiddenFilterMenu: true,
      })
    },

    /**
     * 有街区时，切换左侧街区事件
     */
    selectedBlockMenu: function(e) {
      var that = this
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var data = [],
        data1 = []

      this.data.firColData.forEach(function(item, index) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
          //显示对应的2级菜单
          that.data.secColData.forEach(function(itemF, indexF) {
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
     * 聚合筛选中选择区域，楼层始终使用全部区域的楼层数据
     */
    selectedFilterBlockMenu: function (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var firColData = this.data.firColData

      firColData.forEach(function (item) {
        item.selected = item.ID === key && item.Name === name
      })

      this.setData({
        blockID: key,
        firColData: firColData,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 聚合筛选中选择楼层，保留已选区域
     */
    selectedFilterFloorMenu: function (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var filterFloorData = this.data.filterFloorData

      filterFloorData.forEach(function (item) {
        item.selected = item.ID === key && item.Name === name
      })

      this.setData({
        floorID: key,
        filterFloorData: filterFloorData,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 有街区时,选择右侧楼层事件
     */
    selectedFloorMenu: function(e) {
      var that = this
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var blockid = e.currentTarget.dataset.blockid

      var data = [],
        data1 = []

      this.data.secColData.forEach(function(item) {
        item.data.forEach(function(item2) {
          if (item2.ID === key && item2.Name === name && item2.blockID === blockid) {
            item2.selected = true
          } else {
            item2.selected = false
          }
        })
      })

      this.data.navBarData.forEach(function(item, index) {
        if (item.type == 'floor') {
          item.selected = true
          if (key === '') {
            var fitem = that.data.firColData.filter(function(d) {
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
    selectedOnlyFloorMenu: function(e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name

      var data = [],
        data1 = []

      this.data.onlyFloorData.forEach(function(item) {
        if (item.ID === key && item.Name === name) {
          item.selected = true
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function(item, index) {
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
    selectedCateMenu: function(e) {
      var key = e.currentTarget.dataset.key
      this.filterCatekey(key)
    },
    filterCatekey: function(key) {
      var data = [],
        data1 = []
      var name

      this.data.cateData.forEach(function(item) {
        if (item.Code == key) {
          item.selected = true
          name = item.Name
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function(item, index) {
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
    selectedSortMenu: function(e) {
      var key = e.currentTarget.dataset.key
      var name

      var data = [],
        data1 = []

      this.data.sortData.forEach(function(item) {
        if (item.ShopSort === key) {
          item.selected = true
          name = item.Name
        } else {
          item.selected = false
        }
      })

      this.data.navBarData.forEach(function(item, index) {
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
     * 获取楼层数据
     */
    getFloorData: function(callback) {
      var that = this
      if (!this.data.firColData.length && !this.data.onlyFloorData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI($Domain_Home_API + 'shop/GetBlockAndFloor', postData, {
          successCallback: function(res) {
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
                var filterFloorData = []
                //处理全部楼层数据
                if (allBFoorList != null && allBFoorList.length > 0) {
                  if (hasAll) {
                    allBFoorList.unshift(defaultFloorData)
                  }
                  for (var item of allBFoorList) {
                    item.blockID = ''
                  }
                  var selectedFloorID = that.data.floorID == null ? '' : String(that.data.floorID)
                  var hasSelectedFloor = false
                  filterFloorData = allBFoorList.map(function (item, index) {
                    var selected = !hasSelectedFloor && (
                      selectedFloorID === ''
                        ? index === 0
                        : String(item.ID) === selectedFloorID
                    )
                    if (selected) hasSelectedFloor = true
                    return Object.assign({}, item, { selected: selected })
                  })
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

                floorData.forEach(function(group) {
                  group.data.forEach(function(item) {
                    item.selected = item.ID == (that.data.floorID || '') && item.blockID == (that.data.blockID || '')
                  })
                })

                // 处理街区数据
                blockData.forEach(function(item) {
                  if (that.data.blockID != null && item.ID == that.data.blockID) {
                    item.selected = true
                  } else {
                    item.selected = false
                  }
                })

                blockData.unshift(defaultBlockData)

                //判断左侧算中了哪项，对应显示该项对应的2级楼层
                blockData.forEach(function(item, index) {
                  if (item.selected == true) {
                    floorData.forEach(function(itemF, indexF) {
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
                  filterFloorData: filterFloorData,
                })
              } else if (floorList != null && floorList.length > 0) {
                //无街区数据,有楼层数据
                var arr = []
                for (var item of floorList) {
                  item.selected = item.ID == that.data.floorID
                  arr.push(item)
                }
                defaultFloorData.selected = that.data.floorID == null || that.data.floorID === ''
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

            if (typeof callback == 'function') {
              callback()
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
          errorCallback: function(res) {
          },
        })
      } else {
        if (typeof callback == 'function') {
          callback()
        } else {
          that.setData({
            hiddenFloorBox: false,
            hiddenSortBox: true,
            hiddenCateBox: true,
            hiddenMask: false,
            scrollTop: 0,
          })
        }
      }
    },

    /**
     * 获取分类数据
     */
    getCateData: function(callback) {
      var that = this
      if (!this.data.cateData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI($Domain_Home_API + 'shop/GetListMallCategory', postData, {
          successCallback: function(res) {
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

            if (typeof callback == 'function') {
              that.setData({
                cateData: result,
              })
              callback()
            } else {
              that.setData({
                cateData: result,
                hiddenFloorBox: true,
                hiddenSortBox: true,
                hiddenCateBox: false,
                hiddenMask: false,
                scrollTop: 0,
              })
            }
          },
          errorCallback: function(res) {
          },
        })
      } else if (typeof callback == 'function') {
        callback()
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
    getSortData: function() {
      var that = this

      if (!this.data.sortData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI($Domain_Home_API + 'MallConfig/GetByMallID', postData, {
          successCallback: function(res) {
            if (res == null || res.d == null) return
            var result = res.d.ShopCollateList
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
                item.url = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + shopConfigExt.RecommendShopList[i].ID
                hotitemObj.hotitem.push(item)
              }
            }

            that.setData({
              sortData: result,
              hotitemObj: hotitemObj,
              pageSize: shopConfigExt.ShopListDisplayType == 1 ? 10 : 28,
              shopListDisplayType: shopConfigExt.ShopListDisplayType,
              hiddenFloorBox: true,
              hiddenCateBox: true,
              //hiddenSortBox: false,
              //hiddenMask: false,
              scrollTop: 0,
            })
            //加载数据
            if (that.data.categoryID == 0) {
              that.getData()
            } else {
              that.getCateData(() => {
                //加载指定分类数据
                that.filterCatekey(that.data.categoryID)
              })
            }
          },
          errorCallback: function(res) {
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
    resetBoxStatus: function() {
      this.setData({
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        hiddenFilterMenu: true,
      })
    },
  })
)
