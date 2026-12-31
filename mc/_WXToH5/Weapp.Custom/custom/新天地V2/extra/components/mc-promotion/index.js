// components/mc-swiper/mc-swiper.js
import common from '../../../utils/common.js'
const add_mini_cookie = '_add_mini'

Component({
  /**
   * 组件的属性列表
   */
  properties: {},

  /**
   * 组件的初始数据
   */
  data: {
    showMiniTip: false,
    top: getApp().globalData.statusBarHeight,
    obj: {},
    proList: [],
    list: [],
    domain: getApp().globalData.domain
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getPromotionList: function() {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 2,
        pageIndex: 1,
        pageSize: 50,
        dataType: 0,
        orderField: 6,
        shopID: null,
        CategoryID: -1,
        timeType: 0,
        isNeedSign: null,
      }

      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList?_type=3', postData, {
        successCallback: function(res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          if (proList && proList.length > 0) {
            for (var i in proList) {
              proList[i].href = that.data.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/detail?id=' + proList[i].ID
              if (common.isNullOrEmpty(proList[i].PhotoSmall)) {
                proList[i].Photo = 'https://res.mallcoo.net/custom_mini/10763/images/coupon-default.png'
              } else {
                proList[i].Photo = common.formatImgUrl(proList[i].PhotoSmall, 180, 180, 1, 100, '_raw')
              }
              proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
            }
          }
          let pageJson = that.data.pageJson
          that.setData({
            list: proList
          })
          // for (var i in pageJson) {
          //   if (pageJson[i] && (pageJson[i].Name == '新天地小程序优惠列表' || '新天地-小程序-首页-活礼惠组件')) {
          //     pageJson[i].promotionList = proList
          //     pageJson[i].promotionUrl = that.data.domain + 'a/custom/' + getApp().globalData.mallId + '/xtd/offerlist'
          //     if(proList.length < that.data.psObj.coupons) {
          //       pageJson[i].promotionAll = true
          //     }
          //   }
          //   var obj = pageJson[i]
          //   that.setData({
          //     ['pageJson['+ i +']'] : obj
          //   }, function() {
          //     that.data.initStatus.push(true)
          //     that.init()
          //   })
          // }
          // that.setData({
          //   pageJson: pageJson,
          // }, function() {
          //   that.data.initStatus.push(true)
          //   that.init()
          // })
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },
  },

  ready() {
    this.getPromotionList()
  },
})
