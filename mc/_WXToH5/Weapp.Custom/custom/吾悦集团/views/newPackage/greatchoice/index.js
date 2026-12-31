const master = require('../../../utils/app/master.js');
const common = require('../../../utils/common.js');
const api = require('../../../utils/config/api.js');
const app = getApp(),
  { domain, statusBarHeight, windowHeight } = app.globalData;
let arrTouchBarPosition = null,
  touchTimer = null;


var $mid = 0 //10008;
var $Domain_Home_API = ''
var $Domain_Home_WebSite = '' //'https://m-t.mallcoo.cn/a/home/';
var $Domain_Map_WebSite = '' //'https://m-t.mallcoo.cn/a/map/';
//顶部切换数据
const defaultNavData = [
  {
    type: 'floor',
    title: '楼层1',
    defaultTitle: '楼层1',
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
  windowHeight:
    getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
  navigationBarHeight: app.globalData.statusBarHeight + 44,
  shopmenuHeight: app.globalData.statusBarHeight + 44 + 30,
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
  NavtopHeight: 0,
  swiperTabHeight: 0,
  scrollViewHeight: 0,
  scrollViewBrandHeight: 0,
  statusBarHeight: "",
  backgroundValue: 'rgba(255, 255, 255, 0)',
  tabList: [{
    id: 0,
    Name: "品牌活动",
    isShow: "true"
  },
  {
    id: 1,
    Name: "精选好店",
    isShow: "false"
  }],
  tabIndex: 0,
  isShow: "true",//只有两个tab的时候用
  b_pageIndex: 1,//品牌活动列表的pageIndex
  b_pageSize: 100,//品牌活动列表的pageSize
  brandActivityList: [],
  swiperList: [],
  indicatorDots: true,
  autoplay: true,
  interval: 5000,
  duration: 1000,
  curMcwxSwiperIdx: 0,//当前选中swiper
  first: true,//判断是否第一点击精选好店
  c_index: 0,//商户店铺请求index
  loading_brand: false, //加载状态   true表示加载中
  loadText_brand: "",
  over_brand: false
}



Page(master.build({
  data: JSON.parse(JSON.stringify(dataAttrObj)),
  onLoad() {
    this.setData({
      statusBarHeight,
      windowHeight
    });
    //重置数据
    var that = this
    //MallID
    $mid = getApp().globalData.mallId
    //WebSite
    $Domain_Home_API = api.ApiRootUrl_Home;
    $Domain_Home_WebSite = this.domain + 'a/home/' //home_website;
    $Domain_Map_WebSite = this.domain + 'a/map/' //map_website;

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
    Promise.all([this.getSwiperList()]).then(() => {
      setTimeout(() => {
        wx.createSelectorQuery()
          .select('#swiper-tab')
          .boundingClientRect(res => {
            let scrollViewBrandHeight = getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - res.height;
            this.setData({
              swiperTabHeight: res.height,
              scrollViewBrandHeight
            })
          })
          .exec()
      }, 600)
    })
    this.getSwiperList();
    this.getBrandActivity();
  },
  onShow() {

  },
  getTabList: common.throttle(function (e) {
    var self = this;
    var navigitionIndex = e != undefined ? e.currentTarget.dataset.index : self.data.tabIndex;
    var first = this.data.first;
    self.setData({
      tabIndex: navigitionIndex
    })
    if (navigitionIndex == 1 && first) {

      //获取推荐位数据
      Promise.all([this.getSortData(), this.getRecommend()]).then(() => {
        setTimeout(() => {
          wx.createSelectorQuery()
            .select('#topheadId')
            .boundingClientRect(res => {
              var swiperTabHeight = self.data.swiperTabHeight;
              var scrollViewHeight = getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44 - swiperTabHeight - res.height;
              this.setData({
                NavtopHeight: res.height,
                first: false,
                scrollViewHeight
              })
            })
            .exec()

        }, 600)
      })
    }

  }, 300),
  /**
   * 获取头图
   */
  getSwiperList: function () {
    var self = this
    var postData = {
      Mallid: getApp().globalData.mallId,
    }
    common.invokeAPI(
      self.domain + 'api/custom/XCWY/WYchoice',
      postData,
      {
        successCallback: function (res) {

          if (res != null && res.d != null) {
            let resData = res.d;
            for (var i in resData) {
              resData[i].ImageUrl = common.formatImgUrl(resData[i].ImageUrl, 686, 320, 1, 100, '_raw');
            }
            self.setData({
              swiperList: resData
            })
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      }
    )
  },
  //swiper轮播
  mcwxSwiperChage: function (e) {
    this.setData({
      curMcwxSwiperIdx: e.detail.current
    })
  },
  /**
   * 获取品牌活动列表
   */
  getBrandActivity: function () {
    var self = this
    if (self.data.loading_brand || self.data.over_brand) { //加载完成
      return;
    }
    self.setData({
      loading_brand: true,
      loadText_brand: '正在加载中...'
    })
    wx.showLoading({
      mask: true,
      title: '加载中...',
    })
    var postData = {
      Mallid: getApp().globalData.mallId,
      pageInfo: {
        PageIndex: self.data.b_pageIndex,
        PageSize: self.data.b_pageSize
      }
    }
    common.invokeAPI(
      self.domain + 'api/custom/XCWY/WYBrandActivity',
      postData,
      {
        successCallback: function (res) {
          wx.hideLoading();
          if (res != null && res.d != null) {
            let resData = res.d;
            let brandActivityList = self.data.brandActivityList;
            let newarr=  brandActivityList.filter(x=>{return x.commodityList.length>0 })
            let b_pageIndex = self.data.b_pageIndex;
            if (resData.length == 0) {
              if (b_pageIndex == 0||newarr.length==0) {
                self.setData({
                  loading_brand: false,
                  loadText_brand: '暂无数据',
                  over_brand: true
                })
              } else {
                self.setData({
                  loading_brand: false,
                  loadText_brand: "以上为全部",
                  over_brand: true
                })
              }
            } else {
              b_pageIndex++
              for (var i in resData) {
                resData[i].ShopLogo = common.formatImgUrl(resData[i].ShopLogo, 88, 88, 1, 100, '_raw');
                let PostData = JSON.parse(resData[i].PostData);
                resData[i].href = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + PostData.ShopId;
                brandActivityList.push(resData[i]);
              }
              if (resData.length < self.data.b_pageSize) {
                self.setData({
                  loading_brand: false,
                  loadText_brand: "以上为全部",
                  over_brand: true
                })
              }
              self.setData({
                brandActivityList,
                b_pageIndex: b_pageIndex,
                loading_brand: false,
              })
              self.getCommodityList();
            }
          }
        },
        errorCallback: function (res) {
          wx.hideLoading();
          self.setData({
            loading_brand: false,
            loadText_brand: ""
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      }
    )
  },

  getCommodityList: function () {
    let self = this;
    let brandActivityList = self.data.brandActivityList;
    let index = self.data.c_index;
    let postData = JSON.parse(brandActivityList[index].PostData);
    let commodityUrl = brandActivityList[index].CommodityUrl;
    var Commodityource = brandActivityList[index].Commodityource;
    common.invokeAPI(
      self.domain + commodityUrl,
      postData,
      {
        successCallback: function (res) {
          if (res && res.d) {
            let resData = res.d.ProducList;
            for (var j in resData) {
              var urlold = "i1.mallcoo.cn/";
              var url = resData[j].PhotoDefault;
              if (!common.isNullOrEmpty(url) && url.indexOf(urlold) != -1) {
                url = url.substring(url.indexOf(urlold) + urlold.length);
              }
              resData[j].PhotoDefault = common.formatImgUrl(url, 88, 88, 0, 100, '_raw');
              if (Commodityource == "GroupBuy") {
                resData[j].href = self.domain + "a/tuan/" + getApp().globalData.mallId + "/tuan/detail?tid=" + resData[j].ID; //跳转链接
              } else {
                resData[j].href = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + resData[j].ID
              }

            }
            brandActivityList[index].commodityList = resData;
            index++;
            self.setData({
              brandActivityList,
              c_index: index
            })
            if (index < brandActivityList.length) {
              self.getCommodityList();
            }
            if(index==brandActivityList.length){
            let newarry=  brandActivityList.filter(x=>{
                return x.commodityList.length>0
              })
              if(newarry.length<self.data.b_pageSize){
                self.getBrandActivity()
              }
            }
          }
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      }
    )


  },
  loadMoreBrandActivityList: function () {
    this.getBrandActivity();
  },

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
    common.invokeAPI(
      api.ApiRootUrl_Content + 'Recommend/GetRecommend',
      postData,
      {
        successCallback: function (res) {
          if (res != null && res.d != null) {
            var imgUrl = common.formatImgUrl(
              res.d.Photo,
              750,
              200,
              1,
              100,
              '_raw'
            )
            res.d.Photo = imgUrl
            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      }
    )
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

    this.setData({
      loading: false,
    })

    common.invokeAPI($Domain_Home_API + 'shop/GetList', postData, {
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
              result[i].mapURL =
                $Domain_Map_WebSite +
                $mid +
                '/shop/p0#p=p1&mode=shop&fid=' +
                floorID +
                '&searchType=3&searchVal=' +
                result[i].ID
            }
            if (result[i].ShopMode == 2) {
              result[i].iconAddress = ''
            }
            result[i].dataHref =
              $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].ID
            if (
              result[i].PromotionInfo &&
              result[i].PromotionInfo.length > 0
            ) {
              result[i].pInfo = result[i].PromotionInfo.split('<br />')
            }
            if (result[i].Logo) {
              result[i].logoURL = common.formatImgUrl(
                result[i].Logo,
                160,
                160
              )
            } else {
              result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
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
      success(res) {
        if (res.confirm) {
          wx.removeStorage({
            key: 'shopSearch' + $mid,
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
      successCallback: function (res) {
        that.setData({
          hiddenShopWrap: true, //是否隐藏内容主体
          hiddenHispanel: false, //是否隐藏搜索
        })

        if (res != null && res.d != null && res.d.length > 0) {
          var result = res.d
          for (var i = 0; i < result.length; i++) {
            result[i].Address =
              (!common.isNullOrEmpty(result[i].BlockName)
                ? result[i].BlockName
                : '') +
              (!common.isNullOrEmpty(result[i].FloorName)
                ? result[i].FloorName
                : '') +
              ' ' +
              (!common.isNullOrEmpty(result[i].DoorNo)
                ? result[i].DoorNo
                : '')
            result[i].dataURL =
              $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].ID
          }
          that.setData({
            searchListData: result,
          })
        }
      },
      errorCallback: function (res) {
        console.log('errorCallback = ' + JSON.stringify(res))
      },
    })
  },

  /**
   * 将搜索结果保存到本地
   */
  setLocalShopSearch: function (e) {
    var listOld = []
    var listNew = []

    try {
      const value = wx.getStorageSync('shopSearch' + $mid)
      if (value) {
        listOld = JSON.parse('[' + value + ']')
      }

      var id = e.currentTarget.dataset.id,
        name = e.currentTarget.dataset.name,
        subcategory = e.currentTarget.dataset.subcategory,
        address = e.currentTarget.dataset.address,
        url = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + id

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
        key: 'shopSearch' + $mid,
        data: str.substr(1).substr(0, str.length - 2),
      })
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
      if (item.Code === key) {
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
   * 获取楼层数据
   */
  getFloorData: function () {
    var that = this
    if (!this.data.firColData.length && !this.data.onlyFloorData.length) {
      var postData = {
        MallID: $mid,
      }

      common.invokeAPI($Domain_Home_API + 'shop/GetBlockAndFloor', postData, {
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
          console.log('errorCallback = ' + JSON.stringify(res))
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
        $Domain_Home_API + 'shop/GetListMallCategory',
        postData,
        {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var defCateUrl =
              'https://i1.mallcoo.cn/mc/0bf298f5-0e94-4bd3-bc67-4822416a2fe0_60x60_1_0_0.png'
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
          errorCallback: function (res) {
            console.log('errorCallback = ' + JSON.stringify(res))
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
        $Domain_Home_API + 'MallConfig/GetByMallID',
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
                hotitemObj.hotpic = common.formatImgUrl(shopConfigExt.BranWallPhoto)
              } else {
                hotitemObj.hotpic = 'https://i1.mallcoo.cn/sp_mall/64gae204-4a1f-438c-b9cf-764df583c2ed.png'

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
                item.url =
                  $Domain_Home_WebSite +
                  $mid +
                  '/shop/detail?id=' +
                  shopConfigExt.RecommendShopList[i].ID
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
            console.log('errorCallback = ' + JSON.stringify(res))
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
}));