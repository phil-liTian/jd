// views/activity/pastReview/index.js
// 往期回顾页面：与 list 列表页逻辑完全一致,通过 DataType=1 让接口返回往期数据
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
      activOldListJson: {
        PromotionDisplayStyle: 1, //列表风格
        type: 1,
        PromotionModelList: [], //列表数据
      }, //往期回顾列列表

      navBarData: [], //活动大分类数据
      hiddenMask: true, //是否隐藏遮罩层
      activeNavIndex: -1, //当前展开下拉的导航索引，-1表示无
      pageIndex: 0, //正常页数
      pageSize: 10, //数量
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      isOver: false, //是否结束加载数据（正常）
      isOldOver: false, //是否结束加载数据（往期回顾）
      isLookBackShow: true, //是否需要展示往期优惠列表（true：展示）
      sortData: [], // 默认排序数据

      firstFilterData: [], // 筛选左侧数据
      secondFilterData: [], // 筛选右侧数据
      isopenDatePick: false,
      localData: {
        //一级分类ID
        oneID: -1,
        //二级分类ID
        twoID: -1,
        //排序 0:正序 1:倒序
        Sort: 0,
        //专享标签 ActLabel
        ActLabel: '',
        //特色筛选 ActSelLabel
        ActSelLabel: '',
        //时间筛选 StartTime / EndTime
        StartTime: null,
        EndTime: null,
        //数据类型 1:往期回顾 0/不传:正常活动
        DataType: 1,
      },
      myActivity: '', //我的活动
      calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png', //活动日历背景图
      triggred: false,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function (options) {
      let cateID = options.cateID
      let subCateID = options.subCateID
      let localData = this.data.localData
      // 处理 cateID 可能包含 "|" 分隔的多级分类，如 "2044|2440"
      // 第一级作为 CategoryID，第二级作为 SubCategoryID
      if (cateID && String(cateID).indexOf('|') !== -1) {
        const parts = String(cateID).split('|')
        cateID = parts[0]
        subCateID = parts[1] || subCateID
      }
      localData.oneID = cateID
      localData.twoID = subCateID
      // DataType 从 options 传入,默认为 1（往期回顾)
      if (options.DataType !== undefined) {
        localData.DataType = options.DataType
      } else {
        localData.DataType = 1
      }
      var that = this

      // 固定标签列表(写死):运动友好/宠物友好/亲子友好/绿色友好/旅客友好/文化艺术/潮流时尚/银发友好
      var labelColors = ['#F7BF89', '#F7D0A9', '#FEE8D3']
      var labelKeys = ['运动友好', '宠物友好', '亲子友好', '绿色友好', '旅客友好', '文化艺术', '潮流时尚', '银发友好']
      var colorIdx = 0
      var labelList = labelKeys.map(function (name) {
        var isGreen = name === '绿色友好'
        var bg, color
        if (isGreen) {
          bg = '#C8EC9D'
          color = '#234105'
        } else {
          bg = labelColors[colorIdx % 3]
          color = '#8D4C0D'
          colorIdx++
        }
        return {
          key: name,
          label: name,
          bg: bg,
          color: color,
          selected: false,
        }
      })

      //顶部筛选导航——只保留:你的专享(下拉) + 固定标签横滑筛选
      var listNavData = [
        {
          type: 'exclusive',
          index: 0,
          title: '你的专享',
          defaultTitle: '你的专享',
          eventName: 'onNavTap',
          selected: false,
          hasDropdown: true,
          options: [
            { key: '', label: '默认' },
            { key: '业主专享', label: '业主专享' },
            { key: '办公专享', label: '办公专享' },
            { key: '黑金专享', label: '黑金专享' },
            // { key: '白金+专享', label: '白金+专享' },
            // { key: '金卡+专享', label: '金卡+专享' },
          ],
          activeOption: '',
        },
        {
          type: 'label',
          index: 1,
          title: '',
          eventName: '',
          selected: false,
          hasDropdown: false,
          labels: labelList,
        },
      ]

      let myActivity = `a/hui/${getApp().globalData.mallId}/activity/SignUpRecord`
      this.setData({
        navBarData: listNavData,
        localData: localData,
        myActivity: myActivity,
        activeNavIndex: -1,
      })
      this.getInitData()
      this.getActivList(true)

      wx.getSystemInfo({
        success: function (res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
    },

    /**
     * 构建活动费用文案
     */
    buildActFeeText: function (item) {
      var jifen = getApp().globalData.jifen || '积分'
      var fmt = function (n) {
        return parseFloat(n || 0)
      }
      var bonus = fmt(item.PayBonus)
      var amount = fmt(item.PayAmount)
      switch (item.PayType) {
      case 1:
        return bonus + jifen
      case 2:
        return `${amount}元`
      case 3:
        return `${bonus + jifen}+ ${amount}元`
      case 0:
      default:
        return '免费'
      }
    },

    /**
     * 构建日期显示文案与周几
     */
    buildActCaptionTime: function (item) {
      var startDate = item.StartTime ? new Date(item.StartTime) : null
      var endDate = item.EndTime ? new Date(item.EndTime) : null
      if (startDate && endDate) {
        var startDay = `${startDate.getFullYear()}-${startDate.getMonth() + 1}-${startDate.getDate()}`
        var endDay = `${endDate.getFullYear()}-${endDate.getMonth() + 1}-${endDate.getDate()}`
        if (startDay === endDay) {
          item.captiontime = common.dateFormat(item.StartTime, 'yyyy.MM.dd HH:mm')
          item.weekday = ['周日','周一','周二','周三','周四','周五','周六'][startDate.getDay()]
          return
        }
      }
      item.captiontime = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')} - ${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
    },

    onReady: function () {},

    getInitData: function () {},

    /**
     * 获取活动列表数据 - 复用 list 接口,新增 DataType 参数
     */
    getActivList: function (isFirst) {
      let that = this
      if (this.data.isOver) {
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
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Sort = this.data.localData.Sort
      postData.ActLabel = this.data.localData.ActLabel || null
      postData.ActSelLabel = this.data.localData.ActSelLabel || null
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.StartTime = this.data.localData.StartTime || null
      postData.EndTime = this.data.localData.EndTime || null
      postData.PageIndex = this.data.pageIndex
      postData.PageSize = this.data.pageSize
      // 新增 DataType：往期回顾页面固定传 1
      postData.DataType = this.data.localData.DataType || 1

      common.invokeAPI(`${api.ApiRootUrl_Hui_Activity}GetXtdActList`, postData, {
        successCallback: function (res) {
          var proList = res.d && Array.isArray(res.d) ? res.d : []
          
          let activityListJson = that.data.activityListJson
          if (isFirst) {
            activityListJson.PromotionModelList = []
          }
          console.log('proList', proList, activityListJson.PromotionModelList)

          if (proList.length == 0 && activityListJson.PromotionModelList.length == 0) {
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
              loading: false,
              triggred: false,
            })
            return
          }
          if (proList && proList.length > 0) {
            for (var i in proList) {
              proList[i].href = `${that.domain}a/hui/${getApp().globalData.mallId}/activity/detailV2?id=${proList[i].ID}`
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 340, 1, 80, 'jpg')
              that.buildActCaptionTime(proList[i])

              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
              }

              proList[i].feeText = that.buildActFeeText(proList[i])

              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'https://i1.mallcoo.cn/sp_mall/8edfcd06-f44b-4ee8-85d8-c69683ca7a03.png'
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

    /**
     * 排序按钮点击
     */
    onSortTap: function (e) {
      var navData = this.data.navBarData
      var sortItem = navData[0]
      var newOption = sortItem.activeOption === '0' ? '1' : '0'
      sortItem.activeOption = newOption
      var localData = this.data.localData
      localData.Sort = parseInt(newOption)

      this.setData({
        navBarData: navData,
        localData: localData,
        pageIndex: 0,
        isOver: false,
        'activOldListJson.PromotionModelList': [],
        showCalendarDropdown: false,
        hiddenMask: true,
        activeNavIndex: -1,
      })
      this.getActivList(true)
    },

    /**
     * 标签筛选点击
     */
    onLabelTap: function (e) {
      var key = e.currentTarget.dataset.key
      var navData = this.data.navBarData
      var labelNav = navData.find(function (item) { return item.type === 'label' })
      if (!labelNav) return

      var localData = this.data.localData
      var currentSelected = null
      labelNav.labels.forEach(function (lb) {
        if (lb.selected) currentSelected = lb.key
      })

      if (currentSelected === key) {
        labelNav.labels.forEach(function (lb) { lb.selected = false })
        localData.ActSelLabel = ''
        labelNav.selected = false
      } else {
        labelNav.labels.forEach(function (lb) { lb.selected = (lb.key === key) })
        localData.ActSelLabel = key
        labelNav.selected = true
      }

      this.setData({
        navBarData: navData,
        localData: localData,
        pageIndex: 0,
        isOver: false,
        'activOldListJson.PromotionModelList': [],
        showCalendarDropdown: false,
        hiddenMask: true,
        activeNavIndex: -1,
      })
      this.getActivList(true)
    },

    /**
     * 切换顶部选项卡
     */
    onNavTap: function (e) {
      var index = e.currentTarget.dataset.index
      var item = this.data.navBarData[index]
      if (!item.hasDropdown) {
        return
      }
      var activeNavIndex = this.data.activeNavIndex === index ? -1 : index
      this.data.navBarData.forEach(function (navItem, i) {
        if (navItem.type === 'sort') {
          navItem.selected = true
        } else {
          navItem.selected = (i === index)
        }
      })
      this.setData({
        activeNavIndex: activeNavIndex,
        navBarData: this.data.navBarData,
        hiddenMask: activeNavIndex === -1,
        showCalendarDropdown: false,
      })
    },

    /**
     * 下拉选项点击
     */
    onNavOptionTap: function (e) {
      var navIndex = e.currentTarget.dataset.navIndex
      var optionKey = e.currentTarget.dataset.optionKey
      var navData = this.data.navBarData

      navData[navIndex].activeOption = optionKey

      if (optionKey === '') {
        navData[navIndex].title = navData[navIndex].defaultTitle
        navData[navIndex].selected = false
      } else {
        var optionItem = navData[navIndex].options.find(function (opt) {
          return opt.key === optionKey
        })
        if (optionItem) {
          navData[navIndex].title = optionItem.label
          navData[navIndex].selected = true
        }
      }

      navData.forEach(function (navItem) {
        if (navItem.type === 'sort') {
          navItem.selected = true
        }
      })

      var localData = this.data.localData
      if (navData[navIndex].type === 'sort') {
        localData.Sort = parseInt(optionKey)
      } else if (navData[navIndex].type === 'exclusive') {
        localData.ActLabel = optionKey || ''
      } else if (navData[navIndex].type === 'feature') {
        localData.ActSelLabel = optionKey || ''
      } else if (navData[navIndex].type === 'time') {
        var timeResult = this.calcTimeRange(optionKey)
        localData.StartTime = timeResult.StartTime
        localData.EndTime = timeResult.EndTime
      }

      this.setData({
        navBarData: navData,
        localData: localData,
        activeNavIndex: -1,
        hiddenMask: true,
        pageIndex: 0,
        isOver: false,
        'activOldListJson.PromotionModelList': [],
        showCalendarDropdown: false,
      })
      this.getActivList(true)
    },

    calcTimeRange: function (key) {
      var now = new Date()
      var result = { StartTime: null, EndTime: null }
      if (!key) return result

      var fmt = function (d) {
        return `${d.getFullYear()}-${String(d.getMonth() + 1).padStart(2, '0')}-${String(d.getDate()).padStart(2, '0')}`
      }
      var addDays = function (d, n) {
        var nd = new Date(d)
        nd.setDate(nd.getDate() + n)
        return nd
      }
      var day = now.getDay()
      if (key === 'weekend') {
        var sat = day === 0 ? addDays(now, -1) : (day === 6 ? now : addDays(now, 6 - day))
        var sun = day === 0 ? now : (day === 6 ? addDays(now, 1) : addDays(now, 7 - day))
        result.StartTime = fmt(sat)
        result.EndTime = fmt(sun)
      } else if (key === 'week') {
        result.StartTime = fmt(now)
        result.EndTime = fmt(addDays(now, 6))
      } else if (key === 'month') {
        result.StartTime = fmt(now)
        result.EndTime = fmt(addDays(now, 29))
      } else if (key === 'year') {
        result.StartTime = fmt(now)
        result.EndTime = fmt(addDays(now, 364))
      }
      return result
    },

    resetBoxStatus: function () {
      this.setData({
        hiddenCateBox: true,
        hiddenFilterBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        activeNavIndex: -1,
        showCalendarDropdown: false,
      })
    },

    openCalendar () {
      if (!common.isLogin()) {
        common.goAuthPage(this.pageUrl)
        return
      }
      let startDate = this.data.localData.StartTime || ''
      let endDate = this.data.localData.EndTime || ''
      this.setData({
        showCalendarDropdown: true,
        hiddenMask: false,
        activeNavIndex: -1,
      })
      this.selectComponent('#canlender-activity').showCalendar(startDate, endDate)
    },

    onShow: function () {},
    onHide: function () {},
    onUnload: function () {},

    loadMore: function () {
      let loading = this.data.loading
      if (!loading) {
        this.getActivList(false)
      }
    },

    getSelectData (e) {
      let startDate = e.detail.startDate || ''
      let endDate = e.detail.endDate || ''
      let localData = this.data.localData
      let navData = this.data.navBarData
      localData.StartTime = startDate || null
      localData.EndTime = endDate || null

      let timeNav = navData.find(item => item.type === 'time')
      if (timeNav) {
        timeNav.activeOption = ''
        timeNav.selected = false
      }

      if (!startDate && !endDate) {
        let timeNav = navData.find(item => item.type === 'time')
        if (timeNav) {
          timeNav.title = timeNav.defaultTitle
        }
      }

      this.setData({
        localData: localData,
        navBarData: navData,
        pageIndex: 0,
        scrollTop: 0,
        isOver: false,
        showCalendarDropdown: false,
        hiddenMask: true,
      })
      this.getActivList(true)
    },

    onShareAppMessage: function () {
      let shareUrl = this.shareUrl
      return {
        title: '往期回顾',
        path: shareUrl,
      }
    },

    onShareTimeline: function () {
      return {
        title: '往期回顾',
      }
    },

    onRefresh: function () {
      if (this.data.loading) {
        return
      }
      this.setData({
        'activityListJson.PromotionModelList': [],
        'activOldListJson.PromotionModelList': [],
        pageIndex: 0,
        triggred: true,
        isOver: false,
      })
      this.getInitData()
      this.getActivList(true)
    },
  })
)