// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      windowHeight: '',
      loading: false, //加载状态
      pageIndex: 0, //正常页数
      pageSize: 10, //数量
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      isOver: false, //是否结束加载数据（正常）
      isOldOver: false, //是否结束加载数据（往期回顾）
      backImg: '',
      categories: [],
      activityList: [],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      var that = this
      this.getCustomConfig()
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
    },

    getCustomConfig: function () {
      let that = this
      let postData = {
        MallID: getApp().globalData.mallId,
        ConfigKey: 'THGC_ActivityCustom_Config',
      }
      common.invokeAPI(api.ApiRootUrl_Custom + 'MallExtentionConfig/GetMallExtentionConfig', postData, {
        successCallback: function (res) {
          let configValue = JSON.parse(res.d.ConfigValue)
          let backImg = configValue.BackImg ? configValue.BackImg : 'https://i1.mallcoo.cn/sp_mall/67sf7e83-961d-41d3-85d2-4721e8d89e2a.png'
          let categories = configValue.IconList
          categories.forEach((element, index) => {
            element.isSelect = index == 0 ? true : false
          })
          that.setData({
            backImg,
            categories,
          })
          that.getActivList()
        },
        errorCallback: function (res) {
          console.log(res)
        },
      })
    },
    checkcate: function (e) {
      let categories = this.data.categories
      let idx = e.currentTarget.dataset.idx
      categories.forEach((element, index) => {
        element.isSelect = index == idx ? true : false
      })
      this.setData({
        categories,
        loading: false, //加载状态
        pageIndex: 0, //正常页数
        pageSize: 10, //数量
        loadText: '', //加载提醒文案
        hasLoadingText: true, //显示加载提示文案
        hasNoDataText: false, //显示无数据文案
        isOver: false, //是否结束加载数据（正常）
        isOldOver: false, //是否结束加载数据（往期回顾）
        activityList: [],
      })
      this.getActivList()
    },
    /**
     * 获取活动列表数据
     */
    getActivList: function () {
      let that = this
      let isOver = this.data.isOver
      let isOldOver = this.data.isOldOver
      let cate = {}
      this.data.categories.forEach(element => {
        if (element.isSelect) {
          cate = element
        }
      })
      if (cate.IsHaveHistory && isOver && !isOldOver) {
        let pageIndex = this.data.pageIndex
        pageIndex++
        this.setData({
          loading: true,
          pageIndex: pageIndex,
          hasNoDataText: false,
          hasLoadingText: true,
          loadText: '正在加载中...',
        })
        this.getOldActivList()
      }
      if (isOver) {
        return
      }
      let pageIndex = this.data.pageIndex
      pageIndex++
      this.setData({
        loading: true,
        pageIndex: pageIndex,
        hasNoDataText: false,
        hasLoadingText: true,
        loadText: '正在加载中...',
      })
      //console.log(cate)
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = cate.CId
      postData.SubCategoryID = null
      postData.pageIndex = this.data.pageIndex
      postData.pageSize = this.data.pageSize
      postData.orderField = 1
      postData.timeType = 0
      postData.isNeedSign = null
      postData.dataType = cate.IsHistory ? 1 : 0
      let activityList = this.data.activityList
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetList', postData, {
        successCallback: function (res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          if (proList.length == 0 && activityList.length == 0) {
            if (!cate.IsHaveHistory) {
              that.setData({
                hasNoDataText: true,
                hasLoadingText: false,
              })
              return
            }
          }
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version;
              if (version == 2) {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
              }
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 375, 1, 100, '_raw')
              proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              proList[i].IsShowMark = cate.IsShowMark
              let status = proList[i].Status
              if (status == 1) {
                proList[i].sta = ''
                proList[i].staStr = '进行中'
              } else if (status == 2) {
                proList[i].sta = 'ready'
                proList[i].staStr = '即将开始'
              } else if (status == 3) {
                proList[i].sta = 'end'
                proList[i].staStr = '活动结束'
              }
              activityList.push(proList[i])
            }
          }
          if (proList.length < that.data.pageSize) {
            that.setData({
              isOver: true,
            })
            if (cate.IsHaveHistory) {
              that.setData({
                pageIndex: 1,
              })
              that.getOldActivList()
            } else {
              that.setData({
                hasNoDataText: false,
                hasLoadingText: true,
                loadText: '以上为全部',
              })
            }
          }
          that.setData({
            loading: false,
            activityList: activityList,
          })
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    /**
     * 获取活动列表数据
     */
    getOldActivList: function () {
      let that = this
      let cate = {}
      this.data.categories.forEach(element => {
        if (element.isSelect) {
          cate = element
        }
      })
      //console.log(cate)
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = cate.CId
      postData.SubCategoryID = null
      postData.pageIndex = this.data.pageIndex
      postData.pageSize = this.data.pageSize
      postData.orderField = 1
      postData.timeType = 0
      postData.isNeedSign = null
      postData.dataType = 1
      let activityList = this.data.activityList
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetList', postData, {
        successCallback: function (res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version;
              if (version == 2) {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              } else {
                proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detail?id=${proList[i].ID}`
              }
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 375, 1, 100, '_raw')
              proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              proList[i].IsShowMark = cate.IsShowMark
              proList[i].isGrey = true
              let status = proList[i].Status
              if (status == 1) {
                proList[i].sta = ''
                proList[i].staStr = '进行中'
              } else if (status == 2) {
                proList[i].sta = 'ready'
                proList[i].staStr = '即将开始'
              } else if (status == 3) {
                proList[i].sta = 'end'
                proList[i].staStr = '活动结束'
              }
              activityList.push(proList[i])
            }
          }
          if (proList.length < that.data.pageSize) {
            that.setData({
              isOldOver: true,
            })
            if (activityList.length == 0) {
              that.setData({
                hasNoDataText: true,
                hasLoadingText: false,
              })
            } else {
              that.setData({
                hasNoDataText: false,
                hasLoadingText: true,
                loadText: '以上为全部',
              })
            }
          }
          that.setData({
            loading: false,
            activityList: activityList,
          })
        },
        errorCallback: function (res) {
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function () { },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function () { },
    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function () { },
    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function () { },
    /**
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function () { },
    /**
     * 页面上拉触底事件的处理函数
     */
    loadMore: function () {
      let loading = this.data.loading
      if (!loading) {
        this.getActivList()
      }
    },
  }))