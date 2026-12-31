// views/promotion/activity/index.js
const common = require('../../utils/common.js')

const $SiteDomain = 'a/hui/'
const $SiteDomain_Res = 'https://res.mallcoo.net/'
const app = getApp()
const master = require('../../utils/app/master.js')
const api = require('../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: '',
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      hasShowLastData: true, // 是否展示往期活动优惠数据,
      loading: true, // 是否开启加载状态
      loadText: '', //加载提醒文案
      pageSize: 10,
      pageIndex: 1,
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      currentData: [], //当前正常数据
      lastData: [], //往期数据
      triggred: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    onShow: function() {
      //获取页面高度用于scroll分页加载
      this.setData({
        windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
        couponRecordsURL: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/prizelist`,
      })
      this.getInitData()
    },

    /**
     * 加载更多
     */
    loadMore: function() {
      if (this.data.loading) {
        this.getCurrentData()
      }
    },
    openCalendar() {
      if (!common.isLogin()) {
        common.goAuthPage(`${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/promotion/index`)
        return
      }
      this.setData({
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      this.selectComponent('#canlender').showCalendar()
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 获取图片、分类数据、往期展示状态
     */
    getInitData: function() {
      var that = this

      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 2,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetListIndex', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            that.setData({
              hasShowLastData: res.d.IsLookBackShow, //是否展示往期数据
            })

            that.getCurrentData() //获取正常活动优惠列表数据
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * 获取当前正常活动优惠数据
     */
    getCurrentData: function() {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 2,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        dataType: 0,
        orderField: 1,
        timeType: 0,
      }
      if (!that.data.hasCurrentData) {
        that.getLastData()
        return false
      }
      that.setData({
        loading: false,
      })
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetProIndexList', postData, {
        successCallback: function(res) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据
            var list = that.data.currentData.concat(that.formatResultData(result))
            var flag, loadTips

            if (result.length < that.data.pageSize) {
              flag = false
              loadTips = '以上为全部'
              that.setData({
                hasCurrentData: false,
              })

              // 需要加载往期数据
              if (that.data.hasShowLastData) {
                flag = true
                loadTips = '正在加载中'
              }
            } else {
              flag = true
              loadTips = '正在加载中'
            }

            if (that.data.hasCurrentData) {
              var pageIndex = ++that.data.pageIndex
            } else {
              var pageIndex = 1
              that.setData({
                pageIndex: pageIndex,
              })

              if (that.data.hasShowLastData) {
                that.getCurrentData()
              }
            }

            that.setData({
              currentData: list,
              pageIndex: pageIndex,
              loading: flag,
              loadText: loadTips,
              triggred: false,
            })
          } else {
            that.setData({
              hasCurrentData: false,
              triggred: false,
            })
            //需要展示往期数据
            if (that.data.hasShowLastData) {
              that.getCurrentData()
            } else {
              that.setData({
                hasLoadingText: false,
              })
            }
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
          that.setData({
            triggred: false,
          })
        },
      })
    },

    /**
     * 获取往期活动优惠数据
     */
    getLastData: function() {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 2,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        dataType: 1,
        orderField: 5,
        timeType: 0,
      }
      that.setData({
        loading: false,
      })

      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetProIndexList', postData, {
        successCallback: function(res) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据
            var list = that.data.lastData.concat(that.formatResultData(result))
            var pageIndex = ++that.data.pageIndex
            var flag, loadTips

            if (result.length < that.data.pageSize) {
              flag = false
              loadTips = '以上为全部'
            } else {
              flag = true
              loadTips = '正在加载中'
            }

            that.setData({
              lastData: list,
              pageIndex: pageIndex,
              loading: flag,
              loadText: loadTips,
            })
          } else {
            //已存在正常数据
            if (that.data.currentData.length) {
              that.setData({
                hasNoDataText: false,
                hasLoadingText: true,
                loadText: '以上为全部',
              })
            } else {
              that.setData({
                hasNoDataText: false,
                hasLoadingText: false,
              })
            }
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * formatResultData
     */

    formatResultData: function(result) {
      result.forEach(function(item) {
        // 调整跳转链接
        item.hrefUrl = getApp().globalData.domain + $SiteDomain + getApp().globalData.mallId + '/promotion/detail?id=' + item.ID
        item.imgUrl = common.formatImgUrl(item.Photo, 750, 340, 1, 100)
        //状态
        switch (item.Status) {
          case 1:
            item.stateImg = 'https://i1.mallcoo.cn/sp_mall/79h945bf-b417-4c10-b359-cd252c71362a.png'
            break
          case 2:
            item.stateImg = 'https://i1.mallcoo.cn/sp_mall/70h2428c-3d6e-448a-aa55-b28a5e217e60.png'
            break
          case 3:
            item.stateImg = 'https://i1.mallcoo.cn/sp_mall/79hb463f-60a1-48e6-afd1-27172366884f.png'
            break
          default:
            break
        }
        //活动时间
        item.Time = common.dateFormat(item.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(item.EndTime, 'yyyy.MM.dd')
      })
      return result
    },

    getSelectData(e) {
      let date = e.detail.date ? common.dateFormat(e.detail.date, 'yyyy-MM-dd') : ''
      let startDate = e.detail.date ? date + ' 00:00:00' : ''
      let endDate = e.detail.date ? date + ' 23:59:59' : ''
      this.setData({
        timeType: e.detail.date ? 6 : 0,
        startDate: startDate,
        endDate: endDate,
        currentData: [],
        lastData: [],
        pageIndex: 1,
        hasCurrentData: true,
      })
      this.getCurrentData()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = `${getApp().globalData.domain}a/custom/${getApp().globalData.mallId}/promotion/index`
      return {
        title: this.data.pageTitle,
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: his.data.pageTitle,
      }
    },

    onRefresh: function() {
      this.setData({
        hasCurrentData: true,
        pageIndex: 1,
        currentData: [], //当前正常数据
        lastData: [], //往期数据
        triggred: true,
      })
      this.getInitData()
    },
  }),
)
