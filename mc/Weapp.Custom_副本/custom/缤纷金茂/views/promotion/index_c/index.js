// views/promotion/activity/index.js
const common = require('../../../utils/common.js');
const $SiteDomain = 'a/hui/';
const $SiteDomain_Res = 'https://res.mallcoo.net/';
const app = getApp();
const master = require("../../../utils/app/master.js");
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
    loadText: '', //加载提醒文案
    pageSize: 100,
    pageIndex: 1,
    hasLoadingText: true, //显示加载提示文案
    hasNoDataText: false, //显示无数据文案
    listStyleType: '', //模板类型
    listClassName: '', //模板样式名
    currentData: [], //当前正常数据
    lastData: [], //往期数据
    isopenDatePick: false,
    timeType: 0,
    myActivity: "", //我的活动 
    recommendData: {}, //推荐位
    calendarBgImg: "https://res.mallcoo.net/mobile/css/1.0.0/images/wx-mini/actipic.png",//活动日历背景图
    activeDays: [],
    currentDataList: [], //当前正常数据（源）
    lastDataList: [], //往期数据（源）
  },

  /**
   * 生命周期函数--监听页面加载
   */
  onLoad: function(options) {},

  onShow: function() {
    if (this.options.t) {
      this.setData({
        type: this.options.t
      })
    }
    //获取页面高度用于scroll分页加载
    let myActivity = this.domain + $SiteDomain + this.mallId + '/activity/SignUpRecord';
    this.setData({
      windowHeight: app.globalData.windowHeight - app.globalData.statusBarHeight - 44,
      myActivity: myActivity
    })
    if (this.options.t == 2){
      this.getRecommend();
    }
    this.getInitData();
  },

  /**
   * 加载更多
   */
  loadMore: function() {
    // if (this.data.loading) {
    //   this.getCurrentData();
    // }
  },
  openCalendar() {
    this.setData({
      hiddenFilterBox: true,
      hiddenMask: true,
    })
    this.selectComponent('#canlender').showCalendar()
  },
  /**
   * 生命周期函数--监听页面初次渲染完成
   */
  onReady: function() {

  },

   //获取商场推荐位
   getRecommend: function () {
    var self = this;
    var postData = {
      MallID: getApp().globalData.mallId,
      ModuleID: 7,
      moduleName: "优惠",
      subModuleName: "优惠列表",
      hasPrivateModule: true,
      RefID: '',
      SubModuleID: 71, 
      photoWidth: 750,
      photoHeight: 200,
    }
    common.invokeAPI(self.domain + "api/content/Recommend/GetRecommend", postData, {
      successCallback: function (res) {
        if (res != null && res.d != null) {
          var imgUrl = common.formatImgUrl(res.d.Photo,750,200,1,100,'_raw');
          res.d.Photo = imgUrl;
          if (common.isNullOrEmpty(res.d.ResUrl)) {
            res.d.ResUrl = '';
          }
          self.setData({
            recommendData: res.d
          })
        }
      }
    })
  },

  /**
   * 获取图片、分类数据、往期展示状态
   */
  getInitData: function() {
    var that = this;

    var postData = {
      MallID: that.mallId,
      Type: that.data.type
    }
    let calendarBgImg = this.data.calendarBgImg;
    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetListIndex', postData, {
      successCallback: function(res) {
        if (res != null && res.d != null) {
          var result = res.d,
            bannerUrl = common.formatImgUrl(result.Photo, 750, 340),
            len = result.FirstCategoryList.length,
            title = result.Title == null ? (that.data.type == 1 ? '活动列表' : '优惠列表') : result.Title;
          
          if(!common.isNullOrEmpty(result.CalendarBgImg)){
            calendarBgImg = common.formatImgUrl(result.CalendarBgImg, 686, 110);
          }
          if (result.IsHasIcon) {
            result.cateType = 'chart_ex';
            if (len < 5) {
              result.className = 'col' + len;
            } else {
              result.className = 'col5';
            }
          } else {
            result.cateType = 'grid_ex';
            if (len <= 3) {
              result.className = 'col' + len;
            } else if (len == 4) {
              result.className = 'col2';
            } else {
              result.className = 'col3';
            }
          }
          result.FirstCategoryList.forEach(function(item) {
            item.animtetype = "atime" + parseInt(Math.random() * 9 + 1);
            item.TypeIconUrl = common.formatImgUrl(item.TypeIcon, 80, 80, 1, 80, '_raw', 4);
            item.hrefUrl = that.domain + $SiteDomain + that.mallId + '/promotion/list?cateID=' + item.ID + '&t=' + that.data.type + '&orderF=5&subCateID=-1' + "&isNew=true"
          })

          var len = result.FirstCategoryList.length;

          if (result.cateType == 'chart_ex') { //图文类chart_e
            if (len >= 6) {
              result.maxLength = 6; //最多显示5个,如果超过5个，则第5个为'更多'
              var obj = {
                TypeIconUrl: $SiteDomain_Res + "2.0.0/smc_home/images/more.png",
                Name: "更多",
                moreEvent: 'displayAllCateMenu'
              }
              result.FirstCategoryList.splice(4, 0, obj);
            }
          } else { //表格类 grid_ex
            if (len >= 7) {
              result.maxLength = 7; //最多显示6个,如果超过6个，则第6个为'更多'
              var obj = {
                Name: "更多",
                moreEvent: 'displayAllCateMenu'
              }
              result.FirstCategoryList.splice(5, 0, obj);
            }
          }

          that.setData({
            pageTitle: title,
            bannerUrl: bannerUrl,
            calendarBgImg: calendarBgImg,
            cateData: result,
            hasShowLastData: result.IsLookBackShow //是否展示往期数据
          })

          that.getCurrentData(); //获取正常活动优惠列表数据
        }
      },
      errorCallback: function(res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },
  /**
   * 展开全部分类
   */

  displayAllCateMenu: function(e) {
    var i = e.currentTarget.dataset.idx;
    this.data.cateData.maxLength = this.data.cateData.FirstCategoryList.length;
    this.data.cateData.FirstCategoryList.splice(i, 1);
    var data = this.data.cateData;

    this.setData({
      cateData: data
    })
  },

  /**
   * 获取当前正常活动优惠数据
   */
  getCurrentData: function() {
    var that = this;
    var postData = {
      MallID: that.mallId,
      Type: that.data.type,
      pageIndex: that.data.pageIndex,
      pageSize: that.data.pageSize,
      dataType: 0,
      orderField: 1
    }
    let timeType = this.data.timeType;
    if (timeType == 6){
      postData.timeType = timeType;
      postData.StartDate = this.data.startDate;
      postData.EndDate = this.data.endDate; 
    }

    if (!that.data.hasCurrentData) {
      that.getLastData();
      return false;
    }

    that.setData({
      loading: false,
      activeDays: [],
      currentData: [],
      currentDataList: [],
    })

    let activeDays = this.data.activeDays
    postData.pageSize = 100
    postData.pageIndex = 1

    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetProIndexList', postData, {
      successCallback: function(res) {
        if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
          var result = res.d.PromotionModelList; //数据
          var type = res.d.PromotionDisplayStyle; //列表类型
          var displayClassName = that.typeToClassName(type);
          var list = that.data.currentData.concat(that.formatResultData(result, type));
          var flag, loadTips;

          if (result.length < that.data.pageSize) {
            flag = false;
            loadTips = "以上为全部";
            that.setData({
              hasCurrentData: false
            })

            // 需要加载往期数据
            if (that.data.hasShowLastData) {
              flag = true;
              loadTips = "正在加载中";
            }
          } else {
            flag = true;
            loadTips = "正在加载中";
          }

          if (that.data.hasCurrentData) {
            var pageIndex = ++that.data.pageIndex;
          } else {
            var pageIndex = 1;
            if (that.data.hasShowLastData) {
              that.getCurrentData();
            }
          }


          list.forEach(function(item) {
            // activityListJson.PromotionModelList.push(proList[i])
            var days = that.getYmdOfDateRange(item.StartTime, item.EndTime)
            activeDays.push(...days)
            // activityListJson.list.push(proList[i])
          })

          that.setData({
            listStyleType: type,
            listClassName: displayClassName,
            currentData: list,
            pageIndex: pageIndex,
            loading: flag,
            loadText: loadTips,
            activeDays: activeDays,
            currentDataList: list,
          })

        } else {
          that.setData({
            hasCurrentData: false
          })
          //需要展示往期数据
          if (that.data.hasShowLastData) {
            that.getCurrentData();
          } else {
            that.setData({
              hasLoadingText: false
            })
          }
        }
      },
      errorCallback: function(res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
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
   * 获取往期活动优惠数据
   */
  getLastData: function() {
    var that = this;
    var postData = {
      MallID: that.mallId,
      Type: that.data.type,
      pageIndex: that.data.pageIndex,
      pageSize: that.data.pageSize,
      dataType: 1,
      orderField: 5
    }
    let timeType = this.data.timeType;
    if (timeType == 6) {
      postData.timeType = timeType;
      postData.StartDate = this.data.startDate;
      postData.EndDate = this.data.endDate;
    }
    that.setData({
      loading: false,
      lastData: [],
      lastDataList: [],
    })
    postData.pageIndex = 1
    postData.pageSize = 50
    let activeDays = this.data.activeDays

    common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetProIndexList', postData, {
      successCallback: function(res) {
        if (res.d.PromotionModelList != null && res.d.PromotionModelList.length != 0) {
          var result = res.d.PromotionModelList; //数据
          var type = res.d.PromotionDisplayStyle; //列表类型
          var displayClassName = that.typeToClassName(type);
          var list = that.data.lastData.concat(that.formatResultData(result, type));
          var pageIndex = ++that.data.pageIndex;
          var flag, loadTips;

          console.log(result.length, that.data.pageSize)

          if (result.length < 50) { //that.data.pageSize
            flag = false;
            loadTips = "以上为全部";
          } else {
            flag = true;
            loadTips = "正在加载中";
          }

          list.forEach(function(item) {
            // activityListJson.PromotionModelList.push(proList[i])
            var days = that.getYmdOfDateRange(item.StartTime, item.EndTime)
            activeDays.push(...days)
            // activityListJson.list.push(proList[i])
          })

          that.setData({
            listStyleType: type,
            listClassName: displayClassName,
            lastData: list,
            pageIndex: pageIndex,
            loading: flag,
            loadText: loadTips,
            activeDays: activeDays,
            lastDataList: list,
          })

          console.log('lastData')
          console.log(that.data.lastData)
        } else {
          //已存在正常数据
          if (that.data.currentData.length) {
            that.setData({
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: '以上为全部'
            })
          } else {
            that.setData({
              hasNoDataText: false,
              hasLoadingText: false
            })
          }
        }
      },
      errorCallback: function(res) {
        console.log("errorCallback = " + JSON.stringify(res));
      }
    });
  },

  /**
   * typeToClassName
   */
  typeToClassName: function(type) {
    var className;

    switch (type) {
      case 3:
      case 4:
        className = 'activeList_v2';
        break;
      case 5:
        className = 'activeList_v3';
        break;
      case 6:
        className = 'activeList_v4';
        break;
      default:
        className = '';
        break;
    }

    return className;
  },

  /**
   * formatResultData
   */

  formatResultData: function(result, type) {
    var that = this;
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
            item.Avatars[n] = "https://i1.mallcoo.cn/mc/6fa5ea8e-a46f-4333-a0f2-b8e0f82be95b_800x1_3_0_0.png"
          }else{
            if (item.Avatars[n].indexOf("http") == -1){
              item.Avatars[n] = common.formatImgUrl(item.Avatars[n], 32, 32, 1, 80);
            }
          }
        }
      }
      
      //状态
      switch (item.Status) {
        case 1:
          item.tagName = '进行中';
          item.tagClassName = 'flag2';
          break;
        case 2:
          item.tagName = '即将开始';
          item.tagClassName = 'flag1';
          break;
        case 3:
          item.tagName = '已结束';
          item.tagClassName = 'flag3';
          break;
        default:
          break;
      }

      //图片大小
      switch (type) {
        case 1:
          item.imgUrl = common.formatImgUrl(item.Photo, 176, 175, 1, 80);
          break;
        case 2:
        case 3:
        case 4:
        case 6:
          item.imgUrl = common.formatImgUrl(item.Photo, 750, 340, 1, 80);
          break;
        case 5:
          item.imgUrl = common.formatImgUrl(item.Photo, 370, 230, 1, 80);
          break;
        default:
          break
      }

      //活动时间
      item.Time = common.dateFormat(item.StartTime, 'yyyy.MM.dd') + '-' + common.dateFormat(item.EndTime, 'yyyy.MM.dd')
    })
    return result;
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
  getSelectData(e) {
    if (e.detail.date === '') {
      this.setData({
        currentData: this.data.currentDataList, //列表数据
        lastData: this.data.lastDataList, //列表数据
      })
      return
    }
    // let idList = this.data.idList;
    let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd')
    let tips = '以上为全部'
    //console.log("date = " + date);
    // let activityListJson = this.data.activityListJson
    // let activOldListJson = this.data.activOldListJson
    // activityListJson.PromotionModelList = []
    // activOldListJson.PromotionModelList = []

    let lastDataList = this.data.lastDataList
    let currentDataList = this.data.currentDataList
    let currentData = []
    let lastData = []
    
    var dateSelect = new Date(date)
    for (var i in currentDataList) {
      //console.log(currentDataList[i].dataStart);
      var dateStart = new Date(common.dateFormat(currentDataList[i].StartTime, 'yyyy-MM-dd'))
      var dateEnd = new Date(common.dateFormat(currentDataList[i].EndTime, 'yyyy-MM-dd'))
      if (dateStart.getTime() <= dateSelect.getTime() && dateEnd.getTime() >= dateSelect.getTime()) {
        currentData.push(currentDataList[i])
      }
    }
    for (var i in lastDataList) {
      var dateStart = new Date(common.dateFormat(lastDataList[i].StartTime, 'yyyy-MM-dd'))
      var dateEnd = new Date(common.dateFormat(lastDataList[i].EndTime, 'yyyy-MM-dd'))
      if (dateStart.getTime() <= dateSelect.getTime() && dateEnd.getTime() >= dateSelect.getTime()) {
        lastData.push(lastDataList[i])
      }
    }
    // var data = []
    // this.data.navBarData.forEach(function(item, index) {
    //   item.selected = false
    // })
    // data = this.data.navBarData
    if (currentData.length == 0 && lastData.length == 0) {
      tips = '暂无数据'
    }
    this.setData({
      loadText: tips,
      currentData: currentData,
      lastData: lastData,
      // navBarData: data,
    })
  },
  // getSelectData(e) {
  //   let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd');
  //   let startDate = date + " 00:00:00";
  //   let endDate = date + " 23:59:59" ;
  //   this.setData({
  //     timeType: 6,
  //     startDate: startDate,
  //     endDate: endDate,
  //     currentData: [], 
  //     lastData: [], 
  //     pageIndex: 1,
  //     hasCurrentData: true
  //   })
  //   this.getCurrentData();
  // },

  /**
      * 用户点击右上角分享
      */
  onShareAppMessage: function () {

    let shareUrl = this.shareUrl;
    return {
      title: this.data.pageTitle,
      path: shareUrl,
    }
  }
}))