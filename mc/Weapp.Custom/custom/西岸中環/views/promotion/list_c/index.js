// views/promotion/list/index.js
const common = require('../../../utils/common.js')
const $mid = 10057
const api = require('../../../utils/config/api.js')
const $SiteDomain = 'a/hui/'
const app = getApp()
const master = require('../../../utils/app/master.js')
var $copyData = {
  firstCateData: [],
  secondCateData: [],
  CategoryID: 0,
  subCategoryID: 0,
}

Page(master.build({
  /**
   * 页面的初始数据
   */
  data: {
    tabData: [{
      title: '活动',
      select: false,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=1`,
    }, {
      title: '购买',
      select: false,
      url: `${getApp().globalData.domain}a/tuan/${getApp().globalData.mallId}/tuan/index`,
    }, {
      title: '领券',
      select: true,
      url: `${getApp().globalData.domain}a/hui/${getApp().globalData.mallId}/promotion/list?t=2`,
    }],
    //状态列表
    statedata: [{
      id: 0,
      name: '全部',
    }, {
      id: 1,
      name: '即将上线',
    }, {
      id: 2,
      name: '进行中',
    }, {
      id: 3,
      name: '往期领券',
    }],
    curstate: 0,
    indexNum: 0,
    windowHeight: '',
    pageTitle: '优惠列表', // 标题
    type: 1, // 页面类型：1:activity, 2:promotion
    bannerUrl: '', // 顶部图片URL
    cateData: {}, // 分类按钮数据
    hasCurrentData: true, // 正常优惠是否还可加载数据,
    hasShowLastData: true, // 是否展示往期活动优惠数据,
    hiddenCateBox: true, //是否隐藏分类弹窗框
    hiddenSortBox: true, //是否隐藏排序弹窗框
    hiddenMask: true, //是否隐藏遮罩层
    loading: true, // 是否开启加载状态
    loadText: '', //加载提醒文案
    CategoryID: 0,
    subCategoryID: 0,
    orderField: 1,
    SearchType: 0,
    PageSize: 10,
    PageIndex: 1,
    hasLoadingText: true, //显示加载提示文案
    hasNoDataText: false, //显示无数据文案
    listStyleType: '', //模板类型
    listClassName: '', //模板样式名
    currentData: [], //当前正常数据
    lastData: [], //往期数据
    cursort: 0,
    isshowfilter: false,
    sortData: [{
      id: 1,
      Name: '默认排序',
      selected: true,
    }, {
      id: 2,
      Name: '开始时间升序',
      selected: false,
    }, {
      id: 3,
      Name: '开始时间降序',
      selected: false,
    }, {
      id: 4,
      Name: '结束时间升序',
      selected: false,
    }, {
      id: 5,
      Name: '结束时间降序',
      selected: false,
    }], // 默认排序数据
    firstCateData: [], // 优惠左侧数据
    secondCateData: [], // 优惠右侧数据
    showVenue: false,
  },


  /**
   * 生命周期函数--监听页面加载
   */

  onLoad: function () {
    var that = this
    this.setData({
      CategoryID: this.options.cateID,
      subCategoryID: this.options.subCateID,
    })

    if (this.options.t && !this.data.afterFirst) {
      this.setData({
        type: this.options.t,
      })
      this.data.afterFirst = true
    }

    //获取页面高度用于scroll分页加载
    this.setData({
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    })

    //顶部分类导航
    var listNavData = [{
      type: 'cate',
      title: '全部',
      defaultTitle: '全部',
      iconName: 'Siconv2-allpos',
      eventName: 'getCateData',
      selected: false,
    }, {
      type: 'sort',
      title: '默认排序',
      defaultTitle: '默认排序',
      iconName: 'Siconv2-sort',
      eventName: 'getSortData',
      selected: false,
    }]
    this.setData({
      navBarData: listNavData,
    })
    this.resetsort()
    this.innitCateData()
    // this.getInitData()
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

  getSelectData (e) {
    let date = e.detail.date ? common.dateFormat(e.detail.date, 'yyyy-MM-dd') : ''
    let startDate = e.detail.date ? `${date} 00:00:00` : ''
    let endDate = e.detail.date ? `${date} 23:59:59` : ''
    this.setData({
      StarDate: startDate,
      EndDate: endDate,
      PageIndex: 0,
      scrollTop: 0,
      isOver: false,
      isOldOver: false,
      currentData: [],
    })
    this.getCurrentData()
  },

  /**
   * 加载更多
   */
  loadMore: function () {
    console.log(`loading: ${this.data.loading}`)
    if (this.data.loading) {
      this.getCurrentData()
    }
  },

  //筛选弹框
  showfilter () {
    this.setData({
      isshowfilter: !this.data.isshowfilter,
    })
  },

  //排序
  sortclick (e) {
    let idx = e.currentTarget.dataset.index
    let id = e.currentTarget.dataset.id
    //先清空数据
    this.setData({
      cursort: idx,
      orderField: id,
    })
  },

  //确认
  confirmsort () {
    this.setData({
      isshowfilter: false,
      currentData: [],
      PageIndex: 1,
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      loading: true, // 是否开启加载状态
      hasNoDataText: false,
      hasLoadingText: true,
    })
    this.getCurrentData()
  },

  //重置
  resetsort () {
    this.setData({
      isshowfilter: false,
      currentData: [],
      cursort: 0,
      orderField: 1,
      PageIndex: 1,
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      loading: true, // 是否开启加载状态
      hasNoDataText: false,
      hasLoadingText: true,
    })
    this.getCurrentData()
  },

  /**
* 获取分类数据
*/
  getInitData () {
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetCategoryListAll?type=1&mallID=${getApp().globalData.mallId}`, {}, {
      successCallback: (res) => {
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
        this.setData({
          secondCateData: firstResult,
          scrollTop: 0,
        })
        console.log('secondCateData', this.data.secondCateData)
      },
      errorCallback: (res) => {
        wx.showToast({
          icon: 'none',
          duration: 2000,
          title: res.e ? res.e : res.errMsg,
        })
      },
    })
  },

  //切换业态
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
    this.getCurrentData()
  },

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () {

  },

  /**
   * 获取当前正常活动优惠数据
   */
  getCurrentData: function () {
    var postData = {
      MallID: getApp().globalData.mallId,
      PageIndex: this.data.PageIndex,
      PageSize: 10,
      OrderField: this.data.orderField,
      CategoryID: this.data.CategoryID,
      SearchType: this.data.SearchType,
      ShowType: 1,
      StarDate:this.data.StarDate,
      EndDate:this.data.EndDate,
    }

    this.setData({
      loading: false,
    })
    var list = []
    var flag = false
    var loadTips = ''
    common.invokeAPI('https://huiapi.mallcoo.cn' + '/Customized/GetPromotionList', postData, {
      successCallback: (res) => {
        var PageIndex = 1
        if (res.d.PromotionItemList != null && res.d.PromotionItemList.length != 0) {
          var result = res.d.PromotionItemList //数据
          list = this.data.currentData.concat(this.formatResultData(result))
          if (result.length < this.data.PageSize) {
            flag = false
            // loadTips = "以上为全部";
            this.setData({
              hasCurrentData: false,
            })
          }

          if (this.data.hasCurrentData) {
            PageIndex = ++this.data.PageIndex
            flag = true
          } else {
            PageIndex = 1
          }
          this.setData({
            currentData: list,
            PageIndex,
            loading: flag,
            loadText: loadTips,
          })
        } else {
          this.setData({
            hasCurrentData: false,
            hasNoDataText: true,
          })
        }
      },
      errorCallback: (res) => {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  //切换活动状态
  changestate (e) {
    var index = e.currentTarget.dataset.index
    let id = e.currentTarget.dataset.id
    this.setData({
      curstate: index,
      SearchType: id,
      dataNone: 'none',
      loadmsg: '',
      hasNoDataText: false,
      PageIndex: 1,
      currentData: [], //清空列表
    })
    this.getCurrentData()
  },

  /**
   * typeToClassName
   */
  typeToClassName (type) {
    var className

    //1:左右图文结构
    //2:文案加阴影，浮在图片底部
    //3:隐藏底部文案
    //4:正常结构，文字居左
    //5:左右两组列表项 ，文字居左
    //6:正常结构，文字居中，副标题颜色为主题色

    switch (type) {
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
      item.hrefUrl = `${that.domain + $SiteDomain + that.options.mallId}/promotion/detail?id=${item.ID}`

      //进行中的将到期
      if (item.PrmotionStatus == 2) {
        let endtime = new Date(item.EndTime).getTime()
        let nowtime = Date.now()
        let timediff1 = 7 * 24 * 60 * 60 * 1000
        let timediff2 = endtime - nowtime
        if (endtime > nowtime && timediff2 <= timediff1) {
          item.PrmotionStatus = 4
        }
      }

      //状态
      switch (item.PrmotionStatus) {
      case 1:
        item.tagName = '将开始'
        item.tagClassName = 'sflag1'
        break
      case 2:
        item.tagName = '进行中'
        item.tagClassName = 'sflag2'
        break
      case 3:
        item.tagName = '已结束'
        item.tagClassName = 'sflag3'
        break
      case 4:
        item.tagName = '将到期'
        item.tagClassName = 'sflag4'
        break
      default:
        break
      }

      //图片大小
      item.imgUrl = common.formatImgUrl(item.Photo, 190, 254, 1, 80)

      //活动时间
      item.Time = `${common.dateFormat(item.StartTime, 'yyyy.MM.dd')} 至 ${common.dateFormat(item.EndTime, 'yyyy.MM.dd')}`
    })

    return result
  },

  //选项卡
  checkviolation: function (e) {
    var index = e.currentTarget.dataset.index
    let categorie = this.data.secondCateData[index].ID
    this.setData({
      indexNum: index,
      CategoryID: categorie,
      dataNone: 'none',
      loadmsg: '',
      currentData: [], //清空列表
      hasNoDataText: false,
    })
    this.getCurrentData()
  },

  /**
   * 切换顶部选项卡
   */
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
    $copyData.firstCateData = JSON.parse(JSON.stringify(this.data.firstCateData))
    $copyData.secondCateData = JSON.parse(JSON.stringify(this.data.secondCateData))
    $copyData.CategoryID = JSON.parse(JSON.stringify(this.data.CategoryID))
    $copyData.subCategoryID = JSON.parse(JSON.stringify(this.data.subCategoryID))
  },

  /**
  * 初始化分类数据
  */
  innitCateData: function (callback) {
    var that = this
    if (!this.data.cateData.length) {
      var postData = {}

      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetCategoryListAll?mallID=${this.options.mallId}&type=${2}`, postData, {
        successCallback: function (res) {
          if (res == null || res.d == null) return
          var result = res.d
          var firstList = []
          var secondList = []
          secondList.push({ ID: -1, Name: '全部', ParentID: 0, TypeIcon: '', Rank: 0, IsLookBackShow: true })
          for (var j = 0; j < result.length; j++) {
            if (result[j].ParentID == -1) {
              firstList.push(result[j])
            } else {
              secondList.push(result[j])
            }
          }

          that.setData({
            secondCateData: firstList,
          })
          that.innitTitle()
        },
        errorCallback: function (res) {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
      })
    } else {
      that.setData({
      })
    }
  },

  /**
   * 初始化分类
   */
  innitTitle: function (e) {
    var data = []
    var that = this
    this.data.navBarData.forEach(function (item, index) {
      if (item.type == 'cate') {
        that.data.firstCateData.forEach(function (itemF, indexF) {
          if (itemF.ID == that.data.CategoryID) {
            item.title = itemF.Name
            item.selected = true
            itemF.selected = true
            //显示对应的2级菜单
            that.data.secondCateData.forEach(function (itemE, indexE) {
              if (itemF.ID == itemE.ParentID || itemE.ParentID == '0') {
                itemE.hasShow = true
              } else {
                itemF.hasShow = false
              }
              if (itemE.ParentID == '0') {
                itemE.selected = true
              }
            })
          }
        })
      }
    })
    data = this.data.navBarData
    this.setData({
      navBarData: data,
      firstCateData: that.data.firstCateData,
      secondCateData: that.data.secondCateData,
    })
  },


  /** 
   *选中左侧分类
   * */
  selectedFirstCateMenu: function (e) {
    var that = this
    var key = e.currentTarget.dataset.key
    var name = e.currentTarget.dataset.name
    var data = [],
      data1 = [],
      data2 = []
    this.setData({
      CategoryID: key,
      subCategoryID: -1,
    })
    this.data.firstCateData.forEach(function (item, index) {
      if (item.ID === key && item.Name === name) {
        item.selected = true
        if (key == -2) {
          that.data.secondCateData.forEach(function (itemF, indexF) {
            itemF.hasShow = false
          })
          that.data.navBarData.forEach(function (itemN, indexN) {
            if (itemN.type == 'cate') {
              itemN.title = name
              itemN.selected = true
            }
          })

          that.setData({
            PageIndex: 1,
            hasCurrentData: true, // 正常优惠是否还可加载数据,
            hasShowLastData: true, // 是否展示往期活动优惠数据,
            hiddenCateBox: true, //是否隐藏分类弹窗框
            hiddenSortBox: true, //是否隐藏排序弹窗框
            hiddenMask: true, //是否隐藏遮罩层
            loading: true, // 是否开启加载状态
            hasNoDataText: false,
            hasLoadingText: true,
          })
          that.getCurrentData()
          data = that.data.firstCateData
          data1 = that.data.secondCateData
          data2 = that.data.navBarData
          that.setData({
            firstCateData: data,
            secondCateData: data1,
            navBarData: data2,
            hiddenCateBox: true,
            hiddenMask: true,
            currentData: [],
            lastData: [],
            PageIndex: 1,
            hasCurrentData: true, // 正常优惠是否还可加载数据,
            hasShowLastData: true, // 是否展示往期活动优惠数据,
            hiddenCateBox: true, //是否隐藏分类弹窗框
            hiddenSortBox: true, //是否隐藏排序弹窗框
            hiddenMask: true, //是否隐藏遮罩层
            loading: true, // 是否开启加载状态
          })
          return
        }
        //显示对应的2级菜单
        that.data.secondCateData.forEach(function (itemF, indexF) {
          if (key == -2 || key == itemF.ParentID || itemF.ParentID == '0') {
            itemF.hasShow = true
            itemF.selected = false
          } else {
            itemF.hasShow = false
          }
        })
      } else {
        item.selected = false
      }
    })

    data = this.data.firstCateData
    data1 = this.data.secondCateData

    this.setData({
      firstCateData: data,
      secondCateData: data1,
    })
  },

  /** 
   *选中右侧分类
   * */
  selectedSecondCateMenu: function (e) {
    var that = this
    var key = e.currentTarget.dataset.key
    var name = e.currentTarget.dataset.name
    var blockid = e.currentTarget.dataset.blockid
    this.setData({
      subCategoryID: key,
    })

    var data = [],
      data1 = [],
      dataNavBar = []

    this.data.secondCateData.forEach(function (item) {
      if (item.ID == key && item.Name == name) {
        item.selected = true
        that.data.navBarData.forEach(function (itemF, indexF) {
          if (itemF.type == 'cate') {
            if (item.ID == -1) {
              that.data.firstCateData.forEach(function (itemE, indexE) {
                if (itemE.selected == true) {
                  itemF.title = itemE.Name
                }
              })
            } else {
              itemF.title = item.Name
            }

          }
        })
      } else {
        item.selected = false
      }


    })
    dataNavBar = this.data.navBarData
    this.setData({
      navBarData: dataNavBar,
    })
    data = this.data.firstCateData
    data1 = this.data.secondCateData

    this.setData({
      firstCateData: data,
      secondCateData: data1,
      hiddenCateBox: true,
      hiddenMask: true,
      currentData: [],
      lastData: [],
      PageIndex: 1,
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      hasShowLastData: true, // 是否展示往期活动优惠数据,
      hiddenCateBox: true, //是否隐藏分类弹窗框
      hiddenSortBox: true, //是否隐藏排序弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      loading: true, // 是否开启加载状态
      hasNoDataText: false,
      hasLoadingText: true,
    })

    that.setData({
      hasCurrentData: true,
    })
    that.setData({
      loading: true,
    })
    this.getCurrentData()
  },

  /**
   * 展示分类数据
   */
  getCateData: function (callback) {
    var that = this
    that.setData({
      hiddenFloorBox: true,
      hiddenSortBox: true,
      hiddenCateBox: false,
      hiddenMask: false,
      scrollTop: 0,
    })
  },
  /**
   * 埋点方法
   */
  // funTrackPV: function(){

  // },
  /**
    * 用户点击右上角分享
    */
  onShareAppMessage: function () {

    let shareUrl = this.shareUrl
    return {
      title: '优惠',
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: '优惠',
    }
  },


}))