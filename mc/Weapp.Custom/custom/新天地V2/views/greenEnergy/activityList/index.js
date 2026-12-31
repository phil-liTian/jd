// views/activity/list/index.js
import { getGreenActivityPageConfig, getAmountExchangeRule } from '../../../extra/apis/greenEnergy/greenEnergy'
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
      bannerUrl: '', // 顶部图片URL
      loading: false, //加载状态
      activityListJson: {
        PromotionDisplayStyle: 1, //列表风格
        type: 1,
        PromotionModelList: [], //列表数据
      }, //活动列表
      navBarData: [], //活动大分类数据
      pageIndex: 0, //正常页数
      pageSize: 10, //数量
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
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
      timeType: 0,
      myActivity: '', //我的活动
      triggred: false,
      dataType: 0, //0, 进行中的活动 1,往期活动
      proportion: -1,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      var that = this

      //顶部筛选导航
      var listNavData = [
        {
          type: 'new',
          title: '本期活动',
          eventName: 'getNewData',
          selected: true,
        },
        {
          type: 'old',
          title: '往期活动',
          eventName: 'getOldData',
          selected: false,
        },
        {
          type: 'change',
          title: '积分兑绿心',
          eventName: 'gotoChange',
          selected: false,
        },
      ]
      this.setData({
        navBarData: listNavData,
        exchangeUrl: `${this.domain}a/custom/${getApp().globalData.mallId}/greenEnergy/jifenExchangeGreenEnergy`,
      })
      // 获取分类数据
      this.getGreenActivityPageConfig()

      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    async getGreenActivityPageConfig() {
      await getGreenActivityPageConfig({
        MallID: getApp().globalData.mallId,
      }).then(res => {
        if (res.d.data) {
          let picture = res.d.data.Recommend.picture ? common.formatImgUrl(res.d.data.Recommend.picture, 750, 285, 0) : res.d.data.Recommend.picture
          let cateID = res.d.data.ActivityCategoryId
          let subCateID = -1
          let localData = this.data.localData
          localData.oneID = cateID
          localData.twoID = subCateID
          this.setData({
            pictureUrl: res.d.data.Recommend.url,
            picture,
            localData,
          })
          this.getAmountExchangeRule()
        }
      })
    },

    async getAmountExchangeRule() {
      await getAmountExchangeRule({
        MallID: getApp().globalData.mallId,
      })
        .then(res => {
          if (res.m == 1 && res.d.bizCode == 1) {
            this.setData({
              proportion: res.d.data.Proportion,
            })
          }
          this.getActivList(true)
        })
        .catch(err => {
          this.getActivList(true)
        })
    },

    getNewData() {
      this.setData({
        loadText: '', //加载提醒文案
        hasLoadingText: true, //显示加载提示文案
        hasNoDataText: false, //显示无数据文案
        pageIndex: 0,
        isOver: false,
        dataType: 0,
      })
      this.getActivList(true)
    },
    getOldData() {
      this.setData({
        loadText: '', //加载提醒文案
        hasLoadingText: true, //显示加载提示文案
        hasNoDataText: false, //显示无数据文案
        pageIndex: 0,
        isOver: false,
        dataType: 1,
      })
      this.getActivList(true)
    },

    /**
     * 获取活动列表数据
     */
    getActivList: function(isFirst) {
      let that = this
      let isOver = this.data.isOver
      if (isOver) {
        return
      } ////有效期数据加载完
      let pageIndex = this.data.pageIndex
      pageIndex++
      this.setData({
        loading: true,
        pageIndex: pageIndex,
        hasNoDataText: false,
        hasLoadingText: true,
        loadText: '正在加载中...',
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.pageIndex = this.data.pageIndex
      postData.pageSize = this.data.pageSize
      postData.orderField = this.data.localData.orderField
      postData.timeType = this.data.localData.timeType
      postData.isNeedSign = this.data.localData.isNeedSign
      postData.dataType = this.data.dataType
      let timeType = this.data.localData.timeType
      if (timeType == 6) {
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          let activityListJson = that.data.activityListJson
          if (isFirst) {
            activityListJson.PromotionModelList = []
          }
          activityListJson.PromotionDisplayStyle = result.PromotionDisplayStyle
          if (proList.length == 0 && activityListJson.PromotionModelList.length == 0) {
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
            })
            return
          }
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version
              if (version == 2) {
                proList[i].href = that.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + proList[i].ID
              } else {
                proList[i].href = that.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detail?id=' + proList[i].ID
              }
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 340, 1, 100, '_raw')
              proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              let status = proList[i].Status
              let btStr = '免费参与'
              btStr = proList[i].PayBonus > 0 ? proList[i].PayBonus + getApp().globalData.jifen : btStr
              let payAmountStr = that.data.proportion > 0 ? (that.data.proportion * (proList[i].PayAmount * 1000)) / 1000 + '绿心' : proList[i].PayAmount + '元'
              btStr = proList[i].PayAmount > 0 ? (proList[i].PayBonus > 0 ? btStr + '+' + payAmountStr : payAmountStr) : btStr
              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
                btStr = '即将开始'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
                btStr = '已结束'
              }
              proList[i].btStr = btStr
              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  } else {
                    if (proList[i].Avatars[n].indexOf('http') == -1) {
                      proList[i].Avatars[n] = common.formatImgUrl(proList[i].Avatars[n], 32, 32, 1, 80)
                    }
                  }
                }
              }
              activityListJson.PromotionModelList.push(proList[i])
            }
          }
          if (proList.length < that.data.pageSize) {
            that.setData({
              isOver: true,
            })
            that.setData({
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: '以上为全部',
            })
          }
          that.setData({
            loading: false,
            activityListJson: activityListJson,
            triggred: false,
          })
        },
        errorCallback: function(res) {
          that.setData({
            triggred: false,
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
     * 切换顶部选项卡
     */
    selectedNavMenu: function(e) {
      var data = []
      var type = e.currentTarget.dataset.type
      if (type == 'change') {
        common.goRoutePage(this.data.exchangeUrl)
        return
      }
      this.data.navBarData.forEach(function(item, index) {
        if (item.type == type) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      data = this.data.navBarData
      this.setData({
        navBarData: data,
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
      let loading = this.data.loading
      if (!loading) {
        this.getActivList(false)
      }
    },

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        title: '活动',
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: '活动',
        query: 'mallId=' + this.options.mallId +  '&changeMid=' + getApp().globalData.mallId + "&pageUrl=" + this.pageUrl
      }
    },
    onRefresh: function() {
      if (this.data.loading) {
        return
      }
      this.setData({
        'activityListJson.PromotionModelList': [],
        'activOldListJson.PromotionModelList': [],
        pageIndex: 0,
        triggred: true,
        isOver: false,
        isOldOver: false,
      })
      this.getActivList(true)
    },
  }),
)
