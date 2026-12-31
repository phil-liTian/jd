// views/promotion/activity/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const api = require('../../../utils/config/api.js')
Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 96,
      swiperIndex: 0,
      //cateData: {}, //进行中的分类数据
      activData: [], //分类按钮数据
      sortData: [], // 默认排序数据
      firstCateData: [], // 活动左侧数据
      secondCateData: [], // 活动右侧数据
      pageSize: 10,
      pageIndex: 1,
      listOnData: [], //进行中的数据
      listBeginData: [], //即将开始的数据
      currentData: [], //当前正常数据
      lastData: [], //往期数据
      timeType: 0,
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      hasShowLastData: true, // 是否展示往期活动优惠数据,
      hasNoDataText: false,
      loading: true, // 是否开启加载状态
      loadText: '', //加载提醒文案
      viewId: '',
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
      triggred: false,
      //hasListOnList: false, // 是否有进行中的数据（未分类）
      // showListBeginEmpty: false,
      // showListOnEmpty: false,
      filterType: 0, //1 分类 2 排序
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function() {
      let myActivity = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/SignUpRecord'
      this.setData({
        myActivity,
      })
      // 获取分类数据
      this.getInitData()
      this.getCategoryData()
      this.getDate()
      this.getActivityList(1)
      this.getActivityList(2)
    },
    scrollToFilter() {
      this.setData({
        viewId: 'filter',
      })
    },

    getDate: function() {
      let date = new Date()
      let year = date.getFullYear()
      let month = this.getMonthName(date.getMonth())
      let day = date.getDate()
      this.setData({
        year,
        month,
        day,
      })
    },
    getMonthName(month) {
      let monthName = ['一月', '二月', '三月', '四月', '五月', '六月', '七月', '八月', '九月', '十月', '十一月', '十二月']
      return monthName[month]
    },

    /**
     * 获取图片、分类数据、往期展示状态
     */
    getInitData: function() {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 1,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetListIndex', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            let result = res.d
            result.FirstCategoryList.forEach(function(item) {
              item.selected = false
            })
            that.setData({
              //cateData: result,
              hasShowLastData: result.IsLookBackShow, //是否展示往期数据
            })
            that.getCurrentData() //获取正常活动优惠列表数据
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    // categoryTap: function(e) {
    //   let idx = e.currentTarget.dataset.idx
    //   let id = e.currentTarget.dataset.id
    //   let cateData = this.data.cateData
    //   cateData.FirstCategoryList.forEach(function(item, index) {
    //     item.selected = idx == index ? !item.selected : false
    //     if (idx == index && !item.selected) {
    //       id = null
    //     }
    //   })
    //   this.setData({
    //     cateData,
    //     showListOnEmpty: false,
    //     listOnData: [],
    //   })
    //   this.getActivityList(2, id)
    // },

    /**
     * 获取当前正常活动优惠数据
     */
    getCurrentData: function(scrollToFilter) {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 1,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        dataType: 0,
        CategoryID: this.data.localData.oneID,
        SubCategoryID: this.data.localData.twoID == 0 ? null : this.data.localData.twoID,
        orderField: this.data.localData.orderField,
      }
      postData.timeType = this.data.localData.timeType
      let timeType = this.data.timeType
      if (timeType == 6) {
        postData.timeType = timeType
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }

      if (!that.data.hasCurrentData && that.data.hasShowLastData) {
        that.getLastData(scrollToFilter)
        return false
      }

      that.setData({
        loading: false,
      })

      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetProIndexList', postData, {
        successCallback: function(res) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据
            var list = that.data.currentData.concat(that.formatResultData(result, 3))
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
                loadTips = '下滑查看更多'
              }
            } else {
              flag = true
              loadTips = '下滑查看更多'
            }

            if (that.data.hasCurrentData) {
              var pageIndex = ++that.data.pageIndex
              that.setData({
                pageIndex: pageIndex,
              })
            } else {
              that.setData({
                pageIndex: 1,
              })

              if (that.data.hasShowLastData) {
                that.getCurrentData(scrollToFilter)
              }
            }

            that.setData({
              currentData: list,
              loading: flag,
              loadText: loadTips,
              triggred: false,
            })
            if (scrollToFilter) {
              that.scrollToFilter()
            }
          } else {
            that.setData({
              hasCurrentData: false,
              triggred: false,
            })
            //需要展示往期数据
            if (that.data.hasShowLastData) {
              that.getCurrentData(scrollToFilter)
            } else {
              that.setData({
                hasNoDataText: true,
              })
              if (scrollToFilter) {
                that.scrollToFilter()
              }
            }
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
          that.setData({
            triggred: false,
          })
          if (scrollToFilter) {
            that.scrollToFilter()
          }
        },
      })
    },

    getActivityList: function(dataType, categoryID) {
      let that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        DataType: dataType,
        pageIndex: 1,
        pageSize: 3,
        CategoryID: categoryID,
        SubCategoryID: null,
      }
      common.invokeAPI(api.ApiRootUrl_Hui_Activity + 'GetActivityList', postData, {
        successCallback: function(res) {
          if (res.d && res.d.ActivityList != null && res.d.ActivityList.length != 0) {
            let result = res.d.ActivityList
            let list = that.formatResultData(result, dataType)
            var listObj = dataType == 1 ? `listBeginData` : `listOnData`
            that.setData({
              [listObj]: list,
              //hasListOnList: dataType == 2 ? true : that.data.hasListOnList,
            })
          }
          // else {
          //   var showObj = dataType == 1 ? `showListBeginEmpty` : `showListOnEmpty`
          //   that.setData({
          //     [showObj]: true,
          //   })
          // }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },

    /**
     * 获取往期活动优惠数据
     */
    getLastData: function(scrollToFilter) {
      var that = this
      var postData = {
        MallID: getApp().globalData.mallId,
        Type: 1,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        dataType: 1,
        CategoryID: this.data.localData.oneID,
        SubCategoryID: this.data.localData.twoID == 0 ? null : this.data.localData.twoID,
        orderField: 5,
      }
      let timeType = this.data.timeType
      if (timeType == 6) {
        postData.timeType = timeType
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }
      that.setData({
        loading: false,
      })

      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetProIndexList', postData, {
        successCallback: function(res) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据
            var list = that.data.lastData.concat(that.formatResultData(result, 3))
            var pageIndex = ++that.data.pageIndex
            var flag, loadTips

            console.log(result.length, that.data.pageSize)

            if (result.length < that.data.pageSize) {
              flag = false
              loadTips = '以上为全部'
            } else {
              flag = true
              loadTips = '下滑查看更多'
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
                loadText: '以上为全部',
              })
            } else {
              that.setData({
                hasNoDataText: true,
              })
            }
          }
          if (scrollToFilter) {
            that.scrollToFilter()
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
          if (scrollToFilter) {
            that.scrollToFilter()
          }
        },
      })
    },

    /**
     * 获取分类数据
     */
    getCategoryData: function() {
      let that = this
      common.invokeAPI(
        api.ApiRootUrl_Hui_Promotion + 'GetCategoryListAll?type=1&mallID=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            let result = res.d
            let isLookBackShow = false
            let firstResult = []
            let secondResult = []
            let navBarData = that.data.navBarData
            for (var i in result) {
              result[i].selected = false
              isLookBackShow = result[i].IsLookBackShow
              if (result[i].ID == -2) {
                result[i].selected = true
              }

              if (result[i].ParentID == -1) {
                firstResult.push(result[i])
              }
            }
            that.setData({
              cateTit: '全部活动',
              isLookBackShow: isLookBackShow,
              navBarData: navBarData,
              activData: result,
              firstCateData: firstResult,
              secondCateData: secondResult,
            })
            that.initSortData()
          },
          errorCallback: function(res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        },
      )
    },

    initSortData: function() {
      var result = [
        {
          Name: '默认排序',
          UpdateOrderField: 1,
          selected: true,
        },
        {
          Name: '开始时间升序',
          UpdateOrderField: 2,
          selected: false,
        },
        {
          Name: '开始时间降序',
          UpdateOrderField: 3,
          selected: false,
        },
        {
          Name: '结束时间升序',
          UpdateOrderField: 4,
          selected: false,
        },
        {
          Name: '结束时间降序',
          UpdateOrderField: 5,
          selected: false,
        },
      ]
      this.setData({
        sortData: result,
        sortTit: '默认排序',
      })
    },

    /**
     * 获取分类数据
     */
    getActivData: function() {
      this.selectComponent('#filter').showCateData()
      this.setData({
        filterType: 1,
      })
    },
    // 切换优惠列表
    selectedFirstCateMenu: function(e) {
      let id = e.detail.data.currentTarget.dataset.key
      let activData = this.data.activData
      let localData = this.data.localData
      localData.oneID = id
      if (id == -2) {
        for (var i in activData) {
          if (activData[i].ID == id) {
            activData[i].selected = true
          } else {
            activData[i].selected = false
          }
        }
        let firstCateData = this.data.firstCateData
        let secondCateData = []
        //navBarData[0].title = "全部活动";
        localData.twoID = -1
        this.setData({
          cateTit: '全部活动',
          localData: localData,
          activData: activData,
          firstCateData: firstCateData,
          secondCateData: secondCateData,
          currentData: [],
          lastData: [],
          pageIndex: 1,
          hasCurrentData: true,
          hasNoDataText: false,
        })
        this.selectComponent('#filter').hiddenFilter()
        this.getCurrentData(true)
      } else {
        let firstCateData = this.data.firstCateData
        for (var i in firstCateData) {
          if (firstCateData[i].ID == id) {
            firstCateData[i].selected = true
          } else {
            firstCateData[i].selected = false
          }
        }
        let secondCateData = []
        let json = {
          ID: -1,
          Name: '全部',
          ParentID: id,
          TypeIcon: '',
          Rank: 0,
          IsLookBackShow: true,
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
        })
      }
    },
    // 选择优惠
    selectedSecondCateMenu: function(e) {
      let id = e.detail.data.currentTarget.dataset.key
      let parentID = e.detail.data.currentTarget.dataset.parent
      let name = e.detail.data.currentTarget.dataset.name
      let activData = this.data.activData
      let localData = this.data.localData
      localData.twoID = id
      for (var i in activData) {
        if (activData[i].ParentID != -1) {
          if (activData[i].ID == id) {
            if (id == -1) {
              if (activData[i].ParentID == parentID) {
                activData[i].selected = true
              } else {
                activData[i].selected = false
              }
            } else {
              activData[i].selected = true
            }
          } else {
            activData[i].selected = false
          }
        }
      }
      let secondCateData = this.data.secondCateData
      if (id == -1) {
        let firstCateData = this.data.firstCateData
        for (var i in firstCateData) {
          if (firstCateData[i].selected) {
            name = firstCateData[i].Name
          }
        }
      }
      this.setData({
        cateTit: name,
        localData: localData,
        activData: activData,
        secondCateData: secondCateData,
        currentData: [],
        lastData: [],
        pageIndex: 1,
        hasCurrentData: true,
        hasNoDataText: false,
      })
      this.selectComponent('#filter').hiddenFilter()
      this.getCurrentData(true)
    },
    /**
     * 获取排序数据
     */
    getSortData: function() {
      this.selectComponent('#filter').showSortData()
      this.setData({
        filterType: 2,
      })
    },
    /**
     * 选择排序-子项
     */
    selectedSortMenu: function(e) {
      let name = e.detail.data.currentTarget.dataset.name
      let sort = e.detail.data.currentTarget.dataset.sort
      let sortData = this.data.sortData
      //let navBarData = this.data.navBarData
      for (var i in sortData) {
        if (sortData[i].UpdateOrderField == sort) {
          sortData[i].selected = true
        } else {
          sortData[i].selected = false
        }
      }
      let localData = this.data.localData
      localData.orderField = sort
      this.setData({
        sortTit: name,
        sortData: sortData,
        hiddenCateBox: true,
        hiddenSortBox: true,
        currentData: [],
        lastData: [],
        pageIndex: 1,
        hasCurrentData: true,
        hasNoDataText: false,
      })
      this.selectComponent('#filter').hiddenFilter()
      this.getCurrentData(true)
    },

    reset: function() {
      let filterType = this.data.filterType
      if (filterType == 1) {
        let activData = this.data.activData
        let localData = this.data.localData
        localData.oneID = -2

        for (var i in activData) {
          if (activData[i].ID == -2) {
            activData[i].selected = true
          } else {
            activData[i].selected = false
          }
        }
        let firstCateData = this.data.firstCateData
        let secondCateData = []
        localData.twoID = -1
        this.setData({
          cateTit: '全部活动',
          localData: localData,
          activData: activData,
          firstCateData: firstCateData,
          secondCateData: secondCateData,
        })
      } else {
        let sortData = this.data.sortData
        let sort = ''
        let name = ''
        for (var n in sortData) {
          sortData[n].selected = n == 0
          if (n == 0) {
            sort = sortData[n].UpdateOrderField
            name = sortData[n].Name
          }
        }
        let localData = this.data.localData
        localData.orderField = sort
        this.setData({
          sortTit: name,
          sortData: sortData,
        })
      }
      this.setData({
        currentData: [],
        lastData: [],
        pageIndex: 1,
        hasCurrentData: true,
        hasNoDataText: false,
        hiddenCateBox: true,
        hiddenSortBox: true,
      })
      this.selectComponent('#filter').hiddenFilter()
      this.getCurrentData(true)
    },

    swiperChage: function(e) {
      let idx = e.detail.current
      this.setData({
        swiperIndex: idx,
      })
    },

    openCalendar() {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      this.selectComponent('#canlender').showCalendar()
    },

    /**
     * formatResultData
     * type: 1,即将开始 2,进行中 3,所有
     */
    formatResultData: function(result, type) {
      result.forEach(function(item) {
        // 调整跳转链接
        if (item.Version >= 2) {
          item.hrefUrl = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + item.ID
        } else {
          item.hrefUrl = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detail?id=' + item.ID
        }
        //状态
        if (type == 3) {
          switch (item.Status) {
            case 1:
              item.tagName = '进行中'
              item.tagClassName = 'on'
              break
            case 2:
              item.tagName = '即将开始'
              item.tagClassName = 'start'
              break
            case 3:
              item.tagName = '已结束'
              item.tagClassName = 'end'
              break
            default:
              break
          }
        }
        //活动时间
        item.Time = common.dateFormat(item.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(item.EndTime, 'yyyy.MM.dd')
        switch (type) {
          case 1:
            //图片大小
            item.imgUrl = common.formatImgUrl(item.Photo, 600, 273, 1, 80)
            item.signStartTime = common.dateFormat(item.SignStartTime, 'yyyy.MM.dd HH:mm:ss')
            break
          case 2:
            //图片大小
            item.imgUrl = common.formatImgUrl(item.Photo, 560, 254, 1, 80)
            break
          case 3:
            //图片大小
            item.imgUrl = common.formatImgUrl(item.Photo, 600, 273, 1, 80)
            break
          default:
            break
        }
      })
      return result
    },
    onShow: function() {},

    /**
     * 加载更多
     */
    loadMore: function() {
      console.log('loadMore')
      if (this.data.loading) {
        this.getCurrentData()
      }
    },

    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    getSelectData(e) {
      let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd')
      let startDate = date + ' 00:00:00'
      let endDate = date + ' 23:59:59'
      let url = `${getApp().globalData.domain}a/hui/${
        getApp().globalData.mallId
      }/promotion/list?type=3&t=1&timeType=6&startDate=${startDate}&endDate=${endDate}`
      common.goRoutePage(url)
    },

    gotoActBeginList() {
      let url = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/list?type=1&t=1'
      common.goRoutePage(url)
    },
    gotoActOnList() {
      let url = getApp().globalData.domain + 'a/hui/' + getApp().globalData.mallId + '/promotion/list?type=2&t=1'
      common.goRoutePage(url)
    },
    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      let shareUrl = this.shareUrl
      return {
        title: this.data.pageTitle,
        path: shareUrl,
      }
    },
    onShareTimeline: function() {
      return {
        title: this.data.pageTitle,
      }
    },
    onRefresh: function() {
      this.setData({
        hasCurrentData: true,
        pageIndex: 1,
        currentData: [], //当前正常数据
        lastData: [], //往期数据
        triggred: true,
        hasNoDataText: false,
        // showListBeginEmpty: false,
        // showListOnEmpty: false,
      })
      this.getCurrentData()
      this.getActivityList(1)
      this.getActivityList(2)
    },
  }),
)
