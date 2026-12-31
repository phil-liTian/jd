// components/mc-head/mc-head.js
const baseBehavior = require('../../utils/behavior/baseBehavior.js')
const app = getApp()
const common = require('../../utils/common.js')

Component({
  properties: {
    data: {
      type: Object,
      value: {},
      observer: function (val) {
        this.setData({
          message: val,
        })
      },
    },
    ua_page: {
      type: String,
      value: '',
    },
    idx: {
      type: Number,
      value: 0,
    },

  },

  /**
   * 组件混入
   */
  behaviors: [baseBehavior],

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
    topArr: [], // 分类列表
    currentId: 0, // 当前分类id
    currentIndex: 0, // 当前分类高亮
    cateArr: [], // 一级分类列表
    parentCategoryID: 0,// 一级分类ID
    sid:0,// 当前店铺ID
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

    showTitle: 0, // 显示标题
    showTitleType: 0, // 标题样式：0、无；1、一个标题；2、多个标题切换
    showMore: true, // 显示更多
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
      buttonPic: '',
    },
    ID: null,
    modelHeight: 100,
    message: {},
    ProductDataSource: 2,
    dateNow: null,
    timeDiff: null,
    intervalStarted: false,
    setTimeInterval: null,
    IsShowCountDown: false,
    currentSwiper: 0,
  },

  methods: {
    _click (e) {
      let that = this
      let id = e.currentTarget.dataset.id
      let index = e.currentTarget.dataset.index
      let type = e.currentTarget.dataset.type
      if (`${id}-${index}` == this.data.currentIndex || this.data.loading) {
        return
      }
      this.setData(
        {
          currentId: id,
          currentIndex: `${id}-${index}`,
          pageIndex: 0,
          isAll: false,
          isChange: true,
          // tableData: [],
          currentSwiper: 0,
        }
      )
      
      if (this.data.ProductDataSource === 1) {
        this.getTuanList(id, [])
        this.setData({
          moreUrl: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index?cid=${id || 0}`,
        })
      } else {
        if(type == 1) {
          that.getProductList(id)
          this.setData({
            moreUrl:  `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/list?cateID=${id}`,
          })
        }else if(type == 2) {
          that.GetList(id)
          this.setData({
            moreUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/chosen/List?cid=${id}`,
          })
        }
      }
      
    },
    // 跳转链接
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    getCates (list) {
      if(!list || !list.length) return
      list.sort(function (a, b) {return a.Rank - b.Rank})
      let that = this
      let api = require('../../utils/config/api.js')
      common.invokeAPI(`${api.ApiRootUrl_Shopping}category/GetCategoriesName`,
        {
          'MallId': getApp().globalData.mallId,
          'CategoryIds': list.map(m => {
            return {
              CategoryId: m.CategoryID,
              CategoryType: m.CategoryType,
            }
          }),
        }, {
          successCallback (res) {
            if(res && res.d && res.d.length) {
              let arr = []
              list.forEach(f => {
                let item = res.d.find(e => e.CategoryId === f.CategoryID)
                if(item) {
                  arr.push({...item, ShowCategoryName: f.ShowCategoryName})
                }
              })
              if(that.data.showTitle && that.data.showTitleType == 1) {
                let _moreUrl = ''
                if(arr[0].CategoryType == 1) {
                  _moreUrl = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/list?cateID=${arr[0].CategoryId}`
                }else if(arr[0].CategoryType == 2) {
                  _moreUrl = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/chosen/List?cid=${arr[0].CategoryId}`
                }
                that.setData({
                  categroyTitle: arr[0].ShowCategoryName || arr[0].CategoryName,
                  moreUrl: _moreUrl,
                })
              }
              if(that.data.showTitle && that.data.showTitleType == 2) {
                that.setData({
                  topArr: arr,
                  currentId: arr[0].CategoryId,
                  currentIndex: `${arr[0].CategoryId}-${0}`,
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
    getProductList (id) {
      let that = this
      var api = require('../../utils/config/api.js')
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Product/GetProductList?_mid=${getApp().globalData.mallId}`, {
        'categoryId': id,
        'ps': that.data.showListNumber,
        'pi': 1,
      }, {
          successCallback (res) {
            if (res.d) {
              let data = res.d.ProducList
              that.setData({
                showMore: data?.length >= that.data.showListNumber,
              })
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
                    ProductDisplayStyle:that.data.ProductDisplayStyle,
                  })
                }
                return
              }
              if (data) {
                data = data.filter((f, i) => i < 12)
                let goodsIds = []
                data.map(item => {
                  item.Photo = common.formatImgUrl(
                    item.PhotoDefault.replace(/\/\/i1.mallcoo.cn/g, ''), 330, 330, 1, 100, '_raw'
                  )
                  item.url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ID}`
                  item.Title = item.Name
                  item.Point = item.Bonus
                  goodsIds.push(item.ID)
                  item.ProductId = item.ID
                })
                if (that.data.isChange) {
                  that.data.tableData = []
                }
                res.d.ProducList[0].showGoodsLable = that.data.showListType == 2 ? true : false
                common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProducList).then((res) => {
                  that.setData({
                    tableData: data,
                    loading: false,
                    isChange: false,
                    tableLines: that.data.showListStyle == 2 ? Math.ceil(data.length / (that.data.showListLine * that.data.showListType)) : 0,
                  })
                })
              }
            } else {
              // 错误
            }
          },
        }
      )
    },
    // 聚合分类
    GetList (id) {
      let that = this
      var api = require('../../utils/config/api.js')
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Chosen/GetList?_mid=${getApp().globalData.mallId}&cid=${id}`, {
        
      }, {
          successCallback (res) {
            if (res.d) {
              let data = res.d.ProductList
              that.setData({
                showMore: data?.length >= (that.data.showListNumber || 6),
              })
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
                    ProductDisplayStyle:that.data.ProductDisplayStyle,
                  })
                }
                return
              }
              if (data) {
                const _ProductCategoryList = res.d.ProductCategoryList
                let goodsIds = []
                data = data.filter((f, i) => i < that.data.showListNumber)
                data.map(item => {
                  item.Photo = common.formatImgUrl(item.Photo, 330, 330, 1, 100, '_raw')
                  goodsIds.push(item.ItemID)
                  item.ProductId = item.ItemID
                  item.url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ItemID}`
                  let ProductCategory = _ProductCategoryList.find(f => f.ID === item.CategoryID)
                  item.Photo_Decorate = ProductCategory && ProductCategory.Photo_Decorate ? common.formatImgUrl(ProductCategory.Photo_Decorate, 330, 330, 1, 100, '_raw') : ''
                })
                if (that.data.isChange) {
                  that.data.tableData = []
                }
                res.d.ProductList[0].showGoodsLable = that.data.showListType == 2 ? true:false
                common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProductList).then((res) => {
                  that.setData({
                    tableData: data,
                    loading: false,
                    isChange: false,
                    tableLines: that.data.showListStyle == 2 ? Math.ceil(data.length / (that.data.showListLine * that.data.showListType)) : 0,
                  })
                })
              }
            } else {
              // 错误
            }
          },
        }
      )
    },
    // 图片加载
    imgLoad (e) {
      var allLoad = true
      var that = this
      // 校验是否加载完毕
      if (allLoad) {
        setTimeout(() => {
          wx.createSelectorQuery().in(that)
          .select(`#leftrow-${that.data.ID}-0`)
          .boundingClientRect(rect => {
            if (rect != null) {
              that.setData({
                modelHeight: rect.height,
              })
            }
          })
          .exec()
        }, 500)
        
      }
    },
    getTuanList (id, list) {
      this.setData({
        loading: true,
      })
      const that = this
      if(list) {
        list.sort(function (a, b) {return a.Rank - b.Rank})
      }
      const _CategoryId = list && list.length ? list[0].CategoryID : 0
      const postData = {
        MallId: getApp().globalData.mallId,
        CategoryId: id || _CategoryId,
        PageIndex: 0,
        Count: that.data.showListNumber,
        DataSource: 10,
        QueryCategory: true,
        QueryListType: true,
      }
      let api = require('../../utils/config/api.js')
      common.invokeAPI(`${api.ApiRootUrl_Tuan}Tuan/List`, postData, {
          successCallback (res) {
            that.setData({
              loading: false,
            })
            if(res && res.m === 1) {
              that.setData({
                showMore: res?.d?.Tuans?.length >= that.data.showListNumber,
              })
              if(list && list.length) {
                let arr = []
                list.forEach(f => {
                  if(f.CategoryID === 0) {
                    arr.push({
                      ...f,
                      CategoryId: f.CategoryID,
                    })
                  }else {
                    let item = res.d.Categories.find(e => e.Id === f.CategoryID)
                    if(item) {
                      arr.push({...item, ShowCategoryName: f.ShowCategoryName || item.Name, CategoryId: f.CategoryID})
                    }
                  }
                })
                if(that.data.showTitle && that.data.showTitleType == 1) {
                  let _moreUrl = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index?cid=${arr.length ? arr[0].CategoryId:0}`
                  that.setData({
                    categroyTitle: arr.length?arr[0].ShowCategoryName:'',
                    moreUrl: _moreUrl,
                  })
                }
                if(that.data.showTitle && that.data.showTitleType == 2) {
                  that.setData({
                    topArr: arr,
                    currentId: id || ( arr.length ? arr[0].CategoryId : 0 ),
                    currentIndex: id ? (`${id}-${0}`) : ( arr.length ? `${arr[0].CategoryId}-${0}` : 0 ),
                  })
                }
                that.setData({
                  moreUrl: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index?cid=${arr.length?arr[0].CategoryId:0}`,
                })

              }
              
              let result = res.d
              let showSoldout = result.ShowSoldout
              let tuanListType
              let dateNow = +new Date(result.ServerTime * 1000)
              let timeDiff = Date.now() - dateNow
              that.setData({
                timeDiff: timeDiff,
                dateNow: dateNow,
              })
              if (result.TuanListType != null) {
                tuanListType = result.TuanListType
              }
              let data = res.d.Tuans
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
                    ProductDisplayStyle: that.data.ProductDisplayStyle,
                  })
                }
                return
              }
              if (data) {

                let list = []
                let goodsIds = []
                for (let i = 0; i < result.Tuans.length; i++) {
                  goodsIds.push(result.Tuans[i].Id)
                  let start = +new Date(result.Tuans[i].BeginTime * 1000) // 团购开始时间
                  let end = +new Date(result.Tuans[i].EndTime * 1000) // 团购结束时间
                  let type = result.Tuans[i].Type // 团购类型
                  const _image = result.Tuans[i].SmallImage || result.Tuans[i].BigImage
                  result.Tuans[i].Photo = common.formatImgUrl(_image, 330, 330, 1, 100, '_raw')

                  result.Tuans[i].url = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${result.Tuans[i].Id}` // 跳转链接
                  result.Tuans[i].start = start
                  result.Tuans[i].end = end

                  result.Tuans[i].showPriceOnly = true
                  if(result.Tuans[i].IsAllowScoreDeduct){
                    let json = {}
                    json.Text = `支持${that.data.jifen}抵扣`
                    json.Order = 0
                    json.Color = null
                    result.Tuans[i].Remarks.push(json)
                  }
                  if(result.Tuans[i].IsCompatFullScore){
                    result.Tuans[i].showPriceOnly = false
                    if(result.Tuans[i].Type == 2){
                      if(!result.Tuans[i].IsAllowScoreDeduct){
                        result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                      }else{
                        result.Tuans[i].payScore = result.Tuans[i].GroupPayScore
                        result.Tuans[i].payAmount = result.Tuans[i].GroupPayAmount
                        if(result.Tuans[i].IsAllowDynamicDeduct){
                          result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                          result.Tuans[i].payScore = 0
                        } 
                      }      
                    }else{
                      if(!result.Tuans[i].IsAllowDynamicDeduct && result.Tuans[i].IsAllowScoreDeduct){
                        result.Tuans[i].payScore = result.Tuans[i].TuanPayScore
                        result.Tuans[i].payAmount = result.Tuans[i].TuanPayAmount
                      }else{
                        result.Tuans[i].showPriceOnly = true
                      }              
                    }
                    if(result.Tuans[i].payAmount > 0){
                      result.Tuans[i].payment = `￥${result.Tuans[i].payAmount}`
                      if(result.Tuans[i].payScore > 0) {
                        result.Tuans[i].payment += `+${result.Tuans[i].payScore}${that.data.jifen}`
                      }
                    }else{
                      if(result.Tuans[i].payScore > 0) {
                        result.Tuans[i].payment = result.Tuans[i].payScore + that.data.jifen
                      }
                    }
                  }
                  result.Tuans[i].disabled = (showSoldout && result.Tuans[i].Stock == 0 && dateNow <= result.Tuans[i].end) || (dateNow > result.Tuans[i].end)
                  list.push(result.Tuans[i])
                }
                if (that.data.isChange) {
                  that.data.tableData = []
                }
               
               
                if (that.data.showListStyle == 2) {
                  that.setData({
                    _showSoldout: showSoldout,
                    tuanListType: tuanListType,
                    tableData: list,
                    loading: false,
                    isChange: false,
                    tableLines: Math.ceil(data.length / (that.data.showListLine * that.data.showListType)),
                  })
                  that.handleInterval()
                  
                } else {
                  that.setData({
                    _showSoldout: showSoldout,
                    tuanListType: tuanListType,
                    tableData: list,
                    loading: false,
                    isChange: false,
                  })
                  that.handleInterval()
                }
              }
            }
          },
        }
      )
    },
    // 处理定时器
    handleInterval: function () {
      if (this.data.tableData == null || this.data.tableData.length == 0) {
        return
      }
      if (this.data.intervalStarted) {
        return
      }
      this.setData({
        intervalStarted: true,
      })
      // todo 开启定时器
      this.timeInterval()
    },
  
    wen: function (leftTime) {
      let s = leftTime % 60
      let m = parseInt(leftTime / 60 % 60)
      let h = parseInt(leftTime / 3600 % 24)
  
      let ss = s < 10 ? (`0${s}`) : s
      let mm = m < 10 ? (`0${m}`) : m
      let hh = h < 10 ? (`0${h}`) : h
  
      let time = {
        hour: hh,
        minute: mm,
        second: ss,
      }
  
      return time
    },
  
    countDown: function () {
      let list = this.data.tableData
      let dateNow = this.data.dateNow
      if (list.length == 0)
        return
      let goodsIds = []
      for (var i in list) {
        goodsIds.push(list[i].Id)
        var tuan = list[i]
        if (dateNow < tuan.start) { // 团购未开始
          var leftTime = parseInt((tuan.start - dateNow) / 1000)
          var day = parseInt(leftTime / 3600 / 24)
          if (day == 0) { // 团购开始倒计时
            tuan.time = this.wen(leftTime)
          }
          tuan.day = day
        } else if (dateNow < tuan.end) { // 团购进行中
          var endTime = parseInt((tuan.end - dateNow) / 1000)
          var endday = parseInt(endTime / 3600 / 24)
          if (endday == 0) { // 团购开始倒计时
            tuan.time = this.wen(endTime)
          }
          tuan.endday = endday
        }
        list[i] = tuan
      }
      dateNow += 1000
      this.setData({
        tableData: list,
        dateNow: dateNow,
      })
    },
  
    timeInterval: function () {
      var that = this
  
      var setTimeInterval = setInterval(function () {
        that.countDown()
      }, 1000)
      that.setData({
        setTimeInterval: setTimeInterval,
      })
    },
  },
  lifetimes: {
    ready () {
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
          buttonPic: val.ButtonImg ? common.formatImgUrl(val.ButtonImg) : '',
        },
        ID: val.ID,
        ProductDataSource: val.ProductDataSource,
        IsShowCountDown: val.IsShowCountDown,
      })
      if (val.ProductDataSource === 1) {
        this.getTuanList(null, val.GoodsCategoryItems)
      } else {
        this.getCates(val.GoodsCategoryItems)
      }
      
      if(val.StyleChoise == 1) {
        this.setData({
          imgw: '180rpx',
          imgh: '180rpx',
          tableLineh: 260,
        })
      }else if(val.StyleChoise == 3) {
        this.setData({
          imgw: '212rpx',
          imgh: '212rpx',
          tableLineh: 440,
        })
      }
    },
  },
})
