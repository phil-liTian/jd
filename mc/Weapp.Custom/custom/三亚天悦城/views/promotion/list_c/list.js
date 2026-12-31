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
  categoryID: 0,
  subCategoryID: 0,
}

Page(master.build({

  /**
   * 页面的初始数据
   */
  data: {
    windowHeight: '',
    pageTitle: '领券中心', // 标题
    curtab: 0,
    type: 1, // 页面类型：1:activity, 2:promotion
    bannerUrl: '', // 顶部图片URL
    cateData: {}, // 分类按钮数据
    hasCurrentData: true, // 正常优惠是否还可加载数据,
    hasShowLastData: true, // 是否展示往期活动优惠数据,
    loading: true, // 是否开启加载状态
    loadText: '', // 加载提醒文案
    categoryID: 0,
    subCategoryID: 0,
    orderField: 1,
    pageSize: 10,
    pageIndex: 1,
    hasLoadingText: true, // 显示加载提示文案
    hasNoDataText: false, // 显示无数据文案
    listStyleType: '', // 模板类型
    listClassName: '', // 模板样式名
    currentData: [], // 当前正常数据
    lastData: [], // 往期数据
    showarw: false,// 是否显示箭头
  },


  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function (options) { },

  onShow: function () {
    this.setData({
      categoryID: this.options.cateID,
      subCategoryID: this.options.subCateID,
    })

    if (this.options.t) {
      this.setData({
        type: this.options.t,
      })
    }

    // 获取页面高度用于scroll分页加载
    this.setData({
      windowHeight: getApp().globalData.windowHeight - getApp().globalData.statusBarHeight - 44,
    })
    this.innitCateData()
    this.getCurrentData()
    this.getbanner()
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

  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function () { },

  /**
     * 生命周期函数--监听页面隐藏
     */
   onHide () {
    this.setData({
      hasCurrentData:true,
      pageIndex:1,
      categoryID: 0,
      subCategoryID: 0,
      curtab: 0,
      currentData:[],
      lastData:[],
    })
  },

  // 获取banner图
  getbanner () {
    var postData = {
      MallID: getApp().globalData.mallId,
      Type: this.data.type,
    }
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetListIndex`, postData, {
      successCallback: (res) => {
        if (!common.isNullOrEmpty(res.d)) {
          let bannerUrl = common.formatImgUrl(res.d.Photo, 750, 340)
          this.setData({
            bannerUrl,
          })
        }
      },
      errorCallback: function (res) {
        console.log(res?.e)
      },
    })
  },

  /**
   * 获取当前正常活动优惠数据
   */
  getCurrentData: function () {
    var that = this
    var postData = {
      MallID: this.options.mallId,
      Type: 2,
      pageIndex: that.data.pageIndex,
      pageSize: 10,
      dataType: 0,
      orderField: this.data.orderField,
      shopID: null,
      CategoryID: this.data.categoryID,
      SubCategoryID: this.data.subCategoryID,
      timeType: 0,
      isNeedSign: null,
    }

    if (!that.data.hasCurrentData) {
      that.getLastData()
      return false
    }

    that.setData({
      loading: false,
    })
    var list = []
    var flag = false
    var loadTips = ''
    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetList?_type=3`, postData, {
      successCallback: function (res) {
        var type = res.d.PromotionDisplayStyle // 列表类型
        var displayClassName = that.typeToClassName(type)
        var pageIndex = 1
        if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
          var result = res.d.PromotionModelList // 数据
          list = that.data.currentData.concat(that.formatResultData(result, type))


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
            pageIndex = ++that.data.pageIndex
          } else {
            pageIndex = 1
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
            loadText: '',
          })
          // 需要展示往期数据
          if (that.data.hasShowLastData) {
            that.getLastData()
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
  getLastData () {
    var postData = {
      MallID: this.options.mallId,
      Type: 2,
      pageIndex: this.data.pageIndex,
      pageSize: 10,
      dataType: 1,
      orderField: this.data.orderField,
      shopID: null,
      CategoryID: this.data.categoryID,
      SubCategoryID: this.data.subCategoryID,
      timeType: 0,
      isNeedSign: null,
    }

    this.setData({
      loading: false,
    })

    common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetList?_type=3`, postData, {
      successCallback: (res) => {
        if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
          var result = res.d.PromotionModelList // 数据
          var type = res.d.PromotionDisplayStyle // 列表类型
          var displayClassName = this.typeToClassName(type)

          var list = this.data.lastData.concat(this.formatResultData(result, type))

          var pageIndex = ++this.data.pageIndex
          var flag, loadTips

          console.log(result.length, this.data.pageSize)

          if (result.length < this.data.pageSize) {
            flag = false
            loadTips = '以上为全部'
          } else {
            flag = true
            loadTips = '正在加载中'
          }

          this.setData({
            listStyleType: type,
            listClassName: displayClassName,
            lastData: list,
            pageIndex: pageIndex,
            loading: flag,
            loadText: loadTips,
          })

          console.log('lastData')
          console.log(this.data.lastData)
        } else {
          // 已存在正常数据
          console.log(`that.data.currentData.length = ${this.data.currentData.length}`)
          if (this.data.currentData.length) {
            this.setData({
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: '以上为全部',
            })
          } else {
            this.setData({
              hasNoDataText: true,
              hasLoadingText: false,
            })
          }
        }
      },
      errorCallback: (res) => {
        console.log(`errorCallback = ${JSON.stringify(res)}`)
      },
    })
  },

  /**
   * typeToClassName
   */
  typeToClassName (type) {
    var className

    // 1:左右图文结构
    // 2:文案加阴影，浮在图片底部
    // 3:隐藏底部文案
    // 4:正常结构，文字居左
    // 5:左右两组列表项 ，文字居左
    // 6:正常结构，文字居中，副标题颜色为主题色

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

  /**
  * 初始化分类数据
  */
  innitCateData () {
    if (!this.data.cateData.length) {
      var postData = {}

      common.invokeAPI(`${api.ApiRootUrl_Hui_Promotion}GetCategoryListAll?mallID=${this.options.mallId}&type=${this.options.t}`, postData, {
        successCallback: (res) => {
          if (!common.isNullOrEmpty(res.d)) {
            var result = res.d
            var secondList = []
            let showarw = this.data.showarw
            secondList.push({ ID: -1, Name: '全部', ParentID: 0, TypeIcon: '', Rank: 0, IsLookBackShow: true })
            for (var j = 0; j < result.length; j++) {
              if (result[j].ParentID != -1) {
                secondList.push(result[j])
              }
            }
            showarw = secondList.length > 4 ? true : false

            this.setData({
              secondCateData: secondList,
              showarw,
            })
          }
        },
        errorCallback: (res) => {
          console.log(`errorCallback = ${JSON.stringify(res)}`)
        },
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
          if (itemF.ID == that.data.categoryID) {
            item.title = itemF.Name
            item.selected = true
            itemF.selected = true
            // 显示对应的2级菜单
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
   *选择分类
   * */
  selectedSecondCateMenu (e) {
    var idx = e.currentTarget.dataset.index
    var key = e.currentTarget.dataset.key

    this.setData({
      subCategoryID: key,
      currentData: [],
      lastData: [],
      pageIndex: 1,
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      hasShowLastData: true, // 是否展示往期活动优惠数据,
      loading: true, // 是否开启加载状态
      hasNoDataText: false,
      hasLoadingText: true,
      curtab: idx,
    })
    this.getCurrentData()
  },

  /**
    * 用户点击右上角分享
    */
  onShareAppMessage: function () {
    let shareUrl = this.shareUrl
    return {
      title: '领券中心',
      path: shareUrl,
    }
  },
  onShareTimeline: function () {
    return {
      title: '领券中心',
    }
  },


}))