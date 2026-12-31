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
    type: 'floor',
    title: '楼层',
    defaultTitle: '楼层',
    iconName: 'hl-shanghu_louti',
    eventName: 'getFloorData',
    selected: false,
  },
  {
    type: 'cate',
    title: '分类',
    defaultTitle: '分类',
    iconName: 'hl-shanghu_fenlei',
    eventName: 'getCateData',
    selected: false,
  },
  {
    type: 'sort',
    title: '排序',
    defaultTitle: '排序',
    iconName: 'hl-huaban2',
    eventName: 'getSortData',
    selected: false,
  },
  {
    type: 'icon',
    title: '图标',
    defaultTitle: '图标',
    iconName: 'hl-info',
    eventName: 'geticonData',
    selected: false,
  },
]

// 默认数据类型
const dataAttrObj = {
  title: '商户列表',
  windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
  navigationBarHeight: getApp().globalData.statusBarHeight + 44,
  shopmenuHeight: getApp().globalData.statusBarHeight + 44 + 30,
  hiddenShopWrap: false, // 是否隐藏内容主体
  hiddenHispanel: true, // 是否隐藏搜索
  hiddenSeachRecording: true, // 是否隐藏查询记录
  hiddenFloorBox: true, // 是否隐藏楼层弹窗框
  hiddenCateBox: true, // 是否隐藏分类弹窗框
  hiddenSortBox: true, // 是否隐藏排序弹窗框
  hiddenMask: true, // 是否隐藏遮罩层
  mapbarStyle: '',
  mapUrl: '',
  focus: false, // 搜索框是否获取焦点
  key: '', // 默认搜索值
  blockID: null, // 初始街区
  floorID: null, // 初始楼层
  categoryID: 0, // 初始业态
  sortType: 1, // 初始排序
  themeNameID: 0, // 初始主题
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
  recommendData: {}, // 推荐位图片
  index: 0,
  isCur: false,
  isopen: false,
  ctitle: '分类',
  isfloor: true,
  hotitemObj: {},
  shopListDisplayType: 0,
  NavtopHeight: 0,
  navbarHeight: getApp().globalData.statusBarHeight + 44 + 44,
  NavtopHeight2: 0,
  searshowbox: false,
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
      // 获取推荐位数据
      Promise.all([this.getSortData(), this.getRecommend()]).then(() => {
        setTimeout(() => {
          wx.createSelectorQuery()
            .select('#taglist')
            .boundingClientRect(res1 => {
              this.setData({
                NavtopHeight1: res1.height,
              })
            })
            .exec()
          console.log('NavtopHeight1', this.data.NavtopHeight1)

          wx.createSelectorQuery()
            .select('#topheadId')
            .boundingClientRect(res => {
              this.setData({
                NavtopHeight: res.height - this.data.NavtopHeight1,
                NavtopHeight2: res.height,
              })
            })
            .exec()
        }, 1500)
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

    onShow: function () {},

    /**
     * 加载更多
     */
    loadMore: function () {
      if (this.data.loading) {
        this.getData()
      }
    },

    // 获取商场推荐位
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
    getData () {
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })

      var that = this

      var postData = {
        MallID: $mid,
        // BlockID: this.data.blockID,
        floorID: this.data.floorID,
        sortType: this.data.sortType,
        categoryID: this.data.categoryID,
        themeNameID: this.data.themeNameID,
        key: this.data.key,
        // OrderField: this.data.orderField,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      }

      this.setData({
        loading: false,
      })

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HL/GetShopListV2`, postData, {
        successCallback: function (res) {
          var result = res.d.data.data // 商户数据

          if (result.length > 0) {
            if (result.length < that.data.pageSize) {
              var flag = false,
                tips = '以上为全部'
            } else {
              var flag = true,
                tips = '正在加载中...'
            }

            for (var i = 0; i < result.length; i++) {
              var floorID = result[i].floorID == null ? 0 : result[i].floorID
              result[i].mapURL = `${$Domain_Map_WebSite + $mid}/shop/p0#p=p1&mode=shop&fid=${floorID}&searchType=3&searchVal=${result[i].shopID}`
              if (result[i].ShopMode == 2) {
                result[i].iconAddress = ''
              }
              result[i].dataHref = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${result[i].shopID}`
              if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                result[i].pInfo = result[i].PromotionInfo.split('<br />')
              }
              if (result[i].logo) {
                result[i].logoURL = common.formatImgUrl(result[i].logo, 160, 160)
              } else {
                result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              }
              if (result[i].ResvDes && result[i].ResvDes.length > 0) {
                result[i].ResvDesInfo = result[i].ResvDes.split('<br />')
              }
            }

            var list = that.data.shopList.concat(result)
            var pageIndex = ++that.data.pageIndex

            result.map((item)=>{
              if(!common.isNullOrEmpty(item.legendInfoList) && item.legendInfoList.length > 0){
                item.legendInfoList.map((citem)=>{
                  citem.image = common.formatImgUrl(citem.image, 40, 40,1,100,'_raw')
                })
              }
            })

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
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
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
          let data = JSON.parse(`[${value}]`)

          that.setData({
            searchHistoryData: data,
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
        var v = decodeURI(this.data.key.replace(/(^\s*)|(\s*$)/g, '')) // 清空输入文本的两侧空格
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
        key: v,
        pageIndex: 1,
        pageSize: 10,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HL/GetShopListV2`, postData, {
        successCallback: function (res) {
          that.setData({
            hiddenShopWrap: true, // 是否隐藏内容主体
            hiddenHispanel: false, // 是否隐藏搜索
          })

          if (res.d.bizCode == 1 && res.d.data.data.length > 0) {
            var result = res.d.data.data
            for (var i = 0; i < result.length; i++) {
              result[i].Address = `${(!common.isNullOrEmpty(result[i].BlockName) ? result[i].BlockName : '') +
                (!common.isNullOrEmpty(result[i].FloorName) ? result[i].FloorName : '')} ${!common.isNullOrEmpty(result[i].DoorNo) ? result[i].DoorNo : ''}`
              result[i].dataURL = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${result[i].shopID}`
            }
            that.setData({
              searchListData: result,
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

        const { id, name, subname, fname } = e.currentTarget.dataset
        const isHas = listOld.find(item => item.id == id)
        let url = `${$Domain_Home_WebSite + $mid}/shop/detail?id=${id}`
        let itemStr = `{"id":"${id}","shopName":"${name}","subCommercialTypeName":"${subname}","floorName":"${fname}","dataURL": "${url}"}`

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

      let searshowbox = this.data.searshowbox
      if (searshowbox) {
        searshowbox = false
        this.resetBoxStatus()
      } else {
        searshowbox = true
      }
      console.log('searshowbox', searshowbox)
      this.setData({
        searshowbox,
      })
    },

    // 点击图标弹框
    geticonData () {
      this.setData({
        isshowico: true,
        hiddenFloorBox: true,
        hiddenSortBox: true,
        hiddenCateBox: true,
        hiddenMask: true,
        scrollTop: 0,
      })
    },

    // 关闭弹框
    hideicopop () {
      this.setData({
        isshowico: false,
        ['navBarData[3].selected']: false,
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
              name = fitem.name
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
        searshowbox: false,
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
        searshowbox: false,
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
          item.title = name ? name : '分类'
        }
      })

      data = this.data.cateData
      data1 = this.data.navBarData
      this.setData({
        categoryID: key != 0 ? key : 0,
        cateData: data,
        navBarData: data1,
        hiddenCateBox: true,
        hiddenMask: true,
        searshowbox: false,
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
            // item.selected = false
          }
          item.title = name
        }
      })

      data = this.data.sortData
      data1 = this.data.navBarData

      this.setData({
        sortType: key,
        sortData: data,
        navBarData: data1,
        hiddenSortBox: true,
        hiddenMask: true,
        searshowbox: false,
      })

      this.resetDataStatus()
      this.getData()
    },

    // 选择主题筛选列表
    selecttheme (e) {
      var key = e.currentTarget.dataset.key
      let tagdatas = this.data.tagdatas

      tagdatas.forEach(item => {
        if (item.ID == key) {
          item.selected = true
        } else {
          item.selected = false
        }
      })

      this.setData({
        tagdatas,
        themeNameID: key,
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

        common.invokeAPI( `${$Domain_Home_API}shop/GetListMallCategory`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var defCateUrl = 'https://i1.mallcoo.cn/sp_mall/72idx986-7a7f-47c9-9487-b185a8828221.png'
            if (!common.isNullOrEmpty(res.d.Icon)) {
              defCateUrl = common.formatImgUrl(res.d.Icon, 64, 64, 2)
            }
            var result = res.d.List

            for (var i = 0; i < result.length; i++) {
              result[i].imgURL = common.formatImgUrl( result[i].Icon, 64, 64, 2 )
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
                hiddenMask: false,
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
     * 获取标签、主题数据
     */
    getCateData1 () {
      var that = this
      var postData = {
        MallID: $mid,
      }

      common.invokeAPI(`${getApp().globalData.domain}api/customv3/HL/GetSearchConfig`, postData, {
        successCallback: res => {
          if (res.m == 1 && !common.isNullOrEmpty(res.d.data)) {
            // 处理数据
            const configdata = res.d.data

            // 筛选数据，type：4分类, 1 主题tag ,3图标
            const data1 = configdata.filter(item => {
              return item.type == 1
            })

            const data3 = configdata.filter(item => {
              return item.type == 3
            })

            var defCateUrl = 'https://i1.mallcoo.cn/sp_mall/72idx986-7a7f-47c9-9487-b185a8828221.png'

            for (var i = 0; i < data3.length; i++) {
              data3[i].imgURL = common.formatImgUrl(data3[i].image, 48, 48, 1)
            }

            var defaultObj = {
              type: 4,
              subCommercialTypeID: 0,
              name: '全部',
              subCommercialTypeName: '全部',
              imgURL: defCateUrl,
              categoryID: 0,
            }

            var defaultcate = {
              image: null,
              name: '全部',
              subCommercialTypeID: 0,
              subCommercialTypeName: null,
              type: 1,
              ID: 0,
              selected: true,
            }

            data1.unshift(defaultcate)

            if (typeof callback === 'function') {

            } else {
              that.setData({
                hiddenFloorBox: true,
                hiddenSortBox: true,
                hiddenCateBox: true,
                hiddenMask: true,
                searshowbox: false,
                scrollTop: 0,
              })
            }
            that.setData({
              tagdatas: data1,
              icoData: data3,
            })
          }
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    },

    /**
     * 获取排序数据
     */
    getSortData: function () {
      var that = this
      if (!this.data.sortData.length) {
        let arr = [
          {
            IsChecked: true,
            Name: '名称A~Z',
            ShopSort: 1,
          },
          {
            IsChecked: true,
            Name: '名称Z~A',
            ShopSort: 2,
          },
        ]
        that.setData({
          sortData: arr,
          hiddenFloorBox: true,
          hiddenCateBox: true,
          scrollTop: 0,
        })
        // 加载数据
        if (common.isNullOrEmpty(that.data.categoryID)) {
          that.getData()
          that.getCateData()
          that.getCateData1()
        } else {
          that.getCateData(() => {
            that.getCateData1()
            // 加载指定分类数据
            that.filterCatekey(that.data.categoryID)
          })
        }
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

    /* 模式一选择楼层 */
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
        searshowbox: false,
      })
    },
  })
)
