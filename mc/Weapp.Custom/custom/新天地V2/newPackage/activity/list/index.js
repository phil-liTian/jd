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
      loading: false, //加载状态
      activityListJson: {
        list: [],
        PromotionModelList: [], //列表数据
      }, //活动列表
      activOldListJson: {
        list: [],
        PromotionModelList: [], //列表数据
      }, //往期回顾列列表
      categoryID: 0,
      navBarData: [], //活动大分类数据
      hiddenFilterBox: true, //是否隐藏筛选弹窗框
      hiddenMask: true, //是否隐藏遮罩层
      pageSize: 100, //数量
      loadText: '', //加载提醒文案
      hasLoadingText: true, //显示加载提示文案
      hasNoDataText: false, //显示无数据文案
      isLookBackShow: true, //是否需要展示往期优惠列表（true：展示）
      filtrateData: [], // 分类数据
      orderField: 6, //最热
      activeDays: [],
      idList: [],
      recommendUrl: '',
      shopID: null,
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let cateID = options.cateID
      let recommendUrl = this.domain + 'a/hui/' + getApp().globalData.mallId + '/activity/SignUpRecord'
      this.setData({
        noShowCategory: +options.noShowCategory,
        recommendUrl: recommendUrl,
      })
      if (cateID) {
        this.setData({
          categoryID: cateID,
        })
      }
      if (!common.isNullOrEmpty(options.shopID)) {
        this.setData({
          shopID: parseInt(options.shopID),
        })
      }
      var that = this

      // 获取分类数据
      this.getInitData()

      wx.createSelectorQuery()
        .select('#hd_nav1')
        .boundingClientRect(rect => {
          if (rect && rect.height) {
            this.setData({
              showBoxTopStyle: `top: ${rect.height}px;`,
            })
          }
        })
        .exec()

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
      let that = this
      let cateID = that.data.categoryID
      let idList = []
      let postData = {
        MallID: getApp().globalData.mallId,
        CategoryID: -1,
      }
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetActivityCategoryList', postData, {
        successCallback: function(res) {
          let result = res.d
          let isLookBackShow = result.IsLookBackShow
          let categoryList = result.CategoryList
          for (var i in categoryList) {
            if (cateID == categoryList[i].CategoryID) {
              categoryList[i].selected = true
              idList.push(categoryList[i].CategoryID)
            } else {
              categoryList[i].selected = false
            }
          }

          that.setData({
            idList: idList,
            isLookBackShow: isLookBackShow,
            filtrateData: categoryList,
            scrollTop: 0,
            categoryID: 0,
          })
          that.getActivList()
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
     * 获取活动列表数据
     */
    getActivList: function() {
      let that = this
      let isLookBackShow = this.data.isLookBackShow
      let activeDays = this.data.activeDays
      let idList = this.data.idList
      this.setData({
        loading: true,
        hasNoDataText: false,
        hasLoadingText: true,
        loadText: '正在加载中...',
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = this.data.shopID
      postData.CategoryID = 0
      postData.pageSize = this.data.pageSize
      postData.orderField = this.data.orderField
      postData.timeType = 0
      postData.dataType = 0
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          let activityListJson = that.data.activityListJson

          if (proList.length == 0) {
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
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 670, 280, 1, 100, '_raw')
              var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
              var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
              var week = ' 周' + '日一二三四五六'.charAt(date.getDay())
              proList[i].dataStr = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week + ' ' + common.dateFormat(proList[i].StartTime, 'HH:mm')
              proList[i].dataStart = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd')
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = '进行中'
              } else if (status == 2) {
                proList[i].flag = '即将开始'
              } else if (status == 3) {
                proList[i].flag = '已经结束'
              }
              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'http://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  } else {
                    if (proList[i].Avatars[n].indexOf('http') == -1) {
                      proList[i].Avatars[n] = common.formatImgUrl(proList[i].Avatars[n], 32, 32, 1, 80)
                    }
                  }
                }
              }
              var days = that.getYmdOfDateRange(proList[i].StartTime, proList[i].EndTime)
              activeDays.push(...days)
              activityListJson.list.push(proList[i])
              if (idList.length > 0) {
                if (idList.indexOf(proList[i].CategoryID) != -1) {
                  activityListJson.PromotionModelList.push(proList[i])
                }
              } else {
                activityListJson.PromotionModelList.push(proList[i])
              }
            }
          }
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
          // 需加载往期
          if (isLookBackShow) {
            that.getActivOldList()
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
    getActivOldList: function() {
      let that = this
      let activeDays = this.data.activeDays
      let idList = this.data.idList
      this.setData({
        loading: true,
      })
      let postData = {}
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = this.data.shopID
      postData.CategoryID = this.data.categoryID
      postData.pageSize = 50
      postData.orderField = 0
      postData.timeType = 0
      postData.dataType = 1
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          var proList = res.d.PromotionModelList ? res.d.PromotionModelList : []
          let activOldListJson = that.data.activOldListJson

          activOldListJson.PromotionDisplayStyle = result.PromotionDisplayStyle
          if (proList.length == 0) {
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
              proList[i].Photo = common.formatImgUrl(proList[i].Photo, 670, 280, 1, 100, '_raw')
              var dateArray = common.dateFormat(proList[i].StartTime, 'yyyy.MM.dd').split('.')
              var date = new Date(dateArray[0], parseInt(dateArray[1] - 1), dateArray[2])
              var week = ' 周' + '日一二三四五六'.charAt(date.getDay())
              proList[i].dataStr = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd') + week + ' ' + common.dateFormat(proList[i].StartTime, 'HH:mm')
              proList[i].dataStart = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd')
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = '进行中'
              } else if (status == 2) {
                proList[i].flag = '即将开始'
              } else if (status == 3) {
                proList[i].flag = '已经结束'
              }
              if (proList[i].Avatars && proList[i].Avatars.length > 0) {
                for (var n in proList[i].Avatars) {
                  if (common.isNullOrEmpty(proList[i].Avatars[n])) {
                    proList[i].Avatars[n] = 'http://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png'
                  } else {
                    if (proList[i].Avatars[n].indexOf('http') == -1) {
                      proList[i].Avatars[n] = common.formatImgUrl(proList[i].Avatars[n], 32, 32, 1, 80)
                    }
                  }
                }
              }
              var days = that.getYmdOfDateRange(proList[i].StartTime, proList[i].EndTime)
              activeDays.push(...days)
              activOldListJson.list.push(proList[i])

              if (idList.length > 0) {
                if (idList.indexOf(proList[i].CategoryID) != -1) {
                  activOldListJson.PromotionModelList.push(proList[i])
                }
              } else {
                activOldListJson.PromotionModelList.push(proList[i])
              }
            }
          }
          if (proList.length < 50) {
            that.setData({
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
     * 获取最热数据
     */
    getHotData: function(callback) {
      this.setData({
        orderField: 6,
        hiddenFilterBox: true,
        hiddenMask: true,
        scrollTop: 0,
        activityListJson: {
          list: [],
          PromotionModelList: [], //列表数据
        }, //活动列表
        activOldListJson: {
          list: [],
          PromotionModelList: [], //列表数据
        }, //往期回顾列列表
      })
      this.getActivList()
    },

    /**
     * 获取筛选数据
     */
    getFilterData: function() {
      this.setData({
        hiddenFilterBox: false,
        hiddenMask: false,
        scrollTop: 0,
      })
    },

    /**
     * 获取最新数据
     */
    getNewData: function() {
      this.setData({
        orderField: 7,
        hiddenFilterBox: true,
        hiddenMask: true,
        scrollTop: 0,
        activityListJson: {
          list: [],
          PromotionModelList: [], //列表数据
        }, //活动列表
        activOldListJson: {
          list: [],
          PromotionModelList: [], //列表数据
        }, //往期回顾列列表
      })
      this.getActivList()
    },

    /**
     * 选择排序-子项
     */
    selectedSortMenu: function(e) {
      let filtrateData = this.data.filtrateData
      var id = e.currentTarget.dataset.id
      for (var i in filtrateData) {
        if (filtrateData[i].CategoryID == id) {
          if (filtrateData[i].selected) {
            filtrateData[i].selected = false
          } else {
            filtrateData[i].selected = true
          }
        }
      }
      this.setData({
        filtrateData: filtrateData,
      })
    },

    filtrateDataReset: function() {
      let filtrateData = this.data.filtrateData
      for (var i in filtrateData) {
        filtrateData[i].selected = false
      }
      this.setData({
        filtrateData: filtrateData,
      })
    },

    filtrateDataSearch: function() {
      let filtrateData = this.data.filtrateData
      var idList = []
      for (var i in filtrateData) {
        if (filtrateData[i].selected) {
          idList.push(filtrateData[i].CategoryID)
        }
      }
      var data = []
      this.data.navBarData.forEach(function(item, index) {
        item.selected = false
      })
      data = this.data.navBarData
      let tips = '以上为全部'
      let activList = this.data.activityListJson.list
      let activModelList = []
      let activOldList = this.data.activOldListJson.list
      let activOldModelList = []
      if (idList.length > 0) {
        for (var i in activList) {
          if (idList.indexOf(activList[i].CategoryID) != -1) {
            activModelList.push(activList[i])
          }
        }
        for (var i in activOldList) {
          if (idList.indexOf(activOldList[i].CategoryID) != -1) {
            activOldModelList.push(activOldList[i])
          }
        }
      } else {
        activModelList = activList
        activOldModelList = activOldList
      }
      if (activModelList.length == 0 && activOldModelList.length == 0) {
        tips = '暂无数据'
      }
      this.setData({
        idList: idList,
        loadText: tips,
        hiddenFilterBox: true,
        hiddenMask: true,
        activityListJson: {
          list: activList,
          PromotionModelList: activModelList, //列表数据
        }, //活动列表
        activOldListJson: {
          list: activOldList,
          PromotionModelList: activOldModelList, //列表数据
        }, //往期回顾列列表
        navBarData: data,
      })
    },
    // 点击遮罩
    resetBoxStatus: function() {
      var data = []
      this.data.navBarData.forEach(function(item, index) {
        item.selected = false
      })
      data = this.data.navBarData
      this.setData({
        navBarData: data,
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      //console.log(JSON.stringify(this.data.navBarData))
    },

    /**
     * 生命周期函数--监听页面显示
     */
    onShow: function() {
      //顶部筛选导航
      var listNavData = [
        {
          type: 'hot',
          title: '最热',
          eventName: 'getHotData',
          selected: true,
        },
        {
          type: 'new',
          title: '最新',
          eventName: 'getNewData',
          selected: false,
        },
        {
          type: 'filter',
          title: '筛选',
          eventName: 'getFilterData',
          selected: false,
        },
        {
          type: 'time',
          title: '活动日历',
          iconName: 'dz_icon iconxtd-calendar',
          eventName: 'openCalendar',
          selected: false,
        },
      ]
      const { noShowCategory } = this.data
      this.setData({
        navBarData: listNavData?.filter(n => !noShowCategory || n.title !== '筛选'),
      })
    },

    openCalendar() {
      this.setData({
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      this.selectComponent('#canlender').showCalendar()
      //console.log(JSON.stringify(this.data.activeDays))
    },

    getSelectData(e) {
      if (e.detail.date === '') {
        this.setData({
          'activityListJson.PromotionModelList': this.data.activityListJson.list, //列表数据
          'activOldListJson.PromotionModelList': this.data.activOldListJson.list, //列表数据
        })
        return
      }
      let idList = this.data.idList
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
          if (idList.length > 0) {
            if (idList.indexOf(activityListJson.list[i].CategoryID) != -1) {
              activityListJson.PromotionModelList.push(activityListJson.list[i])
            }
          } else {
            activityListJson.PromotionModelList.push(activityListJson.list[i])
          }
        }
      }
      for (var i in activOldListJson.list) {
        var dateStart = new Date(common.dateFormat(activOldListJson.list[i].StartTime, 'yyyy-MM-dd'))
        var dateEnd = new Date(common.dateFormat(activOldListJson.list[i].EndTime, 'yyyy-MM-dd'))
        if (dateStart.getTime() <= dateSelect.getTime() && dateEnd.getTime() >= dateSelect.getTime()) {
          if (idList.length > 0) {
            if (idList.indexOf(activOldListJson.list[i].CategoryID) != -1) {
              activOldListJson.PromotionModelList.push(activOldListJson.list[i])
            }
          } else {
            activOldListJson.PromotionModelList.push(activOldListJson.list[i])
          }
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
    loadMore: function() {},

    /**
     * 用户点击右上角分享
     */
    onShareAppMessage: function() {
      return {
        title: '最新活动',
        path: common.getShareUrl(this.domain + 'a/custom/' + getApp().globalData.mallId + '/xtd/activitylist'),
      }
    },
  }),
)
