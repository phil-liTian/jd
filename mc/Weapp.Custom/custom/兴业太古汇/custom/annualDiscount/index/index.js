const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
var $mid = getApp().globalData.mallId
var $Domain_Home_API = getApp().globalData.domain + 'api/home/' //'https://m-t.mallcoo.cn/api/home/';
var $Domain_Home_WebSite = getApp().globalData.domain + 'a/home/' //'https://m-t.mallcoo.cn/a/home/';
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight + 44,
      cateData: [],
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      categoryID: '',
      pageIndex: 1,
      pageSize: 10,
      isOver: false, //是否加载完成
      hasLoadingText: false,
      hasNoDataText: false,
      shopList: [],
      cardGrade: ['十全卡', '百诺卡', '千寻卡', '菁英会会员'],
      describe:''
    },
    onLoad: function() {
      $mid = getApp().globalData.mallId
      $Domain_Home_API = getApp().globalData.domain + 'api/home/' //'https://m-t.mallcoo.cn/api/home/';
      $Domain_Home_WebSite = getApp().globalData.domain + 'a/home/' //'https://m-t.mallcoo.cn/a/home/';
      this.getCateData()
      this.getTGHDisCountCopywritingConfig()
    },
    ///获取业态
    getCateData: function() {
      let _this = this
      var postData = { MallID: $mid }
      common.invokeAPI($Domain_Home_API + 'shop/GetListMallCategory', postData, {
        successCallback: function(res) {
          var cateData = []
          var categoryID = ''
          if (res == null || res.d == null) return

          var result = res.d.List

          for (var i = 0; i < result.length; i++) {
            result[i].imgURL = common.formatImgUrl(result[i].Icon, 64, 64, 2)
            if (i == 0) {
              categoryID = result[i].Code
            }
          }
          var chunk = 4 //每三个分一组
          for (var i = 0, j = result.length; i < j; i += chunk) {
            cateData.push(result.slice(i, i + chunk))
          }
          _this.setData({
            cateData: cateData,
            categoryID: categoryID,
          })
          _this.getData(true)
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },
    getData: function(first) {
      var _this = this
      if (first) {
        _this.setData({
          pageIndex: 1,
          shopList: [],
          isOver: false,
        })
      }
      if (_this.data.isOver) {
        return
      }
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      var postData = {
        MallID: $mid,
        BlockID: '',
        FloorID: '',
        CategoryID: this.data.categoryID,
        Key: '',
        OrderField: 1,
        pageIndex: this.data.pageIndex,
        pageSize: this.data.pageSize,
      }
      var over = false,
        tips = ''
      common.invokeAPI($Domain_Home_API + 'shop/GetList', postData, {
        successCallback: function(res) {
          var result = res.d.ShopList //商户数据

          if (result != null && result.length > 0) {
            if (result.length < _this.data.pageSize) {
              over = true;tips = '以上为全部';
            } else {
              tips = '正在加载中...'
            }

            for (var i = 0; i < result.length; i++) {
              result[i].dataHref = $Domain_Home_WebSite + $mid + '/shop/detail?id=' + result[i].ID
              //处理优惠
              var pInfo = []
              if (result[i].PromotionInfo && result[i].PromotionInfo.length > 0) {
                pInfo = result[i].PromotionInfo.split('<br />')
              }
              var PromotionInfoList = []
              for (var j = 0; j < _this.data.cardGrade.length; j++) {
                var item = _this.data.cardGrade[j]
                PromotionInfoList.push({
                  name: item,
                  content: pInfo.length >= j + 1 ? pInfo[j] : '无',
                })
              }
              result[i].promotionInfoList = PromotionInfoList
              //处理logo
              if (result[i].Logo) {
                result[i].logoURL = common.formatImgUrl(result[i].Logo, 160, 160)
              } else {
                result[i].logoURL = 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/shop.png'
              }
            }

            var list = _this.data.shopList.concat(result)
            var pageIndex = ++_this.data.pageIndex

            _this.setData({
              shopList: list,
              pageIndex: pageIndex,
              isOver: over,
              hasLoadingText: true,
              loadText: tips,
              hasNoDataText: false,
            })
          } else {
            _this.setData({
              isOver: true,
              hasLoadingText: _this.data.pageIndex == 1 ? false : true,
              loadText: '以上为全部',
              hasNoDataText: _this.data.pageIndex == 1 ? true : false,
            })
          }
          wx.hideLoading()
        },
        errorCallback: function(res) {
          _this.setData({
            isOver: true,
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
    getTGHDisCountCopywritingConfig:function(){
      let _this = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'XYTGH_DisCount_Copywriting',
      }
      common.invokeAPI(getApp().globalData.domain + 'api/custom/MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function(res) {
          let ConfigValue = res.d.ConfigValue
          ConfigValue= ConfigValue.replace(/\\n/g, "\n")
          _this.setData({
            describe: ConfigValue,
          })
        },
        errorCallback: function(err) {},
      })
    },
    selectedCategory: function(e) {
      var code = e.currentTarget.dataset.code
      if (code != this.data.categoryID) {
        this.setData({
          categoryID: code,
        })
        this.getData(true)
      }
    },
    loadMore: function() {
      this.getData(false)
    }
  })
)
