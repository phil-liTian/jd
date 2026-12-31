// components/mc-head/mc-head.js

const app = getApp()
const common = require('../../utils/common.js')

Component({
  properties: {
    data: {
      type: Object,
      value: {},
      observer: function(val) {
        this.setData({
          message: val
        })
      }
    }

  },

  data: {
    statusBarHeight: app.globalData.statusBarHeight,
    navigationBarHeight: app.globalData.statusBarHeight + 44,
    leftArr: [],
    rightArr: [],
    hidden: false,
    tableData: [],
    loading: false,
    pageIndex: 0,
    isAll: false,
    topArr: [], //分类列表
    currentId: 0, //当前分类id
    cateArr: [], //一级分类列表
    parentCategoryID: 0,//一级分类ID
    sid:0,//当前店铺ID
    isChange: false,
    showtab: true,
    linecolumn:'',
    showType:'',
    windowHeight: app.globalData.windowHeight,
    ShoppingChoiseClassify: '',

    isMore: false,
    categroyTitle: '',
    moreUrl: '',
    imgw: '330rpx',
    imgh: '330rpx',
    tableLines: 0,
    tableLineh: 556,

    showTitle: 0, //显示标题
    showTitleType: 0, //标题样式：0、无；1、一个标题；2、多个标题切换
    showMore: true, //显示更多
    showListType: 1, // 1 一列 2 两列 3 三列
    showListStyle: 1, // 1 平铺 2 滑动
    showListLine: 1, // 显示行数
    showListNumber: 12, // 展示列表个数
    showListItemStyle: {
      name: true,
      sale: true,
      color: '#f5a623',
      line: true,
      tips: true,
      button: true,
      buttonPic: ''
    },
    ID: null,
    modelHeight: 100,
    message: {}
  },

  methods: {
    _click(e) {
      let that = this
      let id = e.currentTarget.dataset.id
      let type = e.currentTarget.dataset.type
      if (id == this.data.currentId || this.data.loading) {
        return
      }
      this.setData(
        {
          currentId: id,
          pageIndex: 0,
          isAll: false,
          isChange: true,
          tableData: [],
        }
      )
      if(type == 1) {
        that.getProductList(id)
      }else if(type == 2) {
        that.GetList(id)
      }
    },
    //跳转链接
    gotoPage(e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    getCates(list) {
      if(!list || !list.length) return;
      list.sort(function(a, b) {return a.Rank - b.Rank})
      let that = this;
      let api = require('../../utils/config/api.js');
      common.invokeAPI(`${api.ApiRootUrl_Shopping}category/GetCategoriesName`,
        {
          "MallId": getApp().globalData.mallId,
          "CategoryIds": list.map(m => {
            return {
              CategoryId: m.CategoryID,
              CategoryType: m.CategoryType
            }
          })
        }, {
          successCallback(res) {
            if(res && res.d && res.d.length) {
              let arr = []
              list.forEach(f => {
                let item = res.d.find(e => e.CategoryId === f.CategoryID)
                if(item) {
                  arr.push({...item, ShowCategoryName: f.ShowCategoryName})
                }
              });
              if(that.data.showTitle && that.data.showTitleType == 1) {
                let _moreUrl = ''
                if(arr[0].CategoryType == 1) {
                  _moreUrl = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/list?cateID=${arr[0].CategoryId}`
                }else if(arr[0].CategoryType == 2) {
                  _moreUrl = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/chosen/List?cid=${arr[0].CategoryId}`
                }
                that.setData({
                  categroyTitle: arr[0].ShowCategoryName || arr[0].CategoryName,
                  moreUrl: _moreUrl
                })
              }
              if(that.data.showTitle && that.data.showTitleType == 2) {
                that.setData({
                  topArr: arr,
                  currentId: arr[0].CategoryId
                })
              }

              if(arr[0].CategoryType == 1) {
                that.getProductList(arr[0].CategoryId)
              }else if(arr[0].CategoryType == 2) {
                that.GetList(arr[0].CategoryId)
              }
            }
          },
        }
      )
    },
    // 精选分类
    getProductList(id) {
      let that = this;
      var api = require('../../utils/config/api.js');
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Product/GetProductList?_mid=${getApp().globalData.mallId}`, {
        "categoryId": id,
        "ps": that.data.showListNumber,
        "pi": 1
      }, {
          successCallback(res) {
            if (res.d) {
              let data = res.d.ProducList
              if (!data || data.length == 0) {
                if (!that.data.isChange) {
                  that.setData({
                    isAll: true,
                    loading: false,
                  })
                } else {
                  that.setData({
                    isAll: true,
                    loading: false,
                    tableData: [],
                    leftArr: [],
                    rightArr: [],
                    isChange: false,
                    ProductDisplayStyle:that.data.ProductDisplayStyle
                  })
                }
                return
              }
              if (data) {
                data = data.filter((f, i) => i < 12)
                let goodsIds = [];
                data.map(item => {
                  item.Photo = common.formatImgUrl(
                    item.PhotoDefault.replace(/\/\/i1.mallcoo.cn/g, '')
                  )
                  item.url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ID}`
                  item.Title = item.Name
                  item.Point = item.Bonus
                  goodsIds.push(item.ID);
                  item.ProductId = item.ID
                })
                if (that.data.isChange) {
                  that.data.tableData = []
                }
               
               
                if (that.data.showListStyle == 2) {
                  common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProducList).then((res) => {
                    that.setData({
                      tableData: data,
                      loading: false,
                      isChange: false,
                      tableLines: Math.ceil(data.length / (that.data.showListLine * that.data.showListType))
                    })
                  });
                 
                } else {
                  that.setData({
                    tableData: data,
                    loading: false,
                    isChange: false,
                  })
                }
              }
            } else {
              //错误
            }
          },
        }
      )
    },
    // 聚合分类
    GetList(id) {
      let that = this;
      var api = require('../../utils/config/api.js');
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Chosen/GetList?_mid=${getApp().globalData.mallId}&cid=${id}`, {
        
      }, {
          successCallback(res) {
            if (res.d) {
              let data = res.d.ProductList
              if (!data || data.length == 0) {
                if (!that.data.isChange) {
                  that.setData({
                    isAll: true,
                    loading: false,
                  })
                } else {
                  that.setData({
                    isAll: true,
                    loading: false,
                    tableData: [],
                    leftArr: [],
                    rightArr: [],
                    isChange: false,
                    ProductDisplayStyle:that.data.ProductDisplayStyle
                  })
                }
                return
              }
              if (data) {
                let goodsIds = [];
                data = data.filter((f, i) => i < that.data.showListNumber)
                data.map(item => {
                  item.Photo = common.formatImgUrl(
                    item.Photo.replace(/\/\/i1.mallcoo.cn/g, '')
                  )
                  goodsIds.push(item.ItemID);
                  item.ProductId = item.ItemID
                  item.url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ItemID}`
                  
                })
                if (that.data.isChange) {
                  that.data.tableData = []
                }
               
               
                if (that.data.showListStyle == 2) {
                  common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProductList).then((res) => {
                    that.setData({
                      tableData: data,
                      loading: false,
                      isChange: false,
                      tableLines: Math.ceil(data.length / (that.data.showListLine * that.data.showListType))
                    })
                  });
                  
                } else {
                  that.setData({
                    tableData: data,
                    loading: false,
                    isChange: false,
                  })
                }
                
              }
            } else {
              //错误
            }
          },
        }
      )
    },
    //图片加载
    imgLoad(e) {
      var allLoad = true
      var that = this
      //校验是否加载完毕
      if (allLoad) {
        wx.createSelectorQuery().in(that)
        .select(`#leftrow-${that.data.ID}-0`)
        .boundingClientRect(rect => {
          if (rect != null) {
            that.setData({
              modelHeight: rect.height+20
            })
          }
        })
        .exec()
      }
    },
  },
  lifetimes: {
    ready() {
      this.setData({ jifen: getApp().globalData.jifen })
      var val = this.data.message
      this.setData({
        showTitle: val.IsShowTitle,
        showTitleType: val.TitleStyle,
        showMore: val.IsOpenMore,
        showListType: val.StyleChoise,
        showListStyle: val.ShowEffect,
        showListLine: val.ShowLineCount,
        showListNumber: val.ShowGoodsCount,
        showListItemStyle: {
          name: val.IsShowGoodsName,
          sale: val.IsShowGoodsPrice,
          color: val.GoodsPriceColor,
          line: val.IsShowScribingPrice,
          tips: val.IsShowDiscountTab,
          button: val.IsShowButton,
          buttonPic: val.ButtonImg ? common.formatImgUrl(val.ButtonImg) : ''
        },
        ID: val.ID
      })
      this.getCates(val.GoodsCategoryItems)
      if(val.StyleChoise == 1) {
        this.setData({
          imgw: '180rpx',
          imgh: '180rpx',
          tableLineh: 260
        })
      }else if(val.StyleChoise == 3) {
        this.setData({
          imgw: '212rpx',
          imgh: '212rpx',
          tableLineh: 440
        })
      }
    },
  },
})
