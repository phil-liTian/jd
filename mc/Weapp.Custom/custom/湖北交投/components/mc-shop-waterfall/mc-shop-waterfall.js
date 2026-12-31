// components/mc-head/mc-head.js
const baseBehavior = require('../../utils/behavior/baseBehavior.js')
const app = getApp()
const common = require('../../utils/common.js')


Component({
  properties: {
    //标题
    title: {
      type: String,
      value: '',
    },
    showtab: {
      type: Boolean,
      value: true,
      observer: function (newval) {
        this.setData({
          showtab: newval,
        })
      },
    },
    sid: {
      type: String,
      value: '',
    },
    islimitht: {
      type: Boolean,
      value: true,
    },
    linecolumn: {
      type: String,
      value: '',
      observer: function (newval) {
        this.setData({
          linecolumn: (newval == 2 || newval == 0) ? 2 : 1,
        })
      },
    },
    showType: {
      type: String,
      value: '',
      observer: function (newval) {
        this.setData({
          showType: newval,
        })
      },
    },
    ShoppingChoiseClassify: {
      type: String,
      value: '',
      observer: function (newval) {
        this.setData({
          ShoppingChoiseClassify: newval,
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
    productId: {
      type: String,
      value: '',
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
    topArr: [], //分类列表
    currentId: 0, //当前分类id
    cateArr: [], //一级分类列表
    parentCategoryID: 0,//一级分类ID
    sid: 0,//当前店铺ID
    isChange: false,
    showtab: true,
    linecolumn: '',
    showType: '',
    windowHeight: app.globalData.windowHeight,
    isMore: false,
    ShoppingChoiseClassify: '',
    categroyTitle: '',
    moreUrl: '',
    dateNow: null,
    timeDiff: null,
    intervalStarted: false,
    setTimeInterval: null,
    IsShowCountDown: false,
  },

  methods: {
    _cateClick (e) {
      let that = this
      let id = e.currentTarget.dataset.id
      if (id == this.data.parentCategoryID || this.data.loading) {
        return
      }
      this.setData(
        {
          parentCategoryID: id,
          pageIndex: 0,
          isAll: false,
          isChange: true,
          // tableData: [],
        },
        function () {
          that.getList()
        }
      )
    },
    _click (e) {
      let that = this
      let id = e.currentTarget.dataset.id
      if (id == this.data.currentId || this.data.loading) {
        return
      }
      this.setData(
        {
          currentId: id,
          pageIndex: 0,
          isAll: false,
          isChange: true,
          // tableData: [],
        },
        function () {
          that.getList()
        }
      )
    },
    handleTuan (e) {
      let that = this
      let id = e.currentTarget.dataset.id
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
          // leftArr: [],
          // rightArr: [],
        },
        function () {
          that.getTuanList(id, [])
        }
      )
    },
    getTuanList (id, list) {
      if (this.data.isAll || this.data.loading) {
        return
      }
      let pageIndex = this.data.pageIndex + 1
      this.setData({
        loading: true,
      })
      const that = this
      const _CategoryId = list && list.length ? list[0].CategoryID : 0
      const postData = {
        MallId: getApp().globalData.mallId,
        CategoryId: id || _CategoryId,
        PageIndex: pageIndex - 1,
        Count: 10,
        DataSource: 10,
        QueryCategory: true,
        QueryListType: true,
      }
      let api = require('../../utils/config/api.js')
      common.invokeAPI(`${api.ApiRootUrl_Tuan}Tuan/List`, postData, {
        successCallback (res) {
          that.data.pageIndex = pageIndex
          that.setData({
            loading: false,
          })
          if (res && res.m === 1) {
            if (res.d && res.d.Categories && res.d.Categories.length && !that.data.isChange) {
              let arr = []
              arr.push({
                CategoryName: '全部',
                CategoryId: 0,
              })
              res.d.Categories.forEach(f => {
                arr.push({ CategoryName: f.Name, CategoryId: f.Id })
              })
              that.setData({
                topArr: arr,
                currentId: id || arr[0].CategoryId,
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
            } else {

              let list = []
              let goodsIds = []
              for (let i = 0; i < result.Tuans.length; i++) {
                goodsIds.push(result.Tuans[i].Id)
                let start = +new Date(result.Tuans[i].BeginTime * 1000) //团购开始时间
                let end = +new Date(result.Tuans[i].EndTime * 1000) //团购结束时间
                let type = result.Tuans[i].Type //团购类型
                const _image = result.Tuans[i].SmallImage || result.Tuans[i].BigImage
                result.Tuans[i].Photo = common.formatImgUrl(_image, 330, 330, 1, 100, '_raw')

                result.Tuans[i].url = `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/detail?tid=${result.Tuans[i].Id}` //跳转链接
                result.Tuans[i].start = start
                result.Tuans[i].end = end

                result.Tuans[i].showPriceOnly = true
                if (result.Tuans[i].IsAllowScoreDeduct) {
                  let json = {}
                  json.Text = `支持${that.data.jifen}抵扣`
                  json.Order = 0
                  json.Color = null
                  result.Tuans[i].Remarks.push(json)
                }
                if (result.Tuans[i].IsCompatFullScore) {
                  result.Tuans[i].showPriceOnly = false
                  if (result.Tuans[i].Type == 2) {
                    if (!result.Tuans[i].IsAllowScoreDeduct) {
                      result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                    } else {
                      result.Tuans[i].payScore = result.Tuans[i].GroupPayScore
                      result.Tuans[i].payAmount = result.Tuans[i].GroupPayAmount
                      if (result.Tuans[i].IsAllowDynamicDeduct) {
                        result.Tuans[i].payAmount = result.Tuans[i].GroupPrice
                        result.Tuans[i].payScore = 0
                      }
                    }
                  } else {
                    if (!result.Tuans[i].IsAllowDynamicDeduct && result.Tuans[i].IsAllowScoreDeduct) {
                      result.Tuans[i].payScore = result.Tuans[i].TuanPayScore
                      result.Tuans[i].payAmount = result.Tuans[i].TuanPayAmount
                    } else {
                      result.Tuans[i].showPriceOnly = true
                    }
                  }
                  if (result.Tuans[i].payAmount > 0) {
                    result.Tuans[i].payment = `￥${result.Tuans[i].payAmount}`
                    if (result.Tuans[i].payScore > 0) {
                      result.Tuans[i].payment += `+${result.Tuans[i].payScore}${that.data.jifen}`
                    }
                  } else {
                    if (result.Tuans[i].payScore > 0) {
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

              that.setData({
                _showSoldout: showSoldout,
                tuanListType: tuanListType,
                tableData: that.data.tableData.concat(list),
                loading: false,
                isChange: false,
              })
              that.handleInterval()
            }
          }
        },
      }
      )
    },
    getList () {
      if (this.data.isAll || this.data.loading) {
        return
      }
      let that = this
      let pageIndex = this.data.pageIndex + 1
      var api = require('../../utils/config/api.js')
      let postData = {
        _mid: getApp().globalData.mallId,
        categoryId: this.data.currentId,
        pi: pageIndex,
        ps: 10,
        _sid: this.data.sid,
        categoryType: this.data.showType == 1 ? '2' : '1',
        parentCategoryID: this.data.parentCategoryID,
      }
      if(this.data.ShoppingChoiseClassify) {
        postData.categoryId = this.data.ShoppingChoiseClassify
      }
      if (!(!common.isNullOrEmpty(this.data.sid) && this.data.sid > 0)) {
        postData.miniIndex = true
      }
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Product/GetProductList?_mid=${getApp().globalData.mallId}`, postData, {
        async successCallback (res) {
          that.data.pageIndex = pageIndex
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
                ProductDisplayStyle: that.data.ProductDisplayStyle,
              })
            }
            return
          }
          if (data) {
            let goodsIds = []
            const r = await that.getActivityShops(data.map(i=>i.ID))
            data.forEach(item=>{
              const aItem = r.find(i=>i.activityProductID == item.ID)
              if(aItem){
                Object.assign(item,aItem)
              }
            })

            data.map(item => {
              if (!common.isNullOrEmpty(item.PhotoDefault)) {
                item.Photo = common.formatImgUrl(
                  item.PhotoDefault.replace(/\/\/i1.chudy.cn/g, ''), 330, 330, 3, 100, '_raw'
                )
              } else {
                item.Photo = ''
              }
              item.ProductId = item.ID
              goodsIds.push(item.ID)
              item.url = ''
              if(item.ShopID > 0) {
                item.url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ID}`
              }
              if(item.SysfunctionResUrl) {
                item.url = item.SysfunctionResUrl
              }
            })
            if (that.data.isChange) {
              that.data.tableData = []
            }
            res.d.ProducList[0].showGoodsLable = that.data.linecolumn == 2 ? true : false
            common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProducList).then((res) => {
              console.log(that.data.tableData.concat(data),'!!!!!!!!!!!!')
              that.setData({
                tableData: that.data.tableData.concat(data),
                loading: false,
                isChange: false,
              })
            })
          }
        },
      }
      )
    },
    //图片加载
    imgLoad (e) {
      var allLoad = true
      this.data.tableData[e.currentTarget.dataset.index].width = e.detail.width
      this.data.tableData[e.currentTarget.dataset.index].height = e.detail.height
      //判断是否全部加载完毕
      this.data.tableData.map((item) => {
        if (!item.height) {
          allLoad = false
        }
      })
      //校验是否加载完毕
      if (allLoad) {
        this.setLongImgArr()
      }
    },
    //设置数组的位置
    setLongImgArr () {
      var that = this
      var sourceArr = this.data.tableData
      var leftArr = []
      var rightArr = []
      //处理数据
      sourceArr.map((item, index) => {
        var leftHeight = that.getHeight(leftArr) //获取左边的高度
        var rightHeight = that.getHeight(rightArr) //获取右边的高度
        if (leftHeight > rightHeight) {
          rightArr.push(item)
        } else {
          leftArr.push(item)
        }
      })
      this.setData({
        leftArr: leftArr,
        rightArr: rightArr,
      })
      this.handleInterval()
    },
    getHeight (arr) {
      if (arr.length == 0) return 0
      //计算各个位置的高度
      var total = 0
      arr.map((item, index) => {
        var imgHeight = (item.height / item.width) * 331
        // var height = Math.ceil(item.Name.length / 11) * 28
        // total += imgHeight + height
        total += imgHeight
      })
      return total
    },
    //跳转链接
    gotoPage (e) {
      if (e.currentTarget.dataset.url) {
        common.goRoutePage(e.currentTarget.dataset.url)
      }
    },
    //获取分类列表
    getId () {
      let that = this
      var api = require('../../utils/config/api.js')

      common.invokeAPI(`${api.ApiRootUrl_Shopping}Chosen/GetCategoryList?_mid=${getApp().globalData.mallId}`, {}, {
        successCallback (res) {
          if (res.d) {
            let arr = res.d
            arr.unshift({
              CustomerCategoryID: 0,
              IsSupportJumpOtherUrl: false,
              Name: '全部',
            })
            that.setData({
              topArr: arr,
              currentId: 0,
            })
          } else {
            //错误
          }
        },
      }
      )
    },
    //获取一级分类
    getCategoryList () {
      let that = this
      var api = require('../../utils/config/api.js')
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Category/GetParentCategoryList?_mid=${getApp().globalData.mallId}`, {}, {
        successCallback (res) {
          if (res.d) {
            let arr = res.d
            arr.unshift({
              ID: 0,
              IsSupportJumpOtherUrl: false,
              Name: '全部',
            })
            that.setData({
              cateArr: arr,
              currentId: 0,
            })
          } else {
            //错误
          }
        },
      }
      )
    },
    getCategoryDetailList () {
      let that = this
      var api = require('../../utils/config/api.js')
      this.setData({
        loading: true,
      })
      let pageIndex = this.data.pageIndex + 1
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Chosen/GetChosenProducts?_mid=${getApp().globalData.mallId}`, {
        'MallId': getApp().globalData.mallId,
        'CId': this.data.ShoppingChoiseClassify,
        'PageSize': 10,
        'PageIndex': pageIndex,
      }, {
        successCallback (res) {
          if (res.d) {
            that.setData({
              categroyTitle: res.d.CategoryName,
              pageIndex,
            })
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
                  ProductDisplayStyle: that.data.ProductDisplayStyle,
                })
              }
              return
            }
            if (data) {
              let goodsIds = []
              data.map(item => {
                goodsIds.push(item.ItemID)
                item.Photo = common.formatImgUrl(item.Photo, 330, 330, 1, 100, '_raw')
                item.PhotoDefault = common.formatImgUrl(item.PhotoDefault, 330, 330, 1, 100, '_raw')
                item.Photo_Decorate = res.d.DecoratePhoto ? common.formatImgUrl(res.d.DecoratePhoto, 330, 330, 1, 100, '_raw') : ''
                item.url = ''
                item.ProductId = item.ItemID
                if(item.ShopID > 0) {
                  item.url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ItemID}`
                }
                if(item.SysfunctionResUrl) {
                  item.url = item.SysfunctionResUrl
                }
              })
              if (that.data.isChange) {
                that.data.tableData = []
              }
              common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProductList).then((res) => {
                that.setData({
                  tableData: that.data.tableData.concat(data),
                  loading: false,
                  isChange: false,
                })
              })
              if (data.length > 9) {
                that.setData({
                  isMore: true,
                  moreUrl: `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/chosen/List?cid=${that.data.ShoppingChoiseClassify}`,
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
    //处理定时器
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
      //todo 开启定时器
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
        if (dateNow < tuan.start) { //团购未开始
          var leftTime = parseInt((tuan.start - dateNow) / 1000)
          var day = parseInt(leftTime / 3600 / 24)
          if (day == 0) { //团购开始倒计时
            tuan.time = this.wen(leftTime)
          }
          tuan.day = day
        } else if (dateNow < tuan.end) { //团购进行中
          var endTime = parseInt((tuan.end - dateNow) / 1000)
          var endday = parseInt(endTime / 3600 / 24)
          if (endday == 0) { //团购开始倒计时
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
    countDownList (arr, dateNow) {
      let list = arr
      if (list.length == 0) return []
      let goodsIds = []
      for (var i in list) {
        goodsIds.push(list[i].Id)
        var tuan = list[i]
        if (dateNow < tuan.start) { //团购未开始
          var leftTime = parseInt((tuan.start - dateNow) / 1000)
          var day = parseInt(leftTime / 3600 / 24)
          if (day == 0) { //团购开始倒计时
            tuan.time = this.wen(leftTime)
          }
          tuan.day = day
        } else if (dateNow < tuan.end) { //团购进行中
          var endTime = parseInt((tuan.end - dateNow) / 1000)
          var endday = parseInt(endTime / 3600 / 24)
          if (endday == 0) { //团购开始倒计时
            tuan.time = this.wen(endTime)
          }
          tuan.endday = endday
        }
        list[i] = tuan
      }
      return list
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
    //获取 活动商品
    async getActivityShops (ProductIDList){
      var api = require('../../utils/config/api.js')
      try{
        const url = `${api.ApiRootUrl_Shopping}/product/GetPointsCash`
        const {m,d} = await common.invokeAPI(url,{mallId:getApp().globalData.mallId ,IsCart:false,ProductIDList})
        if(m === 1){
          return d.map(i=>{
            return {
              activityPoints:i.Points,
              activityPrice:i.Price,
              activityProductID:i.ProductID,
              activityPropertyValueIds:i.PropertyValueIds,
              isActivityShop:!!(i.Points && i.Price),
            }
          })
        }
      }catch(e){
        return []
      }
    },
    //商品详情页新增根据当前商品id获取相同类型的商品
    getsimilerProducts () {
      if (this.data.isAll || this.data.loading) {
        return
      }
      let that = this
      let pageIndex = this.data.pageIndex + 1
      var api = require('../../utils/config/api.js')
      let postData = {
        _mid: getApp().globalData.mallId,
        categoryId: this.data.currentId,
        pi: pageIndex,
        ps: 10,
        _sid: this.data.sid,
        categoryType: this.data.showType == 1 ? '2' : '1',
        parentCategoryID: this.data.parentCategoryID,
        productID:this.data.productId,
      }
      if (!(!common.isNullOrEmpty(this.data.sid) && this.data.sid > 0)) {
        postData.miniIndex = true
      }
      this.setData({
        loading: true,
      })
      common.invokeAPI(`${api.ApiRootUrl_Shopping}Product/GetProductList?_mid=${getApp().globalData.mallId}`, postData, {
        async successCallback (res) {
          that.data.pageIndex = pageIndex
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
                ProductDisplayStyle: that.data.ProductDisplayStyle,
              })
            }
            return
          }
          if (data) {
            let goodsIds = []
            const r = await that.getActivityShops(data.map(i=>i.ID))
            data.forEach(item=>{
              const aItem = r.find(i=>i.activityProductID == item.ID)
              if(aItem){
                Object.assign(item,aItem)
              }
            })
            data.map(item => {
              if (!common.isNullOrEmpty(item.PhotoDefault)) {
                item.Photo = common.formatImgUrl(
                  item.PhotoDefault.replace(/\/\/i1.chudy.cn/g, ''), 330, 330, 3, 100, '_raw'
                )
              } else {
                item.Photo = ''
              }
              item.ProductId = item.ID
              goodsIds.push(item.ID)
              item.url = `${getApp().globalData.domain}a/shopping/${getApp().globalData.mallId}/product/detail?id=${item.ID}`
            })
            if (that.data.isChange) {
              that.data.tableData = []
            }
            res.d.ProducList[0].showGoodsLable = that.data.linecolumn == 2 ? true : false
            common.handleOrignalData({ goodsMark: 'imageLabal', goodsIds: goodsIds, dataType: '' }, res.d.ProducList).then((res) => {
              that.setData({
                tableData: that.data.tableData.concat(data),
                loading: false,
                isChange: false,
              })
              console.log(that.data.tableData,'aaaaaaaaa')
            })


          }
        },
      }
      )
    },
    getMoreList () {
      if (this.data.showType == 1 || this.data.showType == 2) {
        this.getList()
      } else if (this.data.showType == 3) {
        this.getCategoryDetailList()
      } else if (this.data.showType == 5) {
        this.getTuanList(this.data.currentId, [])
      } else if (this.data.showType == 6) {
        this.getTuanList(this.data.ShoppingChoiseClassify, [])
      } else if (this.data.showType == 7) {
        this.getsimilerProducts()
      }
    },
  },
  lifetimes: {
    ready () {
      this.setData({ jifen: getApp().globalData.jifen })
      if (this.data.showType == 1) {
        this.getList()
        this.getCategoryList()
      } else if (this.data.showType == 2 && !this.data.ShoppingChoiseClassify) {
        this.getList()
        this.getId()
      } else if (this.data.showType == 2 && this.data.ShoppingChoiseClassify) {
        this.getList()
      } else if (this.data.showType == 3) {
        this.getCategoryDetailList()
      } else if (this.data.showType == 5) {
        this.getTuanList(null, [])
      } else if (this.data.showType == 6) {
        this.getTuanList(this.data.ShoppingChoiseClassify, [])
      } else if (this.data.showType == 7) {
        this.getsimilerProducts()
      }
    },
  },
})
