// views/activity/list/index.js
const master = require('../../../utils/app/master.js')
const common = require('../../../utils/common.js')
const app = getApp()

Page(
  master.build({
    /**
     * 页面的初始数据
     */
    data: {
      navigationBarHeight: app.globalData.statusBarHeight + 44,
      windowHeight: '',
      bannerUrl: '', // 顶部图片URL
      loading: false, //加载状态
      activityListJson: {
        list: [],
        PromotionDisplayStyle: 1, //列表风格
        PromotionModelList: [], //列表数据
      }, //活动列表
      activOldListJson: {
        list: [],
        PromotionDisplayStyle: 1, //列表风格
        PromotionModelList: [], //列表数据
      }, //往期回顾列列表
      activData: [], //分类按钮数据
      filterData: [], //活动筛选数据
      navBarData: [], //活动大分类数据
      hiddenCateBox: true, //是否隐藏活动分类弹窗框
      hiddenFilterBox: true, //是否隐藏筛选弹窗框
      hiddenSortBox: true, //是否隐藏排序弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      pageIndex: 0, //正常页数
      pageSize: 100, //数量
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      isOver: false, //是否结束加载数据（正常）
      isOldOver: false, //是否结束加载数据（往期回顾）
      isLookBackShow: true, //是否需要展示往期优惠列表（true：展示）
      sortData: [], // 默认排序数据
      firstCateData: [], // 活动左侧数据
      secondCateData: [], // 活动右侧数据
      firstFilterData: [], // 筛选左侧数据
      secondFilterData: [], // 筛选右侧数据
      isopenDatePick: false,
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
      calendarBgImg: 'https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png', //活动日历背景图
      activeDays: [],
      // idList:[],
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let cateID = options.cateID
      let subCateID = options.subCateID
      let localData = this.data.localData
      localData.oneID = cateID
      localData.twoID = subCateID
      var that = this

      //顶部筛选导航
      var listNavData = [
        {
          type: 'allactive',
          title: '全部活动',
          defaultTitle: '全部活动',
          iconName: 'Siconv2-allpos',
          eventName: 'getActivData',
          selected: false,
        },
        {
          type: 'filter',
          title: '筛选',
          defaultTitle: '筛选',
          iconName: 'Siconv2-filter',
          eventName: 'getFilterData',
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
      let myActivity = this.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/SignUpRecord'
      this.setData({
        navBarData: listNavData,
        localData: localData,
        myActivity: myActivity,
      })
      // 获取分类数据
      this.getInitData()
      // 获取分类数据
      this.getActivList(true)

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

    /**
     * 获取分类数据
     */
    getInitData: function() {
      let oneID = this.data.localData.oneID
      console.log('oneid = ' + oneID)
      let twoID = this.data.twoID
      let that = this
      common.invokeAPI(
        getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetCategoryListAll?type=1&mallID=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            let result = res.d
            let isLookBackShow = false
            let firstResult = []
            let secondResult = []
            let name = ''
            let navBarData = that.data.navBarData
            for (var i in result) {
              result[i].selected = false
              isLookBackShow = result[i].IsLookBackShow
              if (oneID != -1) {
                if (result[i].ID == oneID) {
                  result[i].selected = true
                  name = result[i].Name
                  navBarData[0].title = name
                  navBarData[0].selected = true
                }
              } else {
                if (result[i].ID == -2) {
                  result[i].selected = true
                }
              }
              if (result[i].ParentID == -1) {
                firstResult.push(result[i])
              }
            }
            if (oneID != -1) {
              let json = {
                ID: -1,
                Name: '全部',
                ParentID: oneID,
                TypeIcon: '',
                Rank: 0,
                IsLookBackShow: true,
                selected: true,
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
          errorCallback: function(res) {
            wx.showToast({
              icon: 'none',
              duration: 2000,
              title: res.e ? res.e : res.errMsg,
            })
          },
        }
      )
    },
    getYmdOfDateRange(start, end) {
      let dateAll = []
      let i = 0
      let startDate = new Date(start)
      let endDate = new Date(end)
      while (endDate.getTime() - startDate.getTime() >= 0) {
        let y = startDate.getFullYear()
        let m = (startDate.getMonth() + 1).toString().length === 1 ? '0' + (startDate.getMonth() + 1).toString() : (startDate.getMonth() + 1).toString()
        let d = startDate.getDate().toString().length === 1 ? '0' + startDate.getDate().toString() : startDate.getDate().toString()
        dateAll[i] = y + '-' + m + '-' + d
        startDate.setDate(startDate.getDate() + 1)
        i += 1
      }
      return dateAll
    },
    /**
     * 获取活动列表数据
     */
    getActivList: function(isFirst) {
      let that = this

      //清空历史数据
      this.setData({
        // orderField: 7,
        // hiddenFilterBox: true,
        // hiddenMask: true,
        activeDays: [],
        scrollTop: 0,
        activityListJson: {
          list: [],
          PromotionDisplayStyle: 1, //列表风格
          PromotionModelList: [], //列表数据
        }, //活动列表
        activOldListJson: {
          list: [],
          PromotionDisplayStyle: 1, //列表风格
          PromotionModelList: [], //列表数据
        }, //往期回顾列列表
      })

      let isOldOver = this.data.isOldOver
      let isLookBackShow = this.data.isLookBackShow
      let isOver = this.data.isOver
      if (isOldOver) {
        return
      } //往期活动加载完
      if (isLookBackShow && isOver && !isOldOver) {
        // 需加载往期 + 有效期活动数据加载完 + 往期未加载完
        // let pageIndex = this.data.pageIndex;
        // pageIndex++;
        this.setData({
          loading: true,
          // pageIndex: pageIndex,
          hasNoDataText: false,
          hasLoadingText: true,
          loadText: '正在加载中...',
        })
        this.getActivOldList(isFirst)
      }
      if (isOver) {
        return
      } ////有效期数据加载完
      // let pageIndex = this.data.pageIndex;
      // pageIndex++;
      this.setData({
        loading: true,
        // pageIndex: pageIndex,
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
      let calendarBgImg = this.data.calendarBgImg

      let activeDays = this.data.activeDays
      postData.pageIndex = 1
      // postData.pageSize = 100
      // let idList = this.data.idList;

      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          let promotionDisplayStyle = result.PromotionDisplayStyle
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          let activityListJson = that.data.activityListJson
          if (!common.isNullOrEmpty(result.CalendarBgImg)) {
            calendarBgImg = common.formatImgUrl(result.CalendarBgImg, 686, 110)
            that.setData({
              calendarBgImg: calendarBgImg,
            })
          }
          if (isFirst) {
            activityListJson.PromotionModelList = []
          }
          activityListJson.PromotionDisplayStyle = result.PromotionDisplayStyle
          if (proList.length == 0 && activityListJson.PromotionModelList.length == 0) {
            if (!isLookBackShow) {
              that.setData({
                hasNoDataText: true,
                hasLoadingText: false,
              })
              return
            }
          }
          if (proList && proList.length > 0) {
            for (var i in proList) {
              let version = proList[i].Version
              if (version == 2) {
                proList[i].href = that.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detailV2?id=' + proList[i].ID
              } else {
                proList[i].href = that.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/detail?id=' + proList[i].ID
              }
              if (promotionDisplayStyle == 1) {
                proList[i].Photo = common.formatImgUrl(proList[i].Photo, 176, 176, 1, 100, '_raw')
              } else if (promotionDisplayStyle == 2 || promotionDisplayStyle == 3 || promotionDisplayStyle == 4 || promotionDisplayStyle == 6) {
                proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 375, 1, 100, '_raw')
              } else if (promotionDisplayStyle == 5) {
                proList[i].Photo = common.formatImgUrl(proList[i].Photo, 370, 230, 1, 100, '_raw')
              }

              proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
              }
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
              var days = that.getYmdOfDateRange(proList[i].StartTime, proList[i].EndTime)
              activeDays.push(...days)
              activityListJson.list.push(proList[i])
              // if (idList.length > 0){
              //   if (idList.indexOf(proList[i].CategoryID) != -1) {
              //     activityListJson.PromotionModelList.push(proList[i]);
              //   }
              // }else{
              //   activityListJson.PromotionModelList.push(proList[i]);
              // }
            }
          }
          // if (proList.length < that.data.pageSize) {
          that.setData({
            isOver: true,
          })
          //   if (!isLookBackShow) {
          //     that.setData({
          //       hasNoDataText: false,
          //       hasLoadingText: true,
          //       loadText: "以上为全部"
          //     })
          //   }
          // }
          if (activityListJson.PromotionModelList.length < that.data.pageSize) {
            if (!isLookBackShow) {
              that.setData({
                hasNoDataText: false,
                hasLoadingText: true,
                loadText: '以上为全部',
              })
            }
          }
          if (activityListJson.PromotionModelList.length == 0) {
            if (!isLookBackShow) {
              that.setData({
                loadText: '暂无数据',
              })
            }
          }
          that.setData({
            loading: false,
            activityListJson: activityListJson,
            activeDays: activeDays,
          })
          // 需加载往期 + 有效期活动数据 + 往期未加载完
          if (isLookBackShow && that.data.isOver && !that.data.isOldOver) {
            that.getActivOldList(isFirst)
          }
        },
        errorCallback: function(res) {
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
    getActivOldList: function(isFirst) {
      let that = this

      this.setData({
        loading: true,
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = this.data.localData.oneID
      postData.SubCategoryID = this.data.localData.twoID == 0 ? null : this.data.localData.twoID
      postData.pageIndex = this.data.pageIndex
      postData.pageSize = 50 //this.data.pageSize;
      postData.orderField = this.data.localData.orderField
      postData.timeType = this.data.localData.timeType
      postData.isNeedSign = this.data.localData.isNeedSign
      postData.dataType = 1
      let timeType = this.data.localData.timeType
      if (timeType == 6) {
        postData.StartDate = this.data.startDate
        postData.EndDate = this.data.endDate
      }
      let activeDays = this.data.activeDays
      // let idList = this.data.idList;

      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          var proList = res.d.PromotionModelList ? res.d.PromotionModelList : []
          let activOldListJson = that.data.activOldListJson
          if (isFirst) {
            activOldListJson.PromotionModelList = []
          }
          activOldListJson.PromotionDisplayStyle = result.PromotionDisplayStyle
          if (proList.length == 0 && activOldListJson.PromotionModelList.length == 0) {
            let tips = '暂无数据'
            that.setData({
              hasNoDataText: true,
              hasLoadingText: false,
            })
            if (that.data.activityListJson.PromotionModelList.length > 0) {
              tips = '以上为全部'
              that.setData({
                hasNoDataText: false,
                hasLoadingText: true,
              })
            }
            that.setData({
              loadText: tips,
              loading: false,
              activOldListJson: activOldListJson,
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
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 750, 375, 1, 100, '_raw')
              proList[i].captiontime = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(proList[i].EndTime, 'yyyy.MM.dd')
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
              }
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
              activOldListJson.PromotionModelList.push(proList[i])
              var days = that.getYmdOfDateRange(proList[i].StartTime, proList[i].EndTime)
              activeDays.push(...days)
              activOldListJson.list.push(proList[i])
              // if (idList.length > 0) {
              //   if (idList.indexOf(proList[i].CategoryID) != -1) {
              //     activOldListJson.PromotionModelList.push(proList[i]);
              //   }
              // } else {
              //   activOldListJson.PromotionModelList.push(proList[i]);
              // }
            }
          }
          // if (proList.length < that.data.pageSize) {
          //   that.setData({
          //     isOldOver: true,
          //     hasNoDataText: false,
          //     hasLoadingText: true,
          //     loadText: "以上为全部"
          //   })
          // }
          if (proList.length <= 50) {
            that.setData({
              isOldOver: true,
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: '以上为全部',
            })
          }
          let activityListJson = that.data.activityListJson
          if (activityListJson.PromotionModelList.length == 0 && activOldListJson.PromotionModelList.length == 0) {
            that.setData({
              loadText: '暂无数据',
            })
          }
          that.setData({
            loading: false,
            activOldListJson: activOldListJson,
            activeDays: activeDays,
          })
        },
        errorCallback: function(res) {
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
     * 获取分类数据
     */
    getActivData: function(callback) {
      this.setData({
        hiddenCateBox: false,
        hiddenFilterBox: true,
        hiddenSortBox: true,
        hiddenMask: false,
        scrollTop: 0,
      })
    },
    // 切换优惠列表
    selectedFirstCateMenu: function(e) {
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
        let activOldListJson = this.data.activOldListJson
        activOldListJson.PromotionModelList = []
        navBarData[0].title = '全部活动'
        localData.twoID = -1
        this.setData({
          pageIndex: 0,
          localData: localData,
          activData: activData,
          firstCateData: firstCateData,
          secondCateData: secondCateData,
          activOldListJson: activOldListJson,
          navBarData: navBarData,
          hiddenCateBox: true,
          hiddenSortBox: true,
          hiddenMask: true,
          scrollTop: 0,
          isOver: false,
          isOldOver: false,
        })
        this.getActivList(true)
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
      let activOldListJson = this.data.activOldListJson
      activOldListJson.PromotionModelList = []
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
        pageIndex: 0,
        localData: localData,
        activData: activData,
        secondCateData: secondCateData,
        activOldListJson: activOldListJson,
        navBarData: navBarData,
        hiddenCateBox: true,
        hiddenFilterBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        scrollTop: 0,
        isOver: false,
        isOldOver: false,
      })
      this.getActivList(true)
    },

    initFilterData: function() {
      let filterData = [
        {
          ID: -2,
          Name: '活动时间',
          ParentID: -1,
          TimeType: -1,
          UpdateIsNeedSign: null,
          selected: true,
        },
        {
          ID: -3,
          Name: '报名',
          ParentID: -1,
          TimeType: -1,
          UpdateIsNeedSign: null,
          selected: false,
        },
        {
          ID: 100,
          Name: '全部报名时间',
          ParentID: -2,
          TimeType: 0,
          UpdateIsNeedSign: null,
          selected: false,
        },
        {
          ID: 101,
          Name: '今天',
          ParentID: -2,
          Rank: 23,
          TimeType: 1,
          UpdateIsNeedSign: null,
          selected: false,
        },
        {
          ID: 102,
          Name: '明天',
          ParentID: -2,
          TimeType: 2,
          UpdateIsNeedSign: null,
          selected: false,
        },
        {
          ID: 103,
          Name: '后天',
          ParentID: -2,
          TimeType: 3,
          UpdateIsNeedSign: null,
          selected: false,
        },
        {
          ID: 104,
          Name: '本周六',
          ParentID: -2,
          TimeType: 4,
          UpdateIsNeedSign: null,
          selected: false,
        },
        {
          ID: 105,
          Name: '本周日',
          ParentID: -2,
          TimeType: 5,
          UpdateIsNeedSign: null,
          selected: false,
        },
        {
          ID: 200,
          Name: '全部',
          ParentID: -3,
          TimeType: 0,
          UpdateIsNeedSign: 'all',
          selected: false,
        },
        {
          ID: 201,
          Name: '需要',
          ParentID: -3,
          TimeType: 0,
          UpdateIsNeedSign: true,
          selected: false,
        },
        {
          ID: 202,
          Name: '不需要',
          ParentID: -3,
          TimeType: 0,
          UpdateIsNeedSign: false,
          selected: false,
        },
      ]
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

    selectedFirstFilterMenu: function(e) {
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

    selectedSecondFilterMenu: function(e) {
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
      let activOldListJson = this.data.activOldListJson
      activOldListJson.PromotionModelList = []
      this.setData({
        pageIndex: 0,
        localData: localData,
        filterData: filterData,
        secondFilterData: secondFilterData,
        activOldListJson: activOldListJson,
        navBarData: navBarData,
        hiddenCateBox: true,
        hiddenFilterBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        isOver: false,
        isOldOver: false,
      })
      this.selectComponent('#canlender')._removeAllSelect()
      this.getActivList(true)
    },

    /**
     * 获取筛选数据
     */
    getFilterData: function() {
      this.setData({
        hiddenCateBox: true,
        hiddenFilterBox: false,
        hiddenSortBox: true,
        hiddenMask: false,
        scrollTop: 0,
      })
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
      })
    },
    /**
     * 获取排序数据
     */
    getSortData: function() {
      this.setData({
        hiddenCateBox: true,
        hiddenFilterBox: true,
        hiddenSortBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    },

    /**
     * 选择排序-子项
     */
    selectedSortMenu: function(e) {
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
      let activOldListJson = this.data.activOldListJson
      activOldListJson.PromotionModelList = []
      this.setData({
        pageIndex: 0,
        navBarData: navBarData,
        activOldListJson: activOldListJson,
        sortData: sortData,
        hiddenCateBox: true,
        hiddenFilterBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
        isOver: false,
        isOldOver: false,
      })
      this.getActivList(true)
    },
    // 点击遮罩
    resetBoxStatus: function() {
      this.setData({
        hiddenCateBox: true,
        hiddenFilterBox: true,
        hiddenSortBox: true,
        hiddenMask: true,
      })
    },
    openCalendar() {
      this.setData({
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      this.selectComponent('#canlender').showCalendar()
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
     * 页面相关事件处理函数--监听用户下拉动作
     */
    onPullDownRefresh: function() {},

    /**
     * 页面上拉触底事件的处理函数
     */
    loadMore: function() {
      // let loading = this.data.loading;
      // if (!loading){
      //   this.getActivList(false);
      // }
    },

    getSelectData(e) {
      if (e.detail.date === '') {
        this.setData({
          'activityListJson.PromotionModelList': this.data.activityListJson.list, //列表数据
          'activOldListJson.PromotionModelList': this.data.activOldListJson.list, //列表数据
        })
        return
      }
      // let idList = this.data.idList;
      let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd')
      let tips = '以上为全部'
      //console.log("date = " + date);
      let activityListJson = this.data.activityListJson
      let activOldListJson = this.data.activOldListJson
      activityListJson.PromotionModelList = []
      activOldListJson.PromotionModelList = []
      var dateSelect = new Date(date)
      for (var i in activityListJson.list) {
        //console.log(activityListJson.list[i].dataStart);
        var dateStart = new Date(common.dateFormat(activityListJson.list[i].StartTime, 'yyyy-MM-dd'))
        var dateEnd = new Date(common.dateFormat(activityListJson.list[i].EndTime, 'yyyy-MM-dd'))
        if (dateStart.getTime() <= dateSelect.getTime() && dateEnd.getTime() >= dateSelect.getTime()) {
          // if (idList.length > 0){
          //   if (idList.indexOf(activityListJson.list[i].CategoryID) != -1){
          //     activityListJson.PromotionModelList.push(activityListJson.list[i]);
          //   }
          // }else{
          activityListJson.PromotionModelList.push(activityListJson.list[i])
          // }
        }
      }
      for (var i in activOldListJson.list) {
        var dateStart = new Date(common.dateFormat(activOldListJson.list[i].StartTime, 'yyyy-MM-dd'))
        var dateEnd = new Date(common.dateFormat(activOldListJson.list[i].EndTime, 'yyyy-MM-dd'))
        if (dateStart.getTime() <= dateSelect.getTime() && dateEnd.getTime() >= dateSelect.getTime()) {
          // if (idList.length > 0) {
          //   if (idList.indexOf(activOldListJson.list[i].CategoryID) != -1) {
          //     activOldListJson.PromotionModelList.push(activOldListJson.list[i]);
          //   }
          // }else{
          activOldListJson.PromotionModelList.push(activOldListJson.list[i])
          // }
        }
      }
      var data = []
      this.data.navBarData.forEach(function(item, index) {
        item.selected = false
      })
      data = this.data.navBarData
      if (activityListJson.PromotionModelList.length == 0 && activOldListJson.PromotionModelList.length == 0) {
        tips = '暂无数据'
      }
      this.setData({
        loadText: tips,
        activityListJson: activityListJson,
        activOldListJson: activOldListJson,
        navBarData: data,
      })
    },
    // getSelectData(e) {
    //   let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd');
    //   let startDate = date + " 00:00:00";
    //   let endDate = date + " 23:59:59";
    //   let localData = this.data.localData;
    //   localData.timeType = 6;
    //   this.setData({
    //     localData: localData,
    //     startDate: startDate,
    //     endDate: endDate,
    //     pageIndex: 0,
    //     scrollTop: 0,
    //     isOver: false,
    //     isOldOver: false
    //   })
    //   this.getActivList(true);
    // },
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
  })
)
