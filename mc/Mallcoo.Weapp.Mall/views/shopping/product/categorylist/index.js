const master = require('../../../../utils/app/master.js')
const common = require('../../../../utils/common.js')
const api = require('../../../../utils/config/api.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      isIphoneX: getApp().globalData.isIphoneX || false,
      searchHistoryData: [], //搜索历史
      searchEnd: true, //搜索结果是否有商品
      categoryData: [], //分类数据左侧
      currentTab: 0, //当前选中
      searchList: [], //搜索列表
      categoryDataList: [], //分类内容数据
      tabbarList: [],
      recommendData: {}, //推荐位
      cancleName: '取消',
      nosearchdata: false, //搜索时候无数据展示
      isfixedsearch: false, //固定搜索头
      searchHeight: 0,
      windowHeight: getApp().globalData.windowHeight - (getApp().globalData.statusBarHeight + 44),
      SearchDefault: '搜索好物、旺铺', //搜索默认文案
    },
    handleRefresh() {
      this.getSearchHeight()
      this.getCategory()
      this.pullDownComponent.loadingStatus(3, false)
    },
    handleLoadMore() {},
    //搜索
    bindlinkto() {
      var url = this.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/search'
      common.goRoutePage(url)
    },

    getSearchHeight() {
      let that = this
      const query = wx.createSelectorQuery()
      query
        .select('#searchbox')
        .boundingClientRect(function(res) {
          if (!common.isNullOrEmpty(res)) {
            that.setData({
              searchHeight: res.height,
            })
          }
        })
        .exec()
    },

    //监听页面滚动
    pageScroll(e) {
      var topheight = 'top:' + getApp().globalData.statusBarHeight + 'px'
      var barheight = getApp().globalData.statusBarHeight + 44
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
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.closepal()
      let shareUrl = this.shareUrl

      return {
        title: getApp().globalData.jifen + '商城',
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      this.closepal()
      return {
        title: getApp().globalData.jifen + '商城',
      }
    },

    onLoad: function() {
      let self = this
      self.pullDownComponent = this.selectComponent('#pulldown')
      self.getSearchHeight()
      self.getCategory()
      this.getSeachConfig() //获取搜索placeholder 默认文案

      // self.getBottomMenu()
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

    // 获取底部菜单
    getBottomMenu: function() {
      var self = this
      var domain = getApp().globalData.domain
      var postData = {
        MallID: getApp().globalData.mallId,
        PageType: 5,
        Platform: 0,
      }
      common.invokeAPI(domain + 'a/liteapp/api/lapp/gethomepage', postData, {
        successCallback: function(res) {
          var data = JSON.parse(res.d).Page.BottomMenu
          for (var i = 0; i < data.ItemList.length; i++) {
            data.ItemList[i].name = data.ItemList[i].Name
            data.ItemList[i].icon = 'icon3-tabbar-' + (i + 1)
            data.ItemList[i].icon_selected = 'icon3-tabbar-' + String(i + 1) + String(i + 1)
            data.ItemList[i].src = data.ItemList[i].Url
          }
          self.setData({
            tabbarList: data.ItemList,
          })
        },
        errorCallback: function() {
          self.setData({
            tabbarList: [
              {
                name: '首页',
                icon: 'icon3-tabbar-1',
                icon_selected: 'icon3-tabbar-11',
                src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/Home/Index',
              },
              {
                name: '分类',
                icon: 'icon3-tabbar-2',
                icon_selected: 'icon3-tabbar-22',
                src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/CategoryList',
              },
              {
                name: '购物车',
                icon: 'icon3-tabbar-3',
                icon_selected: 'icon3-tabbar-33',
                src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/user/shoppingcart',
              },
              {
                name: '我的订单',
                icon: 'icon3-tabbar-4',
                icon_selected: 'icon3-tabbar-44',
                src: self.domain + 'a/shopping/' + getApp().globalData.mallId + '/order/list',
              },
              {
                name: '个人中心',
                icon: 'icon3-tabbar-5',
                icon_selected: 'icon3-tabbar-55',
                src: self.domain + 'a/user/' + getApp().globalData.mallId + '/center',
              },
            ],
          })
        },
        retryCount: 2,
      })
    },

    // 获取分类数据
    getCategory: function() {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'Category/GetParentCategoryList?_mid=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d != null) {
              var datalist = res.d
              self.getcategoryData(datalist[0].ID, datalist[0].Name)
              for (var i in datalist) {
                if (common.isNullOrEmpty(datalist[i].Picture)) {
                  datalist[i].Picture = ''
                } else {
                  datalist[i].Picture = common.formatImgUrl(datalist[i].Picture, 524 * 2, 360 * 2, 1, 80, 'png')
                }
                if (!common.isNullOrEmpty(datalist[i].SysfunctionResUrl)) {
                  datalist[i].url = datalist[i].SysfunctionResUrl
                } else {
                  datalist[i].url = ''
                }
              }
              self.setData({
                categoryData: datalist,
              })
            }
          },
        }
      )
    },
    // 获取分类数据右侧
    getcategoryData: function(parentid, parentName) {
      let self = this
      common.invokeAPI(
        api.ApiRootUrl_Shopping + 'Category/GetChildrenCategoryList?_mid=' + getApp().globalData.mallId + '&parentID=' + parentid,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d != null) {
              var datalist = res.d
              for (var i in datalist) {
                datalist[i].Picture = common.formatImgUrl(datalist[i].Picture, 210, 210, 1, 80, 'png')
                var url = ''
                if (datalist[i].IsSupportJumpOtherUrl) {
                  datalist[i].url = datalist[i].SysfunctionResUrl
                } else {
                  datalist[i].url =
                    self.domain +
                    'a/shopping/' +
                    getApp().globalData.mallId +
                    '/product/list?cateID=' +
                    datalist[i].ID +
                    '&parentID=' +
                    parentid +
                    '&parentName=' +
                    parentName
                }
              }
              self.setData({
                categoryDataList: datalist,
              })
            }
          },
        }
      )
    },
    //切换左侧分类
    checkmenu: function(event) {
      var cur = event.currentTarget.dataset.current
      var categoryDataId = this.data.categoryData[cur].ID
      var parentName = this.data.categoryData[cur].Name
      this.setData({
        currentTab: cur,
        categoryDataList: [],
        //categoryDataList: categoryDataList,
      })
      this.getcategoryData(categoryDataId, parentName)
    },

    // 跳转
    redirectTo: function(e) {
      let url = e.currentTarget.dataset.url
      //一级页redirectTo
      if (url == this.data.tabbarList[0].src) {
        common.goRoutePage(url, 'redirectTo')
      } else {
        common.goRoutePage(url)
      }
    },
  })
)
