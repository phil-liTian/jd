// views/shop/list/index.js
const common = require('../../../utils/common.js')
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')
const app = getApp()

var $mid = 0 // 10008;
var $Domain_Home_API = ''
var $Domain_Home_WebSite = '' // 'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = '' // 'https://m-t.mallcoo.cn/a/map/';

// 顶部切换数据
const defaultNavData = [
  {
    type: 'sort',
    title: '综合排序',
    defaultTitle: '综合排序',
    iconName: 'Siconv2-sort',
    eventName: 'getSortData',
    selected: false,
  },
  {
    type: 'floor',
    title: '楼层',
    defaultTitle: '楼层',
    iconName: 'Siconv2-floor',
    eventName: 'getFloorData',
    selected: false,
  },
]

// 默认数据类型
const dataAttrObj = {
  title: '商户列表',
  windowHeight:
    getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
  navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  shopmenuHeight: getApp().globalData.statusBarHeight + 44 + 30,
  hiddenShopWrap: false, // 是否隐藏内容主体
  hiddenHispanel: true, // 是否隐藏搜索
  hiddenSeachRecording: true, // 是否隐藏查询记录
  hiddenFloorBox: true, // 是否隐藏楼层弹窗框
  hiddenCateBox: true, // 是否隐藏分类弹窗框
  hiddenSortBox: true, // 是否隐藏排序弹窗框
  hiddenMask: true, // 是否隐藏遮罩层
  hasMapShow: false,
  mapbarStyle: '',
  mapUrl: '',
  focus: false, // 搜索框是否获取焦点
  key: '', // 默认搜索值
  platformClass: '', // 平台类名：ios 或 android
  blockID: null, // 初始街区
  floorID: null, // 初始楼层
  categoryID: 0, // 初始业态
  orderField: 1, // 初始排序
  searchHistoryData: [], // 历史记录数据
  searchListData: [], // 搜索结果数据
  onlyFloorData: [], // 无街区数据
  firColData: [], // 楼层左侧数据
  secColData: [], // 楼层右侧数据
  cateData: [], // 分类数据
  sortData: [], // 默认排序数据
  shopList: [],
  pageIndex: 1,
  pageSize: 10,
  navBarData: JSON.parse(JSON.stringify(defaultNavData)), // 顶部NavBar数据
  loadText: '', // 加载提醒文案
  loading: true, // 是否开启加载
  hasLoadingText: true, // 显示加载提示文案
  hasNoDataText: false, // 显示无数据文案
  scrollTop: 0, // 滚动条置顶,
  index: 0,
  isCur: false,
  isopen: false,
  ctitle: '分类',
  isfloor: true,
  hotitemObj: {},
  shopListDisplayType: 0,
  NavtopHeight: 0,
  indexNum: 0,
  tapCheck: false,
  scrollIntoId: '',
  btmNavaListData: [
    {
      Url: '',
      Photo:
        'https://i1.ltzxgl.com.cn/sp_mall/8b63z700-fcfa-4021-bd7b-9c77f50d4f13.png',
      Name: '首页',
      width: 40,
      height: 40,
      color: '#2C6DFF',
    },
    {
      Url: `${app.globalData.domain}/a/shopping/${$mid}/order/list`,
      Photo:
        'https://i1.chudy.cn/sp_mall/71p2h579-1c1e-487a-b299-df8753af063a.png',
      Name: '订单',
      width: 35,
      height: 40,
      color: '',
    },
    {
      Url: `${app.globalData.domain}/a/user/${$mid}/center`,
      Photo:
        'https://i1.chudy.cn/sp_mall/7dp8h3b4-824f-4477-adf8-9d1efde699a3.png',
      Name: '我的',
      width: 40,
      height: 40,
      color: '',
    },
  ],
  btmNavaHeight: 100,
  selectedServiceArea: {},
  locationObj: {
    lat: '',
    lng: '',
  },
}

// Page Build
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
      // 重置数据
      var that = this
      // MallID
      // $mid = this.mallId
      $mid = getApp().globalData.mallId
      // WebSite
      $Domain_Home_WebSite = `${getApp().globalData.domain}a/home/` // home_website;
      $Domain_Map_WebSite = `${getApp().globalData.domain}a/map/` // map_website;
      $Domain_Home_API = api.ApiRootUrl_Home

      // 初始数据为空
      this.setData({
        mapUrl: $Domain_Map_WebSite + $mid,
      })

      // 设置默认分类
      if (this.options.cid) {
        this.setData({
          categoryID: this.options.cid,
        })
      }
      // 设置默认街区
      if (this.options.bid) {
        this.setData({
          blockID: this.options.bid,
        })
      }
      // 设置默认搜索值
      if (this.options.key) {
        this.setData({
          key: decodeURI(that.options.key),
        })
      }

      this.getCateData()
      // 获取推荐位数据
      Promise.all([this.getSortData()]).then(() => {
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

    // 关闭窗口,重置数据
    onHide: function () {
      // setTimeout(() => {
      //   this.setData({
      //     ...JSON.parse(JSON.stringify(dataAttrObj))
      //   });
      // }, 150)
    },

    /**
     * 获取平台类名并设置
     */
    iyge: function () {
      // 平台检测，设置平台类名
      try {
        const systemInfo = wx.getSystemInfoSync()
        const platform = systemInfo.platform.toLowerCase()
        if (platform.includes('ios')) {
          this.setData({
            platformClass: 'ios',
          })
        } else if (platform.includes('android')) {
          this.setData({
            platformClass: 'android',
          })
        }
      } catch (e) {
        console.log('平台检测失败:', e)
      }
    },

    onShow: function () {
      this.iyge()
    },

    /**
     * 加载更多
     */
    loadMore: function () {
      if (this.data.loading) {
        this.getData()
      }
    },

    // 选项卡
    checkviolation: function (e) {
      this.setData({
        tapCheck: true,
      })
      var index =
        e != undefined ? e.currentTarget.dataset.index : self.data.indexNum
      this.handleCategoreScroll(index)
    },
    handleCategoreScroll (index) {
      let categorie = this.data.cateData[index].Code
      this.setData({
        indexNum: index,
        categoryID: categorie,
      })
      this.resetDataStatus()
      this.getData(true)
      if (index >= 1) {
        this.setData({
          scrollIntoId: `scrollid${index - 1}`,
        })
      } else {
        this.setData({
          scrollIntoId: 'scrollid0',
        })
      }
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
        Floor: this.data.floorID,
        CommercialTypeId: this.data.categoryID,
        ShopName: this.data.key,
        Type: this.data.orderField,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
        ServiceId:this.data.selectedServiceArea.id,
        LongitudeLon:this.data.locationObj.lng,
        Latitude:this.data.locationObj.lat,
        RequestSource:this.data.selectedServiceArea.isAll ? 1 : 0,
      }

      this.setData({
        loading: false,
      })

      common.invokeAPI(
        `${api.ApiRootUrl_Shopping}TakeOut/shop/list`,
        postData,
        {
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

            var result = res.d // 商户数据

            if (result != null && result.length > 0) {
              if (result.length < that.data.pageSize) {
                var flag = false,
                  tips = '以上为全部'
              } else {
                var flag = true,
                  tips = '正在加载中...'
              }
              result.forEach(items => {
                items.dataHref = `${
                  getApp().globalData.domain
                }/a/custom/${$mid}/foodorder/index?id=${items.ShopID}`
                if (items.ShopLogo) {
                  items.logoURL = common.formatImgUrl(
                    items.ShopLogo.replace('//i1.chudy.cn', ''),
                    160,
                    160
                  )
                } else {
                  items.logoURL =
                    'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
                }
                items.Score = parseFloat(items.Score).toFixed(1)
                items.PhotoList = items.PhotoList.map(item => {
                  return common.formatImgUrl(item, 112, 112)
                })
              })
              var list = that.data.shopList.concat(result)
              var pageIndex = ++that.data.pageIndex

              that.setData({
                shopList: list,
                pageIndex: pageIndex,
                loading: flag,
                loadText: tips,
              })
              wx.hideLoading()
              that.getlistheight()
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
              image:
                'https://i1.chudy.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
              title: '加载超时',
            })
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        }
      )
    },
    inputSearch: function (e) {
      this.setData({
        key: e.detail.value,
      })
      this.resetDataStatus()
      this.getData()
    },

    getlistheight () {
      let that = this
      wx.createSelectorQuery()
        .select('#btmnava')
        .boundingClientRect(res => {
          this.setData({
            btmNavaHeight: res.height,
          })
        })
        .exec()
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
          // 显示对应的2级菜单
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
          if (
            item2.ID === key &&
            item2.Name === name &&
            item2.blockID === blockid
          ) {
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

            // if (fitem.ID == '') {
            // } else {
            //   name = item.defaultTitle
            //   item.selected = false
            // }
            name = fitem.Name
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
          // if (key === 1) {
          //   item.selected = false
          //   name = item.defaultTitle
          // }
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
    getFloorData: function () {
      var that = this
      if (!this.data.firColData.length && !this.data.onlyFloorData.length) {
        var postData = {
          MallID: $mid,
        }

        common.invokeAPI(`${$Domain_Home_API}shop/GetBlockAndFloor`, postData, {
          successCallback: function (res) {
            if (res != null && res.d != null) {
              var blockList = res.d.BlockList // 街区数据
              var floorList = res.d.FloorList // 楼层数据
              var allBFoorList = res.d.AllBFloorList // 全部楼层数据

              var blockData = []
              var floorData = []
              var hasAll = true

              // 全部街区选项（默认）
              var defaultBlockData = {
                ID: '',
                Name: '全部',
                Description: '',
                FloorList: [],
                selected: that.data.blockID == null,
              }

              // 全部楼层选项（默认）
              var defaultFloorData = {
                ID: '',
                Name: '全部',
                Tag: null,
              }

              if (blockList != null && blockList.length > 0) {
                // 有街区数据
                // 处理全部楼层数据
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
                    item.FloorList.unshift({
                      ID: '',
                      Name: '全部',
                      Tag: null,
                      blockID: item.ID,
                    })
                  }
                  for (var item2 of item.FloorList) {
                    item2.blockID = item.ID
                  }

                  floorData.push({ data: item.FloorList })
                }

                // 处理街区数据
                blockData.forEach(function (item) {
                  if (
                    that.data.blockID != null &&
                    item.ID == that.data.blockID
                  ) {
                    item.selected = true
                  } else {
                    item.selected = false
                  }
                })

                blockData.unshift(defaultBlockData)

                // 判断左侧算中了哪项，对应显示该项对应的2级楼层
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
                // 无街区数据,有楼层数据
                var arr = []
                for (var item of floorList) {
                  arr.push(item)
                }
                arr.unshift(defaultFloorData)
                that.setData({
                  onlyFloorData: arr,
                })
              } else {
                // 无街区和楼层数据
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

        common.invokeAPI(
          `${$Domain_Home_API}shop/GetListMallCategory`,
          postData,
          {
            successCallback: function (res) {
              if (res == null || res.d == null) return
              var defCateUrl =
                'https://i1.chudy.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
              if (!common.isNullOrEmpty(res.d.Icon)) {
                defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2)
              }
              var result = res.d.List

              for (var i = 0; i < result.length; i++) {
                result[i].imgURL = common.formatImgUrl(
                  result[i].Icon,
                  64,
                  64,
                  2
                )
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
                callback()
              } else {
                that.setData({
                  cateData: result,
                  hiddenFloorBox: true,
                  hiddenSortBox: true,
                  hiddenCateBox: false,
                  scrollTop: 0,
                })
              }
            },
            errorCallback: function (res) {
              console.log(`errorCallback = ${JSON.stringify(res)}`)
            },
          }
        )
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

        common.invokeAPI(
          `${$Domain_Home_API}MallConfig/GetByMallID`,
          postData,
          {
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
                  hotitemObj.hotpic = common.formatImgUrl(
                    shopConfigExt.BranWallPhoto
                  )
                } else {
                  hotitemObj.hotpic =
                    'https://i1.chudy.cn/sp_mall/64gae204-4a1f-438c-b9cf-764df583c2ed.png'
                }
                hotitemObj.hotitem = []
                for (var i in shopConfigExt.RecommendShopList) {
                  let item = {}
                  item.imgUrl = common.formatImgUrl(
                    shopConfigExt.RecommendShopList[i].Photo,
                    160,
                    160,
                    2
                  )
                  item.name = shopConfigExt.RecommendShopList[i].Name
                  item.url = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${
                    shopConfigExt.RecommendShopList[i].ID
                  }`
                  hotitemObj.hotitem.push(item)
                }
              }
              that.setData({
                sortData: [
                  {
                    IsChecked: true,
                    selected: true,
                    Name: '综合排序',
                    ShopSort: 0,
                  },
                  {
                    IsChecked: false,
                    selected: false,
                    Name: '评分',
                    ShopSort: 1,
                  },
                  {
                    IsChecked: false,
                    selected: false,
                    Name: '月销量',
                    ShopSort: 2,
                  },
                ],
                hotitemObj: hotitemObj,
                pageSize: shopConfigExt.ShopListDisplayType == 1 ? 10 : 28,
                shopListDisplayType: shopConfigExt.ShopListDisplayType,
                hiddenFloorBox: true,
                hiddenCateBox: true,
                // hiddenSortBox: false,
                // hiddenMask: false,
                scrollTop: 0,
              })
              // 加载数据
              if (that.data.categoryID == 0) {
                // that.getData()
              } else {
                that.getCateData(() => {
                  // 加载指定分类数据
                  that.filterCatekey(that.data.categoryID)
                })
              }
            },
            errorCallback: function (res) {
              console.log(`errorCallback = ${JSON.stringify(res)}`)
            },
          }
        )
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
   
    onAreaSelect (e){
      const {serviceArea} = e.detail
      console.log('选中的服务区：', serviceArea)
      this.setData({
        selectedServiceArea:serviceArea,
      })
      this.resetDataStatus()
      this.getData()
    },
    setLocation (e){
      const {locationObj} = e.detail
      this.setData({
        locationObj,
      })
    },
  })
)
