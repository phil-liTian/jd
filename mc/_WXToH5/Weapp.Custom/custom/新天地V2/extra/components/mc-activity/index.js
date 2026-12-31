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
    domain: getApp().globalData.domain,
    list: []
  },

  /**
   * 组件的方法列表
   */
  methods: {
    gotoPage(e) {
      common.goRoutePage(e.currentTarget.dataset.url)
    },
    getActivityList: function() {
      let that = this
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = -1
      postData.pageIndex = 1
      postData.pageSize = 50
      postData.orderField = 6
      postData.timeType = 0
      postData.isNeedSign = null
      postData.dataType = 0
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version
              if (version == 2) {
                proList[i].href = that.data.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + proList[i].ID
              } else {
                proList[i].href = that.data.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detail?id=' + proList[i].ID
              }
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 670, 280, 1, 100, '_raw')
              var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
              var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
              var week = ' 周' + '日一二三四五六'.charAt(date.getDay())
              proList[i].dataStr = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week + ' ' + common.dateFormat(proList[i].StartTime, 'HH:mm')
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = '进行中'
              } else if (status == 2) {
                proList[i].flag = '即将开始'
              } else if (status == 3) {
                proList[i].flag = '已经结束'
              }

              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'http://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  }
                }
              }
            }
          }
          that.setData({
            list: proList
          })
          // let pageJson = that.data.pageJson
          // for (var i in pageJson) {
          //   if (pageJson[i] && (pageJson[i].Name == '新天地小程序活动列表' || '新天地-小程序-首页-活礼惠组件')) {
          //     pageJson[i].activityList = proList
          //     pageJson[i].activityUrl = that.data.domain + 'a/custom/' + getApp().globalData.mallId + '/xtd/activitylist'
          //     if(proList.length < 50) {
          //       pageJson[i].activityAll = true
          //     }
          //     var obj = pageJson[i]
          //     that.setData({
          //       ['pageJson['+ i +']'] : obj
          //     }, function() {
          //       that.data.initStatus.push(true)
          //       that.init()
          //     })
          //   }
          // }
          // that.setData({
          //   pageJson: pageJson,
          // }, function () {
          //   that.data.initStatus.push(true)
          //   that.init()
          // })
        },
        errorCallback: function(res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
  },

  ready() {
    this.getActivityList()
  },
})
