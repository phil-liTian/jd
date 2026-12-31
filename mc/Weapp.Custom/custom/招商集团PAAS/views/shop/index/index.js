// views/shop/list/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const { encryptJson } = require('../../../utils/util/util.js')
const { getCustomConfig } = require('../../../extra/apis/common')
const app = getApp()

const removeImgSize = (url) => {
  if (!url || typeof url !== 'string') return url
  return url.replace(/(\|\d+)+$/, '')
}

var $mid = 0
var $Domain_Home_API = ''
var $Domain_Home_WebSite = ''
var $Domain_Map_WebSite = ''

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
  hasMapShow: false,
  mapbarStyle: '',
  mapUrl: '',
  focus: false, //搜索框是否获取焦点
  key: '', // 默认搜索值
  blockID: null, // 初始街区
  floorID: null, // 初始楼层
  categoryID: 0, // 初始业态
  orderField: 1, // 初始排序
  // 楼层筛选行（全部/街区/楼层）
  filterBlockOpen: false, // 街区下拉是否展开
  filterFloorOpen: false, // 楼层下拉是否展开
  filterBlockData: [], // 街区下拉列表
  filterFloorData: [], // 楼层下拉列表（随街区联动）
  filterAllFloorData: [], // 全部楼层数据（缓存 AllBFloorList，含全部选项）
  blockFilterName: '街区', // 街区当前展示文案
  floorFilterName: '楼层', // 楼层当前展示文案
  blockFilterSelected: false, // 街区是否已选具体值
  floorFilterSelected: false, // 楼层是否已选具体值
  hiddenFilterBox: true, //是否隐藏筛选类型弹窗
  filterTypeSelected: false, // 筛选类型是否已选具体值（团购/换礼/优惠）
  filterTypeData: [
    { key: 'all', name: '全部', selected: true },
    { key: 'groupon', name: '商户团购', selected: false },
    { key: 'gift', name: '荟豆换礼', selected: false },
    { key: 'promotion', name: '商户优惠', selected: false },
  ],
  searchHistoryData: [], //历史记录数据
  searchListData: [], //搜索结果数据
  onlyFloorData: [], //无街区数据
  firColData: [], // 楼层左侧数据
  secColData: [], // 楼层右侧数据
  cateData: [], // 分类数据
  cateLoaded: false, // 分类数据是否加载完成（避免初始空数组闪现"暂无数据"）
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
  btnList: [{
    icon: 'https://i1.mallcoo.cn/sp_mall/8b94x96a-b224-43c6-8cdb-229b11b4df67.png',
    name: '首页',
    url: `${getApp().globalData.domain}a/home/${getApp().globalData.mallId}`,
  },
  {
    icon: 'https://i1.mallcoo.cn/sp_mall/81bd173d-a1e0-4670-8f75-7fadfbc32396.png',
    name: '品牌',
    url: '',
  },
  {
    icon: 'https://i1.mallcoo.cn/sp_mall/8c95xd16-a93b-4184-a3e0-2b73e9dd1e73.png',
    name: '',
    url: `${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/Right/Privilege`,
  },
  {
    icon: 'https://i1.mallcoo.cn/sp_mall/8796x1aa-9cd5-4a69-a8c4-8a0be34899cd.png',
    name: '服务',
    url: `${getApp().globalData.domain}a/service/${getApp().globalData.mallId}/service/index`,
  },
  {
    icon: 'https://i1.mallcoo.cn/sp_mall/889axced-d62d-4138-bfd5-dc380354ab90.png',
    name: '我的',
    url:`${getApp().globalData.domain}a/user/${getApp().globalData.mallId}/center`,
  }],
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

      //初始数据为空
      this.setData({
        mapUrl: $Domain_Map_WebSite + $mid,
      })
      that.getOneCateData()
      that.getOnceFloorData()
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
      this.getHomeData()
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
      // 筛选类型：HasGroupon / HasGift / HasPromotion（多选 OR，默认 false 不传）
      var filterTypeMap = {
        groupon: 'HasGroupon',
        gift: 'HasGift',
        promotion: 'HasPromotion',
      }
      this.data.filterTypeData.forEach(function (item) {
        if (item.key !== 'all' && item.selected) {
          postData[filterTypeMap[item.key]] = true
        }
      })

      this.setData({
        loading: false,
      })

      common.invokeAPI(`${$Domain_Home_API}shop/GetList`, postData, {
        successCallback: function (res) {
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
                result[i].mapURL = `${$Domain_Map_WebSite + $mid}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${result[i].ID}`
              }
              if (result[i].ShopMode == 2) {
                result[i].iconAddress = ''
              }
              result[i].dataHref = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${result[i].ID}`
              if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                result[i].pInfo = result[i].PromotionInfo.split('<br />')
              }
              if (result[i].Logo) {
                result[i].logoURL = common.formatImgUrl(result[i].Logo, 160, 160)
              } else {
                result[i].logoURL = 'https://i1-bms.cmsk1979.com/sp_mall/77u6lae2-598b-474c-87f5-e85cc08cbe2f.png'
              }
              if (result[i].ResvDes && result[i].ResvDes.length > 0) {
                result[i].ResvDesInfo = result[i].ResvDes.split('<br />')
              }
              result[i].PromotionInfoArr = result[i]?.PromotionInfo?.split('；').filter(s => s && s.trim()) || []
              // 团购/优惠标记直接取自 shop/GetList 返回字段，不再单独调 Shop/GetPG_ByShop
              result[i].gModel = result[i].GModelList && result[i].GModelList.length > 0 ? 1 : 0
              result[i].pModel = result[i].PModelList && result[i].PModelList.length > 0 ? 1 : 0
              result[i].aModel = result[i].AModelList && result[i].AModelList.length > 0 ? 1 : 0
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
            // 最后一页为空：若已有数据则展示「以上为全部」，避免误展示暂无数据图
            if (that.data.shopList.length > 0) {
              that.setData({
                hasLoadingText: true,
                loadText: '以上为全部',
                hasNoDataText: false,
                loading: false,
              })
            } else {
              that.setData({
                hasLoadingText: false,
                hasNoDataText: true,
                loading: false,
              })
            }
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
            image: 'https://i1-bms.cmsk1979.com/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    // 获取每个商户的优惠 团购（已废弃：字段改由 shop/GetList 直接返回）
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
          }else{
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
      setTimeout(()=>{
        this.setData({
          hiddenShopWrap: false,
          hiddenHispanel: true,
        })
        this.resetDataStatus()
        this.getData()
      },500)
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
     * 切换顶部选项卡
     */
    selectedNavMenu: function (e) {
      var data = []
      var type = e.currentTarget.dataset.type

      this.data.navBarData.forEach(function (item, index) {
        if (item.type == type) {
          item.selected = true
        } else if (item.title == item.defaultTitle) {
          item.selected = false
        }
      })
      data = this.data.navBarData
      this.setData({
        navBarData: data,
      })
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
          if (item2.ID === key && item2.Name === name ) {
            item2.selected = true
          } else {
            item2.selected = false
          }
        })
      })

      this.data.navBarData.forEach(function (item, index) {
        if (item.type === 'floor') {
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
        if (item.type === 'floor') {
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
     * 楼层筛选行：点击「全部」
     * 清空街区与楼层选择，展示全部商户
     */
    onFilterAllTap: function () {
      // 清空街区高亮
      var fbBlockData = this.data.filterBlockData.map(function (item) {
        return Object.assign({}, item, { selected: item.ID === '' })
      })
      // 清空楼层高亮（基于当前 filterFloorData）
      var fbFloorData = this.data.filterFloorData.map(function (item) {
        return Object.assign({}, item, { selected: item.ID === '' })
      })

      this.setData({
        blockID: null,
        floorID: null,
        blockFilterName: '街区',
        floorFilterName: '楼层',
        blockFilterSelected: false,
        floorFilterSelected: false,
        filterBlockData: fbBlockData,
        filterFloorData: fbFloorData,
        filterBlockOpen: false,
        filterFloorOpen: false,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 楼层筛选行：点击「街区」切换下拉
     */
    onFilterBlockTap: function () {
      if (!this.data.filterBlockData.length) return
      var open = !this.data.filterBlockOpen
      // 展开/收起时先关闭业态、排序等旧弹窗，避免遮罩冲突
      this.setData({
        filterBlockOpen: open,
        filterFloorOpen: false,
        hiddenFilterBox: true,
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: !open,
      })
    },

    /**
     * 楼层筛选行：点击「楼层」切换下拉
     * 已选街区 → 展示该街区楼层；未选街区 → 展示全部楼层
     */
    onFilterFloorTap: function () {
      // 没有可选楼层时禁止展开
      if (!this.data.filterAllFloorData.length && !this.data.blockID) return
      var open = !this.data.filterFloorOpen
      if (open) {
        // 即将展开：确保 filterFloorData 与当前街区联动
        this._refreshFilterFloorData()
      }
      this.setData({
        filterFloorOpen: open,
        filterBlockOpen: false,
        hiddenFilterBox: true,
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: !open,
      })
    },

    /**
     * 选择某个街区
     */
    selectFilterBlock: function (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var fbBlockData = this.data.filterBlockData.map(function (item) {
        return Object.assign({}, item, { selected: item.ID === key })
      })

      // 选了具体街区 → 楼层重置为"全部"，展示该街区楼层
      // 选了"全部街区" → 楼层重置为"全部"，展示全部楼层
      var blockID = key === '' ? null : key
      var blockName = key === '' ? '街区' : name
      var blockSelected = key !== ''

      this.setData({
        blockID: blockID,
        floorID: null,
        blockFilterName: blockName,
        floorFilterName: '楼层',
        blockFilterSelected: blockSelected,
        floorFilterSelected: false,
        filterBlockData: fbBlockData,
        filterBlockOpen: false,
        filterFloorOpen: false,
        hiddenMask: true,
      })

      // 选了"全部街区" → 楼层下拉回到全部楼层；选了具体街区 → 该街区楼层
      if (blockID === null) {
        // 未选街区：楼层下拉 = 全部楼层
        var fbAll = this.data.filterAllFloorData.map(function (item) {
          return Object.assign({}, item, { selected: item.ID === '' })
        })
        this.setData({ filterFloorData: fbAll })
      } else {
        this._refreshFilterFloorData()
      }

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 选择某个楼层
     */
    selectFilterFloor: function (e) {
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var fbFloorData = this.data.filterFloorData.map(function (item) {
        return Object.assign({}, item, { selected: item.ID === key })
      })

      var floorID = key === '' ? null : key
      var floorName = key === '' ? '楼层' : name
      var floorSelected = key !== ''

      this.setData({
        floorID: floorID,
        floorFilterName: floorName,
        floorFilterSelected: floorSelected,
        filterFloorData: fbFloorData,
        filterFloorOpen: false,
        filterBlockOpen: false,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 关闭筛选下拉（点击遮罩）
     */
    closeFilterBox: function () {
      this.setData({
        filterBlockOpen: false,
        filterFloorOpen: false,
        hiddenFilterBox: true,
        hiddenMask: true,
      })
    },

    /**
     * 筛选类型：点击「筛选」切换弹窗
     */
    onFilterTypeTap: function () {
      var open = this.data.hiddenFilterBox
      this.setData({
        hiddenFilterBox: !open,
        filterBlockOpen: false,
        filterFloorOpen: false,
        hiddenFloorBox: true,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: !open,
      })
    },

    /**
     * 筛选类型：选择某个类型（多选 OR）
     * 点「全部」清空其它；点具体项时取消「全部」；全部取消后回到「全部」
     */
    selectFilterType: function (e) {
      var key = e.currentTarget.dataset.key
      var list = this.data.filterTypeData.map(function (item) {
        return Object.assign({}, item)
      })

      if (key === 'all') {
        list.forEach(function (item) {
          item.selected = item.key === 'all'
        })
      } else {
        var target = list.find(function (item) { return item.key === key })
        if (target) target.selected = !target.selected
        // 取消「全部」
        var allItem = list.find(function (item) { return item.key === 'all' })
        if (allItem) allItem.selected = false
        // 若具体项全部取消，回到「全部」
        var anySelected = list.some(function (item) { return item.key !== 'all' && item.selected })
        if (!anySelected && allItem) allItem.selected = true
      }

      var hasSelected = list.some(function (item) { return item.key !== 'all' && item.selected })

      this.setData({
        filterTypeData: list,
        filterTypeSelected: hasSelected,
        hiddenFilterBox: true,
        hiddenMask: true,
      })

      this.resetDataStatus()
      this.getData()
    },

    /**
     * 根据当前 blockID 联动更新 filterFloorData
     * 已选街区 → 该街区的 FloorList（带"全部楼层"）
     * 未选街区 → 全部楼层 filterAllFloorData
     */
    _refreshFilterFloorData: function () {
      if (this.data.blockID !== null) {
        // 从 firColData 中取街区（firColData[0] 是"全部街区"，其后为具体街区）
        var blockItem = null
        for (var i = 0; i < this.data.firColData.length; i++) {
          if (this.data.firColData[i].ID === this.data.blockID) {
            blockItem = this.data.firColData[i]
            break
          }
        }
        var floors = []
        if (blockItem && blockItem.FloorList && blockItem.FloorList.length) {
          // 加"全部楼层"头
          floors.push({ ID: '', Name: '全部', Tag: null, selected: this.data.floorID === null })
          const curFloorID = this.data.floorID
          blockItem.FloorList.forEach((f) => {
            if (f.Name === '全部' && f.ID === '') return // 跳过原占位
            floors.push({
              ID: f.ID,
              Name: f.Name,
              Tag: f.Tag,
              selected: curFloorID !== null && f.ID === curFloorID,
            })
          })
        }
        this.setData({ filterFloorData: floors })
      } else {
        // 未选街区：用全部楼层
        const curFloorID2 = this.data.floorID
        var fbFloorData = this.data.filterAllFloorData.map((item) => {
          const isAll = item.ID === ''
          return Object.assign({}, item, { selected: isAll ? curFloorID2 === null : item.ID === curFloorID2 })
        })
        this.setData({ filterFloorData: fbFloorData })
      }
    },

    /**
     * 同步筛选行展示文案（初始化时）
     */
    _syncFilterDisplay: function () {
      var blockName = '街区'
      var blockSelected = false
      var floorName = '楼层'
      var floorSelected = false

      if (this.data.blockID !== null) {
        var bItem = this.data.filterBlockData.find(function (b) { return b.ID === this.data.blockID }, this)
        if (bItem) {
          blockName = bItem.Name
          blockSelected = true
        }
      }
      if (this.data.floorID !== null) {
        // 从全部楼层里找
        var fItem = this.data.filterAllFloorData.find(function (f) { return f.ID === this.data.floorID }, this)
        if (fItem) {
          floorName = fItem.Name
          floorSelected = true
        }
      }
      this.setData({
        blockFilterName: blockName,
        blockFilterSelected: blockSelected,
        floorFilterName: floorName,
        floorFilterSelected: floorSelected,
      })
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
    //首次获取楼层
    getOnceFloorData: function () {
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
                that.setData({allFloorData:res.d.AllBFloorList})

                that.setData({
                  firColData: blockData,
                  secColData: floorData,
                  allFloorData:res.d.AllBFloorList,
                })

                // 构造楼层筛选行数据
                // 街区下拉：全部 + BlockList
                var fbBlockData = [{
                  ID: '',
                  Name: '全部',
                  selected: that.data.blockID === null,
                }]
                if (blockList && blockList.length) {
                  blockList.forEach(function (bItem) {
                    fbBlockData.push({
                      ID: bItem.ID,
                      Name: bItem.Name,
                      selected: that.data.blockID !== null && bItem.ID === that.data.blockID,
                    })
                  })
                }
                // 全部楼层下拉（带"全部"选项），未选街区时使用
                var fbAllFloorData = []
                if (allBFoorList && allBFoorList.length) {
                  fbAllFloorData.push({ ID: '', Name: '全部', Tag: null, selected: that.data.floorID === null })
                  allBFoorList.forEach(function (fItem) {
                    // 跳过原数组里可能存在的"全部"占位，避免重复
                    if (fItem.Name === '全部' && fItem.ID === '') return
                    fbAllFloorData.push({
                      ID: fItem.ID,
                      Name: fItem.Name,
                      Tag: fItem.Tag,
                      selected: that.data.floorID !== null && fItem.ID === that.data.floorID,
                    })
                  })
                }

                that.setData({
                  filterBlockData: fbBlockData,
                  filterAllFloorData: fbAllFloorData,
                })

                // 根据初始 blockID / floorID 同步展示文案
                that._syncFilterDisplay()

              }
              //  else if (floorList != null && floorList.length > 0) {
              //   //无街区数据,有楼层数据
              //   var arr = []
              //   for (var item of floorList) {
              //     arr.push(item)
              //   }
              //   arr.unshift(defaultFloorData)
              //   that.setData({
              //     onlyFloorData: arr,
              //   })
              // } else {
              //   //无街区和楼层数据
              //   blockData.push(defaultBlockData)
              //   that.setData({
              //     firColData: blockData,
              //   })
              // }
            }

            // that.setData({
            //   hiddenFloorBox: false,
            //   hiddenSortBox: true,
            //   hiddenCateBox: true,
            //   hiddenMask: false,
            //   scrollTop: 0,
            // })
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
    getOneCateData (){
      var that = this
      if (!this.data.cateData.length) {
        var postData = {
          MallID: $mid,
        }
        common.invokeAPI(`${$Domain_Home_API}shop/GetListMallCategory`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var defCateUrl = 'https://i1-bms.cmsk1979.com/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
            if (!common.isNullOrEmpty(res.d.Icon)) {
              defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2)
            }
            var result = res.d.List

            for (var i = 0; i < result.length; i++) {
              result[i].imgURL = common.formatImgUrl(result[i].Icon, 64, 64, 2)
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

            that.setData({
              cateData: result,
              cateLoaded: true,
            })

          },
          errorCallback: function (res) {
            that.setData({ cateLoaded: true })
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
     * 获取分类数据
     */
    getCateData: function (callback) {
      var that = this
      if (!this.data.cateData.length) {
        var postData = {
          MallID: $mid,
        }
        console.log($Domain_Home_API,'ooooooooo')
        common.invokeAPI(`${$Domain_Home_API}shop/GetListMallCategory`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var defCateUrl = 'https://i1-bms.cmsk1979.com/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
            if (!common.isNullOrEmpty(res.d.Icon)) {
              defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2)
            }
            var result = res.d.List

            for (var i = 0; i < result.length; i++) {
              result[i].imgURL = common.formatImgUrl(result[i].Icon, 64, 64, 2)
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
            console.log(result,'ttttttttttt')

            if (typeof callback === 'function') {
              that.setData({
                cateData: result,
                cateLoaded: true,
              })
              callback()
            } else {
              that.setData({
                cateData: result,
                cateLoaded: true,
                hiddenFloorBox: true,
                hiddenSortBox: true,
                hiddenCateBox: false,
                hiddenMask: false,
                scrollTop: 0,
              })
            }
          },
          errorCallback: function (res) {
            that.setData({ cateLoaded: true })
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
    getSortData: function () {
      var that = this

      if (!this.data.sortData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI(`${$Domain_Home_API}MallConfig/GetByMallID`, postData, {
          successCallback: function (res) {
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
                hotitemObj.hotpic = 'https://i1-bms.cmsk1979.com/sp_mall/64gae204-4a1f-438c-b9cf-764df583c2ed.png'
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
        hiddenMask: true,
      })
    },

    // 获取首页主题数据
    async getHomeThemeData (type) {
      const { d: { bizCode, data: { configValuesJson } } } = await getCustomConfig({ key: 'zsThemeMap',MallID:12080 })
      if (bizCode == 1) {
        const res = JSON.parse(configValuesJson || '{}')
        const currentTheme = {}
        for (const k in res) {
          if (k.endsWith(`_${type}`)) {
            const key = k.replace(`_${type}`, '')
            currentTheme[key] = res[k]
          }
        }
        currentTheme.bottomBarThreeIcon = common.formatImgUrl(removeImgSize(currentTheme.bottomBarThreeIcon), 111, 153, 4, 100, '_raw')
        currentTheme.bottomBarTwoIcon = common.formatImgUrl(removeImgSize(currentTheme.bottomBarTwoIcon), 111, 153, 4, 100, '_raw')
        return { ...currentTheme }
      }
      return {}
    },

    // 获取首页配置数据，根据主题更新 btnList
    async getHomeData () {
      const { d: { bizCode, data: { configValuesJson } } } = await getCustomConfig({ key: 'zsHomeConfig' })
      if (bizCode == 1) {
        const config = JSON.parse(configValuesJson || '{}')
        const { skinType } = config
        const currentHomeConfig = await this.getHomeThemeData(skinType)
        const btnList = this.data.btnList
        btnList[1].icon = currentHomeConfig.bottomBarTwoIcon
        btnList[2].icon = currentHomeConfig.bottomBarThreeIcon
        this.setData({ btnList })
      }
    },
  })
)
