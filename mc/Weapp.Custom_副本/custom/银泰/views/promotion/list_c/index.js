// views/promotion/list/index.js
const common = require('../../../utils/common.js')
const $mid = 10057
import {ApiRootUrl_Hui_Promotion as ApiRootUrlHuiPromotion} from '../../../utils/config/api'
const $SiteDomain_API = ApiRootUrlHuiPromotion.replace('Promotion/', '')
const $SiteDomain = $SiteDomain_API
const app = getApp()
const master = require('../../../utils/app/master.js')
var $copyData = {
  firstCateData: [],
  secondCateData: [],
  categoryID: 0,
  subCategoryID: 0,
}

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      windowHeight: '',
      pageTitle: '优惠列表', // 标题
      type: 1, // 页面类型：1:activity, 2:promotion
      bannerUrl: '', // 顶部图片URL
      cateData: {}, // 分类按钮数据
      hasCurrentData: true, // 正常优惠是否还可加载数据,
      hasShowLastData: true, // 是否展示往期活动优惠数据,
      hiddenCateBox: true, // 是否隐藏分类弹窗框
      hiddenSortBox: true, // 是否隐藏排序弹窗框
      hiddenMask: true, // 是否隐藏遮罩层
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
      sortData: [], // 默认排序数据
      firstCateData: [], // 优惠左侧数据
      secondCateData: [], // 优惠右侧数据
      categoryList: [],
      categoryWidth: '',
      currentIdx: 0,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function () {
      this.innitCateData()
      // 获取页面高度用于scroll分页加载
      this.setData({
        windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      })

    },

    // 银泰首页分类
    getyttabs: function () {
      var categoryWidth = this.data.firstCateData.length
      this.setData({
        categoryWidth: categoryWidth,
      })
    },
    setCategoryID:function (cid,scid){
      this.setData({
        categoryID: cid,
        subCategoryID: scid,
        hiddenCateBox: true,
        hiddenMask: true,
        currentData: [],
        lastData: [],
        pageIndex: 1,
        hasCurrentData: true, // 正常优惠是否还可加载数据,
        hasShowLastData: true, // 是否展示往期活动优惠数据,
        hiddenCateBox: true, // 是否隐藏分类弹窗框
        hiddenSortBox: true, // 是否隐藏排序弹窗框
        hiddenMask: true, // 是否隐藏遮罩层
        loading: true, // 是否开启加载状态
      })

      if (this.options.t) {
        this.setData({
          type: this.options.t,
        })
      }
      // 顶部分类导航
      var listNavData = [
        {
          type: 'cate',
          title: '全部',
          defaultTitle: '全部',
          iconName: 'Siconv2-allpos',
          eventName: 'getCateData',
          selected: false,
        },
        {
          type: 'sort',
          title: '默认排序',
          defaultTitle: '默认排序',
          iconName: 'Siconv2-sort',
          eventName: 'getSortData',
          selected: false,
        },
      ]
      this.setData({
        navBarData: listNavData,
      })
      this.getCurrentData()
    },

    onShow: function () {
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
    onReady: function () {},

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
      common.invokeAPI(`${that.domain + $SiteDomain_API}Promotion/GetList?_type=3`, postData, {
        successCallback: function (res) {
          var type = res.d.PromotionDisplayStyle // 列表类型
          var displayClassName = that.typeToClassName(type)

          var pageIndex = 1
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList // 数据
            // result.forEach(function(item){
            //   item.hrefUrl = that.domain + $SiteDomain + that.options.mallId + '/promotion/detail?id=' + item.ID
            // })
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
    getLastData: function () {
      var that = this
      var postData = {
        MallID: this.options.mallId,
        Type: 2,
        pageIndex: that.data.pageIndex,
        pageSize: 10,
        dataType: 1,
        orderField: this.data.orderField,
        shopID: null,
        CategoryID: this.data.categoryID,
        SubCategoryID: this.data.subCategoryID,
        timeType: 0,
        isNeedSign: null,
      }

      that.setData({
        loading: false,
      })

      common.invokeAPI(`${that.domain + $SiteDomain_API}Promotion/GetList?_type=3`, postData, {
        successCallback: function (res) {
          if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
            var result = res.d.PromotionModelList // 数据
            var type = res.d.PromotionDisplayStyle // 列表类型
            var displayClassName = that.typeToClassName(type)

            var list = that.data.lastData.concat(that.formatResultData(result, type))
            // list.forEach(function (item) {
            //   item.hrefUrl = that.domain + $SiteDomain + that.options.mallId + '/promotion/detail?id=' + item.ID
            // })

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
      $copyData.categoryID = JSON.parse(JSON.stringify(this.data.categoryID))
      $copyData.subCategoryID = JSON.parse(JSON.stringify(this.data.subCategoryID))
    },

    /**
     * 初始化分类数据
     */
    innitCateData: function (callback) {
      var that = this
      if (!this.data.cateData.length) {
        var postData = {}

        common.invokeAPI(`${that.domain + $SiteDomain_API}Promotion/GetCategoryListAll?mallID=${this.options.mallId}&type=${this.options.t}`, postData, {
          successCallback: function (res) {
            if (res == null || res.d == null) return
            var result = res.d
            var firstList = []
            var secondList = []
            secondList.push({ ID: -1, Name: '全部', ParentID: 0, TypeIcon: '', Rank: 0, IsLookBackShow: true })
            for (var j = 0; j < result.length; j++) {
              if (result[j].ParentID == -1) {
                if(result[j].ID < 0){
                  continue
                }
                result[j].iconImage = common.formatImgUrl(result[j].TypeIcon, 176, 175, 1, 80)
                firstList.push(result[j])
              } else {
                secondList.push(result[j])
              }
            }
            if (typeof callback === 'function') {
              that.setData({
                cateData: result,
              })
              callback()
            } else {
              that.setData({
                firstCateData: firstList,
                secondCateData: secondList,
              })
              // that.innitTitle()
              that.getyttabs()
              that.setCategoryID(firstList[0].ID,-1)
            }
          },
          errorCallback: function (res) {
            console.log(`errorCallback = ${JSON.stringify(res)}`)
          },
        })
      } else {
        that.setData({})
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
        categoryID: key,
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
              pageIndex: 1,
              hasCurrentData: true, // 正常优惠是否还可加载数据,
              hasShowLastData: true, // 是否展示往期活动优惠数据,
              hiddenCateBox: true, // 是否隐藏分类弹窗框
              hiddenSortBox: true, // 是否隐藏排序弹窗框
              hiddenMask: true, // 是否隐藏遮罩层
              loading: true, // 是否开启加载状态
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
              pageIndex: 1,
              hasCurrentData: true, // 正常优惠是否还可加载数据,
              hasShowLastData: true, // 是否展示往期活动优惠数据,
              hiddenCateBox: true, // 是否隐藏分类弹窗框
              hiddenSortBox: true, // 是否隐藏排序弹窗框
              hiddenMask: true, // 是否隐藏遮罩层
              loading: true, // 是否开启加载状态
            })
            return
          }
          // 显示对应的2级菜单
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
        pageIndex: 1,
        hasCurrentData: true, // 正常优惠是否还可加载数据,
        hasShowLastData: true, // 是否展示往期活动优惠数据,
        hiddenCateBox: true, // 是否隐藏分类弹窗框
        hiddenSortBox: true, // 是否隐藏排序弹窗框
        hiddenMask: true, // 是否隐藏遮罩层
        loading: true, // 是否开启加载状态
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
     * 获取排序数据
     */
    getSortData: function () {
      var that = this
      var result = [
        {
          id: 1,
          Name: '默认排序',
          selected: true,
        },
        {
          id: 2,
          Name: '开始时间升序',
          selected: false,
        },
        {
          id: 3,
          Name: '开始时间降序',
          selected: false,
        },
        {
          id: 4,
          Name: '结束时间升序',
          selected: false,
        },
        {
          id: 5,
          Name: '结束时间降序',
          selected: false,
        },
      ]
      if (that.data.sortData.length > 0) {
        result = that.data.sortData
      }
      that.setData({
        sortData: result,
        hiddenCateBox: true,
        hiddenSortBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    },

    /**
     * 选择排序-子项
     */
    selectedSortMenu: function (e) {
      var that = this
      var name = e.currentTarget.dataset.name
      var id = e.currentTarget.dataset.id
      this.data.sortData.forEach(function (item) {
        if (item.id == id) {
          item.selected = true
        } else {
          item.selected = false
        }
      })
      this.data.navBarData.forEach(function (itemN) {
        if (itemN.type == 'sort') {
          itemN.title = name
        }
      })
      this.setData({
        sortData: this.data.sortData,
        hiddenSortBox: true,
        hiddenMask: true,
        orderField: id,
        navBarData: this.data.navBarData,
      })
      // 先清空数据
      this.setData({
        currentData: [],
        lastData: [],
        pageIndex: 1,
        hasCurrentData: true, // 正常优惠是否还可加载数据,
        hasShowLastData: true, // 是否展示往期活动优惠数据,
        hiddenCateBox: true, // 是否隐藏分类弹窗框
        hiddenSortBox: true, // 是否隐藏排序弹窗框
        hiddenMask: true, // 是否隐藏遮罩层
        loading: true, // 是否开启加载状态
      })
      this.getCurrentData()
    },
    // 点击遮罩
    resetBoxStatus: function () {
      var data = [],
        data1 = [],
        data2 = '',
        data3 = ''
      data = $copyData.firstCateData
      data1 = $copyData.secondCateData
      data2 = $copyData.categoryID
      data3 = $copyData.subCategoryID
      this.setData({
        hiddenCateBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        firstCateData: data,
        secondCateData: data1,
        categoryID: data2,
        subCategoryID: data3,
      })
    },

    eventhandle: function (e) {
      var b = e.detail.scrollLeft / (e.detail.scrollWidth - wx.getSystemInfoSync().windowWidth)
      var categoryLineMove = b * 32
      this.setData({
        categoryLineMove: categoryLineMove,
      })
    },
    /**
     * 埋点方法
     */
    // funTrackPV: function(){

    // },
    checkItemTab: function (e) {
      this.setCategoryID(e.currentTarget.dataset.key,-1)
      this.setData({
        currentIdx: e.currentTarget.dataset.index,
      })
    },
  })
)
