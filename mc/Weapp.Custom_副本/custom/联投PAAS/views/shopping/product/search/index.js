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
      showPlaceholder: true, //是否显示placeholder
      txtInput: '', //搜索框內容
      isfocus: true, //是否聚焦
      showSearchPage: true, //显示搜索页面
      searchHistoryData: [], //搜索历史
      searchEnd: true, //搜索结果是否有商品
      tabbarList: [],
      cancleName: '取消',
      nosearchdata: false, //搜索时候无数据展示
      storageKey: 'shoppingproductlistSearch', //保存到本地的key，有商户id的时候保存为shoppingproductlistShopIDSearch 没有商户id 的时候保存为 shoppingproductlistSearch
      searchList: [],
      placeHolder: '',
      recomendList: [],
      searchtype: '0', // 1表示外卖
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      this.closepal()
      let shareUrl = this.shareUrl

      return {
        title: '积分商城',
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: '积分商城',
      }
    },

    onShow: function(options) {
      this.searchHistoryList()
    },
    onHide: function() {
      let self = this
      //self.setData({
      //showSearchPage: false,
      //showPlaceholder: true,
      //txtInput: '',
      //cancleName: '取消',
      // isfocus: true,
      //showSearchPage: true,
      //})
    },
    onLoad: function(options) {
      this.setData({
        searchtype: options?.searchtype || '0',
        shopID: common.isNullOrEmpty(options.shopID) ? 0 : options.shopID,
        jumpType: options.jumpType || '', // 1:首页精选推荐跳转到商品列表页(需要过滤出精选商品)
      })
      if (this.data.shopID > 0) {
        this.setData({
          storageKey: 'shoppingproductlistShopIDSearch' + this.data.shopID,
          placeHolder: '搜索好物',
        })
      } else {
        this.setData({
          placeHolder: '搜索好物、旺铺',
        })
      }
      let self = this
      this.setData({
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
      this.getRecomendData()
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
                placeHolder: res.d.SearchDefault,
              })
            }
          },
        }
      )
    },
    getRecomendData() {
      let self = this
      var url = api.ApiRootUrl_Shopping + 'Template/GetFocusPhoto?_mid=' + getApp().globalData.mallId + '&fptype=3'
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res != null && res.d != null) {
              var data = res.d.PhotoInfoList
              for (var i in data) {
                data[i].sharePhoto = common.formatImgUrl(data[i].Photo, 300, 240, 1, 80, 'jpg')
                data[i].Photo = common.formatImgUrl(data[i].Photo, 710, 220, 0, 80, 'jpg')
                var url = data[i].Url
                if (data[i].TargetPageType == 1) {
                  //商品列表
                  url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=' + data[i].CategoryID + '&parentName=' + data[i].Name
                } else if (data[i].TargetPageType == 2) {
                  //商品详情
                  url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data[i].ActivityID
                }
                data[i].Url = url
              }
              self.setData({
                recomendList: data,
              })
            } else {
              self.setData({
                recomendList: [],
              })
            }
          },
        }
      )
    },
    // 获取搜索历史数据
    getHistory: function() {
      // this.setData({
      //   searchHistoryData: historyData.data,
      // })
    },
    //输入框聚焦
    bindfocus: function() {
      // this.searchHistoryList();
      this.setData({
        hiddenHispanel: false,
        showSearchPage: true,
        searchEnd: true,
      })
    },
    // 输入框失去焦点
    bindblur: function() {
      this.setData({
        //showPlaceholder: false,
        searchEnd: false,
      })
    },
    // 键盘输入触发
    bindinput: function(event) {
      var txtInput = event.detail.value
      let ishow = true
      var cancleName = '取消'
      if (txtInput) {
        ;(ishow = false), (cancleName = '搜索')
      }
      this.setData({
        showPlaceholder: ishow,
        txtInput: txtInput,
        cancleName: cancleName,
        searchList: [],
      })
      //this.suggestJS();
      this.smartSearch()
    },

    // 点击完成触发
    bindconfirm: function() {
      let self = this
      var searchEnd = false
      common.saAddEventArg({
        eventarg: 'DSSearchKeywords',
        refid: '',
        reftit: self.data.txtInput,
        tap: 'bindconfirm',
      })
      self.reachBtn()

      setTimeout(function() {
        self.setData({
          searchEnd: searchEnd,
          searchList: [],
        })
      }, 1000)
    },
    //取消
    cancel: function() {
      if (this.data.showPlaceholder) {
        this.setData({
          txtInput: '',
          isfocus: false,
          showPlaceholder: true,
          showSearchPage: false,
        })
        wx.navigateBack({
          delta: 1,
        })
      } else {
        this.reachBtn()
        common.saAddEventArg({
          eventarg: 'DSSearchKeywords',
          refid: '',
          reftit: this.data.txtInput,
          tap: 'cancel',
        })

        // setTimeout(function(){
        // 	this.setData({
        // 		//showPlaceholder: true,
        // 		searchList: [],
        // 	})
        // },1000)
      }
    },
    //清空搜索内容
    clearSearch: function() {
      this.setData({
        txtInput: '',
        isfocus: true,
        showPlaceholder: true,
        cancleName: '取消',
        hiddenHispanel: false,
        showSearchPage: true,
        searchEnd: true,
      })
      // this.bindfocus()
    },
    //清空历史搜索
    clearHistory: function() {
      var that = this
      wx.removeStorage({
        key: that.data.storageKey + getApp().globalData.mallId,
        success: function(res) {
          that.searchHistoryList()
        },
      })
    },
    /**
     * 显示主体内容
     */
    showShopWrap: function() {
      this.setData({
        txtInput: '',
        // isfocus: false,
        showPlaceholder: true,
        showSearchPage: false,
      })
    },
    /**
     *确认按钮
     */
    reachBtn: function() {
      let self = this
      var listOld = []
      var listNew = []

      var str = self.data.txtInput
      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
      } else {
        var v = str
      }
      var url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/searchresult/list?txtInput=' + str + `&searchtype=${self.data.searchtype}`
      if (this.data.shopID > 0) {
        url = url + '&shopID=' + self.data.shopID
      }
      if (self.data.jumpType) {
        url = url + '&jumpType=' + self.data.jumpType
      }
      common.goRoutePage(url)
      try {
        const value = wx.getStorageSync(self.data.storageKey + getApp().globalData.mallId)
        if (value) {
          listOld = JSON.parse('[' + value + ']')
        }
        var id = '',
          name = str
        var url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/searchresult/list?txtInput=' + str
        if (this.data.shopID > 0) {
          url = url + '&shopID=' + self.data.shopID
        }
        if (self.data.jumpType) {
          url = url + '&jumpType=' + self.data.jumpType
        }
        var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`
        listNew.push(JSON.parse(itemStr))
        if (listOld.length) {
          for (var i in listOld) {
            if (listOld[i].Name != name && i < 9) {
              listNew.push(listOld[i])
            }
            // listNew.push(listOld[i]);
            // if (i >= 9) {
            // 	return false;
            // }
          }
        }
        var str = JSON.stringify(listNew)
        wx.setStorage({
          key: self.data.storageKey + getApp().globalData.mallId,
          data: str.substr(1).substr(0, str.length - 2),
        })
      } catch (e) {
        console.log(e)
      }
    },
    /**
     * 查询搜索结果
     */
    suggestJS: function(str) {
      var that = this
      var str = that.data.txtInput
      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
      } else {
        var v = str
      }
      if (v != '') {
      } else {
        this.searchHistoryList()
        return
      }
      var url =
        api.ApiRootUrl_Shopping +
        'Product/GetList?_mid=' +
        getApp().globalData.mallId +
        '&categoryId=-1' +
        '&typeId=1' +
        '&pi=1' +
        '&ps=100' +
        '&pNameLike=' +
        v
      if (this.data.shopID > 0) {
        url = url + '&_sid=' + that.data.shopID
      }
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d.ProducList != null && res.d.ProducList.length > 0) {
              var list = []
              for (var i = 0; i < res.d.ProducList.length; i++) {
                var data = res.d.ProducList[i]
                var urlold = 'i1.mallcoo.cn/'
                var url = data.PhotoDefault
                if (url.indexOf(urlold) != -1) {
                  url = url.substring(url.indexOf(urlold) + urlold.length)
                }
                //data.img = common.formatImgUrl(url, 165, 165, 1, 100, 'png');
                data.pageurl = that.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + '&sid=' + data.ShopID
                list.push(data)
              }
              var pageIndex = ++that.data.pageindex
              that.setData({
                searchList: list,
                nosearchdata: false,
              })
            } else {
              that.setData({
                nosearchdata: true,
              })
            }
          },
          errorCallback: function(res) {
            that.setData({
              nosearchdata: true,
            })
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        }
      )
    },

    smartSearch: function() {
      var that = this
      var str = that.data.txtInput
      if (typeof str != undefined && !common.isNullOrEmpty(str)) {
        var v = decodeURI(str.replace(/(^\s*)|(\s*$)/g, '')) //清空输入文本的两侧空格
      } else {
        var v = str
      }
      if (v != '') {
      } else {
        this.searchHistoryList()
        return
      }
      var url =
        api.ApiRootUrl_Shopping +
        'SmartSearch/SmartSearch?_mid=' +
        getApp().globalData.mallId +
        '&categoryId=-1' +
        '&pi=1' +
        '&ps=100' +
        '&pNameLike=' +
        v +
        '&sourceType=' +
        (this.data.jumpType ? 4 : this.data.searchtype)

      if (this.data.shopID > 0) {
        url = url + '&_sid=' + that.data.shopID
      }
      common.invokeAPI(
        url,
        {},
        {
          successCallback: function(res) {
            if (res.m == 1 && res.d.SearchList != null && res.d.SearchList.length > 0) {
              var list = []
              for (var i = 0; i < res.d.SearchList.length; i++) {
                var data = res.d.SearchList[i]
                let type = data.SearchResultType
                if (type == 1) {
                  data.pageurl = that.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID
                } else {
                  data.pageurl =
                    that.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/list?cateID=""' + '&parentName=' + data.Name + '&shopID=' + data.ID
                }
                list.push(data)
              }
              that.setData({
                searchList: list,
                nosearchdata: false,
              })
            } else {
              that.setData({
                nosearchdata: true,
              })
            }
          },
          errorCallback: function(res) {
            that.setData({
              nosearchdata: true,
            })
            console.log('errorCallback = ' + JSON.stringify(res))
          },
        }
      )
    },

    /**
     * 将搜索结果保存到本地
     */
    setLocalShopSearch: function(e) {
      var listOld = []
      var listNew = []
      var self = this
      var data = e.currentTarget.dataset.url
      var url = data.pageurl
      // self.suggestJS();

      // setTimeout(function(){
      // 	self.setData({
      // 		//showSearchPage: false,
      // 	    showPlaceholder: true,
      // 		txtInput: '',
      // 		cancleName: '取消',
      // 		isfocus: true,
      // 		showSearchPage: true,
      // 	})
      // },1000)

      try {
        const value = wx.getStorageSync(self.data.storageKey + getApp().globalData.mallId)
        if (value) {
          listOld = JSON.parse('[' + value + ']')
        }

        var id = data.ID,
          name = data.Name,
          //url = self.domain + 'a/shopping/' + getApp().globalData.mallId + '/product/detail?id=' + data.ID + "&sid=" + data.ShopID
          url = data.pageurl
        var itemStr = `{"ID":"${id}","Name":"${name}","url": "${url}"}`

        var json = {}
        json.ID = id
        json.searchKey = self.data.txtInput
        json.Name = name
        json.url = url
        listNew.push(json)
        if (listOld.length) {
          for (var i in listOld) {
            if (listOld[i].ID == id) {
              common.goRoutePage(url)
              return false
            }
            listNew.push(listOld[i])
            if (i >= 9) {
              common.goRoutePage(url)
              return false
            }
          }
        }
        var str = JSON.stringify(listNew)
        wx.setStorage({
          key: self.data.storageKey + getApp().globalData.mallId,
          data: str.substr(1).substr(0, str.length - 2),
        })
      } catch (e) {
        console.log(e)
      }
      common.goRoutePage(url)
    },
    /**
     * 查询搜索记录
     */
    searchHistoryList: function() {
      var that = this
      try {
        const value = wx.getStorageSync(that.data.storageKey + getApp().globalData.mallId)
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

    gonextpage: function(e) {
      let self = this
      var url = e.currentTarget.dataset.url
      common.goRoutePage(url)
      setTimeout(function() {
        self.setData({
          //showSearchPage: false,
          //showPlaceholder: true,
          txtInput: '',
        })
      }, 1000)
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
