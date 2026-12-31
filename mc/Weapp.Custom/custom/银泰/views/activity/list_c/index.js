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
        PromotionDisplayStyle: 1, //列表风格
        PromotionModelList: [], //显示列表数据
        List:[],//列表数据
      }, //活动列表
      activOldListJson: {
        PromotionDisplayStyle: 1, //列表风格
        PromotionModelList: [], //显示列表数据
        List:[],//列表数据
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
      categoryWidth: '',
      categoryID: -1,
      SignUpRecordURL:"",
      activeDays:[],
      orderField:6, //最热
    },

    /**
     * 生命周期函数--监听页面加载
     */
    onLoad: function(options) {
      let cateID = options.cateID?options.cateID:this.data.categoryID
      var that = this
      this.setData({
        categoryID: cateID,
        SignUpRecordURL:this.domain+"a/hui/"+getApp().globalData.mallId+"/activity/SignUpRecord"
      })
      // 获取分类数据
      this.getInitData()

      //获取页面高度用于scroll分页加载
      wx.getSystemInfo({
        success: function(res) {
          that.setData({
            windowHeight: res.windowHeight - that.data.navigationBarHeight,
          })
        },
      })
    },
    // 银泰首页分类
    getyttabs: function() {
      var categoryWidth = this.data.firstCateData.length

      this.setData({
        categoryWidth: categoryWidth,
      })
    },
    /**
     * 生命周期函数--监听页面初次渲染完成
     */
    onReady: function() {},

    /**
     * 获取分类数据(因为银泰只显示一级所以直接舍弃二级分类)
     */
    getInitData: function() {
      let categoryID=this.data.categoryID;
      let that = this
      let isExist=false;
      common.invokeAPI(
        getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetCategoryListAll?type=1&mallID=' + getApp().globalData.mallId,
        {},
        {
          successCallback: function(res) {
            let result = res.d
            let isLookBackShow = false
            let firstResult = []
            for (var i in result) {
              if(result[i].ID<0||result[i].ParentID!=-1){//不是一级标签的舍弃
                  continue;
              }
              result[i].TypeIcon=common.formatImgUrl(result[i].TypeIcon,88,88,0)
              if (categoryID != -1) //当categoryID不为-1的时候，取IsLookBackShow
              {
                if (result[i].ID == categoryID)
                {
                  isLookBackShow=result[i].IsLookBackShow;
                  isExist=true;
                }
              } 
              firstResult.push(result[i])
            }
            if(!isExist)//isExist为false的时候，默认取第一条
            {
              categoryID= firstResult[0].ID;
            }
            that.setData({
              isLookBackShow: isLookBackShow,
              firstCateData: firstResult,
              scrollTop: 0,
              categoryID: categoryID
            })
            // 获取分类数据
            that.getActivList(true)
            that.getyttabs()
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

    /**
     * 获取活动列表数据
     */
    getActivList: function(isFirst) {
      let that = this
      let isOldOver = this.data.isOldOver
      let isLookBackShow = this.data.isLookBackShow
      let isOver = this.data.isOver
      let activeDays=this.data.activeDays
      if (isOldOver) {
        return
      } //往期活动加载完
      if (isLookBackShow && isOver && !isOldOver) {
        // 需加载往期 + 有效期活动数据加载完 + 往期未加载完
        let pageIndex = this.data.pageIndex
        pageIndex++
        this.setData({
          loading: true,
          pageIndex: pageIndex,
          hasNoDataText: false,
          hasLoadingText: true,
          loadText: '正在加载中...',
        })
        this.getActivOldList(isFirst)
      }
      if (isOver) {
        return
      } ////有效期数据加载完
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
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID = this.data.categoryID
      postData.SubCategoryID = 0
      postData.pageIndex = this.data.pageIndex
      postData.pageSize = 100
      postData.orderField =  this.data.orderField
      postData.timeType = 0
      postData.isNeedSign = null
      postData.dataType = 0
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          let promotionDisplayStyle = result.PromotionDisplayStyle
          var proList = result.PromotionModelList ? result.PromotionModelList : []
          let activityListJson = that.data.activityListJson
          if (isFirst) {
            activityListJson.PromotionModelList = []
            activityListJson.List=[]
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
              proList[i].dataStart = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd');
              activeDays.push(proList[i].dataStart);
              activityListJson.PromotionModelList.push(proList[i])
              activityListJson.List.push(proList[i]);
            }
          }
          if (proList.length < that.data.pageSize) {
            that.setData({
              isOver: true,
            })
            if (!isLookBackShow) {
              that.setData({
                hasNoDataText: false,
                hasLoadingText: true,
                loadText: '以上为全部'
              })
            }
          }
          that.setData({
            loading: false,
            activityListJson: activityListJson,
            activeDays:activeDays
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
      let activeDays = this.data.activeDays;
      this.setData({
        loading: true,
      })
      let postData = {}
     
      postData.MallID = getApp().globalData.mallId
      postData.Type = 1
      postData.shopID = null
      postData.CategoryID =  this.data.categoryID
      postData.SubCategoryID =0
      postData.pageIndex = this.data.pageIndex
      postData.pageSize =50
      postData.orderField = this.data.orderField
      postData.timeType = 0
      postData.isNeedSign = null
      postData.dataType = 1
      common.invokeAPI(getApp().globalData.ApiRootUrl_Hui + 'Promotion/GetList', postData, {
        successCallback: function(res) {
          let result = res.d
          var proList = res.d.PromotionModelList ? res.d.PromotionModelList : []
          let activOldListJson = that.data.activOldListJson
          if (isFirst) {
            activOldListJson.PromotionModelList = []
            activOldListJson.List=[]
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
              proList[i].dataStart = common.dateFormat(proList[i].StartTime, 'yyyy-MM-dd');
              let status = proList[i].Status
              if (status == 1) {
                proList[i].flag = 'flag2'
              } else if (status == 2) {
                proList[i].flag = 'flag1'
              } else if (status == 3) {
                proList[i].flag = 'flag3'
              }
              activeDays.push(proList[i].dataStart);
              activOldListJson.PromotionModelList.push(proList[i])
              activOldListJson.List.push(proList[i]);
            }
          }
          if (proList.length < that.data.pageSize) {
            that.setData({
              isOldOver: true,
              hasNoDataText: false,
              hasLoadingText: true,
              loadText: '以上为全部',
            })
          }
          console.log(activeDays);
          that.setData({
            loading: false,
            activOldListJson: activOldListJson,
            activeDays: activeDays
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
      let loading = this.data.loading
      if (!loading) {
        this.getActivList(false)
      }
    },

    eventhandle: function(e) {
      var b = e.detail.scrollLeft / (e.detail.scrollWidth - wx.getSystemInfoSync().windowWidth)
      var categoryLineMove = b * 32
      this.setData({
        categoryLineMove: categoryLineMove,
      })
    },

    checkItemTab: function(e) {
      let activOldListJson = this.data.activOldListJson
      activOldListJson.PromotionModelList = []
      activOldListJson.List = []
      let activityListJson = this.data.activityListJson
      activityListJson.PromotionModelList = []
      activityListJson.List = []
      this.setData({
        categoryID: e.currentTarget.dataset.id,
        pageIndex: 0,
        isOver: false,
        isOldOver: false,
        activOldListJson:activOldListJson,
        activityListJson:activityListJson,
        activeDays:[]
      })
      this.getActivList(true);
    },

    openCalendar() {
      this.setData({
        hiddenFilterBox: true,
        hiddenMask: true,
      })
      this.selectComponent('#canlender').showCalendar()
      console.log(JSON.stringify(this.data.activeDays))
    },
    getSelectData(e) {
    if(e.detail.date === ''){
      this.setData({
        'activityListJson.PromotionModelList': this.data.activityListJson.PromotionModelList,//列表数据
        'activOldListJson.PromotionModelList': this.data.activOldListJson.PromotionModelList //列表数据
      })
      return;
    }
    let idList = this.data.idList;
    let date = common.dateFormat(e.detail.date, 'yyyy-MM-dd');
    let tips = "以上为全部";
    let activityListJson = this.data.activityListJson;
    let activOldListJson = this.data.activOldListJson;
    activityListJson.PromotionModelList = [];
    activOldListJson.PromotionModelList = [];
    for (var i in activityListJson.List){
      if (activityListJson.List[i].dataStart == date){
          activityListJson.PromotionModelList.push(activityListJson.List[i]);
      }
    }
    for (var i in activOldListJson.List) {
      if (activOldListJson.List[i].dataStart == date) {
          activOldListJson.PromotionModelList.push(activOldListJson.List[i]);
      }
    }
    if (activityListJson.PromotionModelList.length == 0 && activOldListJson.PromotionModelList.length == 0) {
      tips = "暂无数据"
    } 
    this.setData({
      loadText: tips,
      activityListJson: activityListJson,
      activOldListJson: activOldListJson,
    })
  }, // 点击遮罩
  resetBoxStatus: function() {
    var data = [];
    this.data.navBarData.forEach(function (item, index) {
      item.selected = false;
    })
    data = this.data.navBarData;
    this.setData({
      navBarData: data,
      hiddenFilterBox: true,
      hiddenMask: true
    })
    //console.log(JSON.stringify(this.data.navBarData))
  },
  }),
)
