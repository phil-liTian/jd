// views/shop/list/index.js
const common = require('../../utils/common.js')
const master = require('../../utils/app/master.js')
const app = getApp()

//顶部切换数据
const defaultNavData = [
  {
    type: 'floor',
    title: '楼层',
    defaultTitle: '楼层',
    iconName: 'Siconv2-floor',
    eventName: 'getFloorData',
    selected: false,
  }
]

//默认数据类型
const dataAttrObj = {
  windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
  navigationBarHeight: app.globalData.statusBarHeight + 44,
  shopmenuHeight: app.globalData.statusBarHeight + 44 + 30,
  hiddenShopWrap: false, //是否隐藏内容主体
  hiddenHispanel: true, //是否隐藏搜索
  hiddenSeachRecording: true, //是否隐藏查询记录
  //hiddenFloorBox: true, //是否隐藏楼层弹窗框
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
  searchHistoryData: [], //历史记录数据
  searchListData: [], //搜索结果数据
  onlyFloorData: [], //无街区数据
  AllBFloorList: [],
  firColData: [], // 楼层左侧数据
  secColData: [], // 楼层右侧数据
  cateData: [], // 分类数据
  sortData: [], // 默认排序数据
  shopList: [],
  brandList: [], //有会员权益列表数据
  pageIndex: 1,
  pageSize: 28,
  navBarData: JSON.parse(JSON.stringify(defaultNavData)), //顶部NavBar数据
  loadText: '', //加载提醒文案
  loading: true, //是否开启加载
  hasLoadingText: true, //显示加载提示文案
  hasNoDataText: false, //显示无数据文案
  scrollTop: 0, //滚动条置顶,
  index: 0,
  isCur: false,
  isopen: false,
  isfloor: true,
  hotitemObj: {},
  shopListDisplayType: 0,
  NavtopHeight: 0,
  scrollLeft:0,
  idx:0,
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
      //初始数据为空
      this.setData({
        mapUrl:getApp().globalData.domain + 'a/map/'  + getApp().globalData.mallId,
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
      this.getFloorData()
      // this.getCateData()
      this.getSortData()
      this.getViplist()  //获取有会员权益列表
      this.getUserAndMallCard()  //获取用户信息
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

    //获取有会员权益列表
    getViplist: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        UID: common.getUid(),
      }

      common.invokeAPI(getApp().globalData.domain + 'api/custom/WD/QueryShopByUser', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var data = res.d
            for (var i = 0; i < data.length; i++) {
              if (!common.isNullOrEmpty(data[i].ShopLogo)) {
                data[i].ShopLogo = common.formatImgUrl(data[i].ShopLogo, 120, 120, 1, 100, '_raw')
              } else {
                data[i].ShopLogo = getApp().globalData.defaultImgUrl
              }
              data[i].dataHref = getApp().globalData.domain+ 'a/home/' +getApp().globalData.mallId+ '/shop/detail?id=' + data[i].ShopId
            }
            self.setData({
              brandList: data,
            })
          }
        },
      })
    },

    //点击翻页
    moveScroll:function(){
      var scrollLeft=this.data.scrollLeft;
      scrollLeft+=200;
      this.setData({
        scrollLeft:scrollLeft
      })
    },

    //获取用户信息
    getUserAndMallCard: function() {
      var self = this
      let postData = {
        MallID: app.globalData.mallId,
      }
      common.invokeAPI(getApp().globalData.domain + "api/user/user/GetUserAndMallCard", postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var data = res.d
            let avatar = data.Avatar
            if (!common.isNullOrEmpty(avatar)) {
              data.Avatar = common.formatImgUrl(avatar, 80, 80, 1, 100, '_raw')
            } else {
              data.Avatar = getApp().globalData.defaultImgUrl
            }
              data.ctit = data.CardTitle
              //ourl = getApp().globalData.domain + 'a/autorpg/index'
            self.setData({
              branddata: data,
              ourl: self.domain + 'a/custom/' + getApp().globalData.mallId + '/wdjn/autorpg/index'
            })
          }
        }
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
        MallID: getApp().globalData.mallId,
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

      common.invokeAPI( getApp().globalData.domain + 'api/home/' + 'shop/GetList', postData, {
        successCallback: function(res) {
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

              result[i].dataHref = getApp().globalData.domain+ 'a/home/' +getApp().globalData.mallId+ '/shop/detail?id=' + result[i].ID
              if (result[i].Logo) {
                result[i].logoURL = common.formatImgUrl(result[i].Logo, 160, 160)
              } else {
                result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              }
            }

            
            var list = that.data.shopList.concat(result)  
            var brandList = that.data.brandList           
            var pageIndex = ++that.data.pageIndex
            
            //筛选数组列表
            var list2=list.filter(ea=>brandList.every(eb => eb.ShopId !=ea.ID));

            that.setData({
              shopList: list2,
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
            image: 'https://i1.mallcoo.cn/sp_mall/6dgdyf6c-fc18-4ec2-a2af-4dfdfc463cac.png',
            title: '加载超时',
          })
          console.log('errorCallback = ' + JSON.stringify(res))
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
        focus: true,
      })
      this.searchHistoryList()
    },

    /**
     * 显示主体内容
     */
    showShopWrap: function() {
      this.setData({
        hiddenShopWrap: false,
        hiddenHispanel: true,
      })
    },

    /**
     * 查询搜索记录
     */
    searchHistoryList: function() {
      var that = this
      try {
        const value = wx.getStorageSync('shopSearch' + getApp().globalData.mallId)
        if (value) {
          that.setData({
            searchHistoryData: JSON.parse('[' + value + ']'),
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
    removeLocalShop: function() {
      var that = this
      wx.showModal({
        title: '提示',
        content: '确认要删除全部搜索记录么？',
        success(res) {
          if (res.confirm) {
            wx.removeStorage({
              key: 'shopSearch' + getApp().globalData.mallId,
              success: function(res) {
                that.searchHistoryList()
              },
            })
          } else if (res.cancel) {
            console.log('用户点击取消')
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
        MallID: getApp().globalData.mallId,
        Key: v,
        pageIndex: 1,
        pageSize: 10,
      }

      common.invokeAPI( getApp().globalData.domain + 'api/home/' + 'shop/GetListSearch', postData, {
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
              result[i].dataURL =getApp().globalData.domain+ 'a/home/' +getApp().globalData.mallId+ '/shop/detail?id=' + result[i].ID
            }
            that.setData({
              searchListData: result,
            })
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function(e) {
      var listOld = []
      var listNew = []

      try {
        const value = wx.getStorageSync('shopSearch' + getApp().globalData.mallId)
        if (value) {
          listOld = JSON.parse('[' + value + ']')
        }

        var id = e.currentTarget.dataset.id,
          name = e.currentTarget.dataset.name,
          subcategory = e.currentTarget.dataset.subcategory,
          address = e.currentTarget.dataset.address,
          url =getApp().globalData.domain+ 'a/home/' +getApp().globalData.mallId+ '/shop/detail?id=' + id

        var itemStr = `{"id":"${id}","name":"${name}","subCategory":"${subcategory}","address":"${address}","url": "${url}"}`

        listNew.push(JSON.parse(itemStr))
        if (listOld.length) {
          for (var i in listOld) {
            if (listOld.id == item.id) {
              return
            }
            listNew.push(listOld[i])
            if (i >= 9) {
              return false
            }
          }
        }
        var str = JSON.stringify(listNew)
        wx.setStorage({
          key: 'shopSearch' + getApp().globalData.mallId,
          data: str.substr(1).substr(0, str.length - 2),
        })
      } catch (e) {
        console.log(e)
      }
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
        if (item.Code === key) {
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
     * 获取分类数据
     */
    getCateData: function(callback) {
      var that = this
      if (!this.data.cateData.length) {
        var postData = {
          MallID: getApp().globalData.mallId,
        }

        common.invokeAPI( getApp().globalData.domain + 'api/home/' + 'shop/GetListMallCategory', postData, {
          successCallback: function(res) {
            if (res == null || res.d == null) return
            var defCateUrl = 'https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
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
            })
            // if (typeof callback == 'function') {
             
            //   callback()
            // } else {
            //   that.setData({
            //     cateData: result,
            //     hiddenFloorBox: true,
            //     hiddenSortBox: true,
            //     hiddenCateBox: false,
            //     hiddenMask: false,
            //     scrollTop: 0,
            //   })
            // }
          },
          errorCallback: function(res) {
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        })
      } else {
        that.setData({
          // hiddenFloorBox: true,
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
          MallID: getApp().globalData.mallId,
        }

        common.invokeAPI( getApp().globalData.domain + 'api/home/' + 'MallConfig/GetByMallID', postData, {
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
                hotitemObj.hotpic = 'http://i1.mallcoo.cn/sp_mall//64gae204-4a1f-438c-b9cf-764df583c2ed.png'
              }
              hotitemObj.hotitem = []
              for (var i in shopConfigExt.RecommendShopList) {
                let item = {}
                item.imgUrl = common.formatImgUrl(shopConfigExt.RecommendShopList[i].Photo, 160, 160, 2)
                item.name = shopConfigExt.RecommendShopList[i].Name
                item.url =getApp().globalData.domain+ 'a/home/' +getApp().globalData.mallId+ '/shop/detail?id=' + shopConfigExt.RecommendShopList[i].ID
                hotitemObj.hotitem.push(item)
              }
            }

            that.setData({
              sortData: result,
              hotitemObj: hotitemObj,
              pageSize:28,
             // pageSize: shopConfigExt.ShopListDisplayType == 1 ? 10 : 28,
             // shopListDisplayType: shopConfigExt.ShopListDisplayType,
              // hiddenFloorBox: true,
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
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        })
      } else {
        that.setData({
          // hiddenFloorBox: true,
          hiddenCateBox: true,
          hiddenSortBox: false,
          hiddenMask: false,
          scrollTop: 0,
        })
      }
    },
    /**
     * 选择分类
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
    //   var key = e.currentTarget.dataset.key
    //   var cateData = this.data.cateData
    //   if (key== 0) {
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
    //   cateData.forEach(function(item, index) {
    //     if (key == item.Code) {
    //       item.isCur = true
    //     } else {
    //       item.isCur = false
    //     }
    //   })
    //   this.setData({
    //     categoryID: key,
    //     hiddenSortBox: true,
    //     hiddenMask: true,
    //     isopen: false,
    //     cateData: cateData,
    //   })
    //   this.resetDataStatus()
    //   this.getData()
    // },

    /*选择楼层*/
    selectfloor: function(e) {
      //var floorData = this.data.onlyFloorData
      var floorData = this.data.AllBFloorList
      var key = e.currentTarget.dataset.key
      var name = e.currentTarget.dataset.name
      var idx = e.currentTarget.dataset.index
      // console.log(`${key}[${name}]`,"选择的楼层")
      floorData.forEach(function(item, index) {
        
        if (idx === key) {
          item.isfloor = true
        } else {
          item.isfloor = false
        }
      })
      this.setData({
        floorID: key,
        idx:idx
        // onlyFloorData: floorData,
      })
      this.resetDataStatus()
      this.getData()
    },
    getFloorData:function(){
      var that = this;
      var postData = {
        MallID: getApp().globalData.mallId
      }
      common.invokeAPI( getApp().globalData.domain + 'api/home/'+ 'shop/GetBlockAndFloor', postData, {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var blockList = res.d.BlockList //街区数据
            //var floorList = res.d.FloorList //楼层数据
            var floorList = res.d.AllBFloorList //楼层数据
            var allBFoorList = res.d.AllBFloorList //全部楼层数据
            //全部楼层选项（默认）
            var defaultFloorData = {
              ID: '',
              Name: '全部',
              Tag: null,
            }
            //无街区数据,有楼层数据
            var arr = []
            for (var item of floorList) {
              arr.push(item)
            }
            arr.unshift(defaultFloorData)
            that.setData({
              onlyFloorData: arr,
            })
          }
        },
        errorCallback: function (res) {
          console.log(res)
        }
      })
    }
  })
)
