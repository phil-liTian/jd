// views/promotion/activity/index.js
const common = require('../../../utils/common.js')

const $SiteDomain = 'a/hui/'
const $SiteDomain_Res = 'https://res.mallcoo.net/'
const app = getApp()
const master = require('../../../utils/app/master.js')
const api = require('../../../utils/config/api.js')

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: '',
    pageTitle: '', // 标题
    type: 1, // 页面类型：1:activity, 2:promotion
    bannerUrl: '', // 顶部图片URL
    cateData: {}, // 分类按钮数据
    hasCurrentData: true, // 正常优惠是否还可加载数据,
    hasShowLastData: true, // 是否展示往期活动优惠数据,
    loading: true, // 是否开启加载状态
    loadText: '', // 加载提醒文案
    pageSize: 10,
    pageIndex: 1,
    hasLoadingText: true, // 显示加载提示文案
    hasNoDataText: false, // 显示无数据文案
    listStyleType: '', // 模板类型
    listClassName: '', // 模板样式名
    currentData: [], // 当前正常数据
    lastData: [], // 往期数据
    isopenDatePick: false,
    timeType: 0,
    myActivity: '', // 我的活动 
    recommendData: {}, // 推荐位
    calendarBgImg: 'https://i1.mallcoo.cn/sp_mall/69u2l1b2-9626-4918-8e3c-0fef9b789e52.png',// 活动日历背景图
    couponRecordsURL:'',
    backgroundValue:'transparent url(https://i1.mallcoo.cn/sp_mall/6cuejbbe-beb3-4d47-92ca-2264fcc995f2.png) no-repeat top left',
    navBarData: [{
      type: 'allactive',
      title: '全部活动',
      defaultTitle: '全部活动',
      iconName: 'Siconv2-allpos',
      eventName: 'getActivData',
      selected: false,
    }, {
      type: 'filter',
      title: '筛选',
      defaultTitle: '筛选',
      iconName: 'Siconv2-filter',
      eventName: 'getFilterData',
      selected: false,
    }, {
      type: 'sort',
      title: '默认排序',
      defaultTitle: '默认排序',
      iconName: 'Siconv2-sort',
      eventName: 'getSortData',
      selected: false,
    }], // 活动筛选分类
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
    hiddenCateBox: true, // 是否隐藏活动分类弹窗框
    hiddenFilterBox: true, // 是否隐藏筛选弹窗框
    hiddenSortBox: true, // 是否隐藏排序弹窗框
    hiddenMask: true, // 是否隐藏遮罩层
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) {
    this.getCategoryInitData()
  },

  onShow: function () {
    if (this.options.t) {
      this.setData({
        type: this.options.t,
      })
    }
    // 获取页面高度用于scroll分页加载
    let myActivity = `${this.domain + $SiteDomain + this.mallId}/activity/SignUpRecord`
    this.setData({
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
      myActivity: myActivity,
      couponRecordsURL:`${this.domain}a/hui/${this.mallId}/promotion/prizelist`,
    })
    if (this.options.t == 2){
      this.getRecommend()
    }
    this.getInitData()
  },

  /**
   * 加载更多
   */
  loadMore: function () {
    if (this.data.loading) {
      this.getCurrentData()
    }
  },
  openCalendar () {
    if(!common.isLogin()){
      common.goAuthPage(this.pageUrl)
      return
    }
    let url = `${this.domain + $SiteDomain + this.mallId}/promotion/calendar`
    
      common.goRoutePage(url)
  
    // this.setData({
    //   hiddenFilterBox: true,
    //   hiddenMask: true,
    // })
    // this.selectComponent('#canlender').showCalendar()
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

   // 获取商场推荐位
   getRecommend: function () {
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
    }
    common.invokeAPI(`${api.ApiRootUrl_Content}Recommend/GetRecommend`, postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var imgUrl = common.formatImgUrl(res.d.Photo,750,200,1,100,'_raw')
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
  getInitData: function () {
    var that = this

    var postData = {
      MallID: that.mallId,
      Type: that.data.type,
    }

    let calendarBgImg = this.data.calendarBgImg
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetListIndex`, postData, {

      successCallback: function (res) {
        if (res != null && res.d != null) {
          var result = res.d,
            bannerUrl = common.formatImgUrl(result.Photo, 750, 340),
            len = result.FirstCategoryList.length,
            title = result.Title == null ? (that.data.type == 1 ? '活动列表' : '优惠列表') : result.Title
          
          if(!common.isNullOrEmpty(result.CalendarBgImg)){
            calendarBgImg = common.formatImgUrl(result.CalendarBgImg, 686, 110)
          }
          if (result.IsHasIcon) {
            result.cateType = 'chart_ex'
            if (len < 5) {
              result.className = `col${len}`
            } else {
              result.className = 'col5'
            }
          } else {
            result.cateType = 'grid_ex'
            if (len <= 3) {
              result.className = `col${len}`
            } else if (len == 4) {
              result.className = 'col2'
            } else {
              result.className = 'col3'
            }
          }
          result.FirstCategoryList.forEach(function (item) {
            item.animtetype = `atime${parseInt(Math.random() * 9 + 1)}`
            item.TypeIconUrl = common.formatImgUrl(item.TypeIcon, 80, 80, 1, 80, '_raw', 4)
            item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/promotion/list?cateID=${item.ID}&t=${that.data.type}&orderF=5&subCateID=-1` + '&isNew=true'
          })

          var len = result.FirstCategoryList.length

          if (result.cateType == 'chart_ex') { // 图文类chart_e
            if (len >= 6) {
              result.maxLength = 6 // 最多显示5个,如果超过5个，则第5个为'更多'
              var obj = {
                TypeIconUrl: `${$SiteDomain_Res}2.0.0/smc_home/images/more.png`,
                Name: '更多',
                moreEvent: 'displayAllCateMenu',
              }
              result.FirstCategoryList.splice(4, 0, obj)
            }
          } else { // 表格类 grid_ex
            if (len >= 7) {
              result.maxLength = 7 // 最多显示6个,如果超过6个，则第6个为'更多'
              var obj = {
                Name: '更多',
                moreEvent: 'displayAllCateMenu',
              }
              result.FirstCategoryList.splice(5, 0, obj)
            }
          }

          that.setData({
            pageTitle: title,
            bannerUrl: bannerUrl,
            calendarBgImg: calendarBgImg,
            cateData: result,
            hasShowLastData: result.IsLookBackShow, // 是否展示往期数据
          })

          that.getCurrentData() // 获取正常活动优惠列表数据
        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },
  /**
   * 展开全部分类
   */

  displayAllCateMenu: function (e) {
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
  getCurrentData: function () {
    var that = this
    var postData = {
      MallID: that.mallId,
      Type: that.data.type,
      pageIndex: that.data.pageIndex,
      pageSize: that.data.pageSize,
      dataType: 0,
      orderField: this.data.localData.orderField,
    }

    // 新增活动筛选参数
    if (this.data.type == 1) {
      postData.timeType = this.data.localData.timeType
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.isNeedSign = this.data.localData.isNeedSign
    }

    let timeType = this.data.timeType
    if (timeType == 6){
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
    })

    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`, postData, {
      successCallback: function (res) {
        if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
          var result = res.d.PromotionModelList // 数据
          var type = res.d.PromotionDisplayStyle // 列表类型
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
          })

        } else {
          that.setData({
            hasCurrentData: false,
          })
          // 需要展示往期数据
          if (that.data.hasShowLastData) {
            that.getCurrentData()
          } else {
            that.setData({
              hasLoadingText: false,
            })
          }
        }
      },
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  /**
   * 获取往期活动优惠数据
   */
  getLastData: function () {
    var that = this
    var postData = {
      MallID: that.mallId,
      Type: that.data.type,
      pageIndex: that.data.pageIndex,
      pageSize: that.data.pageSize,
      dataType: 1,
      orderField: 5,
    }

    // 新增活动筛选参数
    if (this.data.type == 1) {
      postData.timeType = this.data.localData.timeType
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.isNeedSign = this.data.localData.isNeedSign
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

    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetProIndexList`, postData, {
      successCallback: function (res) {
        if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
          var result = res.d.PromotionModelList // 数据
          var type = res.d.PromotionDisplayStyle // 列表类型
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
          // 已存在正常数据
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
      errorCallback: function (res) {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  /**
   * typeToClassName
   */
  typeToClassName: function (type) {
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

  formatResultData: function (result, type) {
    var that = this
    result.forEach(function (item) {
      // 调整跳转链接
      if (that.data.type == 1) {
        if (item.Version == 2) {
          item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/activity/detailV2?id=${item.ID}`
        } else {
          item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/activity/detail?id=${item.ID}`
        }

      } else {
        item.hrefUrl = `${that.domain + $SiteDomain + that.mallId}/promotion/detail?id=${item.ID}`
      }
      if (item.Avatars && item.Avatars.length > 0) {
        for (var n in item.Avatars) {
          if (common.isNullOrEmpty(item.Avatars[n])) {
            item.Avatars[n] = 'https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
          }else{
            if (item.Avatars[n].indexOf('http') == -1){
              item.Avatars[n] = common.formatImgUrl(item.Avatars[n], 32, 32, 1, 80)
            }
          }
        }
      }
      
      // 状态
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

      // 图片大小
      switch (type) {
        case 1:
          item.imgUrl = common.formatImgUrl(item.Photo, 176, 175, 1, 80)
          break
        case 2:
        case 3:
        case 4:
        case 6:
          item.imgUrl = common.formatImgUrl(item.Photo, 750, 340, 1, 80)
          break
        case 5:
          item.imgUrl = common.formatImgUrl(item.Photo, 370, 230, 1, 80)
          break
        default:
          break
      }

      // 活动时间
      item.Time = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')}-${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
    })
    return result
  },

  getSelectData (e) {
    let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd')
    let startDate = `${date} 00:00:00`
    let endDate = `${date} 23:59:59` 
    this.setData({
      timeType: 6,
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
   * 获取分类数据
   */
   getCategoryInitData: function () {
    let oneID = this.data.localData.oneID
    console.log(`oneid = ${oneID}`)
    let twoID = this.data.twoID
    let that = this
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetCategoryListAll?type=1&mallID=${getApp().globalData.mallId}`, {}, {
      successCallback: function (res) {
        let result = res.d
        let isLookBackShow = false
        let firstResult = []
        let secondResult = []
        let name = ''
        let navBarData = that.data.navBarData
        for (var i in result) {
          result[i].selected = false
          isLookBackShow = result[i].IsLookBackShow
          if (oneID != -1){
            if (result[i].ID == oneID){
              result[i].selected = true
              name = result[i].Name
              navBarData[0].title = name
              navBarData[0].selected = true
            }
          }else{
            if (result[i].ID == -2) {
              result[i].selected = true
            }
          }
          if (result[i].ParentID == -1) {
            firstResult.push(result[i])
          }
        }
        if(oneID != -1){
          let json = {
            'ID': -1,
            'Name': '全部',
            'ParentID': oneID,
            'TypeIcon': '',
            'Rank': 0,
            'IsLookBackShow': true,
            'selected':true,
          }
          result.splice(1, 0, json)
          for (var i in result) {
            if (result[i].ParentID == oneID) {
              var data = result[i]
              secondResult.push(data)
            }
          }
        }
        that.setData({
          isLookBackShow: isLookBackShow,
          navBarData: navBarData,
          activData: result,
          firstCateData: firstResult,
          secondCateData: secondResult,
          scrollTop: 0,
        })
        that.initFilterData()
        that.initSortData()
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

  initFilterData: function () {
    let filterData = [{
      ID: -2,
      Name: '活动时间',
      ParentID: -1,
      TimeType: -1,
      UpdateIsNeedSign: null,
      selected: true,
    }, {
      ID: 100,
      Name: '全部报名时间',
      ParentID: -2,
      TimeType: 0,
      UpdateIsNeedSign: null,
      selected: false,
    }, {
      ID: 101,
      Name: '今天',
      ParentID: -2,
      Rank: 23,
      TimeType: 1,
      UpdateIsNeedSign: null,
      selected: false,
    }, {
      ID: 102,
      Name: '明天',
      ParentID: -2,
      TimeType: 2,
      UpdateIsNeedSign: null,
      selected: false,
    }, {
      ID: 103,
      Name: '后天',
      ParentID: -2,
      TimeType: 3,
      UpdateIsNeedSign: null,
      selected: false,
    }, {
      ID: 104,
      Name: '本周六',
      ParentID: -2,
      TimeType: 4,
      UpdateIsNeedSign: null,
      selected: false,
    }, {
      ID: 105,
      Name: '本周日',
      ParentID: -2,
      TimeType: 5,
      UpdateIsNeedSign: null,
      selected: false,
    },
    {
      ID: -3,
      Name: '报名',
      ParentID: -1,
      TimeType: -1,
      UpdateIsNeedSign: null,
      selected: false,
    }, {
      ID: 200,
      Name: '全部',
      ParentID: -3,
      TimeType: 0,
      UpdateIsNeedSign: 'all',
      selected: false,
    }, {
      ID: 201,
      Name: '需要',
      ParentID: -3,
      TimeType: 0,
      UpdateIsNeedSign: true,
      selected: false,
    }, {
      ID: 202,
      Name: '不需要',
      ParentID: -3,
      TimeType: 0,
      UpdateIsNeedSign: false,
      selected: false,
    }]
    var firstResult = []
    var secondResult = []
    for (var i in filterData) {
      if (filterData[i].ParentID == -1) {
        firstResult.push(filterData[i])
      }
      if (filterData[i].ParentID == -2) {
        secondResult.push(filterData[i])
      }
    }
    this.setData({
      filterData: filterData,
      firstFilterData: firstResult,
      secondFilterData: secondResult,
    })
  },

  initSortData: function () {
    var result = [{
      Name: '默认排序',
      UpdateOrderField: 1,
      selected: true,
    }, {
      Name: '开始时间升序',
      UpdateOrderField: 2,
      selected: false,
    }, {
      Name: '开始时间降序',
      UpdateOrderField: 3,
      selected: false,
    }, {
      Name: '结束时间升序',
      UpdateOrderField: 4,
      selected: false,
    }, {
      Name: '结束时间降序',
      UpdateOrderField: 5,
      selected: false,
    }]
    this.setData({
      sortData: result,
    })
  },

  selectedNavMenu: function (e) {
    var data = []
    var type = e.currentTarget.dataset.type

    this.data.navBarData.forEach(function (item, index) {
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

  // 点击遮罩
  resetBoxStatus: function () {
    this.setData({
      hiddenCateBox: true,
      hiddenFilterBox: true,
      hiddenSortBox: true,
      hiddenMask: true,
    })
  },

  // 切换优惠列表
  selectedFirstCateMenu: function (e) {
    let id = e.currentTarget.dataset.key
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
      let navBarData = this.data.navBarData
      // let activOldListJson = this.data.activOldListJson;
      // activOldListJson.PromotionModelList = [];
      navBarData[0].title = '全部活动'
      localData.twoID = -1
      this.setData({
        pageIndex: 1,
        localData: localData,
        activData: activData,
        firstCateData: firstCateData,
        secondCateData: secondCateData,
        lastData: [],
        currentData: [],
        navBarData: navBarData,
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        scrollTop: 0,
        isOver: false,
        isOldOver: false,
        hasCurrentData: true,
      })
      this.getCurrentData()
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
      })
    }
  },

  // 选择优惠
  selectedSecondCateMenu: function (e) {
    let id = e.currentTarget.dataset.key
    let parentID = e.currentTarget.dataset.parent
    let name = e.currentTarget.dataset.name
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
    let navBarData = this.data.navBarData
    // let activOldListJson = this.data.activOldListJson;
    // activOldListJson.PromotionModelList = [];
    if (id == -1) {
      let firstCateData = this.data.firstCateData
      for (var i in firstCateData) {
        if (firstCateData[i].selected) {
          navBarData[0].title = firstCateData[i].Name
        }
      }
    } else {
      navBarData[0].title = name
    }
    this.setData({
      pageIndex: 1,
      localData: localData,
      activData: activData,
      secondCateData: secondCateData,
      lastData: [],
      currentData: [],
      navBarData: navBarData,
      hiddenCateBox: true,
      hiddenFilterBox: true,
      hiddenSortBox: true,
      hiddenMask: true,
      scrollTop: 0,
      isOver: false,
      isOldOver:false,
      hasCurrentData: true,
    })
    this.getCurrentData()
  },

  selectedFirstFilterMenu: function (e) {
    let id = e.currentTarget.dataset.key
    let filterData = this.data.filterData
    let firstFilterData = this.data.firstFilterData
    for (var i in firstFilterData) {
      if (firstFilterData[i].ID == id) {
        firstFilterData[i].selected = true
      } else {
        firstFilterData[i].selected = false
      }
    }
    let secondFilterData = []
    for (var i in filterData) {
      if (filterData[i].ParentID == id) {
        secondFilterData.push(filterData[i])
      }
    }
    this.setData({
      firstFilterData: firstFilterData,
      secondFilterData: secondFilterData,
    })
  },

  selectedSecondFilterMenu: function (e) {
    let id = e.currentTarget.dataset.key
    let name = e.currentTarget.dataset.name
    let timeType = e.currentTarget.dataset.time
    let isNeedSign = e.currentTarget.dataset.sign
    let filterData = this.data.filterData
    for (var i in filterData) {
      if (filterData[i].ParentID != -1) {
        if (filterData[i].ID == id) {
          filterData[i].selected = true
        } else {
          filterData[i].selected = false
        }
      }
    }
    if (id == 100 || id == 200) {
      name = '筛选'
    }
    let secondFilterData = this.data.secondFilterData
    let navBarData = this.data.navBarData
    navBarData[1].title = name
    let localData = this.data.localData
    localData.timeType = timeType
    localData.isNeedSign = isNeedSign
    // let activOldListJson = this.data.activOldListJson;
    // activOldListJson.PromotionModelList = [];
    this.setData({
      pageIndex: 1,
      localData: localData,
      filterData: filterData,
      secondFilterData: secondFilterData,
      lastData: [],
      currentData: [],
      navBarData: navBarData,
      hiddenCateBox: true,
      hiddenFilterBox: true,
      hiddenSortBox: true,
      hiddenMask: true,
      isOver: false,
      isOldOver: false,
      hasCurrentData: true,
    })
    this.selectComponent('#canlender')._removeAllSelect()
    this.getCurrentData()
  },

  /**
   * 选择排序-子项
   */
   selectedSortMenu: function (e) {
    let name = e.currentTarget.dataset.name
    let sort = e.currentTarget.dataset.sort
    let sortData = this.data.sortData
    let navBarData = this.data.navBarData
    for (var i in sortData) {
      if (sortData[i].UpdateOrderField == sort) {
        sortData[i].selected = true
      } else {
        sortData[i].selected = false
      }
    }
    navBarData[2].title = name
    let localData = this.data.localData
    localData.orderField = sort
    // let activOldListJson = this.data.activOldListJson;
    // activOldListJson.PromotionModelList = [];
    this.setData({
      pageIndex: 1,
      navBarData: navBarData,
      lastData: [],
      currentData: [],
      sortData: sortData,
      hiddenCateBox: true,
      hiddenFilterBox: true,
      hiddenSortBox: true,
      hiddenMask: true,
      isOver: false,
      isOldOver: false,
      hasCurrentData: true,
    })
    this.getCurrentData()
  },

  /**
   * 获取筛选数据
   */
   getFilterData: function () {
    this.setData({
      hiddenCateBox: true,
      hiddenFilterBox: false,
      hiddenSortBox: true,
      hiddenMask: false,
      scrollTop: 0,
    })
  },

  /**
   * 获取排序数据
   */
   getSortData: function () {
    this.setData({
      hiddenCateBox: true,
      hiddenFilterBox: true,
      hiddenSortBox: false,
      hiddenMask: false,
      scrollTop: 0,
    })
  },

  /**
   * 获取分类数据
   */
   getActivData: function (callback) {
    this.setData({
      hiddenCateBox: false,
      hiddenFilterBox: true,
      hiddenSortBox: true,
      hiddenMask: false,
      scrollTop: 0,
    })
  },

  /**
      * 用户点击右上角分享
      */
  onShareAppMessage: function () {

    let shareUrl = this.shareUrl
    return {
      title: this.data.pageTitle,
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: his.data.pageTitle,
    }
  },

}))
