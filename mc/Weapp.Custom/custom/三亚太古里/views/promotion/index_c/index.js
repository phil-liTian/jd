// views/promotion/activity/index.js
const common = require('../../../utils/common.js')

const $SiteDomain = 'a/hui/'
const $SiteDomain_Res = 'https://res.mallcoo.net/'
const app = getApp()
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: '',
      activityTab: 'current',
      navigationBarHeight: getApp().globalData.statusBarHeight + 44,
      activityHeaderFixed: false,
      activityCurrentLoading: true,
      historyLoading: false,
      historyHasMore: true,
      historyPageIndex: 1,
      historyListStyleType: '',
      hasCustomCalendarBg: false,
      pageTitle: '', // 标题
      type: 0, // 页面类型：1:activity, 2:promotion
      bannerUrl: '', // 顶部图片URL
      cateData: {}, // 分类按钮数据
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      hasShowLastData: true, // 是否展示往期活动优惠数据,
      loading: true, // 是否开启加载状态
      loadText: '', //加载提醒文案
      pageSize: 10,
      pageIndex: 1,
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      listStyleType: '', //模板类型
      listClassName: '', //模板样式名
      currentData: [], //当前正常数据
      lastData: [], //往期数据
      isopenDatePick: false,
      timeType: 0,
      myActivity: '', //我的活动
      recommendData: {}, //推荐位
      calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png', //活动日历背景图
      couponRecordsURL: '',
      triggred: false,
      mark: '',
      locateid:0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {},

    onShow: function() {
      if (this.options.t) {
        this.setData({
          type: this.options.t,
          mark: this.options.t == 1 ? 'wsk_home/activity/index|activity' : 'wsk_home/promotion/index|promotion',
        })
      }
      //获取页面高度用于scroll分页加载
      let myActivity = this.domain + $SiteDomain + this.mallId + '/activity/SignUpRecord'
      this.setData({
        windowHeight: this.options.t == 1 ? getApp().globalData.windowHeight : getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
        myActivity: myActivity,
        couponRecordsURL: `${this.domain}a/hui/${this.mallId}/promotion/prizelist`,
      })
      if (this.options.t == 2) {
        this.getRecommend()
      }
      this.getInitData()
    },

    /**
     * 加载更多
     */
    loadMore: function() {
      if (this.data.type == 1) {
        if (this.data.activityTab === 'history') {
          this.getActivityHistory()
          return
        }
        if (!this.data.hasCurrentData || this.data.activityCurrentLoading) return
      }
      if (this.data.loading) {
        this.getCurrentData()
      }
    },
    openCalendar() {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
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

    //获取商场推荐位
    getRecommend: function() {
      var self = this
      var postData = {
        MallID: getApp().globalData.mallId,
        ModuleID: 7,
        moduleName: '优惠',
        subModuleName: '优惠列表',
        hasPrivateModule: true,
        RefID: '',
        SubModuleID: 71,
        photoWidth: 750,
        photoHeight: 200,
        AppId: getApp().globalData.appId,
      }
      common.invokeAPI(api.ApiRootUrl_Content + 'Recommend/GetRecommend', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var imgUrl = common.formatImgUrl(res.d.Photo, 750, 200, 1, 80, 'jpg')
            res.d.Photo = imgUrl
            if (common.isNullOrEmpty(res.d.ResUrl)) {
              res.d.ResUrl = ''
            }
            self.setData({
              recommendData: res.d,
            })
          }
        },
      })
    },

    /**
     * 获取图片、分类数据、往期展示状态
     */
    getInitData: function() {
      var that = this

      var postData = {
        MallID: that.mallId,
        Type: that.data.type,
      }

      let calendarBgImg = this.data.calendarBgImg
      let locateid = this.data.locateid
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetListIndex', postData, {
        successCallback: function(res) {
          if (res != null && res.d != null) {
            var result = res.d,
              bannerUrl = that.data.type == 1
                ? common.formatImgUrl(result.Photo, 750, 660, 3, 100, '_raw')
                : common.formatImgUrl(result.Photo, 750, 340, 1, 80, 'jpg'),
              len = result.FirstCategoryList.length,
              title = result.Title == null ? (that.data.type == 1 ? '活动列表' : '优惠列表') : result.Title
              locateid = that.data.type == 1?4:3

            if (!common.isNullOrEmpty(result.CalendarBgImg)) {
              calendarBgImg = common.formatImgUrl(result.CalendarBgImg, 686, 110, 1, 80, '_raw')
            }
            if (result.IsHasIcon) {
              result.cateType = 'chart_ex'
              if (len < 5) {
                result.className = 'col' + len
              } else {
                result.className = 'col5'
              }
            } else {
              result.cateType = 'grid_ex'
              if (len <= 3) {
                result.className = 'col' + len
              } else if (len == 4) {
                result.className = 'col2'
              } else {
                result.className = 'col3'
              }
            }
            result.FirstCategoryList.forEach(function(item) {
              item.animtetype = 'atime' + parseInt(Math.random() * 9 + 1)
              item.TypeIconUrl = common.formatImgUrl(item.TypeIcon, 80, 80, 1, 80, '_raw', 4)
              item.hrefUrl =
                that.domain +
                $SiteDomain +
                that.mallId +
                '/promotion/list?cateID=' +
                item.ID +
                '&t=' +
                that.data.type +
                '&orderF=5&subCateID=-1' +
                '&isNew=true'
            })

            var len = result.FirstCategoryList.length

            if (result.cateType == 'chart_ex') {
              //图文类chart_e
              if (len >= 6) {
                result.maxLength = 6 //最多显示5个,如果超过5个，则第5个为'更多'
                var obj = {
                  TypeIconUrl: $SiteDomain_Res + '2.0.0/smc_home/images/more.png',
                  Name: '更多',
                  moreEvent: 'displayAllCateMenu',
                }
                result.FirstCategoryList.splice(4, 0, obj)
              }
            } else {
              //表格类 grid_ex
              if (len >= 7) {
                result.maxLength = 7 //最多显示6个,如果超过6个，则第6个为'更多'
                var obj = {
                  Name: '更多',
                  moreEvent: 'displayAllCateMenu',
                }
                result.FirstCategoryList.splice(5, 0, obj)
              }
            }

            that.setData({
              pageTitle: title,
              locateid,
              bannerUrl: bannerUrl,
              calendarBgImg: calendarBgImg,
              hasCustomCalendarBg: !common.isNullOrEmpty(result.CalendarBgImg),
              activityTab: result.IsLookBackShow ? that.data.activityTab : 'current',
              cateData: result,
              hasShowLastData: result.IsLookBackShow, //是否展示往期数据
            })

            that.getCurrentData() //获取正常活动优惠列表数据
            if (that.data.type == 1 && that.data.activityTab === 'history') that.getActivityHistory()
          }
        },
        errorCallback: function(res) {
          console.log('errorCallback = ' + JSON.stringify(res))
        },
      })
    },
    /**
     * 展开全部分类
     */

    displayAllCateMenu: function(e) {
      var i = e.currentTarget.dataset.idx
      this.data.cateData.maxLength = this.data.cateData.FirstCategoryList.length
      this.data.cateData.FirstCategoryList.splice(i, 1)
      var data = this.data.cateData

      this.setData({
        cateData: data,
      })
    },

    /**
     * 获取当前正常活动优惠数据
     */
    getCurrentData: function() {
      var that = this
      var postData = {
        MallID: that.mallId,
        Type: that.data.type,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        dataType: 0,
        orderField: 1,
      }
      let timeType = this.data.timeType
      if (timeType == 6) {
        postData.timeType = timeType
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }

      if (!that.data.hasCurrentData) {
        that.getLastData()
        return false
      }

      that.setData({
        loading: false,
        activityCurrentLoading: true,
      })
      wx.showLoading({
        mask: true,
        title: '加载中...',
      })
      const requestId = this._currentRequestId = (this._currentRequestId || 0) + 1
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetProIndexList', postData, {
        successCallback: function(res) {
          if (requestId !== that._currentRequestId) return
          wx.hideLoading()
          that.setData({ activityCurrentLoading: false })
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList //数据
            var type = res.d.PromotionDisplayStyle //列表类型
            var displayClassName = that.typeToClassName(type)
            var list = that.data.currentData.concat(that.formatResultData(result, type))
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
              listStyleType: type,
              listClassName: displayClassName,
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
          if (requestId !== that._currentRequestId) return
          wx.hideLoading()
          that.setData({ activityCurrentLoading: false })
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
      if (this.data.type == 1) {
        this.getActivityHistory()
        return
      }
      var that = this
      var postData = {
        MallID: that.mallId,
        Type: that.data.type,
        pageIndex: that.data.pageIndex,
        pageSize: that.data.pageSize,
        dataType: 1,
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
            var type = res.d.PromotionDisplayStyle //列表类型
            var displayClassName = that.typeToClassName(type)
            var list = that.data.lastData.concat(that.formatResultData(result, type))
            var pageIndex = ++that.data.pageIndex
            var flag, loadTips

            console.log(result.length, that.data.pageSize)

            if (result.length < that.data.pageSize) {
              flag = false
              loadTips = '以上为全部'
            } else {
              flag = true
              loadTips = '正在加载中'
            }

            that.setData({
              listStyleType: type,
              listClassName: displayClassName,
              lastData: list,
              pageIndex: pageIndex,
              loading: flag,
              loadText: loadTips,
            })

            console.log('lastData')
            console.log(that.data.lastData)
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

    handleActivityScroll() {
      if (this.data.type != 1) return
      // 大头图底部到达导航栏下沿时切换头部背景。
      this.createSelectorQuery().select('.coupon-banner').boundingClientRect(rect => {
        if (!rect) return
        const activityHeaderFixed = rect.bottom <= this.data.navigationBarHeight
        if (activityHeaderFixed !== this.data.activityHeaderFixed) {
          this.setData({ activityHeaderFixed })
        }
      }).exec()
    },

    switchActivityTab(e) {
      const tab = e.currentTarget.dataset.tab
      if (tab !== 'current' && tab !== 'history') return
      this.setData({ activityTab: tab })
      if (tab === 'history' && !this.data.lastData.length) this.getActivityHistory()
    },

    // 往期列表使用独立页码，切换展示时不影响进行中列表的分页。
    getActivityHistory() {
      if (!this.data.hasShowLastData || this.data.historyLoading || !this.data.historyHasMore) return
      const postData = {
        MallID: this.mallId,
        Type: this.data.type,
        pageIndex: this.data.historyPageIndex,
        pageSize: this.data.pageSize,
        dataType: 1,
        orderField: 5,
      }
      if (this.data.timeType == 6) {
        postData.timeType = this.data.timeType
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }
      const requestId = this._historyRequestId = (this._historyRequestId || 0) + 1
      this.setData({ historyLoading: true })
      common.invokeAPI(api.ApiRootUrl_Hui_Promotion + 'GetProIndexList', postData, {
        successCallback: res => {
          if (requestId !== this._historyRequestId) return
          const data = res.d || {}
          const rows = data.PromotionModelList || []
          const style = data.PromotionDisplayStyle || this.data.listStyleType
          this.setData({
            lastData: this.data.lastData.concat(this.formatResultData(rows, style)),
            historyListStyleType: style,
            historyPageIndex: this.data.historyPageIndex + 1,
            historyHasMore: rows.length >= this.data.pageSize,
            historyLoading: false,
          })
        },
        errorCallback: () => {
          if (requestId === this._historyRequestId) this.setData({ historyLoading: false })
        },
      })
    },

    resetActivityHistory() {
      this._historyRequestId = (this._historyRequestId || 0) + 1
      this.setData({
        historyPageIndex: 1,
        historyHasMore: true,
        historyLoading: false,
        historyListStyleType: '',
      })
    },

    /**
     * typeToClassName
     */
    typeToClassName: function(type) {
      var className

      switch (type) {
        case 3:
        case 4:
          className = 'activeList_v2'
          break
        case 5:
          className = 'activeList_v3'
          break
        case 6:
          className = 'activeList_v4'
          break
        default:
          className = ''
          break
      }

      return className
    },

    /**
     * formatResultData
     */

    formatResultData: function(result, type) {
      var that = this
      result.forEach(function(item) {
        // 调整跳转链接
        if (that.data.type == 1) {
          if (item.Version == 2) {
            item.hrefUrl = that.domain + $SiteDomain + that.mallId + '/activity/detailV2?id=' + item.ID
          } else {
            item.hrefUrl = that.domain + $SiteDomain + that.mallId + '/activity/detail?id=' + item.ID
          }
        } else {
          item.hrefUrl = that.domain + $SiteDomain + that.mallId + '/promotion/detail?id=' + item.ID
        }
        if (item.Avatars && item.Avatars.length > 0) {
          for (var n in item.Avatars) {
            if (common.isNullOrEmpty(item.Avatars[n])) {
              item.Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
            } else {
              if (item.Avatars[n].indexOf('http') == -1) {
                item.Avatars[n] = common.formatImgUrl(item.Avatars[n], 32, 32, 1, 80)
              }
            }
          }
        }

        //状态
        switch (item.Status) {
          case 1:
            item.tagName = '进行中'
            item.tagClassName = 'flag2'
            break
          case 2:
            item.tagName = '即将开始'
            item.tagClassName = 'flag1'
            break
          case 3:
            item.tagName = '已结束'
            item.tagClassName = 'flag3'
            break
          default:
            break
        }

        // 定制活动卡片统一使用横图，避免标准版方图裁切后再次拉伸。
        if (that.data.type == 1) {
          item.imgUrl = common.formatImgUrl(item.Photo, 620, 240, 1, 100, 'jpg')
        } else switch (type) {
          case 1:
            item.imgUrl = common.formatImgUrl(item.Photo, 176, 175, 1, 80, 'jpg')
            break
          case 2:
          case 3:
          case 4:
          case 6:
            item.imgUrl = common.formatImgUrl(item.Photo, 750, 340, 1, 80, 'jpg')
            break
          case 5:
            item.imgUrl = common.formatImgUrl(item.Photo, 370, 230, 1, 80, 'jpg')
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
      this.resetActivityHistory()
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
      if (this.data.type == 1 && this.data.activityTab === 'history') this.getActivityHistory()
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
        title: his.data.pageTitle,
      }
    },

    onRefresh: function() {
      this.resetActivityHistory()
      this.setData({
        hasCurrentData: true,
        pageIndex: 1,
        currentData: [], //当前正常数据
        lastData: [], //往期数据
        triggred: true,
      })
      this.getInitData()
    },
  })
)
