// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')


Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    navigationBarHeight: (getApp().globalData.statusBarHeight + 44),
    windowHeight: '',
    tabList: [{
      type: 0,
      name: '全部',
      select: true,
    },
    {
      type: 1,
      name: '报名中',
      select: false,
    }, {
      type: 2,
      name: '即将开始',
      select: false,
    }, {
      type: 3,
      name: '往期活动',
      select: false,
    }],
    promotionModelList: [], // 列表数据
    firstCateData: [], // 一级分类
    secondCateData: [], // 二级分类
    venueName: '选择场馆',
    showVenue: false,
    localData: {
      // 一级分类ID
      oneID: -1,
      // 二级分类ID
      twoID: -1,
      // 活动时间：0：全部时间 1：今天 2：明天 3：后台 4：本周六 5：本周日
      timeType: 0,
      // 是否需要报名 null：不限制 true:需要 false：不需要
      isNeedSign: null,
      // 排序 1:默认排序; 2：开始时间升序; 3：开始时间降序; 4：结束时间升序; 5：结束时间降序;
      orderField: 1,
    },
    pageIndex: 0, // 正常页数
    pageSize: 10, // 数量
    loadText: '', // 加载提醒文案
    hasLoadingText: true, // 显示加载提示文案
    hasNoDataText: false, // 显示无数据文案
    isOver: false, // 是否结束加载数据（正常）
    jifen: getApp().globalData.jifen,
    tabType: 0,
    tabData: [{
      title: '活动',
      select: true,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1`,
    }, {
      title: '购买',
      select: false,
      url: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`,
    }, {
      title: '领券',
      select: false,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2`,
    }],
  },

  /**
* 获取分类数据
*/
  getInitData: function () {
    let that = this
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetCategoryListAll?type=1&mallID=${getApp().globalData.mallId}`, {}, {
      successCallback: function (res) {
        let result = res.d
        let firstResult = []
        let secondResult = []
        for (var i in result) {
          result[i].selected = false
          if (result[i].ID == -2) {
            result[i].selected = true
          }
          if (result[i].ParentID == -1) {
            firstResult.push(result[i])
          }
        }
        that.setData({
          activData: result,
          firstCateData: firstResult,
          secondCateData: secondResult,
          scrollTop: 0,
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
  getActivList: function () {
    let that = this
    let isOver = this.data.isOver
    if (isOver) {
      return
    } // //有效期数据加载完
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
    postData.dataType = 0
    let timeType = this.data.localData.timeType
    if (timeType == 6) {
      postData.StartDate = this.data.startDate
      postData.EndDate = this.data.endDate
    }
    let postUrl = ''
    const type = this.data.tabType
    switch (type) {
    case 0:
      postUrl = `${api.ApiRootUrl_Hui_Promotion}GetList`
      break
    case 1:
      postUrl = `${api.ApiRootUrl_Hui_Activity}GetActivityList`
      postData.DataType = 2
      break
    case 2:
      postUrl = `${api.ApiRootUrl_Hui_Activity}GetActivityList`
      postData.DataType = 1
      break
    case 3:
      postUrl = `${api.ApiRootUrl_Hui_Promotion}GetList`
      postData.dataType = 1
      break
    }
    common.invokeAPI(postUrl, postData, {
      successCallback: function (res) {
        let result = res.d
        if ((type == 1 || type == 2) && !result) {
          that.setData({
            hasNoDataText: true,
            hasLoadingText: false,
          })
          return
        }
        var proList
        if (type == 1 || type == 2) {
          proList = result.ActivityList ? result.ActivityList : []
        } else {
          proList = result.PromotionModelList ? result.PromotionModelList : []
        }
        let promotionModelList = that.data.promotionModelList

        if (proList.length == 0 && promotionModelList.length == 0) {
          that.setData({
            hasNoDataText: true,
            hasLoadingText: false,
          })
          return
        }
        if (proList && proList.length > 0) {
          for (var i in proList) {
            proList[i].href = `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
            const item = proList[i]
            proList[i].photoShow = common.formatImgUrl(item.PhotoSmall || item.MidPhotoForList || item.Photo, 190, 253, 1, 100, '_raw')
            proList[i].captiontime = `${common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd')}至${common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')}`
            let status = proList[i].Status
            status = type == 1 ? 1 : status
            status = type == 2 ? 2 : status
            switch (status) {
            case 1:
              proList[i].flag = ''
              proList[i].statusStr = '进行中'
              break
            case 2:
              proList[i].flag = 'start'
              proList[i].statusStr = '将开始'
              break
            case 3:
              proList[i].flag = 'end'
              proList[i].statusStr = '已结束'
              break
            }
            if (status == 1) {
              proList[i].flag = ''
            } else if (status == 2) {
              proList[i].flag = 'start'
            } else if (status == 3) {
              proList[i].flag = 'end'
            }
            proList[i].isFree = proList[i].PayAmount == 0 && proList[i].PayBonus == 0
            promotionModelList.push(proList[i])
          }
        }
        if (proList.length < that.data.pageSize) {
          that.setData({
            isOver: true,
            hasNoDataText: false,
            hasLoadingText: true,
            loadText: '以上为全部',
          })

        }
        that.setData({
          loading: false,
          promotionModelList,
          triggred: false,
        })
      },
      errorCallback: function (res) {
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
  selectedFirstCateMenu: function (e) {
    let id = e.currentTarget.dataset.key
    let activData = this.data.activData
    let localData = this.data.localData
    localData.oneID = id
    if (id == -2) {
      for (var i in activData) {
        activData[i].selected = activData[i].ID == id
      }
      let firstCateData = this.data.firstCateData
      let secondCateData = []
      localData.twoID = -1
      this.setData({
        pageIndex: 0,
        localData: localData,
        activData: activData,
        firstCateData: firstCateData,
        secondCateData: secondCateData,
        venueName: '全部',
        scrollTop: 0,
        isOver: false,
        showVenue: false,
        promotionModelList: [],
        ['localData.twoID']: -1,
      })
      this.getActivList()
    } else {
      let firstCateData = this.data.firstCateData
      let venueName = ''
      let oneID = ''
      for (var i in firstCateData) {
        if(firstCateData[i].ID == id) {
          firstCateData[i].selected = firstCateData[i].ID == id
          venueName = firstCateData[i].Name
          oneID = firstCateData[i].ID
        }else {
          firstCateData[i].selected = false

        }
      
      }
      let secondCateData = []
      let json = {
        'ID': -1,
        'Name': '全部',
        'ParentID': id,
        'TypeIcon': '',
        'Rank': 0,
        'IsLookBackShow': true,
      }
      let isHaveJson = false
      for (var i in activData) {
        if (activData[i].ID == json.ID && activData[i].ParentID == json.ParentID) {
          isHaveJson = true
        }
      }
      if (!isHaveJson) {
        activData.splice(1, 0, json)
      }
      for (var i in activData) {
        if (activData[i].ParentID == id) {
          var data = activData[i]
          secondCateData.push(data)
        }
      }

      this.setData({
        localData: localData,
        activData: activData,
        firstCateData: firstCateData,
        secondCateData: secondCateData,
        showVenue: false,
        venueName,
        scrollTop: 0,
        pageIndex: 0,
        promotionModelList: [],
        ['localData.twoID']: -1,
        ['localData.oneID']: oneID,
        isOver: false,
      })
      this.getActivList()
    }
  },
  selectedSecondCateMenu: function (e) {
    let id = e.currentTarget.dataset.key
    let parentID = e.currentTarget.dataset.parent
    let activData = this.data.activData
    let localData = this.data.localData
    localData.twoID = id
    for (var i in activData) {
      if (activData[i].ParentID != -1) {
        if (activData[i].ID == id) {
          if (id == -1) {
            activData[i].selected = activData[i].ParentID == parentID
          } else {
            activData[i].selected = true
          }
        } else {
          activData[i].selected = false
        }
      }
    }
    let secondCateData = this.data.secondCateData
    this.setData({
      pageIndex: 0,
      localData: localData,
      activData: activData,
      scrollTop: 0,
      isOver: false,
      secondCateData,
      promotionModelList: [],
    })
    this.getActivList()
  },

  /**
   * 页面上拉触底事件的处理函数
   */
  loadMore: function () {
    let loading = this.data.loading
    if (!loading) {
      this.getActivList()
    }
  },
  getSelectData (e) {
    let date = e.detail.date ? common.dateFormat(e.detail.date, 'yyyy-MM-dd') : ''
    let startDate = e.detail.date ? `${date} 00:00:00` : ''
    let endDate = e.detail.date ? `${date} 23:59:59` : ''
    let localData = this.data.localData
    localData.timeType = e.detail.date ? 6 : 0
    this.setData({
      localData: localData,
      startDate: startDate,
      endDate: endDate,
      pageIndex: 0,
      scrollTop: 0,
      isOver: false,
      isOldOver: false,
      promotionModelList: [],
    })
    this.getActivList()
  },

  gotoPage: function (e) {
    if (e.currentTarget.dataset.url) {
      common.goRoutePage(e.currentTarget.dataset.url)
    }
  },
  selectedTab: function (e) {
    var type = e.currentTarget.dataset.type
    let tabList = this.data.tabList
    let tabType
    tabList.forEach(ele => {
      ele.select = ele.type == type
      tabType = ele.select ? ele.type : tabType
    })
    if (tabType != this.data.tabType) {
      this.setData({
        pageIndex: 0,
        scrollTop: 0,
        isOver: false,
        tabType,
        tabList,
        promotionModelList: [],
      })
      this.getActivList()
    }
  },

  showVenue: function () {
    this.setData({
      showVenue: true,
    })
  },
  closeVenue: function () {
    this.setData({
      showVenue: false,
    })
  },
  openCalendar () {
    if (!common.isLogin()) {
      common.goAuthPage(this.pageUrl)
      return
    }
    this.selectComponent('#canlender').showCalendar()
  },

  /**
  * 用户点击右上角分享
  */
  onShareAppMessage: function () {

    let shareUrl = this.shareUrl
    return {
      title: '活动',
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: '活动',
    }
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    var that = this
    wx.getSystemInfo({
      success: function (res) {
        that.setData({
          windowHeight: res.windowHeight - that.data.navigationBarHeight - 128,
        })
      },
    })
    this.getInitData()
    this.getActivList()
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 生命周期函数--监听页面显示
   */
  onShow: function () {

  },

  /**
   * 生命周期函数--监听页面隐藏
   */
  onHide: function () {

  },

  /**
   * 生命周期函数--监听页面卸载
   */
  onUnload: function () {

  },

}))
