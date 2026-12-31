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
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: '',
      //正在进行的活动列表
      activityListJson: {
        PromotionModelList: [], //列表数据
        pageIndex: 0, //正常页数
        pageSize: 10, //数量
        loadText: '', //加载提醒文案
        hasLoadingText: true, //显示加载提示文案
        hasNoDataText: false, //显示无数据文案
        isOver: false, //是否结束加载数据（正常）
        loading: false, //加载状态
        triggred: false,
      },
      //即将开始的活动列表
      activityBeginListJson: {
        PromotionModelList: [], //列表数据
        pageIndex: 0, //正常页数
        pageSize: 10, //数量
        loadText: '', //加载提醒文案
        hasLoadingText: true, //显示加载提示文案
        hasNoDataText: false, //显示无数据文案
        isOver: false, //是否结束加载数据（正常）
        loading: false, //加载状态
        triggred: false,
      },
      //往期回顾的活动列表
      activOldListJson: {
        PromotionModelList: [], //列表数据
        pageIndex: 0, //正常页数
        pageSize: 10, //数量
        loadText: '', //加载提醒文案
        hasLoadingText: true, //显示加载提示文案
        hasNoDataText: false, //显示无数据文案
        isOver: false, //是否结束加载数据（正常）
        loading: false, //加载状态
        triggred: false,
      },

      localData: {
        //一级分类ID
        oneID: -1,
        //二级分类ID
        twoID: -1,
        //活动时间：0：全部时间 1：今天 2：明天 3：后台 4：本周六 5：本周日
        timeType: 0,
        //是否需要报名 null：不限制 true:需要 false：不需要
        isNeedSign: null,
        //排序 1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;
        orderField: 1,
      },
      tabList: [
        {
          name: '正在进行',
          select: true,
        },
        {
          name: '即将开始',
          select: false,
        },
        {
          name: '往期回顾',
          select: false,
        },
      ],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      // 获取分类数据
      this.getActivList(2)
      let that = this
      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight - 50,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    tabSelect: function(e) {
      let tabList = this.data.tabList
      var index = e.currentTarget.dataset.index
      tabList.forEach((item, idx) => {
        item.select = index == idx
      })
      this.setData({
        tabList,
      })
      switch (index) {
        case 0:
          break
        case 1:
          if (this.data.activityBeginListJson.pageIndex == 0) {
            this.getActivList(1)
          }
          break
        case 2:
          if (this.data.activOldListJson.pageIndex == 0) {
            this.getActivOldList()
          }
          break
      }
    },

    /**
     * 获取活动列表数据 1，即将开始 2，进行中
     */
    getActivList: function(dataType) {
      let that = this
      let listJsonName = dataType == 1 ? 'activityBeginListJson' : 'activityListJson'
      let listJson = dataType == 1 ? this.data.activityBeginListJson : this.data.activityListJson
      if (listJson.isOver) {
        return
      }
      listJson.pageIndex++
      listJson.loading = true
      listJson.hasNoDataText = false
      listJson.hasLoadingText = true
      listJson.loadText = '正在加载中...'
      this.setData({
        [listJsonName]: listJson,
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.CategoryID = null
      postData.SubCategoryID = null
      postData.pageIndex = listJson.pageIndex
      postData.pageSize = listJson.pageSize
      postData.DataType = dataType

      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetActivityList', postData, {
        successCallback: function(res) {
          let proList = res.d ? (res.d.ActivityList ? res.d.ActivityList : []) : []
          that.formatResultData(listJsonName, listJson, proList)
        },
        errorCallback: function(res) {
          listJson.triggred = false
          that.setData({
            [listJsonName]: listJson,
          })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    /**
     * 获取往期回顾列表数据
     */
    getActivOldList: function() {
      let that = this
      let activOldListJson = this.data.activOldListJson
      if (activOldListJson.isOver) {
        return
      }
      activOldListJson.pageIndex++
      activOldListJson.loading = true
      activOldListJson.hasNoDataText = false
      activOldListJson.hasLoadingText = true
      activOldListJson.loadText = '正在加载中...'
      this.setData({
        activOldListJson,
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.pageIndex = activOldListJson.pageIndex
      postData.pageSize = activOldListJson.pageSize
      postData.orderField = this.data.localData.orderField
      postData.timeType = this.data.localData.timeType
      postData.isNeedSign = this.data.localData.isNeedSign
      postData.dataType = 1
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetList', postData, {
        successCallback: function(res) {
          let proList = res.d ? (res.d.PromotionModelList ? res.d.PromotionModelList : []) : []
          that.formatResultData('activOldListJson', activOldListJson, proList)
        },
        errorCallback: function(res) {
          activOldListJson.triggred = false
          that.setData({ activOldListJson })
          wx.showToast({
            icon: 'none',
            duration: 2000,
            title: res.e ? res.e : res.errMsg,
          })
        },
      })
    },

    formatResultData: function(listJsonName, listJson, proList) {
      if (proList.length == 0 && listJson.PromotionModelList.length == 0) {
        listJson.hasNoDataText = true
        listJson.hasLoadingText = false
        this.setData({
          [listJsonName]: listJson,
        })
        return
      }
      if (proList && proList.length > 0) {
        for (var i in proList) {
          let version = proList[i].Version
          if (version == 2) {
            proList[i].href = this.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + proList[i].ID
          } else {
            proList[i].href = this.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detail?id=' + proList[i].ID
          }
          proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 340, 1, 100, '_raw')
          proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '~' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
          listJson.PromotionModelList.push(proList[i])
        }
      }
      if (proList.length < listJson.pageSize) {
        listJson.isOver = true
        listJson.hasNoDataText = false
        listJson.hasLoadingText = true
        listJson.loadText = '以上为全部'
        this.setData({
          [listJsonName]: listJson,
        })
      }
      listJson.loading = false
      listJson.triggred = false
      this.setData({
        [listJsonName]: listJson,
      })
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {},

    /**
     * 生命周期函数--监听页面隐藏
     */
    onHide: function() {},

    /**
     * 生命周期函数--监听页面卸载
     */
    onUnload: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    loadMore: function() {
      let listJson = this.data.tabList[0].select
        ? this.data.activityListJson
        : this.data.tabList[1].select
        ? this.data.activityBeginListJson
        : this.data.activOldListJson
      if (listJson.loading) {
        return
      }
      this.data.tabList[0].select ? this.getActivList(2) : this.data.tabList[1].select ? this.getActivList(1) : this.getActivOldList()
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        title: '热门活动',
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: '热门活动',
      }
    },
    onRefresh: function() {
      let listJson
      let listJsonName
      if (this.data.tabList[0].select) {
        listJson = this.data.activityListJson
        listJsonName = 'activityListJson'
      }
      if (this.data.tabList[1].select) {
        listJson = this.data.activityBeginListJson
        listJsonName = 'activityBeginListJson'
      }
      if (this.data.tabList[2].select) {
        listJson = this.data.activOldListJson
        listJsonName = 'activOldListJson'
      }
      if (listJson.loading) {
        return
      }
      listJson.PromotionModelList = []
      listJson.pageIndex = 0
      listJson.triggred = true
      listJson.isOver = false
      this.setData({
        [listJsonName]: listJson,
      })
      this.data.tabList[0].select ? this.getActivList(2) : this.data.tabList[1].select ? this.getActivList(1) : this.getActivOldList()
    },
  }),
)
